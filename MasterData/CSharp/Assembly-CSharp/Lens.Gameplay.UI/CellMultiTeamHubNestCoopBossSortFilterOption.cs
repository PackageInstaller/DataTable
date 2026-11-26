using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubNestCoopBossSortFilterOption : UIModule
{
	private const string ACTIVE_SELECT_GO = "ACTIVE_SELECT_GO";

	private const string ACTIVE_UNSELECT_GO = "ACTIVE_UNSELECT_GO";

	private const string ACTIVE_TEAM_NUM_LARGE = "ACTIVE_TEAM_NUM_LARGE";

	private const string ACTIVE_TEAM_NUM_SMALL = "ACTIVE_TEAM_NUM_SMALL";

	private const string TXT_BOSS_NAME = "TXT_BOSS_NAME";

	private const string TXT_TEAM_NUM_LARGE = "TXT_TEAM_NUM_LARGE";

	private const string TXT_TEAM_NUM_SMALL = "TXT_TEAM_NUM_SMALL";

	private const string ON_CLICK_ITEM = "ON_CLICK_ITEM";

	private const string ACTIVE_LOCK = "ACTIVE_LOCK";

	private const string ALPHA_UNLOCK = "ALPHA_UNLOCK";

	private const string ALPHA_BG = "ALPHA_BG";

	private const string COLOR_TEAM_NUM_LARGE = "COLOR_TEAM_NUM_LARGE";

	private const string ACITVE_MULTIOFF = "ACITVE_MULTIOFF";

	private GameObjectBinderWrapBool m_activeSelectGo;

	private GameObjectBinderWrapBool m_activeUnselectGo;

	private GameObjectBinderWrapBool m_activeTeamNumLarge;

	private GameObjectBinderWrapBool m_activeTeamNumSmall;

	private LTextMeshProUGUIBinderWrap<string> m_txtBossName;

	private LTextMeshProUGUIBinderWrap<string> m_txtTeamNumLarge;

	private LTextMeshProUGUIBinderWrap<string> m_txtTeamNumSmall;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private GameObjectBinderWrapBool m_activeLock;

	private CanvasGroupBinderWrapFloat m_alphaUnlock;

	private CanvasGroupBinderWrapFloat m_alphaBg;

	private LTextMeshProUGUIBinderWrapColor m_colorTeamNumLarge;

	private GameObjectBinderWrapBool m_acitveMultioff;

	private const string IMG_ICON = "imgIcon";

	private const string STAR_LIST = "starList";

	private LImage m_imgIcon;

	private LList m_starList;

	private Action<int, bool> m_clickHandler;

	private string m_name = "";

	private int m_id;

	private bool isSelected;

	private bool isLocked = true;

	private Color m_SelectedColor = new Color(1f, 1f, 1f, 0.9f);

	private Color m_UnSelectedColor = new Color(0.255f, 0.263f, 0.267f, 0.7f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = bind.GetComponent<LImage>("imgIcon");
		m_starList = bind.GetComponent<LList>("starList");
		m_activeSelectGo = new GameObjectBinderWrapBool("ACTIVE_SELECT_GO", bind);
		m_activeUnselectGo = new GameObjectBinderWrapBool("ACTIVE_UNSELECT_GO", bind);
		m_activeTeamNumLarge = new GameObjectBinderWrapBool("ACTIVE_TEAM_NUM_LARGE", bind);
		m_activeTeamNumSmall = new GameObjectBinderWrapBool("ACTIVE_TEAM_NUM_SMALL", bind);
		m_txtBossName = new LTextMeshProUGUIBinderWrap<string>("TXT_BOSS_NAME", bind);
		m_txtTeamNumLarge = new LTextMeshProUGUIBinderWrap<string>("TXT_TEAM_NUM_LARGE", bind);
		m_txtTeamNumSmall = new LTextMeshProUGUIBinderWrap<string>("TXT_TEAM_NUM_SMALL", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("ON_CLICK_ITEM", bind);
		m_activeLock = new GameObjectBinderWrapBool("ACTIVE_LOCK", bind);
		m_alphaUnlock = new CanvasGroupBinderWrapFloat("ALPHA_UNLOCK", bind);
		m_alphaBg = new CanvasGroupBinderWrapFloat("ALPHA_BG", bind);
		m_colorTeamNumLarge = new LTextMeshProUGUIBinderWrapColor("COLOR_TEAM_NUM_LARGE", bind);
		m_acitveMultioff = new GameObjectBinderWrapBool("ACITVE_MULTIOFF", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClick;
		RegisterEvents();
		m_txtTeamNumLarge.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_filter_1");
		m_txtTeamNumSmall.Value = TDWordsTable.GetValue("multiteamhub_nestcoop_ui_filter_2");
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Listen(EMultiTeamHubStoreEvent.TeamNumsUpdate, OnTeamNumsUpdate);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EMultiTeamHubStoreEvent>.instance.Cancel(EMultiTeamHubStoreEvent.TeamNumsUpdate, OnTeamNumsUpdate);
	}

	public void RefreshInfo(int id, Action<int, bool> handler = null)
	{
		m_clickHandler = handler;
		m_id = id;
		List<KeyValuePair<int, int>> list = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetLevelDiffInfoListByBossId(id);
		if (list != null && list.Count > 0)
		{
			KeyValuePair<int, int> keyValuePair = list.get_Item(0);
			int key = keyValuePair.Key;
			_ = keyValuePair.Value;
			TDNestcoopLevel data = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(key);
			m_starList.totalCount = data.starTier;
			m_starList.ReloadData();
			UpdateBossLockState(data.starTier);
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyID);
			m_name = data2.name.value;
			m_txtBossName.Value = m_name;
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.GetBasePetId());
			if (data3 != null)
			{
				string[] petIcon = data3.petIcon;
				if (petIcon != null && petIcon.Length != 0)
				{
					m_imgIcon.LoadSprite(data3.petIcon[0]);
				}
			}
		}
		RefreshTeamNums();
	}

	private void UpdateBossLockState(int tierNum)
	{
		bool flag = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_IsFulfillTierCondition(tierNum);
		isLocked = !flag;
		m_activeLock.Value = isLocked;
		m_acitveMultioff.Value = !isLocked;
		if (isLocked)
		{
			m_alphaBg.Value = 0.55f;
			m_alphaUnlock.Value = 0.7f;
		}
		else
		{
			m_alphaBg.Value = 1f;
			m_alphaUnlock.Value = 1f;
		}
	}

	public void OnClick()
	{
		if (!isLocked)
		{
			isSelected = !isSelected;
			SetActive(isSelected);
			m_clickHandler?.Invoke(m_id, isSelected);
		}
	}

	public void SetActive(bool isActive)
	{
		isSelected = isActive;
		m_activeSelectGo.Value = isActive;
		string text = (isActive ? "#ffffff" : "#414344");
		m_txtBossName.Value = "<color=" + text + ">" + m_name + "</color>";
		m_colorTeamNumLarge.Value = (isActive ? m_SelectedColor : m_UnSelectedColor);
	}

	private void OnTeamNumsUpdate(EMultiTeamHubStoreEvent id, VarList var)
	{
		RefreshTeamNums(m_id == 0);
	}

	private void RefreshTeamNums(bool hide = false)
	{
		if (hide)
		{
			m_activeTeamNumSmall.Value = false;
			m_activeTeamNumLarge.Value = false;
			return;
		}
		int num = StoreManager.GetStore<MultiTeamHubStore>().NestCoop_GetTeamNumsByBossId(m_id);
		int intVal = TDGameTable.GetData("MULTITEAMHUB_FILTER_NESTCOOP_TIPS_FEWTEAM").intVal;
		m_activeTeamNumSmall.Value = num <= intVal;
		m_activeTeamNumLarge.Value = num > intVal;
	}
}
