using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectActivityUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RightBottomGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectCardButton;

	[AutoBind("./RightBottomGroup/CatStoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./RightBottomGroup/ReadButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_readButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./RightBottomGroup/ReadButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_readButtonRedPoint;

	[AutoBind("./RightBottomGroup/CatStoreButton/RedMarkImage", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_storeButtonRedPoint;

	[AutoBind("./PVButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pvButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		m_pvButton.SetActiveSafely(configDataUnrealSeaSetting.Video != 0);
	}

	public void UpdateRedPoint(int p1, int p2, bool p3)
	{
		bool p4 = false;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ULRCollectLevelUtils.HasRedPoint(p1, i, p3))
			{
				p4 = true;
				break;
			}
		}
		m_readButtonRedPoint.SetActiveSafely(p4);
		m_storeButtonRedPoint.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(p1));
	}
}
