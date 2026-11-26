using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysRewardsTip")]
public class pageAbbysRewardsTip : Page, IEscSystem, IUISystem
{
	private const string TXT_TITLENAME = "txt_titleName";

	private const string FOCUSITEMINDEX = "focusItemIndex";

	private const string ONCLICK_BTN_CLOSE = "onclick_btn_close";

	private const string MODULE_LIST = "module_list";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleName;

	private LTableViewBinderWrapInt m_focusItemIndex;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTableViewBinderWrapTable m_moduleList;

	private string m_titleName;

	private int m_selectIndex;

	private AbyssModeType abbysMode;

	private List<AbbysLevelRewardData> m_rewardDatas;

	private TableComponent<cellAbbysRewardsItem> m_list_rewardCellBasicItemTable;

	private AbbysStore m_abbysStore;

	private TimerComponent m_timer;

	private bool m_isRewardOver;

	private bool m_isPlayingRewardAnim;

	private const string DEFAULT_AREA_NAME = "AreaAbbysTip";

	private const string REWARD_AREA_NAME = "AreaAbbysItem";

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitleName = new LTextMeshProUGUIBinderWrap<string>("txt_titleName", bind);
		m_focusItemIndex = new LTableViewBinderWrapInt("focusItemIndex", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("onclick_btn_close", bind);
		m_moduleList = new LTableViewBinderWrapTable("module_list", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleList.Dispose();
	}

	public override void Created()
	{
		m_btnClose.Add = OnClosePage;
		m_moduleList.SetOnAddAction(OnRefreshCell);
		m_timer = AddComponent<TimerComponent>();
		m_list_rewardCellBasicItemTable = AddComponent<TableComponent<cellAbbysRewardsItem>>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		PageAbbysRewardsTipOptions pageAbbysRewardsTipOptions = options as PageAbbysRewardsTipOptions;
		m_titleName = ((pageAbbysRewardsTipOptions.name != string.Empty) ? pageAbbysRewardsTipOptions.name : TDWordsTable.GetData("ui_common_rewardlist_title_starflair").words.value);
		abbysMode = pageAbbysRewardsTipOptions.abbysMode;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_isPlayingRewardAnim = false;
		InitTabData();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Award_Open");
		InitRewardModule();
		LoadModuleCell();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		m_timer = null;
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
	}

	private void OnSwitchToReward(bool isPressed)
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaAbbysTip" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaAbbysItem", isReplace: false, 0, 0);
		}
	}

	private void OnSelectedTabGroup(int tabID)
	{
		m_rewardDatas = m_abbysStore.GetStartRewardList(abbysMode);
		m_rewardDatas.Sort((AbbysLevelRewardData a, AbbysLevelRewardData b) =>
		{
			if (a.received != b.received)
			{
				if (!a.received)
				{
					return -1;
				}
				return 1;
			}
			int num = int.Parse(a.number).CompareTo(int.Parse(b.number));
			return (num != 0) ? num : 0;
		});
	}

	private void InitRewardModule()
	{
		AbbysStore.AbbysRewardMode tabID = m_abbysStore.OnGetCurrentModeRewardState(abbysMode);
		m_txtTitleName.Value = m_titleName;
		m_selectIndex = m_abbysStore.OnGetCurrentstarRewardPos(abbysMode);
		OnSelectedTabGroup((int)tabID);
	}

	private void InitTabData()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
	}

	private void RefershModule()
	{
		if (m_rewardDatas.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (cellAbbysRewardsItem value in m_list_rewardCellBasicItemTable.GetCells().Values)
		{
			value.OnInit(m_rewardDatas.get_Item(num), OnGetRewardAction);
			num++;
		}
		m_focusItemIndex.Value = ((m_selectIndex >= 0) ? m_selectIndex : 0);
	}

	private void LoadModuleCell()
	{
		m_moduleList.Count = 0;
		if (m_rewardDatas.Count != 0)
		{
			m_moduleList.Count = m_rewardDatas.Count;
			m_focusItemIndex.Value = ((m_selectIndex >= 0) ? m_selectIndex : 0);
		}
	}

	private void OnRefreshCell(GameObject go, int index, bool isAn, string type)
	{
		m_list_rewardCellBasicItemTable.Spawn(go).OnInit(m_rewardDatas.get_Item(index), OnGetRewardAction);
	}

	private void OnGetRewardAction(float time)
	{
		if (m_isRewardOver)
		{
			return;
		}
		m_isRewardOver = true;
		m_isPlayingRewardAnim = true;
		foreach (cellAbbysRewardsItem value in m_list_rewardCellBasicItemTable.GetCells().Values)
		{
			if (value.IsCanReward)
			{
				value.PlayRewardAnim();
			}
		}
		m_timer.AddTimerOnce("AbbysReward", (float _) =>
		{
			m_isPlayingRewardAnim = false;
			m_abbysStore.ReqStarReward(abbysMode, () =>
			{
				List<AbbysLevelRewardData> list = m_abbysStore.OnGetCurStarRewardDataByModeType(abbysMode);
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaOptions.Set("itemList", luaTable);
				int num = 1;
				Dictionary<int, AbbysLevelRewardItemData> dictionary = new Dictionary<int, AbbysLevelRewardItemData>();
				foreach (AbbysLevelRewardData item in list)
				{
					foreach (AbbysLevelRewardItemData reward in item.rewardList)
					{
						if (!dictionary.ContainsKey(reward.itemId))
						{
							dictionary.Add(reward.itemId, reward);
						}
						else
						{
							dictionary.get_Item(reward.itemId).num += reward.num;
						}
					}
				}
				List<RewardData> list2 = new List<RewardData>(dictionary.Count);
				foreach (AbbysLevelRewardItemData value2 in dictionary.Values)
				{
					list2.Add(new RewardData
					{
						itemId = value2.itemId,
						itemType = value2.itemType,
						itemNum = value2.num
					});
				}
				List<RewardData> list3 = AbbysLevelData.SortRewardsByRarity(list2);
				for (int i = 0; i < list3.Count; i++)
				{
					RewardData rewardData = list3.get_Item(i);
					LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
					luaTable2.Set("itemId", rewardData.itemId);
					luaTable2.Set("itemType", rewardData.itemType);
					luaTable2.Set("txt_count", rewardData.itemNum.ToString());
					luaTable.Set(num++, luaTable2);
				}
				UIManager.Open("pageReward", luaOptions);
				InitRewardModule();
				RefershModule();
			});
		}, time);
	}

	public void OnEsc()
	{
		OnClosePage();
	}

	private void OnClosePage()
	{
		if (!m_isPlayingRewardAnim)
		{
			UIManager.Close(name);
		}
	}
}
