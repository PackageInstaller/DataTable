using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleResultActorRewardSequenceUIController : BattleResultProcessUIController
{
	[AutoBind("./ScrollView/Viewport/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	private List<BattleResultActorRewardUIController> m_actorCtrlList = new List<BattleResultActorRewardUIController>();

	private List<ActorRewardBaseUIController> m_waitAnimActorCtrlList = new List<ActorRewardBaseUIController>();

	private BattleResultDataCollection m_collection;

	private const int m_maxActorCount = 6;

	public override bool canStart
	{
		get
		{
			for (int i = 0; i < m_actorCtrlList.Count; i++)
			{
				if (m_actorCtrlList.get_Item(i).needPlay)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnActorItemInit);
	}

	private void OnActorItemInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleResultActorRewardUIController battleResultActorRewardUIController = GameObjectUtility.AddControllerToGameObject<BattleResultActorRewardUIController>(_1.obj);
		battleResultActorRewardUIController.actionOnEnd = (Action<ActorRewardBaseUIController>)Delegate.Combine(battleResultActorRewardUIController.actionOnEnd, new Action<ActorRewardBaseUIController>(OnActorAnimEnd));
		_1.AddComponent(battleResultActorRewardUIController);
	}

	private void OnActorAnimEnd(ActorRewardBaseUIController _1)
	{
		m_waitAnimActorCtrlList.Remove(_1);
		if (m_waitAnimActorCtrlList.Count == 0)
		{
			End();
		}
	}

	protected override void OnBeforeStartProcess()
	{
		if (m_collection.battleType != BattleType.BattleType_XiyouStory && m_collection.battleType != BattleType.BattleType_XiyouStoryBoss && m_collection.battleType != BattleType.BattleType_XiyouBoss)
		{
			this.SetActiveSafely(_1: true);
			m_state.SetToUIStateExtra("Normal");
			base.OnBeforeStartProcess();
		}
	}

	protected override void OnStartProcess()
	{
		m_waitAnimActorCtrlList.Clear();
		for (int i = 0; i < m_actorCtrlList.Count; i++)
		{
			m_waitAnimActorCtrlList.Add(m_actorCtrlList.get_Item(i));
		}
		for (int j = 0; j < m_actorCtrlList.Count; j++)
		{
			m_actorCtrlList.get_Item(j).Play();
		}
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		this.SetActiveSafely(_1: false);
		m_collection = _1;
		m_pool.ReleaseAll();
		m_actorCtrlList.Clear();
		int num = Mathf.Max(6, _1.actorInfoList.Count);
		for (int i = 0; i < num; i++)
		{
			BattleResultActorRewardUIController battleResultActorRewardUIController = m_pool.FetchComponent<BattleResultActorRewardUIController>();
			if (i < _1.actorInfoList.Count)
			{
				battleResultActorRewardUIController.SetInfo(_1.actorInfoList.get_Item(i));
			}
			else
			{
				battleResultActorRewardUIController.SetEmptyInfo();
			}
			m_actorCtrlList.Add(battleResultActorRewardUIController);
		}
	}
}
