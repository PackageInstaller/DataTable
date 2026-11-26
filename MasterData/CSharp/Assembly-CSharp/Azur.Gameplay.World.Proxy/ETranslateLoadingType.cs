using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public enum ETranslateLoadingType
{
	[InspectorName("默认展示")]
	Default,
	[InspectorName("普通传送界面展示")]
	UIShow,
	[InspectorName("仅有黑幕界面展示")]
	UIBlack,
	[InspectorName("仅有白幕界面展示")]
	UIWhiteshow,
	[InspectorName("近点传送不展示黑幕")]
	NearNoBlack,
	[InspectorName("新同场景传送表现测试")]
	NewEffectTest,
	[InspectorName("黑屏过渡传送[玩法用]")]
	BlackScreenTransfer
}
