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
		m_charObj.SetActiveSafely(p2: false);
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2);
	}

	public void UpdatePanel(List<int> p1, List<int> p2)
	{
		m_heroPool.Deactive();
		foreach (int item in p1)
		{
			m_heroPool.Allocate().UpdateItem(item, p2: true, p2.Contains(item));
		}
	}
}
