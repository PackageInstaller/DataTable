using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__elementReaction : DungeonContext_battleStatisticListener
{
	private static readonly string _ALIAS_ELEMENT_REACTION_SAME = "ElementReaction_Same";

	private static readonly string _ALIAS_ELEMENT_REACTION_DIFFERENT = "ElementReaction_Diff";

	private Dictionary<string, int> _dictReactionAlias = new Dictionary<string, int>();

	public DungeonContext_battleStatisticListener__elementReaction()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ElementReaction>(CallBack_ElementMerge);
	}

	public override int GetValue()
	{
		return 0;
	}

	public int GetElementReactionCount(string elementAlias)
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in _dictReactionAlias)
		{
			if (item.Key.Contains(elementAlias))
			{
				num += item.Value;
			}
		}
		return num;
	}

	public int GetDifferentReactionTriggerCount()
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in _dictReactionAlias)
		{
			if (item.Key.Contains(_ALIAS_ELEMENT_REACTION_DIFFERENT))
			{
				num++;
			}
		}
		return num;
	}

	public int GetAllCount()
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in _dictReactionAlias)
		{
			num += item.Value;
		}
		return num;
	}

	private void CallBack_ElementMerge(DCombater combater, int oldElementId, int newElementId, int elementReactionId)
	{
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(elementReactionId);
		if (data != null && !data.buffAlias.IsNullOrEmpty())
		{
			if (!_dictReactionAlias.ContainsKey(data.buffAlias))
			{
				_dictReactionAlias.Add(data.buffAlias, 0);
			}
			_dictReactionAlias.get_Item(data.buffAlias)++;
			int in_totalValue = _dictReactionAlias.get_Item(data.buffAlias);
			Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__elementReaction>()?.Invoke(data.buffAlias, in_totalValue, GetAllCount());
			checkSameElementReaction(data.buffAlias);
			checkDifferentElementReaction(data.buffAlias);
		}
	}

	private void checkSameElementReaction(string newElementAlias)
	{
		if (!newElementAlias.Contains(_ALIAS_ELEMENT_REACTION_SAME))
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<string, int> item in _dictReactionAlias)
		{
			if (item.Key.Contains(_ALIAS_ELEMENT_REACTION_SAME))
			{
				num += item.Value;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__sameElementReaction>()?.Invoke(num);
	}

	private void checkDifferentElementReaction(string newElementAlias)
	{
		if (!newElementAlias.Contains(_ALIAS_ELEMENT_REACTION_DIFFERENT))
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<string, int> item in _dictReactionAlias)
		{
			if (item.Key.Contains(_ALIAS_ELEMENT_REACTION_DIFFERENT))
			{
				num = item.Value + num;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_BattleStatistic__differentElementReaction>()?.Invoke(num);
	}
}
