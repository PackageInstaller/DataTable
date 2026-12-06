using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_RogueSuit : MonoBehaviour
{
	public UITexture texture_Icon;

	public UILabel label_name;

	public UILabel label_desc;

	public Transform trans_suit;

	public UILabel label_suitLevel;

	public UILabel label_suitType;

	public UIController uictrl_suitStage;

	public UIController uictrl_state;

	public void RefreshData(List<GameData_RoguePluginSuit> suitDatas, int level)
	{
		if (suitDatas != null && suitDatas.Count != 0)
		{
			GameData_RoguePluginSuit gameData_RoguePluginSuit = suitDatas.get_Item(0);
			label_suitType.text = GLMisc.StringText("UI_RogueCollect6", Localization.Get("PluginName" + gameData_RoguePluginSuit.Type));
			string in_name = gameData_RoguePluginSuit.Icon_activate + ((level > 0) ? "" : "-gray");
			GLMisc.SetUITexture(texture_Icon, GLMisc.LoadUITexture(in_name, "Rogue/plugin"));
			if (level == 0)
			{
				GLMisc.SetText(label_name, GLMisc.StringText("UI_Rogue_PluginSuit_Preview_Type" + gameData_RoguePluginSuit.Type));
			}
			else
			{
				GLMisc.SetText(label_name, gameData_RoguePluginSuit.Name);
			}
			int val = GetNextLevelNeedNum(suitDatas, level) + Singleton<RogueManager>.Get().GetPluginSuitActivateNumDelta(gameData_RoguePluginSuit.Type);
			val = Math.Max(0, val);
			int pluginNum = Singleton<RogueManager>.Get().GetPluginNum(gameData_RoguePluginSuit.Type);
			GLMisc.SetText(label_suitLevel, $"lv.{level}  {pluginNum}/{val}");
			GLMisc.SetText(label_desc, GetSuitEffectDesc(suitDatas, level));
			uictrl_suitStage.Switch(level);
			uictrl_state.Switch((level > 0) ? 1 : 0);
		}
	}

	private int GetNextLevelNeedNum(List<GameData_RoguePluginSuit> suitDatas, int level)
	{
		int num = ((level == suitDatas.Count) ? level : (level + 1));
		for (int i = 0; i < suitDatas.Count; i++)
		{
			if (num == suitDatas.get_Item(i).Level)
			{
				return suitDatas.get_Item(i).Num;
			}
		}
		return 0;
	}

	private string GetSuitEffectDesc(List<GameData_RoguePluginSuit> suitDatas, int level)
	{
		Dictionary<int, List<float>> dictionary = new Dictionary<int, List<float>>();
		for (int i = 0; i < suitDatas.Count; i++)
		{
			string desc = suitDatas.get_Item(i).Desc;
			List<float> list = new List<float>();
			string text = string.Empty;
			string text2 = string.Empty;
			for (int j = 0; j < desc.Length; j++)
			{
				if (text == string.Empty)
				{
					if (desc.get_Chars(j) == '{')
					{
						text = "{";
					}
				}
				else if (desc.get_Chars(j) == '}')
				{
					list.Add(text2.ToFloat());
					text = string.Empty;
					text2 = string.Empty;
				}
				else
				{
					text2 += desc.get_Chars(j);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (!dictionary.ContainsKey(k))
				{
					dictionary.set_Item(k, new List<float>());
				}
				dictionary.get_Item(k).Add(list.get_Item(k));
			}
		}
		string text3 = suitDatas.get_Item(0).Desc;
		_ = string.Empty;
		List<string> list2 = new List<string>();
		string text4 = string.Empty;
		for (int l = 0; l < text3.Length; l++)
		{
			if (text4 == string.Empty)
			{
				if (text3.get_Chars(l) == '{')
				{
					text4 = "{";
				}
				continue;
			}
			text4 += text3.get_Chars(l);
			if (text3.get_Chars(l) == '}')
			{
				list2.Add(text4);
				text4 = string.Empty;
			}
		}
		for (int m = 0; m < list2.Count; m++)
		{
			string newValue = (dictionary.ContainsKey(m) ? GetValueListStr(dictionary.get_Item(m), level) : "");
			text3 = text3.Replace(list2.get_Item(m), newValue);
		}
		return text3;
	}

	private string GetValueListStr(List<float> list, int level)
	{
		string text = string.Empty;
		for (int i = 0; i < list.Count; i++)
		{
			text = ((level != i + 1) ? (text + list.get_Item(i)) : (text + CommonColor.WColor(list.get_Item(i).ToString(), "d0ff95")));
			if (i != list.Count - 1)
			{
				text += "/";
			}
		}
		return text;
	}
}
