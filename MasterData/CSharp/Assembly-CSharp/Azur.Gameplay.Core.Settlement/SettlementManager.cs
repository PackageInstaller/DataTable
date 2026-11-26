using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.Core.Settlement;

public class SettlementManager : BasePlay
{
	private class PendingRequest
	{
		public Action OpenAction;

		public ISettlementCondition[] Conditions;
	}

	private static readonly Dictionary<ESettleCondition, Func<ISettlementCondition>> s_ConditionFactories = new Dictionary<ESettleCondition, Func<ISettlementCondition>> { 
	{
		ESettleCondition.SkillEnd,
		() => new SkillEndCondition()
	} };

	private PendingRequest m_Pending;

	public bool HasPending => m_Pending != null;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_Pending = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_Pending == null)
		{
			return;
		}
		for (int i = 0; i < m_Pending.Conditions.Length; i++)
		{
			if (!m_Pending.Conditions[i].IsSatisfied)
			{
				return;
			}
		}
		Action openAction = m_Pending.OpenAction;
		m_Pending = null;
		openAction?.Invoke();
	}

	public void Request(Action openAction, params ISettlementCondition[] conditions)
	{
		if (conditions == null || conditions.Length == 0)
		{
			m_Pending = null;
			openAction?.Invoke();
		}
		else
		{
			m_Pending = new PendingRequest
			{
				OpenAction = openAction,
				Conditions = conditions
			};
		}
	}

	public void Cancel()
	{
		m_Pending = null;
	}

	public void OpenFailSettle(ESettleType type, ESettleCondition settleCondition = ESettleCondition.None, UIOptions options = null, Action<bool> onSettled = null, bool isRoot = true)
	{
		string pageName = GetFailPageName(type);
		ISettlementCondition[] conditions = CreateConditions(settleCondition);
		Request(() =>
		{
			if (!isRoot)
			{
				UIManager.Open(pageName, options, onSettled);
			}
			else
			{
				UIManager.OpenRoot(pageName, options, onSettled);
			}
		}, conditions);
	}

	public void OpenWinSettle(ESettleType type, ESettleCondition settleCondition = ESettleCondition.None, UIOptions options = null, Action<bool> onSettled = null)
	{
		string pageName = GetWinPageName(type);
		ISettlementCondition[] conditions = CreateConditions(settleCondition);
		Request(() =>
		{
			UIManager.Open(pageName, options, onSettled);
		}, conditions);
	}

	private static ISettlementCondition[] CreateConditions(ESettleCondition settleCondition)
	{
		if (settleCondition == ESettleCondition.None)
		{
			return null;
		}
		List<ISettlementCondition> list = new List<ISettlementCondition>();
		foreach (KeyValuePair<ESettleCondition, Func<ISettlementCondition>> s_ConditionFactory in s_ConditionFactories)
		{
			if ((settleCondition & s_ConditionFactory.Key) != ESettleCondition.None)
			{
				list.Add(s_ConditionFactory.Value());
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list.ToArray();
	}

	private static string GetFailPageName(ESettleType type)
	{
		return type switch
		{
			ESettleType.DungeonFail => "PageFailureEntrust", 
			ESettleType.MultiDungeonFail => "PageFailureMultiDungeon", 
			ESettleType.AbyssFail => "pageAbbysInsideSingleSettle", 
			ESettleType.BigWorldFail => "PageFailureBigWorld", 
			ESettleType.NestCoopFail => "PageFailureNestCoop", 
			ESettleType.KiboDuelFail => "PageFailureKiboDuel", 
			ESettleType.PlayableFail => "PageFailurePlayable", 
			_ => string.Empty, 
		};
	}

	private static string GetWinPageName(ESettleType type)
	{
		return type switch
		{
			ESettleType.AbyssWin => "pageAbbysInsideSingleSettleWin", 
			ESettleType.AbyssWinLast => "PageSettlementCompleted", 
			_ => string.Empty, 
		};
	}
}
