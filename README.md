# 《归去来兮》プログラムの説明
 
主人公の移動でブーメランを間接的に操作し、敵を倒していく Unity 2D のサバイバルゲームです。
 
## 目次
 
- [ゲームの説明](#ゲームの説明)
- [プロジェクト](#プロジェクト)
- [ゲーム全体のフローチャート](#ゲーム全体のフローチャート)
- [主人公](#主人公)
- [アップグレードシステム](#アップグレードシステム)
- [Enemy.cs（敵）](#enemycs敵)
- [敵の状態ループと追跡](#敵の状態ループと追跡)
- [EnemySpawn.cs](#enemyspawncs)
- [UIと流れ](#uiと流れ)
 
## ゲームの説明
 
主人公が動くことで、間接的にブーメランを操作して敵を倒します。敵を倒すとだんだん強くなり、その成長によって、より強い敵の中で生き残ることを目指すゲームです。
 
## プロジェクト
 
- **プロジェクト構成**：Unity 2D、固定の見下ろしカメラ。ダメージはすべて Collider2D のトリガーで判定し、タグ `Player` / `Enemy` / `EnemyBullet` / `Weapon` を使う。
- **シーン**：`Start`（スタートメニュー。Game を読み込む）、`Game`（メインシーン）。`SampleScene` と `TestScene` はテスト用のみ。
- **メインの流れ（Main Loop）**：ゲーム開始 → EnemySpawn がウェーブごとに敵を出す → ブーメランが自動で攻撃 → 敵を倒すと経験値とスコアを獲得 → 経験値が満タンになると一時停止し、3つから1つ選んでアップグレード → HPが0以下になったらスコアを表示 → リスタート／終了。
 
| モジュール | スクリプト | 役割 |
|---|---|---|
| 主人公 | `Move`、`PlayerManager` | 移動と境界。HP、経験値、レベル、スコア、アップグレード効果（シングルトン：`PlayerManager.instance`） |
| 武器 | `Boomerang`、`Child`、`Bullet` | ブーメランの吸引運動とダメージ。子の付き添い。反射用の弾 |
| 敵 | `Enemy`、`SimpleEnemy`、`RushEnemy`、`ShootEnemy`、`EnemyBullet`、`Fade` | 基底クラスと3種類の行動。敵の弾。爆発エフェクトの自動消滅 |
| 流れ | `EnemySpawn`、`Pause` | ウェーブごとに敵を出す。アップグレード時の一時停止と選択肢の生成 |
| UI | `Resume`、`HP`、`EndGame`、`Restart`、`SwitchScene` | アップグレードボタン。HPバー。終了。リスタート。ゲーム開始 |
 
## ゲーム全体のフローチャート
 
<p align="center">
  <img src="images/game-flow.png" alt="ゲーム全体のフローチャート" width="320">
</p>
 
**プレイヤーは移動だけを担当します**：`Move` が主人公を動かし、`Boomerang` は引力に引かれて飛び、ダメージはすべて当たり判定（衝突）で発生します。時系列の流れは次のとおりです。
 
1. **開始**：Start シーンのボタンに `SwitchScene` が設定されていて、クリックすると Game シーンを読み込みます。
2. **初期化**：`PlayerManager.Start` で `level=1`、`nextExp=100`、`currentExp=0`、`maxHP=HP=100` を設定し、`FindObjectOfType` でブーメランを見つけて `weapon` に保存します。`EnemySpawn` の `countingtime` の初期値は0なので、最初のフレームですぐに第1ウェーブの敵が出ます。
3. **戦闘ループ**：`Move` が毎フレーム WASD を読み取って主人公を動かします。`Boomerang` は `FixedUpdate` の中で（主人公の位置 − 自分の位置）× `k` の力を受けます。主人公が動いた方向へブーメランが引っ張られ、その道中に触れた敵がダメージを受けます。敵はうろつきながら主人公に突進してきます（[敵の状態ループと追跡](#敵の状態ループと追跡)を参照）。
4. **成長**：敵の `curHP ≤ 0` になると Dead 状態になり、`currentExp` と `Score` にそれぞれ `exp` を加えます。`currentExp ≥ nextExp` になるとレベルアップします（[アップグレードシステム](#アップグレードシステム)を参照）。
5. **死亡**：`PlayerManager.Attacked` で HP が0以下になると `Dead()` を呼び出します。`timeScale=0` にしてリザルト画面を開き、Score を表示します。Restart で現在のシーンを再読み込みし、EndGame でゲームを終了します。
 
### ダメージ源一覧
 
| ダメージ源 | 受ける側 | 発生するタイミング | ダメージ量 |
|---|---|---|---|
| 敵の体 | 主人公 | `Enemy.OnTriggerEnter2D`：Player に触れた瞬間に1回だけ計算 | その敵の `attack`（「大弱智」は20、それ以外は10） |
| 敵の弾 | 主人公 | `EnemyBullet.OnTriggerEnter2D`、当たったらすぐ消える | 10 |
| ブーメラン | 敵 | トリガーに入った時に1回、その後は `attactInterval` 秒ごとに1回 | `attack`（初期値20） |
| 子の付き添い | 敵 | トリガーに入った時に1回、その後は0.25秒ごとに1回 | `attack`（初期値10） |
| 反射弾 | 敵 | `Bullet.OnTriggerEnter2D`、当たったらすぐ消える | 10 |
 
## 主人公
 
### Move.cs
 
| 変数 | 値 | 説明 |
|---|---|---|
| `moveSpeed` | 6 | 最大移動速度 Vmax |
| `boundray` | x ±8.5、y ±4.5 | 毎フレーム Clamp を行い、主人公は画面の外に出られない |
 
毎フレームの移動量 = (`GetAxis(Horizontal)`, `GetAxis(Vertical)`) × `moveSpeed` × `deltaTime`
 
### PlayerManager.cs（State Machine）
 
| 変数 | 初期値 | 説明 |
|---|---|---|
| `HP` / `maxHP` | 100 / 100 | 現在のHPと最大HP。HPバー = `HP / maxHP` |
| `HPReflexSpeed` / `HPReflexAmount` | 1 / 2（シーンで設定） | HP回復の間隔と1回あたりの回復量。内部タイマーは `HPClock` |
| `level` | 1 | 現在のレベル |
| `nextExp` / `currentExp` | 100 / 0 | レベルアップに必要な経験値 / 現在の経験値 |
| `Score` | 0 | スコア。累計の撃破経験値と同じ |
| `weapon` | Boomerang | アップグレード効果の対象。`Start` の中で `FindObjectOfType` で取得 |
| `pause` / `EndGame` | 参照 | アップグレード時の一時停止制御 / リザルト画面のオブジェクト |
| `shield` / `shieldRebornTime` | false / 0 | シールドのフラグ / シールドが再チャージされるまでの秒数（15 または 10） |
| `ChildEnhancedx`、`EliminateDanMux`、`ChildMaster`、`Rebond`、`Nuclear` | false | 強力なアップグレードを取得済みかどうかのフラグ。次に基本版を出すか上位版を出すかを決める |
| `isDead` | false | 死亡フラグ |
 
- **アップグレード**：`Update` の中で `currentExp ≥ nextExp` になったら → `level++`、`currentExp` を0にリセット、`nextExp` を ×1.25、そして `pause.OnPause()` を呼び出す。
- **被ダメージ**：`Attacked(damage)` で HP を減らし、`HP ≤ 0` になったら `Dead()` を呼び出す。
- **死亡**：`isDead=true`、`Time.timeScale=0` にし、リザルト画面を開いて「Score:」+ Score を表示し、主人公を破壊（`Destroy`）する。
- **HP回復**：`HP < maxHP` かつ `HPClock ≥ HPReflexSpeed` のとき、`HP += HPReflexAmount` を行い、さらに `maxHP` の段階に応じて追加回復する（≥130 で +1、≥150 で +2、≥170 で +3、≥200 で +4）。
 
### Boomerang.cs（ブーメランのスクリプトの説明）
 
| 変数 | 値 | 説明 |
|---|---|---|
| `player` | 主人公オブジェクト | 吸引の対象 |
| `k` | 20 | 吸引力の係数 K |
| `maxSpeed` | 1000 | 最大速度 Vmax |
| `attack` | 20 | 攻撃力 |
| `attactInterval` | 0 | ずっと接触しているときのダメージ判定の間隔（秒）。0 の場合は毎物理フレーム |
| `destroyDanMu` / `reboundDanMu` | false | 弾を消す / 弾を反射する のスイッチ |
| `childPrefab`、`childPosition`、`childrenList` | — | 子分のプレハブ、子分の配置位置 Transform、生成済みの子分 |
| `curChildren` / `maxChildren` | 0 / 4 | 現在の子分の数 / 子分の最大数 |
| `bullet` | Bullet プレハブ | 反射時に生成される弾 |
| `boundray` | ±9 / ±5 | 定義はされているが、制限のコードがコメントアウトされているため、画面の外に飛び出せる |
 
**動き（`FixedUpdate`）**：`rb.AddForce((主人公の位置 − 自分の位置) × k)` を加えます。距離が遠いほど吸引力が大きくなります。速度が `maxSpeed` を超えたら切り捨て（制限）ます。1秒間に720°自転します。
 
### Child.cs と Bullet.cs の内容
 
| スクリプト | 変数 | 動き |
|---|---|---|
| `Child` | `attack=10`、`attactInterval=0.25` | 自転する。スロットの下に付いてブーメランと一緒に回り、決まった半径・決まった角速度で公転する。ダメージ判定はブーメランと同じ |
| `Bullet`（プレイヤーの弾） | `attack=10`、`speed=10` | `transform.up` の方向に飛ぶ。3秒後に消える。Enemy に当たるとダメージを与えて消える |
 
## アップグレードシステム
 
### アップグレードの流れ（経験値 → 一時停止 → 3つから1つ選ぶ → 再開）
 
1. **経験値の獲得**：`Enemy.Dead()` で `exp` を `currentExp` に加えます（普通の小さな敵 50、普通の大きな敵 75、ダッシュ敵 75、単発敵 100、三連発敵 150）。
2. **アップグレード判定**：`PlayerManager.Update` が毎フレーム `currentExp ≥ nextExp` をチェックします。満たしていれば `level++`、`currentExp` を0にリセット（あふれた経験値は保持しない）、`nextExp` を ×1.25 にして、`pause.OnPause()` を呼び出します。各レベルに必要な経験値は約 100、125、156、195、244、305…… となります。
3. **一時停止**：`OnPause` が `Time.timeScale` を0にします。敵の移動、敵を出すカウントダウン、主人公の移動はすべて `deltaTime` を使い、ブーメランは物理フレームで動くので、すべてが止まります。
4. **選択肢の生成**：`OnPause` はまず、今回のアップグレードがどの種類かを判断します。
    - `level % 6 ≠ 0`、または `Nuclear`・`ChildMaster`・`Rebond` の3つの上位アップグレードをすべて取得済み → **通常アップグレード**：番号1〜5の中から重複なしでランダムに3つ選ぶ。「子分を獲得」が選ばれたとき、`weapon.curChildren ≥ 4` なら、その欄を攻撃力／半径／HP上限（対応する欄は1／2／3）に変更する。
    - それ以外（`level % 6 == 0`）→ **強力アップグレード**：3つの欄は固定で、各欄は自分のフラグを見て基本版か上位版を出す（次の表を参照）。
 
    `createbutton(欄, 番号)` が x=-300／0／300 の位置に `UpgradeButton` を生成し、番号を `Resume.UpgradeType` に書き込みます。
5. **選択**：ボタンをクリックすると `Resume.OnClick` が発動し、`UpgradeType` に応じて `PlayerManager` の対応するメソッドを呼び出します（後ろの番号表を参照）。
6. **再開**：`pause.Resume()` が `timeScale` を1に戻し、3つのボタンを破壊して `UpgradeMenu` を閉じます。
 
### 強力アップグレードの進化チェーン
 
3つのルートはそれぞれ2段階あり、欄は固定で、判定フラグによってどちらのレベルを出すかが決まります。
 
| 欄 | 判定フラグ | フラグが false | フラグが true |
|---|---|---|---|
| 子分 | `ChildEnhancedx` | 子分改造（レベル6） | 子分マスター（レベル9） |
| 弾幕 | `EliminateDanMux` | 弾切りブレード（レベル7） | 反射ブレード（レベル10） |
| シールド | `shield` | チャージシールド（レベル8） | 核エネルギーシールド（レベル11） |
 
## Enemy.cs（敵）
 
| 変数 | 説明 |
|---|---|
| `attack` | 主人公に接触したときに与えるダメージ |
| `maxHP` / `curHP` | 最大HP / 現在のHP |
| `exp` | 撃破報酬。`currentExp` と `Score` の両方に加算される |
| `moveSpeed` | 移動速度 |
| `enemyState` | 状態の列挙型：`Idle`、`Patrol`、`Attack`、`Dead` |
| `idleTime` / `partrolTime` / `attackTime` | 各状態の継続時間（秒）。`clock` が状態のタイマー |
| `boundray` | x ±8.5、y ±4.5。敵は画面の外に出られない |
| `Explode` | 死亡時の爆発プレハブ。`Fade`（`countingtime=0.5`）によって自動で消える |
 
## 敵の状態ループと追跡
 
**Attack 状態のときだけ主人公の方向を固定し、それ以外の時間はランダムにうろつく**
 
<p align="center">
  <img src="images/enemy-state-loop.png" alt="敵の状態ループ（Idle → Patrol → Attack）" width="320">
</p>
 
- **Idle**：`clock` が `idleTime` に達すると Patrol に切り替わります。その間は移動しません。
- **Patrol**：`transform.up` の方向に `moveSpeed` で進みます。`clock % 2 < 0.1` の時間帯（Patrol の最初と、その後2秒ごと）に、毎フレームランダムに0〜45°回転します。この時間帯はフレームごとに回転が重なるので、実際の向きの変化はもっと大きくなります。`clock ≥ partrolTime` になると Attack に切り替わります。
- **Attack**：`clock < 0.1` の最初の数フレームで、`Quaternion.FromToRotation(Vector3.up, 主人公の位置 − 自分の位置)` を使って向きを主人公の方向に合わせます。その後はもう回転しません。`clock ≥ attackTime` になると Idle に戻ります。
- **Dead**：`Attacked` の中で `curHP ≤ 0` になったら `enemyState` を Dead にし、次の `Update` で `Dead()` を実行します。
 
| 敵の種類 | Attack 段階での動き |
|---|---|
| `SimpleEnemy`（小さい、大きい） | 方向を固定した後、`moveSpeed` でまっすぐ進む |
| `RushEnemy`（ダッシュ敵） | 方向を固定した後、`dashSpeed=15` でまっすぐ `attackTime` 秒間ダッシュする。その間は画像が rush に変わり、終わると simple に戻る |
| `ShootEnemy`（単発、三連発） | 方向を固定した後、`bulletSpawnerList` の各発射点から1発ずつ弾を生成する。そのフレームですぐに Idle に戻る。射撃周期は約 `idleTime + partrolTime` |
 
## EnemySpawn.cs
 
### 敵を出す処理の流れ（毎フレーム実行）
 
1. **カウントダウン**：`countingtime` から毎フレーム `deltaTime` を引き、0以下になったら敵を1ウェーブ分出します。開始時は `countingtime=0` なので、第1ウェーブはすぐに出現します。また `Start` でも先に小さい普通の敵を1体出します。
2. **リセット**：`countingtime = maxtime` にします。もし `maxtime ≥ 5` なら `maxtime` を 0.5 減らします。ウェーブの間隔は15秒から徐々に短くなり、最短で4.5秒になります。
3. **数の係数**：`wave` が偶数のとき `monsternumber`（以下 n）に1を加えるので、`n = wave / 2`（整数除算）になります。
4. **生成**：`wave` に応じて下の表を参照し、各敵を `positionx` の8つの出現位置の中からランダムに1つ選んで生成します。最後に `wave++` します。
5. **難易度の上昇**：大きい普通の敵は第3ウェーブから、ダッシュ敵は第6ウェーブから、単発弾の敵は第11ウェーブから、三連発弾の敵は第16ウェーブから出現します。第11ウェーブ以降は小さい普通の敵は出なくなります。
 
## UIと流れ
 
- **`HP.cs`**：HPバーの `Image.fillAmount = HP / maxHP`。
- **`Pause.cs` / `Resume.cs`**：アップグレードメニューの生成とクリック処理。`Resume` 上の Attack、Radius、HP、minion、Speed は5つの基本アップグレードアイコン。
- **`EndGame.cs`**：リザルト画面のボタン。`Application.Quit()`。
- **`Restart.cs`**：`timeScale=1` にして、現在のシーンを再読み込みする。
- **`SwitchScene.cs`**：開始ボタン。`LoadScene("Game")`。
