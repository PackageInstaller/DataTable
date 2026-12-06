using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using LogEngine;

public static class IEKODKAAHKE
{
	public class BMCDEMGJAMJ
	{
		[CompilerGenerated]
		private readonly AVG3DScenarioData DINOGLPCIBP__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<string, string> FCNONOMFDHK__BackingField;

		public AVG3DScenarioData JANLOIPDOJK
		{
			[CompilerGenerated]
			get
			{
				return DINOGLPCIBP__BackingField;
			}
		}

		public Dictionary<string, string> LBOCHPOOGOP
		{
			[CompilerGenerated]
			get
			{
				return FCNONOMFDHK__BackingField;
			}
		}

		public BMCDEMGJAMJ(AVG3DScenarioData CDOLFAMNDNK, Dictionary<string, string> IKIIBBKDNHI)
		{
			DINOGLPCIBP__BackingField = CDOLFAMNDNK;
			FCNONOMFDHK__BackingField = IKIIBBKDNHI;
		}
	}

	private static List<AVG3DCommandBase> KHJLJEEJPKI;

	private static Dictionary<string, (AVG3DCommandBase command, string sourcePageId)> PCBHEMNDGKA;

	private static void BDPOJBGIGID(AVG3DScenarioData NMLOGDNDIPP, string BHOGADKFOCF, int OPHLKCELIBB, Dictionary<string, string> IJBALHGBIHM)
	{
		foreach (AVG3DPageData page in NMLOGDNDIPP.pages)
		{
			string id = page.id;
			string text = $"{id}__{OPHLKCELIBB}";
			IJBALHGBIHM.set_Item(id, text);
			page.id = text;
		}
		foreach (AVG3DPageData page2 in NMLOGDNDIPP.pages)
		{
			for (int i = 0; i < page2.nextPageIds.Count; i++)
			{
				string key = page2.nextPageIds.get_Item(i);
				if (IJBALHGBIHM.TryGetValue(key, out var value))
				{
					page2.nextPageIds.set_Item(i, value);
				}
			}
		}
		foreach (AVG3DPageData page3 in NMLOGDNDIPP.pages)
		{
			foreach (AVG3DCommandBase command in page3.commands)
			{
				if (command != null && command is AVG3DCommand_SkipControl aVG3DCommand_SkipControl)
				{
					AVG3DCommand_SkipControl aVG3DCommand_SkipControl2 = aVG3DCommand_SkipControl;
					if (!string.IsNullOrEmpty(aVG3DCommand_SkipControl2.skipToIdWhenSkipped) && IJBALHGBIHM.TryGetValue(aVG3DCommand_SkipControl2.skipToIdWhenSkipped, out var value2))
					{
						aVG3DCommand_SkipControl2.skipToIdWhenSkipped = value2;
					}
				}
			}
		}
	}

	public static BMCDEMGJAMJ DJMOCKOBPFL(List<string> NNNOAAIHJCD)
	{
		if (NNNOAAIHJCD == null || NNNOAAIHJCD.Count == 0)
		{
			LoggerHelper.Error("[LoadAndMergeScenarioDataList] plotIdList 为空或数量为 0，无法加载剧情。");
			return null;
		}
		List<(string, int, AVG3DScenarioData, Dictionary<string, string>)> list = new List<(string, int, AVG3DScenarioData, Dictionary<string, string>)>();
		for (int i = 0; i < NNNOAAIHJCD.Count; i++)
		{
			string text = NNNOAAIHJCD.get_Item(i);
			AVG3DScenarioData aVG3DScenarioData = FGBCIJOPNAJ(text);
			if (aVG3DScenarioData != null && aVG3DScenarioData.pages.Count > 0)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				BDPOJBGIGID(aVG3DScenarioData, text, i, dictionary);
				list.Add((text, i, aVG3DScenarioData, dictionary));
			}
			else
			{
				LoggerHelper.Error("[LoadAndMergeScenarioDataList] 未能加载剧情 " + text + " 或其页为空。");
			}
		}
		if (list.Count == 0)
		{
			LoggerHelper.Error("[LoadAndMergeScenarioDataList] 所有剧情加载失败。");
			return null;
		}
		AVG3DScenarioData aVG3DScenarioData2 = null;
		AVG3DPageData aVG3DPageData = null;
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		for (int j = 0; j < list.Count; j++)
		{
			AVG3DScenarioData item = list.get_Item(j).Item3;
			string value = null;
			if (j + 1 < list.Count)
			{
				AVG3DScenarioData item2 = list.get_Item(j + 1).Item3;
				if (item2.pages.Count > 0)
				{
					value = item2.pages.get_Item(0).id;
				}
			}
			if (!string.IsNullOrEmpty(value))
			{
				foreach (AVG3DPageData page in item.pages)
				{
					dictionary2.set_Item(page.id, value);
				}
			}
			if (aVG3DScenarioData2 == null)
			{
				aVG3DScenarioData2 = item;
			}
			else
			{
				if (aVG3DPageData != null)
				{
					aVG3DPageData.nextPageIds = new List<string> { item.pages.get_Item(0).id };
				}
				aVG3DScenarioData2.pages.AddRange(item.pages);
			}
			aVG3DPageData = item.pages.get_Item(item.pages.Count - 1);
		}
		return new BMCDEMGJAMJ(aVG3DScenarioData2, dictionary2);
	}

	public static void EMPPAHCFOJC(string BHOGADKFOCF, Action<AVG3DScenarioData> FIDMNMMCLJI)
	{
		string text = FKJLMABNILC.JKPCAMPMOLF(BHOGADKFOCF);
		LOEMLAFDMEP.BONDFJDFKMG(new AMELPFDFJJK());
		if (text == null)
		{
			return;
		}
		FIDMNMMCLJI = (Action<AVG3DScenarioData>)Delegate.Combine(FIDMNMMCLJI, (Action<AVG3DScenarioData>)((AVG3DScenarioData scenarioData) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		}));
		LOEMLAFDMEP.FEAHCFLGHOJ(text, FIDMNMMCLJI);
	}

	public static List<AVG3DCommandBase> ONHBJHPGLLG(AVG3DScenarioData DMLAAAJAFLL, string BPGELMIACKJ, string EFBLCBMHMOL, bool BNJHHDPHBBG = false, List<uint> GJEGPMGIKKH = null, bool GKPFBEGEGPP = false)
	{
		int num = 0;
		if (KHJLJEEJPKI == null)
		{
			KHJLJEEJPKI = new List<AVG3DCommandBase>();
		}
		else
		{
			KHJLJEEJPKI.Clear();
		}
		if (DMLAAAJAFLL == null || string.IsNullOrEmpty(BPGELMIACKJ))
		{
			LoggerHelper.Error("[CollectFilteredCommandsUntilSkipTargetPage] data 或 pageId 为空，无法获取指令。");
			return KHJLJEEJPKI;
		}
		AVG3DPageData aVG3DPageData = DMLAAAJAFLL.DGBPBNDJKID(BPGELMIACKJ);
		if (aVG3DPageData == null)
		{
			LoggerHelper.Error("[CollectFilteredCommandsUntilSkipTargetPage] 未找到 Page ID: " + BPGELMIACKJ + " 的页面。");
			return KHJLJEEJPKI;
		}
		if (string.IsNullOrEmpty(EFBLCBMHMOL))
		{
			return KHJLJEEJPKI;
		}
		if (EFBLCBMHMOL == "PLOT_END")
		{
			return KHJLJEEJPKI;
		}
		AVG3DPageData aVG3DPageData2 = null;
		if (BNJHHDPHBBG)
		{
			aVG3DPageData2 = aVG3DPageData;
		}
		else
		{
			aVG3DPageData2 = ((aVG3DPageData.nextPageIds.Count > 0) ? DMLAAAJAFLL.DGBPBNDJKID(aVG3DPageData.nextPageIds.get_Item(0)) : null);
		}
		if (aVG3DPageData2 == null)
		{
			return KHJLJEEJPKI;
		}
		if (PCBHEMNDGKA == null)
		{
			PCBHEMNDGKA = new Dictionary<string, (AVG3DCommandBase, string)>();
		}
		else
		{
			PCBHEMNDGKA.Clear();
		}
		while (aVG3DPageData2 != null)
		{
			if (aVG3DPageData2.id == EFBLCBMHMOL)
			{
				if (GKPFBEGEGPP)
				{
					foreach (AVG3DCommandBase command in aVG3DPageData2.commands)
					{
						if (!(command is AVG3DCommand_ChangeUIType))
						{
							continue;
						}
						foreach (KeyValuePair<string, (AVG3DCommandBase, string)> item in PCBHEMNDGKA)
						{
							if (item.Value.Item1 is AVG3DCommand_ChangeUIType)
							{
								PCBHEMNDGKA.Remove(item.Key);
								break;
							}
						}
					}
				}
				foreach (AVG3DCommandBase command2 in aVG3DPageData2.commands)
				{
					if (command2 is AVG3DCommand_MiniGame)
					{
						PCBHEMNDGKA.Clear();
					}
				}
				break;
			}
			foreach (AVG3DCommandBase command3 in aVG3DPageData2.commands)
			{
				if (!(command3 is AVG3DCommand_Selection) && !(command3 is AVG3DCommand_SkipControl) && !(command3 is AVG3DCommand_MiniGame))
				{
					string text = command3.type.ToString();
					if (command3 is AVG3DCommand_GlobalVariable aVG3DCommand_GlobalVariable)
					{
						text = $"{command3.type}-{aVG3DCommand_GlobalVariable.Parameter.ParameterName}";
					}
					if (command3 is AVG3DCommand_TimelineItemVisible { applyMode: not AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH.SetAndApplyImmediately } aVG3DCommand_TimelineItemVisible)
					{
						text = $"{aVG3DCommand_TimelineItemVisible.applyMode}_{text}";
					}
					PCBHEMNDGKA.set_Item(text, (command3, aVG3DPageData2.id));
				}
			}
			if (aVG3DPageData2.nextPageIds.Count <= 0)
			{
				break;
			}
			if (aVG3DPageData2.nextPageIds.Count == 1)
			{
				aVG3DPageData2 = DMLAAAJAFLL.DGBPBNDJKID(aVG3DPageData2.nextPageIds.get_Item(0));
				continue;
			}
			if (GJEGPMGIKKH == null || num >= GJEGPMGIKKH.Count)
			{
				aVG3DPageData2 = DMLAAAJAFLL.DGBPBNDJKID(aVG3DPageData2.nextPageIds.get_Item(0));
				continue;
			}
			aVG3DPageData2 = DMLAAAJAFLL.DGBPBNDJKID(aVG3DPageData2.nextPageIds.get_Item((int)GJEGPMGIKKH.get_Item(num)));
			num++;
		}
		foreach (KeyValuePair<string, (AVG3DCommandBase, string)> item2 in PCBHEMNDGKA)
		{
			item2.Value.Item1.IsMergeCommand = true;
			KHJLJEEJPKI.Add(item2.Value.Item1);
			LoggerHelper.Info("[CollectCommandsUntilSelection] 收集到指令: " + item2.Key + " (Page ID: " + item2.Value.Item2 + ")");
		}
		return KHJLJEEJPKI;
	}

	public static AVG3DScenarioData FGBCIJOPNAJ(string BHOGADKFOCF)
	{
		string text = FKJLMABNILC.JKPCAMPMOLF(BHOGADKFOCF);
		LOEMLAFDMEP.BONDFJDFKMG(new AMELPFDFJJK());
		if (text == null)
		{
			return null;
		}
		AVG3DScenarioData aVG3DScenarioData = LOEMLAFDMEP.GKILCGJJCEM(text);
		if (aVG3DScenarioData == null)
		{
			return null;
		}
		return aVG3DScenarioData;
	}
}
