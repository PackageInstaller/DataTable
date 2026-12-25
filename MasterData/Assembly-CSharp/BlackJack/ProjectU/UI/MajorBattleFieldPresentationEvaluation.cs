using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldPresentationEvaluation
{
	private readonly List<int> m_matchedRuleIds = new List<int>();

	public MajorBattleFieldPresentationSource Source { get; private set; }

	public int EntryId { get; private set; }

	public int CurrentSupply { get; private set; }

	public int CommanderId { get; private set; }

	public int FirstArrivedGridId { get; private set; }

	public IList<int> MatchedRuleIds { get; private set; }

	internal MajorBattleFieldPresentationEvaluation(MajorBattleFieldPresentationSource p1, int p2, int p3, int p4, int p5)
	{
		Source = p1;
		EntryId = p2;
		CurrentSupply = p3;
		CommanderId = p4;
		FirstArrivedGridId = p5;
		MatchedRuleIds = m_matchedRuleIds.AsReadOnly();
	}

	public IEnumerable<ConfigDataMajorBattleFieldPresentationInfo> GetSortedPresentations(IEnumerable<int> p1 = null)
	{
		List<KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo>> list = new List<KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo>>();
		foreach (int item in p1 ?? m_matchedRuleIds)
		{
			ConfigDataMajorBattleFieldPresentationTriggerInfo configDataMajorBattleFieldPresentationTriggerInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPresentationTriggerInfo(item);
			if (configDataMajorBattleFieldPresentationTriggerInfo == null)
			{
				continue;
			}
			foreach (int presentationId in configDataMajorBattleFieldPresentationTriggerInfo.PresentationIds)
			{
				ConfigDataMajorBattleFieldPresentationInfo configDataMajorBattleFieldPresentationInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPresentationInfo(presentationId);
				if (configDataMajorBattleFieldPresentationInfo != null)
				{
					list.Add(new KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo>(list.Count, configDataMajorBattleFieldPresentationInfo));
				}
			}
		}
		list.Sort(ComparePresentations);
		foreach (KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo> item2 in list)
		{
			yield return item2.Value;
		}
	}

	public void SplitMoveRules(out List<int> p1, out List<int> p2)
	{
		p1 = new List<int>();
		p2 = new List<int>();
		foreach (int matchedRuleId in m_matchedRuleIds)
		{
			ConfigDataMajorBattleFieldPresentationTriggerInfo configDataMajorBattleFieldPresentationTriggerInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPresentationTriggerInfo(matchedRuleId);
			if (configDataMajorBattleFieldPresentationTriggerInfo == null)
			{
				continue;
			}
			bool flag = false;
			foreach (MajorBattleFieldPresentationConditionItem condition in configDataMajorBattleFieldPresentationTriggerInfo.Conditions)
			{
				if (condition.Type == MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_MoveSucceeded)
				{
					flag = true;
				}
			}
			if (flag)
			{
				p1.Add(matchedRuleId);
			}
			else
			{
				p2.Add(matchedRuleId);
			}
		}
	}

	private static int ComparePresentations(KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo> p1, KeyValuePair<int, ConfigDataMajorBattleFieldPresentationInfo> p2)
	{
		int num = p1.Value.SortId.CompareTo(p2.Value.SortId);
		if (num != 0)
		{
			return num;
		}
		return p1.Key.CompareTo(p2.Key);
	}

	internal void AddMatchedRule(int p1)
	{
		m_matchedRuleIds.Add(p1);
	}
}
