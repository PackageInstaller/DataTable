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
		m_descPrefab.SetActiveSafely(_1: false);
	}

	public void ShowOrClosePanel(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void UpdatePanel(List<int> _1, JiuruTowerType _1)
	{
		m_descItemPool.Deactive();
		foreach (int item in _1)
		{
			m_descItemPool.Allocate(out var _).UpdateItem(item, _1);
		}
	}

	public void UpdateCompanionPanel(List<int> _1)
	{
		m_descItemPool.Deactive();
		foreach (int item in _1)
		{
			m_descItemPool.Allocate(out var _).UpdateCompanionItem(item);
		}
	}

	public void UpdateJiuRuProPanel(int _1)
	{
		m_descItemPool.Deactive();
		if (m_descItemPool.Allocate().UpdateJiuRuProItem(_1))
		{
			ShowOrClosePanel(_1: true);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ShowOrClosePanel(_1: false);
	}
}
