using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class KiboCatchAimAssistMode1Config
{
	[Tooltip("准星多远范围内的怪才会被吸附考虑。单位是屏幕像素（按 1080p 折算），调大更容易吸到远处的怪")]
	public float captureRadiusPx = 200f;

	[Tooltip("玩家要把准星往怪身上凑多少像素，才判定为“想吸它”。调小更容易触发吸附，调大则需要更明确地瞄过去")]
	public float enterClosingPx = 20f;

	[Tooltip("上面那个“凑近量”每秒衰减多少。玩家中途改方向时，之前攒的意图会按这个速度消掉。调大＝更看重当下这一下的操作")]
	public float enterDecay = 1.5f;

	[Tooltip("吸上去时镜头飞过去的时间，单位秒。调大更柔和但会有拖拽感，调小更干脆但容易突兀")]
	public float enterDuration = 0.08f;

	[Tooltip("小于这个值的镜头输入当作手抖忽略，不参与吸附判定。防止玩家不动时误吸")]
	public float minInput = 0.01f;

	[Tooltip("锁定后想挣脱需要累积多少输入量。调大＝黏得更牢不容易甩开，调小＝轻轻一拨就脱锁")]
	public float exitBudget = 2f;

	[Tooltip("刚吸上的这段时间内不判定脱锁，单位秒。防止玩家瞄过去那一下的手指余量立刻把锁甩掉")]
	public float exitArmDelay = 0.16f;

	[Tooltip("挣脱进度每秒衰减多少。玩家拨一下就停手时，进度会按这个速度回落。调大＝必须持续用力才能脱锁")]
	public float exitDecay = 12f;

	[Tooltip("脱锁距离的宽容倍数。怪跑到“吸附半径 × 本值”之外才真正断开，避免在边界上反复吸住又松开")]
	public float releaseHysteresis = 1.5f;

	[Tooltip("刚甩掉的怪在这段时间内不会被重新吸住，单位秒。防止刚挣脱又被吸回去")]
	public float reentryCooldown = 0.3f;

	[Tooltip("换锁的方向要求：玩家拨动方向和“目标在准星哪一侧”的吻合度门槛，取值 -1~1。1 ＝必须完全朝着那只怪拨，0.5 ＝大致朝那个方向就行，调低会更容易误换目标")]
	public float switchDirectionDot = 0.5f;

	[Tooltip("换锁时远处目标的权重。1 ＝远近一样容易换，越小越偏向换给离准星近的怪")]
	public float switchMinDistanceWeight = 0.5f;

	[Tooltip("换锁比脱锁容易多少，取值 0~1。玩家挣脱时如果朝向另一只怪的意图达到“挣脱值 × 本值”，就直接换锁而不是放空。调小＝更倾向于换目标，调大＝更倾向于彻底脱锁")]
	public float switchThresholdRatio = 0.35f;

	[Tooltip("锁定后镜头跟随怪移动的迟滞，单位秒。0 ＝每帧硬贴（默认），调大镜头会拖在怪后面一点，更软但可能跟不上快速移动的怪")]
	public float followDamp;
}
