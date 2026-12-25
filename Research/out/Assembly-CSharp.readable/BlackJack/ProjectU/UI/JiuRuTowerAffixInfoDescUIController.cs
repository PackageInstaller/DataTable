using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerAffixInfoDescUIController : UIControllerBase
{
	private GameObjectPool<JiuRuTowerAffixInfoItemUIController> m_descItemPool = new GameObjectPool<JiuRuTowerAffixInfoItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPrefab;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_backButton", OnBackButtonClick);
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixInfoItemUIController>(m_descPrefab);
		m_descItemPool.Setup(m_descPrefab, m_descRoot);
		m_descPrefab.SetActiveSafely(p2: false);
	}

	public void ShowOrClosePanel(bool p1)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close");
	}

	public void UpdatePanel(List<int> p1, JiuruTowerType p2)
	{
		m_descItemPool.Deactive();
		foreach (int item in p1)
		{
			m_descItemPool.Allocate(out var _).UpdateItem(item, p2);
		}
	}

	public void UpdateCompanionPanel(List<int> p1)
	{
		m_descItemPool.Deactive();
		foreach (int item in p1)
		{
			m_descItemPool.Allocate(out var _).UpdateCompanionItem(item);
		}
	}

	public void UpdateJiuRuProPanel(int p1)
	{
		m_descItemPool.Deactive();
		if (m_descItemPool.Allocate().UpdateJiuRuProItem(p1))
		{
			ShowOrClosePanel(p1: true);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ShowOrClosePanel(p1: false);
	}
}
