using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageHeroFavorabilityLevelUp")]
public class pageHeroFavorabilityLevelUp : Page
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_NEXT_LEVEL = "txt_nextLevel";

	protected const string ACTIVE_GO_BTN = "active_goBtn";

	protected const string UNLOCK_LIST = "unlock_list";

	protected const string IMG_HERO = "img_hero";

	protected const string CLICK_MASK = "click_mask";

	protected const string CLICK_GO_BTN = "click_goBtn";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLevel;

	protected GameObjectBinderWrapBool m_activeGoBtn;

	protected LListBinderModuleWrap<cellHeroFavorabilityReward> m_unlockList;

	protected LImageBinderWrap<string> m_imgHero;

	protected LButtonBinderWrap<UnityAction> m_clickMask;

	protected LButtonBinderWrap<UnityAction> m_clickGoBtn;

	private readonly List<HeroFavorLevelUpInfo> m_heroList = new List<HeroFavorLevelUpInfo>();

	private readonly List<string> m_rewardDescList = new List<string>();

	private int m_curIndex;

	private ulong m_heroGuid;

	private int m_startLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtNextLevel = new LTextMeshProUGUIBinderWrap<string>("txt_nextLevel", bind);
		m_activeGoBtn = new GameObjectBinderWrapBool("active_goBtn", bind);
		m_unlockList = new LListBinderModuleWrap<cellHeroFavorabilityReward>("unlock_list", bind, this);
		m_imgHero = new LImageBinderWrap<string>("img_hero", bind);
		m_clickMask = new LButtonBinderWrap<UnityAction>("click_mask", bind);
		m_clickGoBtn = new LButtonBinderWrap<UnityAction>("click_goBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_unlockList.Dispose();
	}

	public override void Created()
	{
		m_clickGoBtn.Add = OnClickGo;
		m_clickMask.Add = OnClickClose;
		m_unlockList.SetOnAddAction(OnUnlockListAdd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_heroList.Clear();
		if (options is pageHeroFavorabilityLevelUpOptions { heroList: not null } pageHeroFavorabilityLevelUpOptions2)
		{
			m_heroList.AddRange(pageHeroFavorabilityLevelUpOptions2.heroList);
		}
		m_curIndex = 0;
		ShowNextHero();
	}

	public override void OnClose()
	{
		m_heroList.Clear();
		m_rewardDescList.Clear();
		m_heroGuid = 0uL;
		m_startLevel = 0;
		m_curIndex = 0;
		base.OnClose();
	}

	private void ShowNextHero()
	{
		if (m_curIndex >= m_heroList.Count)
		{
			UIManager.Close(name);
			return;
		}
		HeroFavorLevelUpInfo heroFavorLevelUpInfo = m_heroList.get_Item(m_curIndex);
		m_curIndex++;
		m_heroGuid = heroFavorLevelUpInfo.heroId;
		HeroData hero = AzurWorld.heroMgr.GetHero(m_heroGuid);
		if (hero == null)
		{
			ShowNextHero();
			return;
		}
		int configId = hero.configId;
		int favorabilityLevel = hero.favorabilityLevel;
		m_startLevel = ((heroFavorLevelUpInfo.startLevel >= 0) ? heroFavorLevelUpInfo.startLevel : Mathf.Max(0, favorabilityLevel - 1));
		RefreshUnlockList(configId, m_startLevel, favorabilityLevel);
		string value = TDWordsTable.GetValue("info_char_lv");
		m_txtLevel.Value = $"{value}{m_startLevel}";
		m_txtNextLevel.Value = $"{value}{favorabilityLevel}";
		m_activeGoBtn.Value = m_curIndex >= m_heroList.Count && !GameUtil.IsInDungeon();
		int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(m_heroGuid, configId);
		m_imgHero.Value = GameUtil.GetAvatarTexturePath(usingClothingId, 5);
	}

	private void RefreshUnlockList(int heroConfigId, int startLevel, int endLevel)
	{
		m_rewardDescList.Clear();
		foreach (KeyValuePair<int, TDHeroFavorabilityInfo> item in TDBaseTable<TDHeroFavorabilityInfoTable, TDHeroFavorabilityInfo, int>.GetInstance())
		{
			TDHeroFavorabilityInfo value = item.Value;
			if (value.heroId != heroConfigId)
			{
				continue;
			}
			int favorabilityLevel = value.favorabilityLevel;
			if (startLevel >= favorabilityLevel || favorabilityLevel > endLevel)
			{
				continue;
			}
			List<LangString> info = value.info;
			if (info == null)
			{
				continue;
			}
			for (int i = 0; i < info.Count; i++)
			{
				string value2 = info.get_Item(i).value;
				if (!string.IsNullOrEmpty(value2))
				{
					m_rewardDescList.Add(value2);
				}
			}
		}
		m_unlockList.Count = m_rewardDescList.Count;
	}

	private void OnUnlockListAdd(GameObject go, int index, bool isNew, cellHeroFavorabilityReward cell)
	{
		if (index >= 0 && index < m_rewardDescList.Count)
		{
			cell?.RefreshUI(m_rewardDescList.get_Item(index));
		}
	}

	private void OnClickGo()
	{
		ulong heroGuid = m_heroGuid;
		bool flag = TryGetOpenedPageHero(out var scriptObject);
		ShowNextHero();
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(26))
		{
			if (flag)
			{
				FocusOpenedPageHero(scriptObject, heroGuid);
				return;
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("heroId", heroGuid);
			luaOptions.table.Set("selectModuleType", "Data");
			UIManager.Open("pageHero", luaOptions);
		}
	}

	private static bool TryGetOpenedPageHero(out LuaTable scriptObject)
	{
		scriptObject = null;
		if (!(UIManager.GetPage("pageHero") is LuaPage { scriptObject: not null } luaPage))
		{
			return false;
		}
		switch (luaPage.status)
		{
		case EUIStatus.ReqOpen:
		case EUIStatus.PreOpen:
		case EUIStatus.Opened:
		case EUIStatus.Hide:
		case EUIStatus.Showed:
		case EUIStatus.FirstOpen:
			scriptObject = luaPage.scriptObject;
			return true;
		default:
			return false;
		}
	}

	private static void FocusOpenedPageHero(LuaTable heroPage, ulong heroGuid)
	{
		if (heroPage != null)
		{
			heroPage.DoAction("focusOpenedHeroModule", heroGuid, "Data");
		}
	}

	private void OnClickClose()
	{
		ShowNextHero();
	}
}
