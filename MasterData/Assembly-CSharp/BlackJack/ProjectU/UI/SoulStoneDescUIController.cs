using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulStoneDescUIController : UIControllerBase
{
	private SoulStonePropDesUICtrl m_mainInfoCtrl;

	private bool m_isPanelShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bgButton;

	[AutoBind("./SoulDescInfo", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mainInfoRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainInfoCtrl = GameObjectUtility.AddControllerToGameObject<SoulStonePropDesUICtrl>(m_mainInfoRoot);
		m_bgButton.onClick.AddListener(HidePanel);
	}

	public void ShowSoulStoneDesc(SoulItemInfo _1)
	{
		if (!m_isPanelShow)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: false, delegate
			{
				m_isPanelShow = true;
			});
		}
		m_mainInfoCtrl.m_curActor = null;
		m_mainInfoCtrl.ShowSoulTipDesc(_1, false, false);
	}

	public void HidePanel()
	{
		if (m_isPanelShow)
		{
			m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				m_isPanelShow = false;
			});
		}
	}
}
