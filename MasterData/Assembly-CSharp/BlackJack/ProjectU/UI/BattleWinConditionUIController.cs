using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleWinConditionUIController : UIControllerBase
{
	private ConditionUIController m_winConditionUIController;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_battleConditionStateController;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_detailRoot;

	[AutoBind("./DetailGroup/ConditionListGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_winConditionGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_winConditionUIController = GameObjectUtility.AddControllerToGameObject<ConditionUIController>(m_winConditionGroup);
		m_detailRoot.SetActiveSafely(p2: false);
	}

	public void ShowBattleCondition(Action p1)
	{
		IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024WDd();
		if (battleCompReferee != null && m_winConditionUIController != null)
		{
			m_winConditionUIController.UpdateView(battleCompReferee._0024Qbd());
		}
		m_battleConditionStateController.SetActiveSafely(p2: true);
		m_battleConditionStateController.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_battleConditionStateController.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
