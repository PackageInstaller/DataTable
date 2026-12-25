using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionAffixInfoDescUIController : UIControllerBase
{
	private GameObjectPool<JiuRuTowerAffixInfoItemUIController> m_descItemPool1 = new GameObjectPool<JiuRuTowerAffixInfoItemUIController>();

	private GameObjectPool<JiuRuTowerAffixInfoItemUIController> m_descItemPool2 = new GameObjectPool<JiuRuTowerAffixInfoItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPrefab;

	[AutoBind("./FixGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descRoot1;

	[AutoBind("./DescScorllView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descRoot2;

	[AutoBind("./DescScorllView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descRootScrollView;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_backButton", OnBackButtonClick);
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixInfoItemUIController>(m_descPrefab);
		m_descItemPool1.Setup(m_descPrefab, m_descRoot1);
		m_descItemPool2.Setup(m_descPrefab, m_descRoot2);
		m_descPrefab.SetActiveSafely(p2: false);
	}

	public void ShowOrClosePanel(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void UpdatePanel(List<int> p1, JiuruTowerType p2)
	{
		m_descItemPool1.Deactive();
		m_descItemPool2.Deactive();
		m_descRootScrollView.verticalNormalizedPosition = 1f;
		GameObjectPool<JiuRuTowerAffixInfoItemUIController> gameObjectPool = ((p1.Count > 3) ? m_descItemPool2 : m_descItemPool1);
		foreach (int item in p1)
		{
			gameObjectPool.Allocate(out var _).UpdateItem(item, p2);
		}
		m_descRoot1.SetActiveSafely(p1.Count <= 3);
		m_descRootScrollView.SetActiveSafely(p1.Count > 3);
	}

	public void UpdateCompanionPanel(List<int> p1)
	{
		m_descItemPool1.Deactive();
		m_descItemPool2.Deactive();
		m_descRootScrollView.verticalNormalizedPosition = 1f;
		GameObjectPool<JiuRuTowerAffixInfoItemUIController> gameObjectPool = ((p1.Count > 3) ? m_descItemPool2 : m_descItemPool1);
		foreach (int item in p1)
		{
			gameObjectPool.Allocate(out var _).UpdateCompanionItem(item);
		}
		m_descRoot1.SetActiveSafely(p1.Count <= 3);
		m_descRootScrollView.SetActiveSafely(p1.Count > 3);
	}

	public void UpdateJiuRuProPanel(int p1)
	{
		m_descItemPool1.Deactive();
		if (m_descItemPool1.Allocate().UpdateJiuRuProItem(p1))
		{
			ShowOrClosePanel(p1: true);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ShowOrClosePanel(p1: false);
	}
}
