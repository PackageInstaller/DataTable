using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public static class CelebrifyStoryUtility
{
	public static List<CelebrifyStoryOriginPropType> m_propIds = new List<CelebrifyStoryOriginPropType>
	{
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GengGu,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_HuiShi,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_QiYun,
		CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_MeiLi
	};

	public static event Action<int> EventOnShowEventWeight;

	[ConsoleMethod("CelebrityEventWeight", "CelebrityEventWeight", new string[] { })]
	public static void GMCelebrityEventWeight(int _1)
	{
		if (EventOnShowEventWeight != null)
		{
			EventOnShowEventWeight(_1);
		}
	}

	public static bool IsCelebrifyStoryOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_CelebrityStory, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CelebrityStory);
			}
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_CelebrityStory);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		if (!IsCelebrifyStoryOpen())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_CelebrifyStory, 0);
			return;
		}
		if (GameStaticVar.gamePlayer._0024mGD() == 0)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_CelebrifyStory, 0);
			return;
		}
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_CelebrityStory))
		{
			if (item._0024hBe())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_CelebrifyStory_Mission, num);
	}

	public static Dictionary<int, int> SplitPoint(int _1)
	{
		Random random = new Random();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CelebrifyStoryOriginPropType propId in m_propIds)
		{
			dictionary.set_Item((int)propId, 0);
		}
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(_1);
		int num = configDataCelebrifyStoryEntryInfo.InitOrginPoints + GameStaticVar.gamePlayer._0024LGD(_1);
		int num2 = 5;
		while (num2-- > 0)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < dictionary.Count - 1; i++)
			{
				list.Add(random.Next(0, num + 1));
			}
			list.Add(0);
			list.Add(num);
			list.Sort();
			int num3 = 0;
			foreach (CelebrifyStoryOriginPropType propId2 in m_propIds)
			{
				dictionary.set_Item((int)propId2, list.get_Item(num3 + 1) - list.get_Item(num3));
				num3++;
			}
			bool flag = true;
			foreach (KeyValuePair<int, int> pk in dictionary)
			{
				int num4 = int.MaxValue;
				OriginPropMaxInfo originPropMaxInfo = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo3) => originPropMaxInfo3.Prop == (CelebrifyStoryOriginPropType)pk.Key);
				if (originPropMaxInfo != null)
				{
					num4 = originPropMaxInfo.MaxVal;
				}
				if (pk.Value > num4)
				{
					flag = false;
				}
			}
			if (flag)
			{
				return dictionary;
			}
		}
		while (num > 0)
		{
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> pk2 in dictionary)
			{
				dictionary2.set_Item(pk2.Key, pk2.Value);
				int num5 = int.MaxValue;
				OriginPropMaxInfo originPropMaxInfo2 = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo3) => originPropMaxInfo3.Prop == (CelebrifyStoryOriginPropType)pk2.Key);
				if (originPropMaxInfo2 != null)
				{
					num5 = originPropMaxInfo2.MaxVal;
				}
				int num6 = num5 - pk2.Value;
				if (num6 > 0)
				{
					int num7 = Math.Min(num6, num);
					int num8 = random.Next(0, num7 + 1);
					dictionary2.set_Item(pk2.Key, pk2.Value + num8);
					num -= num8;
					if (num <= 0)
					{
						break;
					}
				}
			}
			dictionary = dictionary2;
		}
		return dictionary;
	}

	public static string GetRandomByWeight(List<EventParam> _1, Random _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return null;
		}
		int num = 0;
		foreach (EventParam item in _1)
		{
			num += item.ParamWeight;
		}
		int num2 = _1.Next(0, num);
		int num3 = 0;
		foreach (EventParam item2 in _1)
		{
			num3 += item2.ParamWeight;
			if (num2 < num3)
			{
				return item2.ParamDesc;
			}
		}
		return _1.get_Item(_1.Count - 1).ParamDesc;
	}

	public static string GetEventDesc(CelebrityStoryEventInfo _1)
	{
		if (_1 == null || _1.EventId == 0)
		{
			return "";
		}
		ConfigDataCelebrifyStoryEventInfo configDataCelebrifyStoryEventInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventInfo(_1.EventId);
		Random random = new Random(_1.RandomSeed);
		string text = configDataCelebrifyStoryEventInfo.EventDesc;
		if (configDataCelebrifyStoryEventInfo.Params != null && configDataCelebrifyStoryEventInfo.Params.Count > 0)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < configDataCelebrifyStoryEventInfo.Params.Count; i++)
			{
				ConfigDataCelebrifyStoryEventParams configDataCelebrifyStoryEventParams = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEventParams(configDataCelebrifyStoryEventInfo.Params.get_Item(i));
				list.Add(GetRandomByWeight(configDataCelebrifyStoryEventParams.Params, random));
			}
			text = string.Format(text, list.Cast<object>().ToArray());
		}
		return text;
	}

	public static string GetEventEffectDesc(CelebrityStoryEventInfo _1, Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (item.Key < 6 && item.Value != _1.get_Item(item.Key))
			{
				int num = item.Value - _1.get_Item(item.Key);
				string propNameByType = GetPropNameByType((CelebrifyStoryOriginPropType)item.Key);
				if (num > 0)
				{
					dictionary.set_Item(item.Key, propNameByType + "+" + num);
				}
				else if (num < 0)
				{
					dictionary.set_Item(item.Key, propNameByType + num);
				}
			}
		}
		foreach (int doneEffectId in _1.DoneEffectIds)
		{
			ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEffectInfo(doneEffectId);
			if (configDataCelebrifyStoryEffectInfo == null || configDataCelebrifyStoryEffectInfo.Desc.Length == 0)
			{
				continue;
			}
			foreach (CStoryEffectInfo effectInfo in configDataCelebrifyStoryEffectInfo.EffectInfos)
			{
				if ((effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropModify || effectInfo.Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_OriginPropRandom) && dictionary.ContainsKey(effectInfo.P1))
				{
					dictionary.set_Item(effectInfo.P1, dictionary.get_Item(effectInfo.P1) + configDataCelebrifyStoryEffectInfo.Desc);
				}
			}
		}
		foreach (KeyValuePair<int, string> item2 in dictionary)
		{
			stringBuilder.Append(item2.Value + "，");
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Length--;
			return stringBuilder.ToString();
		}
		return null;
	}

	public static Dictionary<int, Rarity> GetDecorationRarity(Dictionary<int, int> _1)
	{
		Dictionary<int, Rarity> dictionary = new Dictionary<int, Rarity>();
		foreach (KeyValuePair<int, ConfigDataCelebrifyStoryDecorationInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCelebrifyStoryDecorationInfo())
		{
			int decorationType = (int)item.Value.DecorationType;
			int value = 0;
			for (int i = 0; i < item.Value.RequiredPoints.Count; i++)
			{
				if (!_1.ContainsKey(decorationType))
				{
					break;
				}
				if (_1.get_Item(decorationType) < item.Value.RequiredPoints.get_Item(i))
				{
					break;
				}
				value = i + 2;
			}
			dictionary.set_Item(decorationType, (Rarity)value);
		}
		return dictionary;
	}

	public static string ColorizeChangeString(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		string[] array = _1.Split('，');
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			int num = text.IndexOf('+');
			if (num == -1)
			{
				num = text.IndexOf('-');
			}
			if (num != -1 && num < text.Length - 1)
			{
				string arg = text.Substring(0, num);
				string text2 = text.Substring(num);
				text = ((!text2.StartsWith("+")) ? string.Format(StringTableId.StringTableId_CelebrifyStoryPorpRedTip.GetString(), arg, text2) : string.Format(StringTableId.StringTableId_CelebrifyStoryPorpGreenTip.GetString(), arg, text2));
			}
			stringBuilder.Append(text);
			if (i < array.Length - 1)
			{
				stringBuilder.Append("，");
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetRankTitleStateByType(CelebrifyStoryOriginPropType _1)
	{
		return _1 switch
		{
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi => "WuLi", 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu => "XianTu", 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe => "ShangYe", 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu => "GuanLu", 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua => "WenHua", 
			_ => null, 
		};
	}

	public static string GetPropNameByType(CelebrifyStoryOriginPropType _1)
	{
		return _1 switch
		{
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_TiZi => StringTableId.StringTableId_CelebrifyStoryPropNameTiZhi.GetString(), 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GengGu => StringTableId.StringTableId_CelebrifyStoryPropNameGenGu.GetString(), 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_HuiShi => StringTableId.StringTableId_CelebrifyStoryPropNameHuiShi.GetString(), 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_QiYun => StringTableId.StringTableId_CelebrifyStoryPropNameQiYun.GetString(), 
			CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_MeiLi => StringTableId.StringTableId_CelebrifyStoryPropNameMeiLi.GetString(), 
			_ => null, 
		};
	}

	public static bool IsGoodEnd(CelebrityStoryEventInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (int doneEffectId in _1.DoneEffectIds)
		{
			ConfigDataCelebrifyStoryEffectInfo configDataCelebrifyStoryEffectInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEffectInfo(doneEffectId);
			if (configDataCelebrifyStoryEffectInfo != null && configDataCelebrifyStoryEffectInfo.EffectInfos != null && configDataCelebrifyStoryEffectInfo.EffectInfos.Count > 0 && configDataCelebrifyStoryEffectInfo.EffectInfos.get_Item(0).Etype == CelebrifyStoryEffectType.CelebrifyStoryEffectType_DiredAfterYear)
			{
				return false;
			}
		}
		return true;
	}
}
