using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiSettlement")]
public class PageMultiSettlementNew : Page, IEscSystem, IUISystem
{
	private TimerComponent m_TimerComponent;

	private TableComponent<CellEntrustDungeonCondition> m_DungeonConditionTable;

	private TableComponent<CellEntrustDungeonReward> m_ChestRewardTable;

	private TableComponent<CellEntrustDungeonReward> m_EntrustRewardTable;

	private Dictionary<int, CellEntrustDungeonReward> _chesRewards = new Dictionary<int, CellEntrustDungeonReward>();

	private PageEntrustDungeonSettlementParams m_Params;

	private PageMultiSettlementTestParams m_TestParams;

	private CancellationTokenSource _chestRewardCts;

	private UnityEvent m_unityEventPause = new UnityEvent();

	private UnityEvent m_unityEventCharge = new UnityEvent();

	private UnityEvent m_unityEventReward = new UnityEvent();

	private UnityEvent m_unityEventHide = new UnityEvent();

	private bool m_finishMvpShow;

	private bool m_hasEnteredDetails;

	private int m_currrentSorceAudio;

	private GameObject m_prefabGo;

	private readonly Dictionary<int, string> m_IconRankMap = new Dictionary<int, string>
	{
		{ 1, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_zc.png" },
		{ 2, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_zb.png" },
		{ 3, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_za.png" },
		{ 4, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_zs.png" },
		{ 5, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_zss.png" },
		{ 6, "UI/Page/MultiCoopTask/tex_crisiscrusade_icon_zsss.png" }
	};

	private readonly Dictionary<int, float> m_RankStarMap = new Dictionary<int, float>
	{
		{ 1, 0f },
		{ 2, 0.235f },
		{ 3, 0.425f },
		{ 4, 0.613f },
		{ 5, 0.803f },
		{ 6, 1f }
	};

	private readonly Dictionary<int, string> m_RankStarMapAudio = new Dictionary<int, string>
	{
		{ 1, "Play_SFX_System_HUD_PamiAdventure_Results_Grade_B" },
		{ 2, "Play_SFX_System_HUD_PamiAdventure_Results_Grade_A" },
		{ 3, "Play_SFX_System_HUD_PamiAdventure_Results_Grade_S" },
		{ 4, "Play_SFX_System_HUD_PamiAdventure_Results_Grade_SS" },
		{ 5, "Play_SFX_System_HUD_PamiAdventure_Results_Grade_SSS" }
	};

	private string prefabPath = "Timeline/UI/Dungeon/Cam/";

	private int m_star;

	private readonly Dictionary<ulong, Texture2D> m_RankHeadTextures = new Dictionary<ulong, Texture2D>();

	private bool m_isDestroy;

	private bool m_IsRealyDestory;

	private int[] m_likeList = new int[3];

	private uint[] m_msgList = new uint[3];

	protected const string REPORT_PLAYER = "reportPlayer";

	protected const string MODULE_HERO_SHOW = "moduleHeroShow";

	protected const string BG1 = "bg1";

	protected const string PAGE_MULTI_MVP = "PageMultiMvp";

	protected const string SHOW = "show";

	protected const string BOTTOM = "bottom";

	protected const string TXT_HERONAME = "txt_heroname";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_RANK = "img_rank";

	protected const string TXT_PT = "txt_pt";

	protected const string TXT_TIME = "txt_time";

	protected const string FILL = "fill";

	protected const string STAR_CONTENT = "StarContent";

	protected const string COMMON_CONTENT = "CommonContent";

	protected const string RANK_STAR_LIST = "RankStarList";

	protected const string BTN_RESTART = "btn_restart";

	protected const string BTN_QUIT = "btn_quit";

	protected const string MISSION_LIST = "mission_list";

	protected const string MODULE_MULTI_RANK_MVP = "ModuleMultiRank_mvp";

	protected const string MODULE_MULTI_RANK_01 = "ModuleMultiRank_01";

	protected const string MODULE_MULTI_RANK_02 = "ModuleMultiRank_02";

	protected const string TXT_PT_BG = "txt_pt_bg";

	protected const string ENTRUST_REWARD = "entrustReward";

	protected const string CHEST_REWARD = "chestReward";

	protected const string BG = "bg";

	protected const string PLAYABLE_DIRECTOR = "playableDirector";

	protected const string SIGNAL_RECEIVER = "signalReceiver";

	protected const string GO_BLOCK_CLICK = "go_blockClick";

	protected const string BTN_CLICK_AREA = "btn_clickArea";

	protected const string GO_STAR_LIST = "go_starList";

	protected const string GP_RANK_LIST = "gp_rankList";

	protected const string BTN_STATISTICS = "btn_statistics";

	protected const string BTN_QUIT_TEAM = "btn_quit_team";

	protected const string BTN_STAY = "btn_stay";

	protected const string TMP_DUNGEON_NAME = "tmp_dungeonName";

	protected const string ALPHA = "alpha";

	private LTextMeshProUGUI m_TxtHeroName;

	private LTextMeshProUGUI m_TxtPlayerName;

	private LTextMeshProUGUI m_TxtFinishTime;

	private LText m_TxtScore;

	private LText m_TxtBgScore;

	private LImage m_ImgScore;

	private LImage m_Slider;

	private LList m_StarRewardList;

	private LList m_CommonRewardList;

	private LList m_missionList;

	private LList m_rankStarList;

	private ModuleMultiRank m_ModuleMultiRankMvp;

	private ModuleMultiRank m_ModuleMultiRank_01;

	private ModuleMultiRank m_ModuleMultiRank_02;

	private LButton m_BtnReturn;

	private LButton m_BtnTry;

	private LButton m_ReportPlayer;

	private GameObject m_GoShow;

	private GameObject m_GoBottom;

	private GameObject m_GoStarContent;

	private GameObject m_GoCommonContent;

	private GameObject m_GoSettlementBg;

	private PlayableDirector m_Director;

	private SignalReceiver m_signalReceiver;

	private GameObject m_GoBlockClick;

	private LButton m_BtnClickEmpty;

	private GameObject m_GoStarList;

	private GameObject m_GoRankList;

	private GameObject m_GORewardGamepadKeyLoc;

	protected LButton m_reportPlayer;

	protected RectTransform m_moduleHeroShow;

	protected RectTransform m_bg1;

	protected RectTransform m_pageMultiMvp;

	protected RectTransform m_show;

	protected RectTransform m_bottom;

	protected LTextMeshProUGUI m_txtHeroname;

	protected LTextMeshProUGUI m_txtName;

	protected LImage m_imgRank;

	protected LText m_txtPt;

	protected LTextMeshProUGUI m_txtTime;

	protected LImage m_fill;

	protected LList m_starContent;

	protected LList m_commonContent;

	protected LButton m_btnRestart;

	protected LButton m_btnQuit;

	protected LButton m_btnQuitTeam;

	protected LButton m_btnStay;

	protected RectTransform m_moduleMultiRankMvp;

	protected RectTransform m_moduleMultiRank01;

	protected RectTransform m_moduleMultiRank02;

	protected LText m_txtPtBg;

	protected RectTransform m_entrustReward;

	protected RectTransform m_chestReward;

	protected RectTransform m_bg;

	protected PlayableDirector m_playableDirector;

	protected RectTransform m_goBlockClick;

	protected LButton m_btnClickArea;

	protected RectTransform m_goStarList;

	protected RectTransform m_gpRankList;

	protected LButton m_btnStatistics;

	protected LTextMeshProUGUI m_tmpDungeonName;

	protected CanvasGroupBinderWrapFloat m_alpha;

	private List<ModuleMultiRank> m_ModuleMultiRanks = new List<ModuleMultiRank>();

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		InitUI();
		InitModule();
		m_isDestroy = false;
		m_TimerComponent = AddComponent<TimerComponent>();
		m_DungeonConditionTable = AddComponent<TableComponent<CellEntrustDungeonCondition>>();
		m_ChestRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		m_EntrustRewardTable = AddComponent<TableComponent<CellEntrustDungeonReward>>();
		EventAdapter<EMultiTeamEvents>.instance.Listen(EMultiTeamEvents.MultiTeamLikeChange, RefreshLike);
		m_ModuleMultiRankMvp.SetAction(LikeBtnClick);
		for (int i = 0; i < m_ModuleMultiRanks.Count; i++)
		{
			m_ModuleMultiRanks.get_Item(i).SetAction(LikeBtnClick);
		}
		m_BtnReturn.onClick.AddListener(ReturnWorld);
		m_BtnClickEmpty.onClick.AddListener(ClickEmpty);
		m_ReportPlayer?.onClick.AddListener(OnClickReportPlayer);
		m_btnStatistics?.onClick.AddListener(OnClickBattleStat);
		m_btnQuitTeam?.onClick.AddListener(_OnClickQuitTeam);
		m_btnStay?.onClick.AddListener(_OnClickStayInTeam);
		m_unityEventPause.AddListener(PauseTimeline);
		m_unityEventCharge.AddListener(StartChargeSlider);
		m_unityEventReward.AddListener(StartShowRewards);
		m_unityEventHide.AddListener(HidePage);
		ShowOrHideShortcut(isShow: true);
		InitTimeline();
	}

	public override void OnPreOpen()
	{
		m_finishMvpShow = false;
		m_hasEnteredDetails = false;
		AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_MVP_Enter");
		m_TimerComponent.AddTimerOnce("Play_SFX_System_HUD_PamiAdventure_MVP_Open", (float _) =>
		{
			AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_MVP_Open");
		}, 0.4f);
		AudioManager.Play("Play_Music_Stinger_General_Dungeon_Win");
		if (options is PageEntrustDungeonSettlementParams pageEntrustDungeonSettlementParams)
		{
			m_Params = pageEntrustDungeonSettlementParams;
		}
		m_TestParams = options as PageMultiSettlementTestParams;
		ChangePreShow(isPreShow: true);
		RefreshMvp();
		PlayAnimFromTime(0f);
		m_star = m_TestParams?.Star ?? AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager().GetDungeonStar();
		if (m_TestParams == null)
		{
			RefreshReportPlayerVisible();
			int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
			AzurWorld.ManagedBattleMgr.TryOpenMsg(dungeonID);
		}
		else
		{
			m_ReportPlayer?.gameObject.SetActive(value: false);
			m_btnStatistics?.gameObject.SetActive(value: false);
		}
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
		if (m_prefabGo != null)
		{
			UnityEngine.Object.Destroy(m_prefabGo);
			m_prefabGo = null;
		}
		EntrustTaskNewStore store = StoreManager.GetStore<EntrustTaskNewStore>();
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(store.MultiSettlement.MainHeroId);
		if (data == null)
		{
			return;
		}
		m_prefabGo = PrefabManager.Instance.Instantiate(prefabPath + data.camPre + ".prefab", EAssetOperationModule.None);
		if (!m_prefabGo)
		{
			return;
		}
		int key = m_TestParams?.TemplateId ?? AzurWorld.proxyCenter.curWorldId;
		TDDungeonTeamsettlementTemplate data2 = TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetData(key);
		if (!(data2 == null))
		{
			_ = data2.id;
		}
		List<float> pos = data2.pos1;
		List<float> rot = data2.rot1;
		Vector3 position = Vector3.zero;
		if (AzurWorld.playerMgr?.myPlayerData != null)
		{
			position = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
		}
		Vector3 euler = Vector3.zero;
		if (pos != null && pos.Count == 3)
		{
			position = new Vector3(pos.get_Item(0), pos.get_Item(1), pos.get_Item(2));
		}
		if (rot != null && rot.Count == 3)
		{
			euler = new Vector3(rot.get_Item(0), rot.get_Item(1), rot.get_Item(2));
		}
		m_prefabGo.transform.position = position;
		m_prefabGo.transform.rotation = Quaternion.Euler(euler);
		PlayableDirector settlementDirector = m_prefabGo.GetComponentInChildren<PlayableDirector>();
		store.ShowMultiSettlement(() =>
		{
			settlementDirector?.Play();
			UIManager.CloseCutin();
		});
		if (m_TestParams != null)
		{
			m_btnQuit.SetActive(_active: true);
			m_btnStay.SetActive(_active: false);
			m_btnQuitTeam.SetActive(_active: false);
			return;
		}
		List<MultTeamNumData> dataList = null;
		m_MultiTeamStore.GetAllTeamData(ref dataList);
		if (dataList.Count > 1)
		{
			m_btnQuit.SetActive(_active: false);
			m_btnStay.SetActive(_active: true);
			m_btnQuitTeam.SetActive(_active: true);
		}
		else
		{
			m_btnQuit.SetActive(_active: true);
			m_btnStay.SetActive(_active: false);
			m_btnQuitTeam.SetActive(_active: false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetUISceneEntryType(EUISceneType.DungeonSettlement);
		UIManager.CloseCutin();
	}

	public override void OnClose()
	{
		AudioManager.Play("Stop_Music_Stinger_General_Dungeon_Win");
		UIManager.CloseCutin();
		StopScoreProgressAudio();
		m_Slider.DOKill();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest, EInputMapType.MainInputMap);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		_chestRewardCts?.Cancel();
		_chestRewardCts?.Dispose();
		_chestRewardCts = null;
		m_unityEventPause.RemoveListener(PauseTimeline);
		m_unityEventCharge.RemoveListener(StartChargeSlider);
		m_unityEventReward.RemoveListener(StartShowRewards);
		m_unityEventHide.RemoveListener(HidePage);
		OnCloseCallback();
		ShowOrHideShortcut(isShow: false);
		StoreManager.GetStore<EntrustTaskNewStore>().CloseScene();
		if (!m_IsRealyDestory)
		{
			StoreManager.GetStore<EntrustTaskNewStore>().ShowScene(isShow: false);
		}
		if (m_prefabGo != null)
		{
			UnityEngine.Object.Destroy(m_prefabGo);
			m_prefabGo = null;
		}
	}

	public override void Destroy()
	{
		m_BtnReturn.onClick.RemoveListener(ReturnWorld);
		m_BtnClickEmpty.onClick.RemoveListener(ClickEmpty);
		m_ReportPlayer?.onClick.RemoveListener(OnClickReportPlayer);
		m_btnStatistics?.onClick.RemoveListener(OnClickBattleStat);
		m_btnQuitTeam?.onClick.RemoveListener(_OnClickQuitTeam);
		m_btnStay?.onClick.RemoveListener(_OnClickStayInTeam);
		m_TimerComponent.RemoveTimer("timer_mvp");
		m_TimerComponent.ClearTimer();
		ClearUI();
		ClearModule();
		foreach (KeyValuePair<ulong, Texture2D> rankHeadTexture in m_RankHeadTextures)
		{
			if (rankHeadTexture.Value != null)
			{
				PhotoManager.ReleaseTexture(rankHeadTexture.Value);
			}
		}
		m_RankHeadTextures.Clear();
		if (m_prefabGo != null)
		{
			UnityEngine.Object.Destroy(m_prefabGo);
			m_prefabGo = null;
		}
		EventAdapter<EMultiTeamEvents>.instance.Cancel(EMultiTeamEvents.MultiTeamLikeChange, RefreshLike);
		base.Destroy();
		m_isDestroy = true;
	}

	public void OnEsc()
	{
	}

	public void SetAlpha(float alpha)
	{
	}

	private void ChangePreShow(bool isPreShow)
	{
		SetBottomVisible(!isPreShow);
	}

	private void RefreshMvp()
	{
		ulong mvp = m_MultiTeamStore.GetMvp();
		ulong num = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)mvp, out var data))
		{
			int showHeroConfigId = StoreManager.GetStore<EntrustTaskNewStore>().GetShowHeroConfigId();
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((showHeroConfigId == 0) ? data.MainHeroPos : showHeroConfigId);
			m_TxtHeroName.text = "-" + data2.name.ToString() + "-";
			m_TxtPlayerName.text = data.PlayerName;
			HeroShowData heroShowData = new HeroShowData
			{
				Id = data.MainHeroPos,
				PlayerId = (long)mvp
			};
		}
		else if (mvp == num)
		{
			uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
			ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
			if (hero != null)
			{
				int showHeroConfigId2 = StoreManager.GetStore<EntrustTaskNewStore>().GetShowHeroConfigId();
				TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((showHeroConfigId2 == 0) ? hero.configId : showHeroConfigId2);
				m_TxtHeroName.text = "-" + data3.name?.ToString() + "-";
				m_TxtPlayerName.text = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
				HeroShowData heroShowData2 = new HeroShowData
				{
					Id = hero.configId
				};
			}
		}
		else
		{
			m_MultiTeamStore.m_TeamEndData.m_Heroes.TryGetValue(mvp, out var value);
			TDHero data4 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(value);
			m_TxtHeroName.text = "-" + data4.name.ToString() + "-";
			m_MultiTeamStore.m_TeamEndData.m_HeroNames.TryGetValue(mvp, out var value2);
			m_TxtPlayerName.text = value2;
		}
	}

	private void RefreshDetail()
	{
		RefreshAllPerson();
		RefreshMission();
	}

	private int calRank(float percentage)
	{
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("MULIT_DUNGEON_GRADE"));
		int num = 6;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if ((int)Math.Round(percentage * 100f, 1) >= readOnlyList.get_Item(i).get_Item(1))
			{
				return num;
			}
			num--;
		}
		return num;
	}

	private void RefershSocre()
	{
		if (m_TestParams != null)
		{
			return;
		}
		long score = AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager().GetDungeonScore();
		m_TxtScore.text = "0";
		m_TxtBgScore.text = "0";
		m_TxtScore.enabled = true;
		m_TxtBgScore.enabled = true;
		TimeSpan timeSpan = TimeSpan.FromSeconds(AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager().GetDungeonPassTime() / 1000);
		string text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		m_TxtFinishTime.text = text;
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", dungeonID));
		if (data != null)
		{
			m_tmpDungeonName.text = StringTool.Format(TDWordsTable.GetValue("show_dungeon_name_difficulty"), data.name.value, AzurWorld.DungeonEntrustManager.IntToRoman(data.difficulty));
		}
		int contributionvalue = data.contributionvalue;
		float percentage = (float)score / (float)contributionvalue;
		int rank = calRank(percentage);
		m_currrentSorceAudio = 0;
		int rankLog = 1;
		m_Slider.fillAmount = 0.06f;
		m_Slider.DOFillAmount(m_RankStarMap.get_Item(rank), 2f).SetEase(Ease.InOutCubic).OnStart(() =>
		{
			AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_Results_Pt");
		})
			.OnComplete(() =>
			{
				m_TxtScore.text = score.ToString();
				m_TxtBgScore.text = score.ToString();
				StopScoreProgressAudio();
			})
			.OnUpdate(() =>
			{
				long num = (long)Math.Round(m_Slider.fillAmount / m_RankStarMap.get_Item(rank) * (float)score);
				m_TxtScore.text = num.ToString();
				m_TxtBgScore.text = num.ToString();
				if (rankLog <= m_RankStarMap.Count && m_Slider.fillAmount >= m_RankStarMap.get_Item(rankLog))
				{
					ActiveStarAndRank(rankLog - 1);
					rankLog++;
				}
			});
	}

	private void StopScoreProgressAudio()
	{
		AudioManager.Play("Stop_SFX_System_HUD_PamiAdventure_Results_Pt");
	}

	private void ActiveStarAndRank(int rank)
	{
		m_GoStarList.transform.GetChild(rank).gameObject.SetActive(value: true);
		m_TimerComponent.AddTimerOnce("timer_OpenStar" + rank, (float t) =>
		{
			m_GoRankList.transform.GetChild(rank).gameObject.SetActive(value: true);
			if (rank > 0)
			{
				m_GoRankList.transform.GetChild(rank - 1).gameObject.SetActive(value: false);
				if (m_currrentSorceAudio != rank)
				{
					AudioManager.Play(m_RankStarMapAudio.get_Item(rank));
					m_currrentSorceAudio = rank;
				}
			}
		}, 0.165f);
	}

	private void RefreshMission()
	{
		if (m_TestParams != null)
		{
			m_missionList.totalCount = 0;
			m_missionList.ReloadData();
		}
		else
		{
			m_missionList.onAddHandler = OnConditionListAddCell;
			m_missionList.totalCount = 3;
			m_missionList.ReloadData();
		}
	}

	private void RefreshRewardShow()
	{
		bool flag = m_Params.entrustRewards.Count != 0;
		bool flag2 = m_Params.entrustRewards.Count == 0 && m_Params.chestRewards.Count + m_Params.extraRewards.Count != 0;
		m_GoStarContent?.SetActive(flag);
		m_GoCommonContent?.SetActive(flag2);
		m_GORewardGamepadKeyLoc?.SetActive(flag | flag2);
	}

	private void RefreshItem()
	{
		if (m_Params == null)
		{
			return;
		}
		m_Params.entrustRewards.Sort((EntrustRewardData a, EntrustRewardData b) => b.star.CompareTo(a.star));
		m_StarRewardList.onAddHandler = OnEntrustRewardListAddCell;
		int num = 0;
		foreach (EntrustRewardData entrustReward in m_Params.entrustRewards)
		{
			num += entrustReward.items.Count;
		}
		m_StarRewardList.totalCount = num;
		m_StarRewardList.ReloadData();
		SetEntrustRewardsShow();
		m_CommonRewardList.onAddHandler = OnChestRewardListAddCell;
		m_CommonRewardList.totalCount = m_Params.chestRewards.Count + m_Params.extraRewards.Count;
		m_CommonRewardList.ReloadData();
	}

	private void PlayChestRewardItemAudio(int chestRewardNum)
	{
		StartCancellableAudioLoop(ref _chestRewardCts, chestRewardNum, 0f, 33f, "Play_SFX_System_UI_EnTrust_Settlement_Rewards", _chesRewards, "委托音效chest");
	}

	private void StartCancellableAudioLoop(ref CancellationTokenSource cts, int count, float delayMs, float intervalMs, string audioKey, Dictionary<int, CellEntrustDungeonReward> table, string debugContext = "")
	{
		cts?.Cancel();
		cts?.Dispose();
		cts = new CancellationTokenSource();
		PlayAudioLoopAsync(count, delayMs, intervalMs, audioKey, debugContext, cts.Token, table).Forget();
	}

	private async UniTask PlayAudioLoopAsync(int count, float delayMs, float intervalMs, string audioKey, string debugContext, CancellationToken token, Dictionary<int, CellEntrustDungeonReward> dic)
	{
		if (count <= 0)
		{
			return;
		}
		try
		{
			await UniTask.Delay(TimeSpan.FromMilliseconds(delayMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			int curCount = 0;
			while (curCount < count)
			{
				token.ThrowIfCancellationRequested();
				AudioManager.Play(audioKey);
				if (dic != null && dic.TryGetValue(curCount, out var value))
				{
					value.PlayFXAnim();
				}
				int num = curCount + 1;
				curCount = num;
				if (curCount < count)
				{
					await UniTask.Delay(TimeSpan.FromMilliseconds(intervalMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void SetEntrustRewardsShow()
	{
		foreach (Transform item in m_GoStarContent.transform.GetChild(1))
		{
			item.gameObject.SetActive(value: false);
		}
		int index = 0;
		m_TimerComponent.AddTimer("showEntrustRewards", (float t) =>
		{
			if (index > m_StarRewardList.totalCount - 1)
			{
				m_TimerComponent.RemoveTimer("showEntrustRewards");
				m_GoCommonContent?.SetActive(m_Params.chestRewards.Count + m_Params.extraRewards.Count != 0);
				PlayChestRewardItemAudio(m_CommonRewardList.totalCount);
				SetChestRewardsShow();
			}
			else
			{
				m_GoStarContent.transform.GetChild(1).GetChild(index).gameObject.SetActive(value: true);
				index++;
			}
		}, 0.033f);
	}

	private void SetChestRewardsShow()
	{
		foreach (Transform item in m_GoCommonContent.transform.GetChild(1))
		{
			item.gameObject.SetActive(value: false);
		}
		int index = 0;
		m_TimerComponent.AddTimer("showRewards", (float t) =>
		{
			if (index > m_CommonRewardList.totalCount - 1)
			{
				m_TimerComponent.RemoveTimer("showRewards");
			}
			else
			{
				m_GoCommonContent.transform.GetChild(1).GetChild(index).gameObject.SetActive(value: true);
				index++;
			}
		}, 0.033f);
	}

	private void RefreshAllPerson()
	{
		ulong mvp = m_MultiTeamStore.GetMvp();
		InitSingleRank(mvp, isMvp: true, m_ModuleMultiRankMvp);
		List<ulong> value;
		using (AzurCollectionPool<List<ulong>, ulong>.Get(out value))
		{
			m_MultiTeamStore.m_TeamEndData.GetPlayerList(ref value);
			int num = 0;
			foreach (ulong item in value)
			{
				if (item != mvp)
				{
					if (num >= m_ModuleMultiRanks.Count)
					{
						break;
					}
					ModuleMultiRank moduleMultiRank = m_ModuleMultiRanks.get_Item(num);
					moduleMultiRank.SetVisible(visible: true);
					InitSingleRank(item, isMvp: false, moduleMultiRank);
					num++;
				}
			}
			for (int i = num; i < m_ModuleMultiRanks.Count; i++)
			{
				m_ModuleMultiRanks.get_Item(i).SetVisible(visible: false);
			}
		}
	}

	private void InitSingleRank(ulong playerId, bool isMvp, ModuleMultiRank rank)
	{
		ulong num = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)playerId, out var data))
		{
			InitRankHead(playerId, isMvp, rank, data.PlayerName, data.Level, data.MainHeroPos);
		}
		else if (num == playerId)
		{
			string playerName = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
			ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
			int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
			if (hero != null)
			{
				InitRankHead(playerId, isMvp, rank, playerName, level, hero.configId);
			}
		}
		else if ((m_TestParams != null) | isMvp)
		{
			m_MultiTeamStore.m_TeamEndData.m_HeroNames.TryGetValue(playerId, out var value);
			m_MultiTeamStore.m_TeamEndData.m_Heroes.TryGetValue(playerId, out var value2);
			m_MultiTeamStore.m_TeamEndData.m_levelMap.TryGetValue(playerId, out var value3);
			InitRankHead(playerId, isMvp, rank, value, value3, value2);
		}
	}

	private void InitRankHead(ulong playerId, bool isMvp, ModuleMultiRank rank, string name, int lv, int heroID)
	{
		float score = m_MultiTeamStore.GetScore(playerId);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_MultiTeamStore.m_TeamEndData.GetClothingId(playerId));
		string rankIcon = string.Empty;
		if (!isMvp)
		{
			int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
			int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
			if (heroID == num || heroID == num2)
			{
				ModuleMultiRank m_rank = rank;
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 2, (Texture2D texture) =>
				{
					if (texture == null)
					{
						MJLog.LogError("测试 Texture is null {0}", playerId, ELogModule.MultiTeam);
					}
					else if (m_isDestroy)
					{
						PhotoManager.ReleaseTexture(texture);
					}
					else
					{
						if (m_RankHeadTextures.TryGetValue(playerId, out var value) && value != texture)
						{
							PhotoManager.ReleaseTexture(value);
						}
						m_RankHeadTextures.set_Item(playerId, texture);
						Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
						m_rank.RefreshIcon(sprite);
					}
				}, heroID);
				rank.SetRank((int)playerId, score.ToString(), rankIcon, name, lv.ToString(), dynamic: false);
			}
			else
			{
				if (data.avatarTexture.Length > 3)
				{
					rankIcon = data.avatarTexture[3];
				}
				rank.SetRank((int)playerId, score.ToString(), rankIcon, name, lv.ToString());
			}
		}
		else
		{
			rank.SetRank((int)playerId, score.ToString(), rankIcon, name, lv.ToString());
		}
	}

	private void PauseTimeline()
	{
		m_Director.Pause();
		m_finishMvpShow = true;
	}

	private void StartChargeSlider()
	{
		RefershSocre();
	}

	private void StartShowRewards()
	{
		RefreshItem();
	}

	private void HidePage()
	{
		ReturnWorld();
	}

	private void ClickEmpty()
	{
		if (m_finishMvpShow && !m_hasEnteredDetails)
		{
			m_hasEnteredDetails = true;
			ChangePreShow(isPreShow: false);
			RefreshDetail();
			AudioManager.Play("Play_SFX_System_HUD_PamiAdventure_Results_Enter");
			PlayAnimFromTime(2.5f);
			m_GoBlockClick.SetActive(value: false);
			RefreshRewardShow();
			RefreshReportPlayerVisible();
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "MainArea", isReplace: true);
		}
	}

	private void PlayAnimFromTime(float time)
	{
		m_Director.time = time;
		m_Director.Play();
	}

	private void InitTimeline()
	{
		TimelineAsset timelineAsset = m_Director.playableAsset as TimelineAsset;
		if (!(timelineAsset != null))
		{
			return;
		}
		foreach (TrackAsset childTrack in timelineAsset.GetRootTracks().ToList().get_Item(0)
			.GetChildTracks())
		{
			if (!(childTrack is SignalTrack))
			{
				continue;
			}
			foreach (SignalEmitter item in GetAllEmittersOnTrack(childTrack as SignalTrack))
			{
				if (!(item.asset == null) && m_signalReceiver.GetReaction(item.asset) == null)
				{
					if (item.asset.name == "signal_event")
					{
						m_signalReceiver.AddReaction(item.asset, m_unityEventPause);
					}
					else if (item.asset.name == "sig_FishSignal")
					{
						m_signalReceiver.AddReaction(item.asset, m_unityEventCharge);
					}
					else if (item.asset.name == "signal_change")
					{
						m_signalReceiver.AddReaction(item.asset, m_unityEventReward);
					}
					else if (item.asset.name == "signal_hide")
					{
						m_signalReceiver.AddReaction(item.asset, m_unityEventHide);
					}
				}
			}
		}
	}

	private List<SignalEmitter> GetAllEmittersOnTrack(SignalTrack track)
	{
		List<SignalEmitter> list = new List<SignalEmitter>();
		foreach (IMarker marker in track.GetMarkers())
		{
			if (marker is SignalEmitter item)
			{
				list.Add(item);
			}
		}
		list.Sort((SignalEmitter a, SignalEmitter b) => a.time.CompareTo(b.time));
		return list;
	}

	private string GetMissionTitle(int index)
	{
		return string.Empty;
	}

	private void ShowOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageMultiSettlement;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}

	private void ReturnAnim()
	{
		PlayAnimFromTime(7f);
	}

	private void ReturnWorld()
	{
		if (m_TestParams != null)
		{
			UIManager.Close(name);
			return;
		}
		bool isRealyDestory = AzurWorld.MultipleDungeonMgr.QuitDungeon(isImmediately: true);
		m_IsRealyDestory = isRealyDestory;
	}

	private void OnClickBattleStat()
	{
		UIManager.Open("PageMultiBattleStat");
	}

	private void _OnClickQuitTeam()
	{
		StoreManager.GetStore<MultiTeamStore>()?.LeaveTeam((int)AzurWorld.playerMgr.myPlayerId, 0);
		StoreManager.GetStore<TeamMatchStore>()?.Beh?.BattleData?.ClearBattleData();
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store != null)
		{
			store.req_MultipleTeamSettlementOption(bStay: false);
			if (store.Beh.IsCreateSTeamed())
			{
				store.Beh.Exit();
			}
			_QuitMultipleDungeon(clearBattleTeamData: true);
		}
	}

	private void _QuitMultipleDungeon(bool clearBattleTeamData = false)
	{
		int obj = AzurWorld.DungeonEntrustManager.store?.GetCurChallengeId() ?? 0;
		m_Params.OnQuitButtonClicked?.Invoke(obj);
		AzurWorld.MultipleDungeonMgr.QuitDungeon(isImmediately: true, clearBattleTeamData);
		AzurWorld.DungeonEntrustManager.store.ClearCurChallenge();
	}

	private void _OnClickStayInTeam()
	{
		if (AzurWorld.DungeonEntrustManager.IsCurrentChallengeEquipmentDungeon() && !AzurWorld.AccessoryMgr.CheckInventorySpaceAndShowTip(_OnInventoryFullConfirm))
		{
			return;
		}
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store == null || !store.Beh.IsCreateSTeamed())
		{
			store?.req_MultipleTeamSettlementOption(bStay: false);
			_QuitMultipleDungeon();
			return;
		}
		store.req_MultipleTeamSettlementOption(bStay: true);
		int curChallengeId = AzurWorld.DungeonEntrustManager.store.GetCurChallengeId();
		EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
		_QuitMultipleDungeon();
		switch (curChallengeType)
		{
		case EDungeonEntrustChallengeType.MultiMaterial:
			AzurWorld.MultiTeamMgr.TryOpenPageMultipleTeam(curChallengeId);
			break;
		case EDungeonEntrustChallengeType.MultiWeeklyBoss:
			AzurWorld.MultiTeamMgr.TryOpenPageMultipleWeekly(curChallengeId);
			break;
		case EDungeonEntrustChallengeType.MultiCrisiscrusade:
			AzurWorld.MultiTeamMgr.TryOpenPageMultipleCrisiscrusade(curChallengeId);
			break;
		case EDungeonEntrustChallengeType.SingleWeeklyBoss:
			break;
		}
	}

	private void _OnInventoryFullConfirm()
	{
		DungeonEntrustStore store = AzurWorld.DungeonEntrustManager.store;
		AzurWorld.MultiTeamMgr.ReturnToDungeonAndOpenAccessoryBag(store.GetCurChallengeId(), store.GetCurChallengeType());
		_OnClickQuitTeam();
	}

	private void OnClickReportPlayer()
	{
		ReportStore.GetStore().TryOpenMultiBattleReportBox(m_MultiTeamStore.m_TeamEndData);
	}

	private void RefreshReportPlayerVisible()
	{
		m_ReportPlayer?.gameObject.SetActive(ReportStore.GetStore().IsMultiBattleReportEnabled(m_MultiTeamStore.m_TeamEndData));
	}

	private void OnConditionListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonCondition cellEntrustDungeonCondition = m_DungeonConditionTable.Spawn(go, index);
		if (index >= 0)
		{
			int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
			LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", dungeonID);
			string value = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID).challengeDes.SafeGetDataSlient(index).value;
			cellEntrustDungeonCondition.Refresh(value, (m_star & (1 << index)) != 0, index);
		}
	}

	private void OnChestRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonReward cellEntrustDungeonReward = m_ChestRewardTable.Spawn(go, index);
		if (index >= 0 && index < m_Params.chestRewards.Count + m_Params.extraRewards.Count)
		{
			bool flag = index >= m_Params.chestRewards.Count;
			CommonItem commonItem = (flag ? m_Params.extraRewards.get_Item(index - m_Params.chestRewards.Count) : m_Params.chestRewards.get_Item(index));
			cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, 0u, playFx: true, null, notShowAccess: false, commonItem.guid);
			cellEntrustDungeonReward.activeExtra = flag;
			_chesRewards.set_Item(index, cellEntrustDungeonReward);
		}
	}

	private void OnEntrustRewardListAddCell(GameObject go, int index, bool isAnim)
	{
		CellEntrustDungeonReward cellEntrustDungeonReward = m_EntrustRewardTable.Spawn(go, index);
		foreach (EntrustRewardData entrustReward in m_Params.entrustRewards)
		{
			if (index < 0)
			{
				break;
			}
			if (index >= entrustReward.items.Count)
			{
				index -= entrustReward.items.Count;
				continue;
			}
			CommonItem commonItem = entrustReward.items.get_Item(index);
			cellEntrustDungeonReward.Refresh(commonItem.itemId, commonItem.itemType, commonItem.itemNum, entrustReward.star, playFx: true, null, notShowAccess: false, commonItem.guid);
			break;
		}
	}

	private void LikeBtnClick(bool isLiked, ulong playerId)
	{
		for (int i = 0; i < m_msgList.Length; i++)
		{
			m_msgList[i] = 0u;
		}
		for (int j = 0; j < m_likeList.Length; j++)
		{
			m_likeList[j] = 0;
		}
		LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
		if (m_MultiTeamStore.TryGetTeamDatByPlayerId((int)playerId, out var data))
		{
			if (m_likeList.Length > data.TeamPos)
			{
				m_likeList[data.TeamPos] = (int)playerId;
			}
			for (int k = 0; k < m_likeList.Length; k++)
			{
				m_msgList[k] = ((!isLiked) ? ((uint)m_likeList[k]) : 0u);
			}
			m_MultiTeamStore.ReqTeamLike(m_msgList);
		}
	}

	private void RefreshLike(EMultiTeamEvents id, VarList varList)
	{
		ulong playerId = m_ModuleMultiRankMvp.GetPlayerId();
		bool isLiked = m_MultiTeamStore.TryGetIsLike((int)playerId);
		m_ModuleMultiRankMvp.SetIsLiked(isLiked);
		for (int i = 0; i < m_ModuleMultiRanks.Count; i++)
		{
			playerId = m_ModuleMultiRanks.get_Item(i).GetPlayerId();
			if (playerId != 0L)
			{
				isLiked = m_MultiTeamStore.TryGetIsLike((int)playerId);
				m_ModuleMultiRanks.get_Item(i).SetIsLiked(isLiked);
			}
		}
	}

	private void InitUI()
	{
		m_GoShow = bind.GetComponent<RectTransform>("show")?.gameObject;
		m_GoBottom = bind.GetComponent<RectTransform>("bottom")?.gameObject;
		m_TxtHeroName = bind.GetComponent<LTextMeshProUGUI>("txt_heroname");
		m_TxtPlayerName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_ImgScore = bind.GetComponent<LImage>("img_rank");
		m_TxtFinishTime = bind.GetComponent<LTextMeshProUGUI>("txt_time");
		m_TxtScore = bind.GetComponent<LText>("txt_pt");
		m_TxtBgScore = bind.GetComponent<LText>("txt_pt_bg");
		m_Slider = bind.GetComponent<LImage>("fill");
		m_StarRewardList = bind.GetComponent<LList>("StarContent");
		m_CommonRewardList = bind.GetComponent<LList>("CommonContent");
		m_rankStarList = bind.GetComponent<LList>("RankStarList");
		m_missionList = bind.GetComponent<LList>("mission_list");
		m_BtnReturn = bind.GetComponent<LButton>("btn_quit");
		m_BtnTry = bind.GetComponent<LButton>("btn_restart");
		m_ReportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_GoStarContent = bind.GetComponent<RectTransform>("entrustReward")?.gameObject;
		m_GoCommonContent = bind.GetComponent<RectTransform>("chestReward")?.gameObject;
		m_GoSettlementBg = bind.GetComponent<RectTransform>("bg")?.gameObject;
		m_Director = bind.GetComponent<PlayableDirector>("playableDirector");
		m_signalReceiver = bind.GetComponent<SignalReceiver>("signalReceiver");
		m_GoBlockClick = bind.GetComponent<RectTransform>("go_blockClick")?.gameObject;
		m_BtnClickEmpty = bind.GetComponent<LButton>("btn_clickArea");
		m_GoStarList = bind.GetComponent<RectTransform>("go_starList")?.gameObject;
		m_GoRankList = bind.GetComponent<RectTransform>("gp_rankList")?.gameObject;
		m_GORewardGamepadKeyLoc = bind.GetComponent<RectTransform>("rewardGamepadKeyLoc")?.gameObject;
		if (m_BtnClickEmpty == null)
		{
			LogError("m_BtnClickEmpty");
		}
		if (m_GoBlockClick == null)
		{
			LogError("m_GoBlockClick");
		}
		if (m_Director == null)
		{
			LogError("m_Director");
		}
		if (m_signalReceiver == null)
		{
			LogError("m_signalReceiver");
		}
		if (m_GoSettlementBg == null)
		{
			LogError("bg");
		}
		if (m_GoStarContent == null)
		{
			LogError("mission_list");
		}
		if (m_GoCommonContent == null)
		{
			LogError("chestReward");
		}
		if (m_missionList == null)
		{
			LogError("mission_list");
		}
		if (m_rankStarList == null)
		{
			LogError("m_rankStarList");
		}
		if (m_StarRewardList == null)
		{
			LogError("StarContent");
		}
		if (m_CommonRewardList == null)
		{
			LogError("CommonContent");
		}
		if (m_BtnReturn == null)
		{
			LogError("btn_quit");
		}
		if (m_BtnTry == null)
		{
			LogError("btn_restart");
		}
		if (m_ReportPlayer == null)
		{
			LogError("reportPlayer");
		}
		if (m_ImgScore == null)
		{
			LogError("img_rank");
		}
		if (m_TxtFinishTime == null)
		{
			LogError("txt_time");
		}
		if (m_TxtBgScore == null)
		{
			LogError("txt_pt_bg");
		}
		if (m_TxtScore == null)
		{
			LogError("txt_pt");
		}
		if (m_Slider == null)
		{
			LogError("fill");
		}
		if (m_TxtPlayerName == null)
		{
			LogError("txt_name");
		}
		if (m_TxtHeroName == null)
		{
			LogError("txt_heroname");
		}
		if (m_GoShow == null)
		{
			LogError("show");
		}
		if (m_GoBottom == null)
		{
			LogError("bottom");
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_reportPlayer = bind.GetComponent<LButton>("reportPlayer");
		m_moduleHeroShow = bind.GetComponent<RectTransform>("moduleHeroShow");
		m_bg1 = bind.GetComponent<RectTransform>("bg1");
		m_pageMultiMvp = bind.GetComponent<RectTransform>("PageMultiMvp");
		m_show = bind.GetComponent<RectTransform>("show");
		m_bottom = bind.GetComponent<RectTransform>("bottom");
		m_txtHeroname = bind.GetComponent<LTextMeshProUGUI>("txt_heroname");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_imgRank = bind.GetComponent<LImage>("img_rank");
		m_txtPt = bind.GetComponent<LText>("txt_pt");
		m_txtTime = bind.GetComponent<LTextMeshProUGUI>("txt_time");
		m_fill = bind.GetComponent<LImage>("fill");
		m_starContent = bind.GetComponent<LList>("StarContent");
		m_commonContent = bind.GetComponent<LList>("CommonContent");
		m_rankStarList = bind.GetComponent<LList>("RankStarList");
		m_btnRestart = bind.GetComponent<LButton>("btn_restart");
		m_btnQuit = bind.GetComponent<LButton>("btn_quit");
		m_btnQuitTeam = bind.GetComponent<LButton>("btn_quit_team");
		m_btnStay = bind.GetComponent<LButton>("btn_stay");
		m_missionList = bind.GetComponent<LList>("mission_list");
		m_moduleMultiRankMvp = bind.GetComponent<RectTransform>("ModuleMultiRank_mvp");
		m_moduleMultiRank01 = bind.GetComponent<RectTransform>("ModuleMultiRank_01");
		m_moduleMultiRank02 = bind.GetComponent<RectTransform>("ModuleMultiRank_02");
		m_txtPtBg = bind.GetComponent<LText>("txt_pt_bg");
		m_entrustReward = bind.GetComponent<RectTransform>("entrustReward");
		m_chestReward = bind.GetComponent<RectTransform>("chestReward");
		m_bg = bind.GetComponent<RectTransform>("bg");
		m_playableDirector = bind.GetComponent<PlayableDirector>("playableDirector");
		m_signalReceiver = bind.GetComponent<SignalReceiver>("signalReceiver");
		m_goBlockClick = bind.GetComponent<RectTransform>("go_blockClick");
		m_btnClickArea = bind.GetComponent<LButton>("btn_clickArea");
		m_goStarList = bind.GetComponent<RectTransform>("go_starList");
		m_gpRankList = bind.GetComponent<RectTransform>("gp_rankList");
		m_btnStatistics = bind.GetComponent<LButton>("btn_statistics");
		m_tmpDungeonName = bind.GetComponent<LTextMeshProUGUI>("tmp_dungeonName");
		m_alpha = new CanvasGroupBinderWrapFloat("alpha", bind);
	}

	private void ClearUI()
	{
		m_GoShow = null;
		m_GoBottom = null;
		m_TxtHeroName = null;
		m_TxtPlayerName = null;
		m_ImgScore = null;
		m_TxtFinishTime = null;
		m_TxtScore = null;
		m_TxtBgScore = null;
		m_Slider = null;
		m_StarRewardList = null;
		m_CommonRewardList = null;
		m_GoSettlementBg = null;
		m_rankStarList = null;
		m_BtnReturn = null;
		m_BtnTry = null;
		m_ReportPlayer = null;
		m_Director = null;
		m_signalReceiver = null;
		m_GoBlockClick = null;
		m_BtnClickEmpty = null;
		m_tmpDungeonName = null;
	}

	private void InitModule()
	{
		m_ModuleMultiRankMvp = UIEntityRegistry.CreateAndAddEntity<ModuleMultiRank, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiRank_mvp")?.gameObject, this);
		m_ModuleMultiRank_01 = UIEntityRegistry.CreateAndAddEntity<ModuleMultiRank, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiRank_01")?.gameObject, this);
		m_ModuleMultiRank_02 = UIEntityRegistry.CreateAndAddEntity<ModuleMultiRank, GameObject>(bind.GetComponent<RectTransform>("ModuleMultiRank_02")?.gameObject, this);
		if (m_ModuleMultiRankMvp == null)
		{
			LogError("ModuleMultiRank_mvp");
		}
		if (m_ModuleMultiRank_01 == null)
		{
			LogError("ModuleMultiRank_01");
		}
		if (m_ModuleMultiRank_02 == null)
		{
			LogError("ModuleMultiRank_02");
		}
		m_ModuleMultiRanks.Clear();
		m_ModuleMultiRanks.Add(m_ModuleMultiRank_01);
		m_ModuleMultiRanks.Add(m_ModuleMultiRank_02);
	}

	private void ClearModule()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleMultiRankMvp);
		m_ModuleMultiRankMvp?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleMultiRank_01);
		m_ModuleMultiRank_01?.Destroy();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_ModuleMultiRank_02);
		m_ModuleMultiRank_02?.Destroy();
		m_ModuleMultiRanks.Clear();
	}

	private void LogError(string message)
	{
		MJLog.LogError("MultiSettlementNewPage: {0} 绑定失败", message);
	}

	private void SetPreShowVisible(bool isPreShow)
	{
	}

	private void SetShowVisible(bool isShow)
	{
		m_GoShow?.SetActive(isShow);
		m_GoSettlementBg?.SetActive(isShow);
	}

	private void SetBottomVisible(bool isBottom)
	{
		m_GoBottom?.SetActive(isBottom);
	}
}
