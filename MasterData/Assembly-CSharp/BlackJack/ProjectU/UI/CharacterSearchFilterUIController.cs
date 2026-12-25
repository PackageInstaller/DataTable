using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterSearchFilterUIController : UIControllerBase
{
	private GameObjectPoolIns m_histroyPool;

	private string m_curSearchKey;

	private static int m_minCharLength = 2;

	private static List<string> m_vagueKeyList = new List<string>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./FindButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_findBtn;

	[AutoBind("./ContentGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ContentGroup/HistoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_historyBtn;

	[AutoBind("./ContentGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_input;

	[AutoBind("./ContentGroup/NameScrollView", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_historyView;

	[AutoBind("./ContentGroup/NameScrollView/Viewport/HistoryGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_historyPanel;

	[AutoBind("./ContentGroup/NameScrollView/Viewport/HistoryGroup/NameGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_historyItem;

	public bool IsValidSearchKey => !string.IsNullOrEmpty(m_curSearchKey);

	public bool IsShowingUI => m_mainStateCtrl.CheckCurrentUIState("Search");

	public event Action EventOnTriggerSearch;

	public event Action EventOnClose;

	public event Action EventOnOpen;

	public static CharacterSearchFilterUIController Bind(GameObject p1)
	{
		if (null == p1)
		{
			return null;
		}
		CharacterSearchFilterUIController component = p1.GetComponent<CharacterSearchFilterUIController>();
		if (null != component)
		{
			return component;
		}
		return GameObjectUtility.AddControllerToGameObject<CharacterSearchFilterUIController>(p1);
	}

	public static string FilterSearchKey(string p1)
	{
		return DeleteSpecialSymbol(string.IsNullOrEmpty(p1) ? string.Empty : p1.ToUpper());
	}

	public static List<StaticActor> FilterStaticActors(string p1, bool p2 = true)
	{
		p1 = FilterSearchKey(p1);
		List<StaticActor> list = new List<StaticActor>();
		if (p1.Length < m_minCharLength && IsNotChinese(p1))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchInputShort);
			}
			return list;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024SnD();
		foreach (IStaticActor item in enumerable)
		{
			if (AccurateMatch(item._0024IJC(), p1))
			{
				list.Add(item as StaticActor);
			}
		}
		if (list.Count < 1)
		{
			List<string> vagueMatchKeyList = GetVagueMatchKeyList(p1);
			foreach (IStaticActor item2 in enumerable)
			{
				if (VagueMatch(item2._0024IJC(), vagueMatchKeyList))
				{
					list.Add(item2 as StaticActor);
				}
			}
		}
		if (list.Count == 0 && p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchFail);
		}
		return list;
	}

	public static List<ConfigDataCharacterBaseInfo> FilterChars(string p1, bool p2 = true)
	{
		p1 = FilterSearchKey(p1);
		List<ConfigDataCharacterBaseInfo> list = new List<ConfigDataCharacterBaseInfo>();
		if (p1.Length < m_minCharLength && IsNotChinese(p1))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchInputShort);
			}
			return list;
		}
		Dictionary<int, ConfigDataCharacterBaseInfo>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo().Values;
		Dictionary<int, ConfigDataCharacterAtlasInfo> allConfigDataCharacterAtlasInfo = ConfigDataLoader.Instance.GetAllConfigDataCharacterAtlasInfo();
		foreach (ConfigDataCharacterBaseInfo item in values)
		{
			if (allConfigDataCharacterAtlasInfo.ContainsKey(item.ID) && allConfigDataCharacterAtlasInfo.get_Item(item.ID).AtlasPriority > 0 && AccurateMatch(item.ID, p1))
			{
				list.Add(item);
			}
		}
		if (list.Count < 1)
		{
			List<string> vagueMatchKeyList = GetVagueMatchKeyList(p1);
			foreach (ConfigDataCharacterBaseInfo item2 in values)
			{
				if (allConfigDataCharacterAtlasInfo.ContainsKey(item2.ID) && allConfigDataCharacterAtlasInfo.get_Item(item2.ID).AtlasPriority > 0 && VagueMatch(item2.ID, vagueMatchKeyList))
				{
					list.Add(item2);
				}
			}
		}
		if (list.Count == 0 && p2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchFail);
		}
		return list;
	}

	public void FilterCharacters(ref List<CharacterShowInfo> p1, ref List<CharacterShowInfo> p2, bool p3 = true)
	{
		if (p1 == null)
		{
			p1 = new List<CharacterShowInfo>();
		}
		if (p2 == null)
		{
			p2 = new List<CharacterShowInfo>();
		}
		p1.Clear();
		p2.Clear();
		string curSearchKey = m_curSearchKey;
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024SnD();
		foreach (IStaticActor item7 in enumerable)
		{
			if (AccurateMatch(item7._0024IJC(), curSearchKey))
			{
				CharacterShowInfo item = new CharacterShowInfo(item7 as StaticActor);
				p1.Add(item);
			}
		}
		Dictionary<int, ConfigDataCharacterStarGrowInfo> allConfigDataCharacterStarGrowInfo = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterStarGrowInfo();
		foreach (KeyValuePair<int, ConfigDataCharacterStarGrowInfo> item2 in allConfigDataCharacterStarGrowInfo)
		{
			if (!enumerable.Any((IStaticActor staticActor) => staticActor._0024Qmd().ID == item2.Key))
			{
				ConfigDataCharacterStarGrowInfo value = item2.Value;
				BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, value.ComposeAndUpStarItemId);
				if (bagItem != null && bagItem.m_count > 0 && AccurateMatch(item2.Value.ID, curSearchKey))
				{
					CharacterShowInfo item3 = new CharacterShowInfo(item2.Value);
					p2.Add(item3);
				}
			}
		}
		if (p2.Count < 1 && p1.Count < 1)
		{
			List<string> vagueMatchKeyList = GetVagueMatchKeyList(curSearchKey);
			foreach (IStaticActor item8 in enumerable)
			{
				if (VagueMatch(item8._0024IJC(), vagueMatchKeyList))
				{
					CharacterShowInfo item4 = new CharacterShowInfo(item8 as StaticActor);
					p1.Add(item4);
				}
			}
			foreach (KeyValuePair<int, ConfigDataCharacterStarGrowInfo> item5 in allConfigDataCharacterStarGrowInfo)
			{
				if (!enumerable.Any((IStaticActor staticActor) => staticActor._0024Qmd().ID == item5.Key))
				{
					ConfigDataCharacterStarGrowInfo value2 = item5.Value;
					BagItem bagItem2 = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, value2.ComposeAndUpStarItemId);
					if (bagItem2 != null && bagItem2.m_count > 0 && VagueMatch(item5.Value.ID, vagueMatchKeyList))
					{
						CharacterShowInfo item6 = new CharacterShowInfo(item5.Value);
						p2.Add(item6);
					}
				}
			}
		}
		if (p1.Count == 0 && p2.Count == 0)
		{
			MatchFail(p3);
		}
		else
		{
			MatchSucc(curSearchKey);
		}
	}

	public void Close(bool p1 = false)
	{
		ClosePanel(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		m_findBtn.OnClick.AddListener(OnSearchBtnClick);
		m_historyBtn.OnClick.AddListener(() =>
		{
			m_historyView.SetActiveSafely(!m_historyView.gameObject.activeSelf);
		});
		if (null != m_historyItem && null != m_historyPanel)
		{
			m_histroyPool = new GameObjectPoolIns();
			m_histroyPool.Setup(m_historyItem, m_historyPanel);
		}
	}

	private void TriggerSearch(string p1)
	{
		string text = (m_curSearchKey = FilterSearchKey(p1));
		m_input.text = text;
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Length < m_minCharLength && IsNotChinese(text))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchInputShort);
				MatchFail(p1: false);
			}
			else if (EventOnTriggerSearch != null)
			{
				EventOnTriggerSearch();
			}
		}
	}

	private static string DeleteSpecialSymbol(string p1, string p2 = "")
	{
		if (string.IsNullOrEmpty(p1))
		{
			return string.Empty;
		}
		return new Regex("[^\\u4e00-\\u9fa5a-zA-Z0-9]").Replace(p1, p2);
	}

	private static bool IsNotChinese(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return true;
		}
		string pattern = "[^\\u4e00-\\u9fa5]";
		new Regex(pattern);
		return Regex.IsMatch(p1, pattern);
	}

	private void OnCloseBtnClick()
	{
		ClosePanel(p1: true);
	}

	private void ClosePanel(bool p1)
	{
		if (IsShowingUI)
		{
			m_input.text = string.Empty;
			m_curSearchKey = string.Empty;
			PlayUIState(p1: false);
			if (p1 && EventOnClose != null)
			{
				EventOnClose();
			}
		}
	}

	private void OnSearchBtnClick()
	{
		m_historyView.SetActiveSafely(p2: false);
		if (!IsShowingUI)
		{
			PlayUIState(p1: true);
			UpdateHistroyView();
			if (EventOnOpen != null)
			{
				EventOnOpen();
			}
		}
		else if (!string.IsNullOrEmpty(m_input.text))
		{
			TriggerSearch(m_input.text);
		}
	}

	private void PlayUIState(bool p1)
	{
		m_historyView.SetActiveSafely(p2: false);
		if (m_mainStateCtrl != null)
		{
			UIManager.Instance.GlobalUIInputEnable("CharacterSearchFilterUIController", p2: false);
			m_mainStateCtrl.SetToUIStateExtra(p1 ? "Search" : "Common", p2: false, p3: true, (bool flag) =>
			{
				UIManager.Instance.GlobalUIInputEnable("CharacterSearchFilterUIController", p2: true);
			});
		}
	}

	private static bool AccurateMatch(int p1, string p2)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterBaseInfo(p1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((configDataCharacterInfo != null) ? ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId) : null);
		if (configDataCharacterBaseInfo == null || configDataCharacterInfo == null || configDataCharacterShowInfo == null)
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterBaseInfo.ID, p3: false))
		{
			return false;
		}
		if (configDataCharacterInfo.Name.Contains(p2))
		{
			return true;
		}
		if (configDataCharacterShowInfo.NamePingYing.Contains(p2))
		{
			return true;
		}
		if (configDataCharacterBaseInfo.SearchKey.Contains(p2))
		{
			return true;
		}
		return false;
	}

	private static bool VagueMatch(int p1, List<string> p2)
	{
		if (p2 == null || p2.Count < 1)
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, p1, p3: false))
		{
			return false;
		}
		foreach (string item in p2)
		{
			if (AccurateMatch(p1, item))
			{
				return true;
			}
		}
		return false;
	}

	private static List<string> GetVagueMatchKeyList(string p1)
	{
		m_vagueKeyList.Clear();
		if (p1.Length < m_minCharLength && IsNotChinese(p1))
		{
			return m_vagueKeyList;
		}
		string pattern = "[\\u4e00-\\u9fa5]";
		MatchCollection matchCollection = Regex.Matches(p1, pattern);
		int num = 0;
		List<Match> list = new List<Match>();
		foreach (Match item in matchCollection)
		{
			list.Add(item);
		}
		list.Sort((Match match2, Match match3) => match2.Index - match3.Index);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			Match match = list.get_Item(num2);
			m_vagueKeyList.Add(match.Value);
			if (num < match.Index && match.Index - num >= m_minCharLength)
			{
				m_vagueKeyList.Add(p1.Substring(num, match.Index - num));
			}
			num = match.Index + match.Length;
		}
		if (p1.Length - num >= m_minCharLength)
		{
			m_vagueKeyList.Add(p1.Substring(num, p1.Length - num));
		}
		return m_vagueKeyList;
	}

	private void MatchFail(bool p1)
	{
		if (p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterSearchFail);
		}
		m_curSearchKey = string.Empty;
	}

	private void MatchSucc(string p1)
	{
		LocalUserConfig.Instance.AddCharacterSearchKey(p1);
		UpdateHistroyView();
	}

	private void UpdateHistroyView()
	{
		if (m_histroyPool == null)
		{
			return;
		}
		List<string> characterSearchKeyList = LocalUserConfig.Instance.Data.m_characterSearchKeyList;
		int num = characterSearchKeyList?.Count ?? 0;
		int num2 = 0;
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			string text = characterSearchKeyList.get_Item(num3);
			GameObject obj = m_histroyPool.Refresh(num2++, out var p);
			if (p)
			{
				obj.GetComponent<ButtonEx>().onClick.AddListener(() =>
				{
					OnHistoryItemClick(obj);
				});
			}
			obj.transform.Find("Text").GetComponent<Text>().text = text;
		}
		m_histroyPool.DeactiveFrom(num);
	}

	private void OnHistoryItemClick(GameObject p1)
	{
		List<string> characterSearchKeyList = LocalUserConfig.Instance.Data.m_characterSearchKeyList;
		int num = characterSearchKeyList?.Count ?? 0;
		int num2 = m_histroyPool.GetList().IndexOf(p1);
		if (num2 >= 0 && num2 < num)
		{
			m_historyView.SetActiveSafely(p2: false);
			TriggerSearch(characterSearchKeyList.get_Item(num - 1 - num2));
		}
	}
}
