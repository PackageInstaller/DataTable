using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FatigueDamageUIController : UIControllerBase
{
	public FatigueDamageCardUI m_fatigueDamageCardUI;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUiState;

	[AutoBind("./Root/Detail/CenterItemGroup/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_caardDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodHunFuSanJinPrefab.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fatigueDamageCardUI = FatigueDamageCardUI.Create(m_caardDummy.transform);
	}

	public void RefreshUI(int _1)
	{
		m_fatigueDamageCardUI.RefreshUI(_1);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		if (_1)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUiState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_mainUiState, "Close", false, true);
		UIPlayingEffectInfo uIPlayingEffectInfo3 = new UIPlayingEffectInfo(m_fatigueDamageCardUI.m_mainUIState, "Disappear", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo2, uIPlayingEffectInfo3);
	}
}
