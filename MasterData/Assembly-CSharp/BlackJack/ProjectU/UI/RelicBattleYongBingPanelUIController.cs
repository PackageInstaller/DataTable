using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleYongBingPanelUIController : UIControllerBase
{
	private GameObjectPool<RelicBattleHeroIconUIController> m_heroPool = new GameObjectPool<RelicBattleHeroIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/Hero/HeroGroupScrollView/ViewPort/Content/HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charObj;

	[AutoBind("./Detail/Hero/HeroGroupScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charRoot;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<RelicBattleHeroIconUIController>(m_charObj);
		m_heroPool.Setup(m_charObj, m_charRoot);
		m_charObj.SetActiveSafely(_1: false);
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1);
	}

	public void UpdatePanel(List<int> _1, List<int> _1)
	{
		m_heroPool.Deactive();
		foreach (int item in _1)
		{
			m_heroPool.Allocate().UpdateItem(item, _1: true, _1.Contains(item));
		}
	}
}
