using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public static class BattleAssistHelper
{
	public static bool _0024dEb(int p1, List<CharAssistUint> p2, out List<int> p3)
	{
		p3 = new List<int>();
		ConfigDataBattleAssistInfo config = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (config == null)
		{
			return false;
		}
		if (config.AssistType == BattleAssistType.BattleAssistType_PlayerAssist)
		{
			if (config.EyeCharacter > 0)
			{
				CharAssistUint charAssistUint = p2.Find((CharAssistUint charAssistUint2) => charAssistUint2.m_charId == config.EyeCharacter);
				if (charAssistUint == null)
				{
					return false;
				}
				p2.Remove(charAssistUint);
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
					if (!_0024DEb(configDataBattleAssistActiveCondGroupInfo.ActiveCondList.get_Item(num2), num2, list, p2))
					{
						return false;
					}
				}
				List<CharAssistUint> p4 = null;
				_0024EEb(list, 0, null, ref p4);
				if (p4 == null)
				{
					return false;
				}
				p3.Add(config.EyeCharacter);
				foreach (CharAssistUint item in p4)
				{
					p3.Add(item.m_charId);
				}
			}
		}
		return true;
	}

	private static bool _0024DEb(int p1, int p2, List<List<CharAssistUint>> p3, List<CharAssistUint> p4)
	{
		ConfigDataBattleAssistActiveCondInfo configDataBattleAssistActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistActiveCondInfo(p1);
		if (configDataBattleAssistActiveCondInfo == null)
		{
			return false;
		}
		List<CharAssistUint> list = p3.get_Item(p2);
		switch (configDataBattleAssistActiveCondInfo.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
			foreach (CharAssistUint item in p4)
			{
				ConfigDataCharacterInfo configDataCharacterInfo3 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.m_charId);
				if (configDataCharacterInfo3 != null && configDataCharacterInfo3.Career == (CareerType)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
			foreach (CharAssistUint item2 in p4)
			{
				ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item2.m_charId);
				if (configDataCharacterInfo2 != null && configDataCharacterInfo2.ActorSign == (ActorSign)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item2);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
			foreach (CharAssistUint item3 in p4)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item3.m_charId);
				if (configDataCharacterInfo != null && configDataCharacterInfo.Gender == (ActorGender)configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item3);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter:
			foreach (CharAssistUint item4 in p4)
			{
				if (item4.m_charId == configDataBattleAssistActiveCondInfo.CondParam1 || CharacterHelper.GetRelationalBasicCharacterId(item4.m_charId) == configDataBattleAssistActiveCondInfo.CondParam1)
				{
					list.Add(item4);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			foreach (CharAssistUint item5 in p4)
			{
				if (_0024eEb(item5.m_charId))
				{
					list.Add(item5);
				}
			}
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
			foreach (int item6 in new List<int> { configDataBattleAssistActiveCondInfo.CondParam1, configDataBattleAssistActiveCondInfo.CondParam2, configDataBattleAssistActiveCondInfo.CondParam3 })
			{
				_0024DEb(item6, p2, p3, p4);
			}
			break;
		}
		if (list.Count == 0)
		{
			return false;
		}
		return true;
	}

	public static bool _0024eEb(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBattleAssistInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleAssistInfo())
		{
			if (item.Value.AssistType == BattleAssistType.BattleAssistType_PlayerAssist && item.Value.EyeCharacter == p1)
			{
				return true;
			}
		}
		return false;
	}

	private static void _0024EEb(List<List<CharAssistUint>> p1, int p2, List<CharAssistUint> p3, ref List<CharAssistUint> p4)
	{
		List<CharAssistUint> list = p1.get_Item(p2);
		for (int i = 0; i < list.Count; i++)
		{
			if (p4 != null)
			{
				break;
			}
			if (p2 == 0)
			{
				p3 = new List<CharAssistUint>();
				p3.AddRange(Enumerable.Repeat<CharAssistUint>(null, p1.Count));
			}
			CharAssistUint charAssistUint = list.get_Item(i);
			if (p3.Contains(charAssistUint))
			{
				continue;
			}
			p3.set_Item(p2, charAssistUint);
			if (p2 == p1.Count - 1)
			{
				if (!p3.Contains(null))
				{
					p4 = p3;
				}
			}
			else
			{
				_0024EEb(p1, p2 + 1, p3, ref p4);
			}
		}
	}
}
