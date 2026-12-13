using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public static class BattleAssistHelper
{
	public static bool _0024XDb(int _1, List<CharAssistUint> _1, out List<int> _1)
	{
		_1 = new List<int>();
		ConfigDataBattleAssistInfo config = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (config == null)
		{
			return false;
		}
		if (config.AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
		{
			if (config.EyeCharacter > 0)
			{
				CharAssistUint charAssistUint = _1.Find((CharAssistUint charAssistUint2) => charAssistUint2.m_charId == config.EyeCharacter);
				if (charAssistUint == null)
				{
					return false;
				}
				_1.Remove(charAssistUint);
			}
			if (config.AssistActiveCondGroup > 0)
			{
				ConfigDataBattleAssistActiveCondGroupInfo configDataBattleAssistActiveCondGroupInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondGroupInfo(config.AssistActiveCondGroup);
				List<List<CharAssistUint>> list = new List<List<CharAssistUint>>();
				for (int num = 0; num < configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count; num++)
				{
					list.Add(new List<CharAssistUint>());
				}
				for (int num2 = 0; num2 < configDataBattleAssistActiveCondGroupInfo.ActiveCondList.Count; num2++)
				{
					if (!_0024yDb(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(num2), num2, list, _1))
					{
						return false;
					}
				}
				List<CharAssistUint> _2 = null;
				_0024zDb(list, 0, null, ref _2);
				if (_2 == null)
				{
					return false;
				}
				_1.Add(config.EyeCharacter);
				foreach (CharAssistUint item in _2)
				{
					_1.Add(item.m_charId);
				}
			}
		}
		return true;
	}

	private static bool _0024yDb(int _1, int _1, List<List<CharAssistUint>> _1, List<CharAssistUint> _1)
	{
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(_1);
		if (configDataBattleAssistActiveCondInfo == null)
		{
			return false;
		}
		List<CharAssistUint> list = _1.get_Item(_1);
		switch (configDataBattleAssistActiveCondInfo.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
			foreach (CharAssistUint item in _1)
			{
				ConfigDataCharacterInfo configDataCharacterInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.m_charId);
				if (configDataCharacterInfo3 != null && configDataCharacterInfo3.Career == (CareerType)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
			foreach (CharAssistUint item2 in _1)
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item2.m_charId);
				if (configDataCharacterInfo2 != null && configDataCharacterInfo2.ActorSign == (ActorSign)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item2);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
			foreach (CharAssistUint item3 in _1)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item3.m_charId);
				if (configDataCharacterInfo != null && configDataCharacterInfo.Gender == (ActorGender)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item3);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter:
			foreach (CharAssistUint item4 in _1)
			{
				if (item4.m_charId == configDataBattleAssistActiveCondInfo.CondParam1 || CharacterHelper.GetRelationalBasicCharacterId(item4.m_charId) == configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item4);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			foreach (CharAssistUint item5 in _1)
			{
				if (_0024YDb(item5.m_charId))
				{
					list.Add(item5);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
			foreach (int item6 in new List<int> { configDataBattleAssistActiveCondInfo.CondParam1, configDataBattleAssistActiveCondInfo.CondParam2, configDataBattleAssistActiveCondInfo.CondParam3 })
			{
				_0024yDb(item6, _1, _1, _1);
			}
			break;
		}
		if (list.Count == 0)
		{
			return false;
		}
		return true;
	}

	public static bool _0024YDb(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBattleAssistInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleAssistInfo())
		{
			if (item.Value.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && item.Value.EyeCharacter == _1)
			{
				return true;
			}
		}
		return false;
	}

	private static void _0024zDb(List<List<CharAssistUint>> _1, int _1, List<CharAssistUint> _1, ref List<CharAssistUint> _1)
	{
		List<CharAssistUint> list = _1.get_Item(_1);
		for (int i = 0; i < list.Count; i++)
		{
			if (_1 != null)
			{
				break;
			}
			if (_1 == 0)
			{
				_1 = new List<CharAssistUint>();
				_1.AddRange(Enumerable.Repeat<CharAssistUint>(null, _1.Count));
			}
			CharAssistUint charAssistUint = list.get_Item(i);
			if (_1.Contains(charAssistUint))
			{
				continue;
			}
			_1.set_Item(_1, charAssistUint);
			if (_1 == _1.Count - 1)
			{
				if (!_1.Contains(null))
				{
					_1 = _1;
				}
			}
			else
			{
				_0024zDb(_1, _1 + 1, _1, ref _1);
			}
		}
	}
}
