using System.ComponentModel;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

public enum EPetCatchTimelineEventType
{
	[Description("无")]
	None = 0,
	[Description("(捕捉阶段)通知手上奇波球出现")]
	Timeline_CastShpere = 1,
	[Description("(捕捉阶段)通知开始抓捕时播放奇波球爆炸效果")]
	Timeline_ShpereBroke = 2,
	[Description("(捕捉阶段)通知连线特效首次出现")]
	Timeline_CastLineRender = 3,
	[Description("(捕捉阶段)通知抓捕后连线特效消失")]
	Timeline_LineRenderHide = 4,
	[Description("(捕捉阶段)通知抓捕后镜头开始推进")]
	Timeline_CameraToTarget = 5,
	[Description("(捕捉阶段)通知抓捕后隐藏奇波球")]
	Timeline_SphereHide = 6,
	[Description("(捕捉阶段)通知抓捕后隐藏选中发光效果和贴花")]
	Timeline_ChooseHide = 7,
	[Description("(捕捉阶段)四叶草出现,播放动画")]
	Timeline_UIGrassShow = 8,
	[Description("(捕捉阶段)出现压暗效果")]
	Timeline_StartDark = 9,
	[Description("(结果阶段)通知镜头进行第一次推进")]
	Timeline_NotifyCameraFirstMove = 21,
	[Description("(结果阶段)通知镜头进行第二次推进")]
	Timeline_NotifyCameraSecondMove = 22,
	[Description("(结果阶段)通知镜头进行第三次推进")]
	Timeline_NotifyCameraThirdMove = 23,
	[Description("(结果阶段)通知镜头进行第一次拉回")]
	Timeline_NotifyCameraFirstBack = 24,
	[Description("(结果阶段)通知镜头进行第二次拉回")]
	Timeline_NotifyCameraSecondBack = 25,
	[Description("(结果阶段)捕捉结束，镜头切回游戏")]
	Timeline_NotifyCameraBackGame = 26,
	[Description("(结果阶段)捕捉成功，播放怪物捕获成功特效")]
	Timeline_NotifyCatchSuccessEffect = 27,
	[Description("(结果阶段)捕捉成功，移除怪物")]
	Timeline_NotifyCatchRemoveMonster = 28,
	[Description("(结果阶段)通知镜头进行第一次推进时播放line特效")]
	Timeline_NotifyCameraFirstMoveLineVfx = 29,
	[Description("(结果阶段)通知镜头进行第一次推进时播放star特效")]
	Timeline_NotifyCameraFirstMoveStarVfx = 30,
	[Description("(结果阶段)通知镜头进行第二次推进时播放line特效")]
	Timeline_NotifyCameraSecondMoveLineVfx = 31,
	[Description("(结果阶段)通知镜头进行第二次推进时播放star特效")]
	Timeline_NotifyCameraSecondMoveStarVfx = 32,
	[Description("(结果阶段)通知镜头进行第三次推进时播放line特效")]
	Timeline_NotifyCameraThirdMoveLineVfx = 33,
	[Description("(结果阶段)通知镜头进行第三次推进时播放star特效")]
	Timeline_NotifyCameraThirdMoveStarVfx = 34,
	[Description("(四叶草增长)四叶草第一次增长变化")]
	Timeline_UIGrassPerChangeFirst = 35,
	[Description("(四叶草增长)四叶草第二次增长变化")]
	Timeline_UIGrassPerChangeSecond = 36,
	[Description("(四叶草增长)四叶草第三次增长变化")]
	Timeline_UIGrassPerChangeThird = 37,
	[Description("(四叶草增长)四叶草第三次成功特效")]
	Timeline_UIGrassPerChangeSuccess = 38,
	[Description("(四叶草增长)四叶草失败消散")]
	Timeline_UIGrassPerChangeFail = 39,
	[Description("(100大跳字)抓捕成功出现大跳字")]
	Timeline_UISuccessBigNum = 40,
	[Description("(四叶草增长)四叶草缓慢增长")]
	Timeline_UIGrassPerChangeSlow = 41,
	[Description("(结果阶段)压暗结束")]
	Timeline_EndDark = 42,
	[Description("(结果阶段)关闭UI")]
	Timeline_CloseUI = 43,
	[Description("播放音效")]
	Timeline_PlayAudio = 44,
	[Description("显示抓捕结果界面")]
	Timeline_ShowPetCatchResult = 45,
	[Description("(结果阶段)通知镜头进行第三次拉回")]
	Timeline_NotifyCameraThridBack = 46,
	[Description("(结果阶段)通知镜头抓取推进")]
	Timeline_NotifyCameraFourMove = 47
}
