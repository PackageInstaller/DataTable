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
		m_detailRoot.SetActiveSafely(_1: false);
	}

	public void ShowBattleCondition(Action _1)
	{
		IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024UCd();
		if (battleCompReferee != null && m_winConditionUIController != null)
		{
			m_winConditionUIController.UpdateView(battleCompReferee._0024Pad());
		}
		m_battleConditionStateController.SetActiveSafely(_1: true);
		m_battleConditionStateController.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_battleConditionStateController.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
