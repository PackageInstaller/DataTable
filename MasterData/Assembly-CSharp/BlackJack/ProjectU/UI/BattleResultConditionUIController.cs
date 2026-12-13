using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleResultConditionUIController : BattleResultProcessSequenceUIController
{
	[AutoBind("./Condition1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condition1Obj;

	[AutoBind("./Condition2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condition2Obj;

	[AutoBind("./Condition3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condition3Obj;

	private List<BattleResultConditionItemUIController> m_starCtrlList = new List<BattleResultConditionItemUIController>();

	private BattleResultDataCollection m_collection;

	public override bool canStart
	{
		get
		{
			if (m_collection != null)
			{
				return m_collection.needAppraise;
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitStarCtrl(m_condition1Obj);
		InitStarCtrl(m_condition2Obj);
		InitStarCtrl(m_condition3Obj);
	}

	private void InitStarCtrl(GameObject _1)
	{
		BattleResultConditionItemUIController battleResultConditionItemUIController = GameObjectUtility.AddControllerToGameObject<BattleResultConditionItemUIController>(_1);
		m_starCtrlList.Add(battleResultConditionItemUIController);
		AddProcess(battleResultConditionItemUIController);
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_collection = _1;
		if (!m_collection.needAppraise)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < _1.starFlagList.Count; i++)
		{
			m_starCtrlList.get_Item(i).UpdateView(_1.starStrList.get_Item(i), _1.starFlagList.get_Item(i));
			if (_1.starFlagList.get_Item(i))
			{
				if (list.Count > 0)
				{
					int num = list.get_Item(0);
					m_starCtrlList.get_Item(i).SwapIconPos(m_starCtrlList.get_Item(num));
					list.RemoveAt(0);
					list.Add(num);
				}
			}
			else
			{
				list.Add(i);
			}
		}
	}
}
