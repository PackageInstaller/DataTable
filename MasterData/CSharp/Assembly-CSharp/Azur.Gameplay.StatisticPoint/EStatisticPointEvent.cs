using UnityEngine;

namespace Azur.Gameplay.StatisticPoint;

public enum EStatisticPointEvent
{
	[InspectorName("宠物解谜埋点事件")]
	EPetPuzzle = 10,
	[InspectorName("剧情文案选项埋点事件")]
	EStoryTextOption,
	[InspectorName("镜头设置埋点事件")]
	ECameraSettings,
	[InspectorName("图像设置埋点事件")]
	EGraphicsSettings,
	[InspectorName("场景加载")]
	ESceneLoading,
	[InspectorName("资源下载埋点事件")]
	EResourceDownload,
	[InspectorName("邮件外链跳转埋点事件")]
	EMailURLJump,
	[InspectorName("性能情况埋点事件")]
	EPerformanceData,
	[InspectorName("家园中枢埋点事件")]
	EHomeCenter,
	[InspectorName("帕米邮件点击事件")]
	EPamiLetterClick,
	[InspectorName("进入商城事件")]
	EEnterMall,
	[InspectorName("点击公告事件")]
	ERedirect,
	[InspectorName("改键事件")]
	EClientKeyboard,
	[InspectorName("分享事件")]
	EShare,
	[InspectorName("装备灵子推荐埋点事件")]
	EWeaponRecommend,
	[InspectorName("固定途径跳转界面埋点事件")]
	EMainPage2,
	[InspectorName("多人主城切换埋点事件")]
	EMultiPlayerCityChange,
	[InspectorName("多人主城分线切换埋点事件")]
	EMultiPlayerCityLineChange,
	[InspectorName("家具交互埋点事件")]
	EHomeDormFurnitureInteract,
	[InspectorName("养成玩法事件")]
	EXiaoyuSession,
	[InspectorName("丝袜交互埋点事件")]
	EHomeDormFurnitureStocking,
	[InspectorName("手柄连接成功事件")]
	EGamepadConnect,
	[InspectorName("手柄使用时长事件")]
	EGamepadDuration,
	[InspectorName("点击活动提前解锁")]
	EActivityQuickUnlock,
	[InspectorName("游戏资源热更进入游戏")]
	EPatchEnterGame,
	[InspectorName("商城点击商品购买")]
	ERechargeClick,
	[InspectorName("SDK发起支付")]
	ERechargeStart,
	[InspectorName("SDK收到已付款通知")]
	ERechargeReceive,
	[InspectorName("发货通知")]
	ERechargeDeliver,
	[InspectorName("活动分享")]
	EShareActivity,
	[InspectorName("活动分享")]
	EShareGacha,
	[InspectorName("捏脸推荐方案")]
	ERoleFaceRcmd,
	[InspectorName("调用SDK唤起建联页")]
	ESdkTriggerPage,
	[InspectorName("Xiaoyu Click")]
	EXiaoyuClick,
	[InspectorName("Qiandai Click")]
	EQiandaiClick,
	[InspectorName("商城推荐页内点击跳转")]
	EShopRecommendJumpClick
}
