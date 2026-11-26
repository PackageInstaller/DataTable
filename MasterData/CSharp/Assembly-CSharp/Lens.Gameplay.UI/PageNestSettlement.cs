using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageNestSettlement")]
public class PageNestSettlement : Page, IEscSystem, IUISystem
{
	public enum NestRewardType
	{
		My,
		Leader,
		Mvp,
		Max
	}

	protected const string TXT_TIME = "Txt_Time";

	protected const string TXT_NUM = "Txt_Num";

	protected const string BTN_EXIT = "Btn_Exit";

	protected const string BTN_STATICS = "Btn_Statics";

	protected const string BTN_TIP = "Btn_Tip";

	protected const string GO_TIP = "Go_Tip";

	protected const string GO_FIRST = "Go_First";

	protected const string GO_NEXT = "Go_Next";

	protected const string BTN_FIRST = "Btn_First";

	protected const string BTN_NEXT = "Btn_Next";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_btnExit;

	protected LButtonBinderWrap<UnityAction> m_btnStatics;

	protected LButtonBinderWrap<UnityAction> m_btnTip;

	protected GameObjectBinderWrapBool m_goTip;

	protected GameObjectBinderWrapBool m_goFirst;

	protected GameObjectBinderWrapBool m_goNext;

	protected LButtonBinderWrap<UnityAction> m_btnFirst;

	protected LButtonBinderWrap<UnityAction> m_btnNext;

	protected const string REPORT_PLAYER = "reportPlayer";

	protected const string CANVAS_GROUP_NEXT = "canvasGroup_next";

	protected const string CANVAS_GROUP_FIRST = "canvasGroup_first";

	protected const string GRID_ANIM_COINS = "gridAnim_coins";

	protected const string ANIM_NEXT = "anim_next";

	protected const string ANIM_FIRST = "anim_first";

	protected const string LIST_ITEM = "List_Item";

	protected const string ANIM_COMPLETE_MODULE = "anim_CompleteModule";

	protected const string CELL_COIN_REWARD = "cellCoinReward";

	protected const string CELL_COIN_REWARD_1 = "cellCoinReward_1";

	protected const string CELL_COIN_REWARD_2 = "cellCoinReward_2";

	protected const string CELL_COIN_REWARD_3 = "cellCoinReward_3";

	protected const string CELL_NEST_KIBO_ITEM_1 = "cellNestKiboItem_1";

	protected const string CELL_NEST_KIBO_ITEM_2 = "cellNestKiboItem_2";

	protected const string CELL_NEST_KIBO_ITEM_3 = "cellNestKiboItem_3";

	protected const string CELL_NEST_LIKE_1 = "cellNestLike_1";

	protected const string CELL_NEST_LIKE_2 = "cellNestLike_2";

	protected const string CELL_NEST_LIKE_3 = "cellNestLike_3";

	protected const string MODULE_NEST_GENE_INFO = "moduleNestGeneInfo";

	protected const string POS_1 = "pos_1";

	protected const string POS_2 = "pos_2";

	protected const string POS_3 = "pos_3";

	protected LButton m_reportPlayer;

	protected CanvasGroup m_canvasGroupNext;

	protected CanvasGroup m_canvasGroupFirst;

	protected LGridAnim m_gridAnimCoins;

	protected Animation m_animNext;

	protected Animation m_animFirst;

	protected LList m_listItem;

	protected Animator m_animCompleteModule;

	protected RectTransform m_cellCoinReward;

	protected RectTransform m_cellCoinReward1;

	protected RectTransform m_cellCoinReward2;

	protected RectTransform m_cellCoinReward3;

	protected RectTransform m_cellNestKiboItem1;

	protected RectTransform m_cellNestKiboItem2;

	protected RectTransform m_cellNestKiboItem3;

	protected RectTransform m_cellNestLike1;

	protected RectTransform m_cellNestLike2;

	protected RectTransform m_cellNestLike3;

	protected RectTransform m_moduleNestGeneInfo;

	protected RectTransform m_pos1;

	protected RectTransform m_pos2;

	protected RectTransform m_pos3;

	private CellNestCoinReward m_TotalReward;

	private Dictionary<NestRewardType, CellNestCoinReward> m_Rewards = new Dictionary<NestRewardType, CellNestCoinReward>();

	private readonly List<string> m_RewardNames = new List<string> { "cellCoinReward_1", "cellCoinReward_2", "cellCoinReward_3" };

	private List<CellNestPetShow> m_Pets = new List<CellNestPetShow>();

	private readonly List<string> m_PetNames = new List<string> { "cellNestKiboItem_1", "cellNestKiboItem_2", "cellNestKiboItem_3" };

	private readonly List<string> m_PlayerNameList = new List<string> { "cellNestLike_1", "cellNestLike_2", "cellNestLike_3" };

	private List<CellNestLike> m_PlayerList = new List<CellNestLike>();

	private readonly List<string> m_PositionList = new List<string> { "pos_1", "pos_2", "pos_3" };

	private List<RectTransform> m_PositionRectList = new List<RectTransform>();

	private TableComponent<CellEntrustDungeonReward> m_ChestRewardTable;

	private NestSettlementData m_Data = new NestSettlementData();

	private ModuleNestGeneInfo m_GeneInfo;

	private TimerComponent m_TimerComponent;

	private int m_CurrentPage;

	private float outTime = 900f;

	private int timerId = -1;

	private bool firstTimeToNext = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_canvasGroupNext = bind.GetComponent<CanvasGroup>("canvasGroup_next");
		m_canvasGroupFirst = bind.GetComponent<CanvasGroup>("canvasGroup_first");
		m_gridAnimCoins = bind.GetComponent<LGridAnim>("gridAnim_coins");
		m_animNext = bind.GetComponent<Animation>("anim_next");
		m_animFirst = bind.GetComponent<Animation>("anim_first");
		m_listItem = bind.GetComponent<LList>("List_Item");
		m_animCompleteModule = bind.GetComponent<Animator>("anim_CompleteModule");
		m_cellCoinReward = bind.GetComponent<RectTransform>("cellCoinReward");
		m_cellCoinReward1 = bind.GetComponent<RectTransform>("cellCoinReward_1");
		m_cellCoinReward2 = bind.GetComponent<RectTransform>("cellCoinReward_2");
		m_cellCoinReward3 = bind.GetComponent<RectTransform>("cellCoinReward_3");
		m_cellNestKiboItem1 = bind.GetComponent<RectTransform>("cellNestKiboItem_1");
		m_cellNestKiboItem2 = bind.GetComponent<RectTransform>("cellNestKiboItem_2");
		m_cellNestKiboItem3 = bind.GetComponent<RectTransform>("cellNestKiboItem_3");
		m_cellNestLike1 = bind.GetComponent<RectTransform>("cellNestLike_1");
		m_cellNestLike2 = bind.GetComponent<RectTransform>("cellNestLike_2");
		m_cellNestLike3 = bind.GetComponent<RectTransform>("cellNestLike_3");
		m_moduleNestGeneInfo = bind.GetComponent<RectTransform>("moduleNestGeneInfo");
		m_pos1 = bind.GetComponent<RectTransform>("pos_1");
		m_pos2 = bind.GetComponent<RectTransform>("pos_2");
		m_pos3 = bind.GetComponent<RectTransform>("pos_3");
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("Txt_Time", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("Txt_Num", bind);
		m_btnExit = new LButtonBinderWrap<UnityAction>("Btn_Exit", bind);
		m_btnStatics = new LButtonBinderWrap<UnityAction>("Btn_Statics", bind);
		m_btnTip = new LButtonBinderWrap<UnityAction>("Btn_Tip", bind);
		m_goTip = new GameObjectBinderWrapBool("Go_Tip", bind);
		m_goFirst = new GameObjectBinderWrapBool("Go_First", bind);
		m_goNext = new GameObjectBinderWrapBool("Go_Next", bind);
		m_btnFirst = new LButtonBinderWrap<UnityAction>("Btn_First", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("Btn_Next", bind);
	}

	private void Builder()
	{
		m_TotalReward = UIEntityRegistry.CreateAndAddEntity<CellNestCoinReward, GameObject>(bind.GetComponent<RectTransform>("cellCoinReward")?.gameObject, this);
		if (m_TotalReward == null)
		{
			MJLog.LogError("Failed to create CellNestCoinReward", ELogModule.MultiNest);
		}
		m_Rewards.Clear();
		for (int i = 0; i < 3; i++)
		{
			if (i < m_RewardNames.Count)
			{
				string text = m_RewardNames.get_Item(i);
				CellNestCoinReward cellNestCoinReward = UIEntityRegistry.CreateAndAddEntity<CellNestCoinReward, GameObject>(bind.GetComponent<RectTransform>(text)?.gameObject, this);
				if (cellNestCoinReward == null)
				{
					MJLog.LogError("Failed to create CellNestCoinReward {0}", text, ELogModule.MultiNest);
				}
				m_Rewards.Add((NestRewardType)i, cellNestCoinReward);
			}
		}
		m_Pets.Clear();
		foreach (string petName in m_PetNames)
		{
			CellNestPetShow cellNestPetShow = UIEntityRegistry.CreateAndAddEntity<CellNestPetShow, GameObject>(bind.GetComponent<RectTransform>(petName)?.gameObject, this);
			if (cellNestPetShow == null)
			{
				MJLog.LogError("Failed to create CellNestPetShow {0}", petName, ELogModule.MultiNest);
			}
			m_Pets.Add(cellNestPetShow);
		}
		m_PlayerList.Clear();
		foreach (string playerName in m_PlayerNameList)
		{
			CellNestLike cellNestLike = UIEntityRegistry.CreateAndAddEntity<CellNestLike, GameObject>(bind.GetComponent<RectTransform>(playerName)?.gameObject, this);
			if (cellNestLike == null)
			{
				MJLog.LogError("Failed to create CellNestLike {0}", playerName, ELogModule.MultiNest);
			}
			m_PlayerList.Add(cellNestLike);
		}
		m_GeneInfo = UIEntityRegistry.CreateAndAddEntity<ModuleNestGeneInfo, GameObject>(m_moduleNestGeneInfo?.gameObject, this);
		if (m_GeneInfo == null)
		{
			MJLog.LogError("Failed to create ModuleNestGeneInfo", ELogModule.MultiNest);
		}
		m_PositionRectList.Clear();
		foreach (string position in m_PositionList)
		{
			RectTransform component = bind.GetComponent<RectTransform>(position);
			if (component != null)
			{
				m_PositionRectList.Add(component);
			}
			else
			{
				MJLog.LogError("Failed to find {0}", position, ELogModule.MultiNest);
			}
		}
	}

	private void Clear()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_TotalReward);
		m_TotalReward = null;
		foreach (KeyValuePair<NestRewardType, CellNestCoinReward> reward in m_Rewards)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(reward.Value);
		}
		m_Rewards.Clear();
		foreach (CellNestPetShow pet in m_Pets)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(pet);
		}
		m_Pets.Clear();
		foreach (CellNestLike player in m_PlayerList)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(player);
		}
		m_PlayerList.Clear();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_GeneInfo);
		m_PositionRectList.Clear();
	}

	private void SetTime(string time)
	{
		m_txtTime.Value = time;
	}

	private void SetNum(string num)
	{
		m_txtNum.Value = num;
	}

	private void SetTipVisible(bool visible)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Tip");
		if (gameObject != null && gameObject.activeSelf != visible)
		{
			gameObject.SetActive(visible);
		}
	}

	private void SetTipChange()
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Tip");
		if (gameObject != null)
		{
			gameObject.SetActive(!gameObject.activeSelf);
		}
	}

	private void SetFirstVisible(bool visible)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_First");
		if (gameObject != null && gameObject.activeSelf != visible)
		{
			gameObject.SetActive(visible);
		}
	}

	private void SetNextVisible(bool visible)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_Next");
		if (gameObject != null && gameObject.activeSelf != visible)
		{
			gameObject.SetActive(visible);
		}
	}

	private void SetNextBtnVisible(bool visible)
	{
		LButton lButton = bind.Get<LButton>("Btn_First");
		if (lButton != null && lButton.gameObject.activeSelf != visible)
		{
			lButton.gameObject.SetActive(visible);
		}
	}

	private void SetFirstBtnVisible(bool visible)
	{
		LButton lButton = bind.Get<LButton>("Btn_Next");
		if (lButton != null && lButton.gameObject.activeSelf != visible)
		{
			lButton.gameObject.SetActive(visible);
		}
	}

	private void SetExitBtnVisible(bool visible)
	{
		LButton lButton = bind.Get<LButton>("Btn_Exit");
		if (lButton != null && lButton.gameObject.activeSelf != visible)
		{
			lButton.gameObject.SetActive(visible);
		}
	}

	public override void Created()
	{
		Builder();
		RegisterButton();
		m_ChestRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		if (options is NestSettlementData data)
		{
			m_Data = data;
		}
		m_CurrentPage = 0;
		m_TimerComponent = AddComponent<TimerComponent>();
		TDGame data2 = TDGameTable.GetData("NESTCOOP_ENDING_TIME_LIMIT");
		if (data2 != null)
		{
			outTime = data2.intVal * 60;
		}
		m_TimerComponent.AddTimerOnce("OutTimer", OutTimerCallback, outTime);
		RefreshView();
	}

	public override void OnClose()
	{
		if (timerId != -1)
		{
			TimerMgr.instance.Stop(timerId);
			timerId = -1;
		}
		AzurWorld.IntegrateMgr.FriendModule.ClosePlayerDetailPageIfOpen();
		m_TimerComponent.RemoveTimer("OutTimer");
		m_Data?.EndAction?.Invoke();
		base.OnClose();
	}

	public override void Destroy()
	{
		UnregisterButton();
		Clear();
		base.Destroy();
	}

	public void OnEsc()
	{
		if (m_CurrentPage == 0)
		{
			ChangeNextPage();
		}
		else
		{
			OnExit();
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		firstTimeToNext = true;
		SetFirstVisible(visible: true);
		SetNextVisible(visible: false);
		RefreshPage(m_CurrentPage);
		m_animCompleteModule.Play("anim_rogue_finish_in");
		GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Results");
		SetCoinsAnimAutoPlay(autoPlay: true);
	}

	public override void OnShow()
	{
	}

	private void RefreshView()
	{
		if (m_Data != null)
		{
			RefreshReportPlayerButtonVisible();
			ShowIsMulti(m_Data.IsMulti);
			RefreshTime(m_Data.UseTime);
			uint dailyGainCurrencyNum = StoreManager.GetStore<NestCoopStore>().GetDailyGainCurrencyNum();
			RefreshLimit(dailyGainCurrencyNum, m_Data.MaxLimit);
			RefreshAllCoinRewards(m_Data.CommonCoinReward, m_Data.MvpCoinReward, m_Data.LeaderCoinReward);
			SetTipVisible(visible: false);
			RefreshReward();
			RefreshPet();
			RefreshPlayerList();
			for (int i = 0; i < m_PlayerList.Count; i++)
			{
				int playerGetLikeNumber = AzurWorld.MultiTeamMgr.GetPlayerGetLikeNumber(m_PlayerList.get_Item(i).GetPlayerId());
				m_PlayerList.get_Item(i).UpdateLikeNum(playerGetLikeNumber);
			}
		}
	}

	private void RefreshTime(float time)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(time);
		string time2 = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		SetTime(time2);
	}

	private void RefreshLimit(uint currentLimit, int maxLimit)
	{
		string num = $"{currentLimit}/{maxLimit}";
		SetNum(num);
	}

	private void ShowIsMulti(bool isMulti)
	{
		if (m_Rewards.TryGetValue(NestRewardType.Mvp, out var value))
		{
			value.SetActive(isMulti);
		}
	}

	private void RefreshAllCoinRewards(int common, int mvp, int leader)
	{
		int currentLimit = m_Data.CurrentLimit;
		m_TotalReward.SetNum(currentLimit);
		if (m_Rewards.TryGetValue(NestRewardType.My, out var value))
		{
			value.SetNum(common);
		}
		if (m_Rewards.TryGetValue(NestRewardType.Mvp, out var value2))
		{
			value2.SetNum(mvp);
		}
		if (m_Rewards.TryGetValue(NestRewardType.Leader, out var value3))
		{
			value3.SetNum(leader);
		}
	}

	private void RefreshReward()
	{
		LList listItem = m_listItem;
		if (listItem != null)
		{
			listItem.onAddHandler = OnRewardListAddCell;
			listItem.totalCount = m_Data.EntrustRewards?.Count ?? 0;
			listItem.ReloadData();
		}
	}

	private void RefreshPet()
	{
		if (m_Data.PlayerData == null)
		{
			MJLog.LogError("m_Data.PlayerData is null", ELogModule.MultiNest);
			return;
		}
		for (int i = 0; i < m_Data.PlayerData.Count; i++)
		{
			if (i < m_Pets.Count)
			{
				m_Pets.get_Item(i).Init(i, m_Data.PlayerData.get_Item(i).Name, m_Data.PlayerData.get_Item(i).States, m_Data.PlayerData.get_Item(i).petData, m_Data.PlayerData.get_Item(i).IsSelf, ShowTip);
				_ = m_Data.PlayerData.get_Item(i).petData;
			}
		}
	}

	private void RefreshPlayerList()
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			if (m_Data.PlayerData != null && m_Data.PlayerData.Count > i)
			{
				ulong playerId = m_Data.PlayerData.get_Item(i).PlayerId;
				string text = m_Data.PlayerData.get_Item(i).Name;
				bool isMvp = m_Data.PlayerData.get_Item(i).PlayerId == m_Data.MvpPlayerId;
				bool isFriend = StoreManager.GetStore<FriendStore>().GetIsFriend((int)playerId);
				bool isSelf = m_Data.PlayerData.get_Item(i).IsSelf;
				m_PlayerList.get_Item(i).InitAndRefresh(playerId, text, isMvp, isFriend | isSelf, m_Data.PlayerData.get_Item(i).isNpc, m_Data.IsMulti, i);
			}
		}
	}

	private void RefreshLike()
	{
		for (int i = 0; i < m_PlayerList.Count; i++)
		{
			int playerGetLikeNumber = AzurWorld.MultiTeamMgr.GetPlayerGetLikeNumber(m_PlayerList.get_Item(i).GetPlayerId());
			m_PlayerList.get_Item(i).UpdateLikeNum(playerGetLikeNumber);
		}
	}

	private void RefreshPage(int page)
	{
		SetFirstBtnVisible(page == 0);
		SetNextBtnVisible(page != 0);
		SetExitBtnVisible(page != 0);
		UpdateBlockRaycast(page);
	}

	private void UpdateBlockRaycast(int page)
	{
		m_canvasGroupFirst.blocksRaycasts = page == 0;
		m_canvasGroupNext.blocksRaycasts = page != 0;
	}

	private void PlayAnimToNextPage()
	{
		if (timerId != -1)
		{
			return;
		}
		SetFirstBtnVisible(visible: false);
		m_animFirst.Play("anim_nest_Settlement_first_hide");
		timerId = TimerMgr.instance.Once((float delta) =>
		{
			if (firstTimeToNext)
			{
				SetNextVisible(visible: true);
				for (int i = 0; i < m_Pets.Count; i++)
				{
					m_Pets.get_Item(i).PlayInAnim();
				}
				firstTimeToNext = false;
				GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Results_Show");
				if (m_Data.IsMulti)
				{
					GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Results_Mvp");
				}
			}
			m_animNext.Play("anim_nest_Settlement_next_show");
			SetNextBtnVisible(visible: true);
			SetExitBtnVisible(visible: true);
			timerId = -1;
		}, 0.166f);
	}

	private void PlayAnimToPrePage()
	{
		if (timerId == -1)
		{
			SetNextBtnVisible(visible: false);
			SetExitBtnVisible(visible: false);
			m_animNext.Play("anim_nest_Settlement_next_hide");
			timerId = TimerMgr.instance.Once((float delta) =>
			{
				m_animFirst.Play("anim_nest_Settlement_first_show");
				SetFirstBtnVisible(visible: true);
				timerId = -1;
			}, 0.166f);
		}
	}

	private void SetCoinsAnimAutoPlay(bool autoPlay)
	{
		m_gridAnimCoins.Show = false;
		m_gridAnimCoins.Show = true;
	}

	private void ShowTip(int pos, LuaTable data)
	{
		m_GeneInfo.SetActive(isActive: true);
		m_GeneInfo.InitData(data);
		if (pos >= 0 && pos < m_PositionRectList.Count)
		{
			RectTransform rectTransform = m_PositionRectList.get_Item(pos);
			if (rectTransform != null)
			{
				m_GeneInfo.SetPosition(rectTransform.localPosition);
			}
		}
		if (pos == 0)
		{
			m_GeneInfo.RefreshArrow(left: true, right: false);
		}
		else
		{
			m_GeneInfo.RefreshArrow(left: false, right: true);
		}
	}

	private void RegisterButton()
	{
		bind.Get<LButton>("Btn_Exit")?.onClick.AddListener(OnExit);
		bind.Get<LButton>("Btn_Statics")?.onClick.AddListener(OnStatics);
		bind.Get<LButton>("Btn_Tip")?.onClick.AddListener(OnTips);
		bind.Get<LButton>("Btn_Next")?.onClick.AddListener(ChangeNextPage);
		bind.Get<LButton>("Btn_First")?.onClick.AddListener(ChangePrevPage);
		m_reportPlayer?.onClick.AddListener(OnClickReportPlayer);
		EventAdapter<ENestMultiCoopEvent>.instance.Listen(ENestMultiCoopEvent.SettlementLike, OnSettlementLike);
	}

	private void UnregisterButton()
	{
		bind.Get<LButton>("Btn_Exit")?.onClick.RemoveListener(OnExit);
		bind.Get<LButton>("Btn_Statics")?.onClick.RemoveListener(OnStatics);
		bind.Get<LButton>("Btn_Tip")?.onClick.RemoveListener(OnTips);
		bind.Get<LButton>("Btn_Next")?.onClick.RemoveListener(ChangeNextPage);
		bind.Get<LButton>("Btn_First")?.onClick.RemoveListener(ChangePrevPage);
		m_reportPlayer?.onClick.RemoveListener(OnClickReportPlayer);
		EventAdapter<ENestMultiCoopEvent>.instance.Cancel(ENestMultiCoopEvent.SettlementLike, OnSettlementLike);
	}

	private void OnExit()
	{
		UIManager.Close<PageNestSettlement>();
		AzurWorld.NestCoopMgr.QuitNestCoop();
	}

	private void OutTimerCallback(float dt)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		string txtContent = TDWordsTable.Get("nestcoop_ending_time_limit_text");
		pageCommonTipParams.txtContent = txtContent;
		pageCommonTipParams.pageClosedCallback = OnExit;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnStatics()
	{
		UIManager.Open<PageNestCoopStatistics>();
	}

	private void OnTips()
	{
		SetTipChange();
	}

	private void OnClickReportPlayer()
	{
		ReportStore.GetStore().TryOpenNestCoopReportBox(m_Data.PlayerData, EComplainType.BombWater);
	}

	private void RefreshReportPlayerButtonVisible()
	{
		bool active = m_Data.IsMulti && ReportStore.GetStore().IsNestCoopReportEnabled(m_Data.PlayerData, EComplainType.BombWater);
		m_reportPlayer.gameObject.SetActive(active);
	}

	private void ChangeNextPage()
	{
		m_CurrentPage = 1;
		PlayAnimToNextPage();
		UpdateBlockRaycast(m_CurrentPage);
	}

	private void ChangePrevPage()
	{
		AzurWorld.IntegrateMgr.FriendModule.ClosePlayerDetailPageIfOpen();
		m_CurrentPage = 0;
		PlayAnimToPrePage();
		UpdateBlockRaycast(m_CurrentPage);
	}

	private void OnRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonReward cellEntrustDungeonReward = m_ChestRewardTable.Spawn(go, index);
		if (index >= 0 && index < m_Data.EntrustRewards.Count)
		{
			CommonItem commonItem = m_Data.EntrustRewards.get_Item(index);
			cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, 0u, playFx: true, null, notShowAccess: true, commonItem.guid);
		}
	}

	private void OnSettlementLike(ENestMultiCoopEvent id, VarList varList)
	{
		RefreshLike();
	}
}
