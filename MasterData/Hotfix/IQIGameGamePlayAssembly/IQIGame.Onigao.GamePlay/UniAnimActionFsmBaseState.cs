using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionFsmBaseState : FSMState<EUniAnimActionState, EUniAnimActionEvent>
{
	protected UniAnim curUniAnim { get; private set; }

	public override EUniAnimActionState stateId => EUniAnimActionState.None;

	public UniAnimActionFsmBaseState(UniAnim uniAnim)
	{
		curUniAnim = uniAnim;
	}

	public override void OnInit()
	{
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		return true;
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}

	protected async UniTask PlayAction(UniAnimActionTag tag)
	{
		List<(int, int)> actionByTag = curUniAnim.GetActionByTag((int)tag);
		if (actionByTag != null && actionByTag.Count > 0)
		{
			int randomAction = GetRandomAction(actionByTag);
			if (randomAction > 0)
			{
				await curUniAnim.PlayAction(randomAction);
			}
		}
	}

	protected async UniTask PlayAction(List<int> tags)
	{
		List<(int, int)> rActionList = ListPool<(int, int)>.Get();
		try
		{
			for (int i = 0; i < tags.Count; i++)
			{
				List<(int, int)> actionByTag = curUniAnim.GetActionByTag(tags.get_Item(i));
				if (actionByTag != null)
				{
					rActionList.AddRange(actionByTag);
				}
			}
			if (rActionList != null && rActionList.Count > 0)
			{
				int randomAction = GetRandomAction(rActionList);
				if (randomAction > 0)
				{
					await curUniAnim.PlayAction(randomAction);
				}
			}
		}
		finally
		{
			ListPool<(int, int)>.Put(rActionList);
		}
	}

	protected async UniTask PlayAction(UniAnimActionTag tag1, UniAnimActionTag tag2)
	{
		List<(int, int)> rList = ListPool<(int, int)>.Get();
		try
		{
			List<(int, int)> actionByTag = curUniAnim.GetActionByTag((int)tag1);
			if (actionByTag != null)
			{
				rList.AddRange(actionByTag);
			}
			List<(int, int)> actionByTag2 = curUniAnim.GetActionByTag((int)tag2);
			if (actionByTag2 != null)
			{
				rList.AddRange(actionByTag2);
			}
			if (rList != null && rList.Count > 0)
			{
				int randomAction = GetRandomAction(rList);
				if (randomAction > 0)
				{
					await curUniAnim.PlayAction(randomAction);
				}
			}
		}
		finally
		{
			if (rList != null)
			{
				ListPool<(int, int)>.Put(rList);
			}
		}
	}

	private int GetRandomAction(List<(int, int)> actionWeight)
	{
		int num = 0;
		for (int i = 0; i < actionWeight.Count; i++)
		{
			num += actionWeight.get_Item(i).Item2;
		}
		int num2 = Random.Range(0, num);
		num = 0;
		for (int j = 0; j < actionWeight.Count; j++)
		{
			num += actionWeight.get_Item(j).Item2;
			if (num2 < num)
			{
				return actionWeight.get_Item(j).Item1;
			}
		}
		return -1;
	}
}
