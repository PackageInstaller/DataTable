using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PausableClock;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

[CSPage("PageKiboArenaInitPick")]
public class PageKiboArenaInitPick : Page, IUpdateSystem, IEscSystem, IUISystem
{
	protected const string PET_LIST = "petList";

	protected const string ON_CLICK_CONFIRM = "onClickConfirm";

	protected const string ACTIVE = "active";

	protected const string ACTIVE_LIST = "activeList";

	protected const string TXT_COUNT_DOWN = "txtCountDown";

	protected const string TXT_TITLE = "txtTitle";

	protected const string SELF_CARD = "selfCard";

	protected const string TXT_STATE_SELF = "txt_stateSelf";

	protected const string TXT_STATE_ENEMY = "txt_stateEnemy";

	protected const string ENEMY_CARD = "enemyCard";

	protected const string ACTIVE_CONFIRM = "activeConfirm";

	protected const string IMG_CARD_BACK = "imgCardBack";

	protected const string ACTIVE_CARD_BACK = "activeCardBack";

	protected const string ACTIVE_WAIT_READY = "activeWaitReady";

	protected const string IMG_COUNT_DOWN1 = "img_CountDown1";

	protected const string IMG_COUNT_DOWN2 = "img_CountDown2";

	protected const string GO_COUNT_DOWN1 = "goCountDown1";

	protected const string GO_COUNT_DOWN2 = "goCountDown2";

	protected LListBinderModuleWrap<CellKiboArenaInitPickCard> m_petList;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected GameObjectBinderWrapBool m_active;

	protected GameObjectBinderWrapBool m_activeList;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCountDown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected UIBindingBinderWrap<CellKiboArenaInitPickCard> m_selfCard;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStateSelf;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStateEnemy;

	protected UIBindingBinderWrap<CellKiboArenaInitPickCard> m_enemyCard;

	protected GameObjectBinderWrapBool m_activeConfirm;

	protected LImageBinderWrap<string> m_imgCardBack;

	protected GameObjectBinderWrapBool m_activeCardBack;

	protected GameObjectBinderWrapBool m_activeWaitReady;

	protected LImageBinderWrap<string> m_imgCountDown1;

	protected LImageBinderWrap<string> m_imgCountDown2;

	protected GameObjectBinderWrapBool m_goCountDown1;

	protected GameObjectBinderWrapBool m_goCountDown2;

	protected const string MODULE_PLAYER_MATCH_INFO = "modulePlayerMatchInfo";

	protected const string MODULE_ENEMY_MATCH_INFO = "moduleEnemyMatchInfo";

	protected const string CARD_BACK_RECT = "cardBackRect";

	protected const string ENEMY_CARD_RECT = "enemyCardRect";

	protected const string PAGE_ANIMATION = "pageAnimation";

	protected const string FX_CARDLIST_ANIMATION = "fxCardlistAnimation";

	protected const string GO_PLAYERCARD_ANIMATION = "goPlayerCardAnimation";

	protected const string FX_TIME_ANIMATION = "fxTimeAnimation";

	protected const string FX_TEXT_ANIMATION = "fxTextAnimation";

	protected const string FX_CARDLIST = "FX_cardlist";

	protected const string FX_TIME = "FX_time";

	protected const string FX_TEXT = "FX_text";

	protected const string SELF_CARD_ANIMATION = "selfCardAnimation";

	protected const string ENEMY_CARD_ANIMATION = "enemyCardAnimation";

	protected const string FX_TIME_COUNTDOWN_ANIMATION = "fxTimeCountdownAnimation";

	protected RectTransform m_modulePlayerMatchInfo;

	protected RectTransform m_moduleEnemyMatchInfo;

	protected RectTransform m_cardBackRect;

	protected RectTransform m_enemyCardRect;

	protected Animation m_pageAnimation;

	protected Animation m_fxCardlistAnimation;

	protected Animation m_goPlayerCardAnimation;

	protected Animation m_fxTimeAnimation;

	protected Animation m_fxTextAnimation;

	protected RectTransform m_fxCardlist;

	protected RectTransform m_fxTime;

	protected RectTransform m_fxText;

	protected Animation m_selfCardAnimation;

	protected Animation m_enemyCardAnimation;

	protected Animation m_fxTimeCountdownAnimation;

	private List<KiboDuelFormationPetInfo> formationList;

	private ulong selectGuid;

	private TimerComponent m_timer;

	private bool isServerPaused;

	private bool isSelfConfirmCached;

	private bool isCountdownFxPlaying;

	private bool isTimeOutAnimationPlayed;

	private bool isExitAnimationPlaying;

	private bool isEnemyShowAnimationPlayed;

	private bool isEnterAnimationPlayed;

	private bool isCountdownZeroShown;

	private float countdownFxStartTime;

	private const float CountdownFxStartSecond = 5f;

	private ModuleKiboArenaInfo playerInfo;

	private ModuleKiboArenaInfo enemyInfo;

	private float simulatorTime = 20f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePlayerMatchInfo = bind.GetComponent<RectTransform>("modulePlayerMatchInfo");
		m_moduleEnemyMatchInfo = bind.GetComponent<RectTransform>("moduleEnemyMatchInfo");
		m_cardBackRect = bind.GetComponent<RectTransform>("cardBackRect");
		m_enemyCardRect = bind.GetComponent<RectTransform>("enemyCardRect");
		m_pageAnimation = bind.GetComponent<Animation>("pageAnimation");
		m_fxCardlistAnimation = bind.GetComponent<Animation>("fxCardlistAnimation");
		m_goPlayerCardAnimation = bind.GetComponent<Animation>("goPlayerCardAnimation");
		m_fxTimeAnimation = bind.GetComponent<Animation>("fxTimeAnimation");
		m_fxTextAnimation = bind.GetComponent<Animation>("fxTextAnimation");
		m_fxCardlist = bind.GetComponent<RectTransform>("FX_cardlist");
		m_fxTime = bind.GetComponent<RectTransform>("FX_time");
		m_fxText = bind.GetComponent<RectTransform>("FX_text");
		m_selfCardAnimation = bind.GetComponent<Animation>("selfCardAnimation");
		m_enemyCardAnimation = bind.GetComponent<Animation>("enemyCardAnimation");
		m_fxTimeCountdownAnimation = bind.GetComponent<Animation>("fxTimeCountdownAnimation");
		m_petList = new LListBinderModuleWrap<CellKiboArenaInitPickCard>("petList", bind, this);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClickConfirm", bind);
		m_active = new GameObjectBinderWrapBool("active", bind);
		m_activeList = new GameObjectBinderWrapBool("activeList", bind);
		m_txtCountDown = new LTextMeshProUGUIBinderWrap<string>("txtCountDown", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_selfCard = new UIBindingBinderWrap<CellKiboArenaInitPickCard>("selfCard", bind, this);
		m_txtStateSelf = new LTextMeshProUGUIBinderWrap<string>("txt_stateSelf", bind);
		m_txtStateEnemy = new LTextMeshProUGUIBinderWrap<string>("txt_stateEnemy", bind);
		m_enemyCard = new UIBindingBinderWrap<CellKiboArenaInitPickCard>("enemyCard", bind, this);
		m_activeConfirm = new GameObjectBinderWrapBool("activeConfirm", bind);
		m_imgCardBack = new LImageBinderWrap<string>("imgCardBack", bind);
		m_activeCardBack = new GameObjectBinderWrapBool("activeCardBack", bind);
		m_activeWaitReady = new GameObjectBinderWrapBool("activeWaitReady", bind);
		m_imgCountDown1 = new LImageBinderWrap<string>("img_CountDown1", bind);
		m_imgCountDown2 = new LImageBinderWrap<string>("img_CountDown2", bind);
		m_goCountDown1 = new GameObjectBinderWrapBool("goCountDown1", bind);
		m_goCountDown2 = new GameObjectBinderWrapBool("goCountDown2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petList.Dispose();
		m_selfCard.Dispose();
		m_enemyCard.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_petList.SetOnAddAction((GameObject go, int index, bool b, CellKiboArenaInitPickCard item) =>
		{
			item.SetData(formationList.get_Item(index), index + 1, OnCardClick);
		});
		m_onClickConfirm.Add = OnClickConfirm;
		playerInfo = AddModuleMulti<ModuleKiboArenaInfo, GameObject>(this, m_modulePlayerMatchInfo.gameObject);
		enemyInfo = AddModuleMulti<ModuleKiboArenaInfo, GameObject>(this, m_moduleEnemyMatchInfo.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (inputActionBinding != null)
		{
			inputActionBinding.m_IsDisableByOtherPageOpen = false;
		}
		if (navigationBinding != null)
		{
			navigationBinding.m_IsDisableByOtherPageOpen = false;
		}
		SetActive(m_enemyCardRect, active: false);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnFinishInitPick);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.OnInitCardPick, OnInitCardPick);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.OnInitPickPlayerConfirm, OnPlayerConfirm);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.OnPlayInitSummonStory, OnPlayInitSummonStory);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.StoryStatusChanged, OnStoryStateChanged);
		AzurWorld.WorldElapseMgr.RegisterEvent(WorldElapseEvent.ServerPause, OnServerPause);
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
		m_txtStateSelf.Value = string.Empty;
		m_txtStateEnemy.Value = string.Empty;
		m_activeWaitReady.Value = false;
		isServerPaused = false;
		isSelfConfirmCached = false;
		isCountdownFxPlaying = false;
		isTimeOutAnimationPlayed = false;
		isExitAnimationPlaying = false;
		isEnemyShowAnimationPlayed = false;
		isCountdownZeroShown = false;
		countdownFxStartTime = 0f;
		selectGuid = 0uL;
		SetActive(m_fxCardlist, active: true);
		SetActive(m_fxTime, active: true);
		SetActive(m_fxText, active: false);
		m_activeList.Value = true;
		PlayEnterAnimation();
		if (AzurWorld.KiboArenaSystemMgr.GetCurrentState() == EKiboArenaSystemUIState.InitPick)
		{
			InitPetList();
			InitCountDown();
			OnPlayerConfirm(EKiboArenaSystemEvent.OnInitPickPlayerConfirm, null);
			SetEnemyCardBack();
			if (StoreManager.GetStore<KiboArenaStore>().firstPickInfo.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out var value))
			{
				OnSelectSucc(value);
			}
			else if (selectGuid == 0L && formationList.Count > 0)
			{
				OnSelectSucc(formationList.get_Item(0).guid);
			}
		}
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusStinger && AzurWorld.KiboDuelArenaMgr.GetRuntimeData().storyStageType == KiboDuelArenaStingerStage.KiboDuelArenaStingerStageFirst)
		{
			OnEnterPerform();
		}
		InitPlayerInfo();
	}

	public override void OnClose()
	{
		base.OnClose();
		isEnterAnimationPlayed = false;
		m_timer?.ClearTimer();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnFinishInitPick);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.OnInitCardPick, OnInitCardPick);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.OnInitPickPlayerConfirm, OnPlayerConfirm);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.OnPlayInitSummonStory, OnPlayInitSummonStory);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.StoryStatusChanged, OnStoryStateChanged);
		AzurWorld.WorldElapseMgr.UnregisterEvent(WorldElapseEvent.ServerPause, OnServerPause);
		EventAdapter<EFriendStoreEvent>.instance.UnregisterEvent(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
	}

	private void InitPetList()
	{
		formationList = AzurWorld.KiboArenaSystemMgr.GetCardList();
		m_petList.Count = formationList.Count;
		if (selectGuid == 0L && formationList.Count > 0)
		{
			OnCardClick(formationList.get_Item(0).guid);
			selectGuid = formationList.get_Item(0).guid;
		}
		StoreManager.GetStore<KiboArenaStore>().firstPickInfo.TryGetValue((int)AzurWorld.playerMgr.myPlayerId, out var value);
		if (value != 0L)
		{
			OnSelectSucc(value);
		}
		else if (selectGuid != 0L)
		{
			OnSelectSucc(selectGuid);
		}
	}

	private void OnCardClick(ulong guid)
	{
		if (isSelfConfirmCached || guid == selectGuid)
		{
			return;
		}
		bool playChangeAnimation = selectGuid != 0;
		if (Macro.IsKiboRingSimulator)
		{
			OnSelectSucc(guid, playChangeAnimation);
			AzurWorld.KiboArenaSystemMgr.SelectInitPet(guid);
			return;
		}
		CSKiboDuelArenaSetFirstReq data = new CSKiboDuelArenaSetFirstReq
		{
			petGuid = guid
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelArenaSetFirstReq, data, (int code, object d) =>
		{
			if (code == 0)
			{
				OnSelectSucc(guid, playChangeAnimation);
			}
		});
	}

	private void OnSelectSucc(ulong guid, bool playChangeAnimation = false)
	{
		selectGuid = guid;
		KiboDuelFormationPetInfo petInfo = formationList.Find((KiboDuelFormationPetInfo x) => x.guid == guid);
		if (playChangeAnimation)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_10_Starter_Select");
			PlayAnimation(m_selfCardAnimation, "anim_petduel_pick_playercard_Schange", "selfCardChange");
		}
		foreach (KeyValuePair<GameObject, CellKiboArenaInitPickCard> cell in m_petList.ModuleTable.GetCells())
		{
			cell.Value.RefreshSelect(selectGuid);
		}
		m_selfCard.Value.SetData(petInfo, 0, null);
	}

	private void OnClickConfirm()
	{
		if (Macro.IsKiboRingSimulator)
		{
			AzurWorld.KiboArenaSystemMgr.FinishInitPick();
			return;
		}
		CSKiboDuelArenaFirstConfirmReq data = new CSKiboDuelArenaFirstConfirmReq();
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelArenaFirstConfirmReq, data);
	}

	private void OnInitCardPick(EKiboArenaSystemEvent e, VarList v)
	{
		int num = v.GetInt(0);
		ulong num2 = v.GetUlong(1);
		if (num != AzurWorld.playerMgr.myPlayerId && num2 == 0L)
		{
			SetEnemyCardBack();
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_10_Starter_Select");
			PlayAnimation(m_enemyCardAnimation, "anim_petduel_pick_playercard_Schange", "enemyCardChange");
		}
	}

	public void SetEnemyCardBack()
	{
		int enemyCatchItem = StoreManager.GetStore<KiboArenaStore>().enemyCatchItem;
		if (enemyCatchItem != 0)
		{
			TDPetCatchitem data = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(enemyCatchItem);
			m_imgCardBack.Value = data.cardBgImg[0];
		}
	}

	private void OnFinishInitPick(EKiboArenaSystemEvent e, VarList v)
	{
		StopInitPickCountdown();
		if (Macro.IsKiboRingSimulator)
		{
			UIManager.Close("pageKiboDuelPVPLoading");
			UIManager.Close<PageKiboArenaInitPick>();
			AzurWorld.KiboArenaSystemMgr.DispatchMainUIShow();
		}
		else
		{
			PlayExitAnimation();
		}
	}

	private void OnPlayInitSummonStory(EKiboArenaSystemEvent e, VarList v)
	{
		CloseInitPickAndLoadingPages();
	}

	public void InitCountDown()
	{
		if (!Macro.IsKiboRingSimulator)
		{
			m_timer.AddTimer("countDown", OnCountDownUpdate, 0.1f);
		}
	}

	private void OnCountDownUpdate(float f)
	{
		if (isServerPaused)
		{
			return;
		}
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFirst)
		{
			PausableClockManager pausableClockMgr = AzurWorld.PausableClockMgr;
			if (pausableClockMgr != null)
			{
				ulong statusEndtime = AzurWorld.KiboDuelArenaMgr.statusEndtime;
				double num = (double)pausableClockMgr.dungeonNowMS / 1000.0;
				double num2 = Math.Max(0.0, (double)statusEndtime - num);
				ulong num3 = (ulong)Math.Ceiling(num2);
				if (num3 > 99)
				{
					num3 = 99uL;
				}
				RefreshCountdown(num3, num2);
				if (num3 == 0L)
				{
					StartCountdownZeroEndTimer();
				}
			}
		}
		else
		{
			RefreshCountdown(0uL, 0.0);
			StartCountdownZeroEndTimer();
		}
	}

	private void RefreshCountdown(ulong second, double remainTime)
	{
		string format = "UI/Page/PetDuel/tex_petduel_word_number_{0}.png";
		if (remainTime <= 5.0 && !isCountdownFxPlaying)
		{
			PlayCountdownFx(remainTime);
		}
		if (second >= 10)
		{
			m_goCountDown1.Value = true;
			m_goCountDown2.Value = true;
			m_imgCountDown1.Value = StringTool.Format(format, second / 10);
			m_imgCountDown2.Value = StringTool.Format(format, second % 10);
		}
		else
		{
			m_goCountDown1.Value = false;
			m_goCountDown2.Value = true;
			m_imgCountDown2.Value = StringTool.Format(format, second);
		}
		m_txtCountDown.Value = second.ToString();
	}

	private void StartCountdownZeroEndTimer()
	{
		if (!isCountdownZeroShown)
		{
			isCountdownZeroShown = true;
			RemoveTimerIfExists("countDown");
			RemoveTimerIfExists("countDownZeroEnd");
			m_timer.AddTimerOnce("countDownZeroEnd", (float _) =>
			{
				StopCountdownFx();
			}, GetCountdownZeroEndDelay());
		}
	}

	private void PlayCountdownFx(double remainTime)
	{
		isCountdownFxPlaying = true;
		RemoveTimerIfExists("timeCountdownFx");
		float num = 5f - (float)remainTime;
		countdownFxStartTime = Time.realtimeSinceStartup - num;
		m_fxTimeCountdownAnimation.Stop();
		m_fxTimeCountdownAnimation.Rewind("anim_petduel_pick_time_countdown");
		m_fxTimeCountdownAnimation.Play("anim_petduel_pick_time_countdown");
		m_fxTimeCountdownAnimation.get_Item("anim_petduel_pick_time_countdown").time = num;
		m_fxTimeCountdownAnimation.Sample();
	}

	private float GetCountdownZeroEndDelay()
	{
		if (!isCountdownFxPlaying)
		{
			return 0f;
		}
		if (m_fxTimeCountdownAnimation == null)
		{
			return 0f;
		}
		AnimationClip clip = m_fxTimeCountdownAnimation.GetClip("anim_petduel_pick_time_countdown");
		if (clip == null)
		{
			return 0f;
		}
		return Mathf.Max(0f, clip.length - (Time.realtimeSinceStartup - countdownFxStartTime));
	}

	private void OnPlayerConfirm(EKiboArenaSystemEvent e, VarList v)
	{
		if (!Macro.IsKiboRingSimulator)
		{
			bool flag = StoreManager.GetStore<KiboArenaStore>().CheckPlayerConfirm(isSelf: true);
			bool flag2 = StoreManager.GetStore<KiboArenaStore>().CheckPlayerConfirm(isSelf: false);
			if (flag && !isSelfConfirmCached)
			{
				PlaySelfConfirmAnimation();
			}
			isSelfConfirmCached = flag;
			if (!flag && !flag2)
			{
				m_txtTitle.Value = TDWordsTable.GetValue("ui_kiboDuel_46");
			}
			else if (flag && !flag2)
			{
				m_txtTitle.Value = TDWordsTable.GetValue("ui_kiboDuel_47");
			}
			else if (!flag2)
			{
			}
			m_activeConfirm.Value = !flag;
			if (!flag)
			{
				m_activeList.Value = true;
			}
			m_activeWaitReady.Value = flag;
			m_txtStateSelf.Value = (flag ? TDWordsTable.GetValue("ui_kiboDuel_48") : string.Empty);
			m_txtStateEnemy.Value = (flag2 ? TDWordsTable.GetValue("ui_kiboDuel_48") : string.Empty);
		}
	}

	private void OnStoryStateChanged(EKiboDuelArenaEvent e, VarList v)
	{
		if (v.GetInt(0) == 2)
		{
			OnEnterPerform();
		}
	}

	public void OnEnterPerform()
	{
		SetActive(m_enemyCardRect, active: true);
		Dictionary<int, ulong> firstPickInfo = StoreManager.GetStore<KiboArenaStore>().firstPickInfo;
		int enemyId = StoreManager.GetStore<KiboArenaStore>().enemyId;
		firstPickInfo.TryGetValue(enemyId, out var value);
		if (value != 0L)
		{
			PetData arenaPet = StoreManager.GetStore<KiBoDuelStore>().GetArenaPet(value);
			if (arenaPet != null)
			{
				KiboDuelFormationPetInfo petInfo = new KiboDuelFormationPetInfo
				{
					guid = value,
					id = (ulong)arenaPet.configId,
					petConfigId = arenaPet.configId
				};
				m_enemyCard.Value.SetData(petInfo, 0, null);
			}
		}
		if (!isSelfConfirmCached)
		{
			PlaySelfConfirmAnimation();
			isSelfConfirmCached = true;
		}
		m_txtStateSelf.Value = string.Empty;
		m_txtStateEnemy.Value = string.Empty;
		m_txtTitle.Value = string.Empty;
		m_activeConfirm.Value = false;
		PlayEnemyShowAnimation(PlayExitAnimation);
		PlayTimeOutAnimation();
	}

	public void OnServerPause(WorldElapseEvent e, VarList v)
	{
		if (isServerPaused = v.GetBool(0))
		{
			StopCountdownFx();
		}
	}

	protected void InitPlayerInfo()
	{
		playerInfo.initModule_playerSelf(AzurWorld.KiboArenaSystemMgr.GetIsPvpMode());
		if (!AzurWorld.KiboArenaSystemMgr.GetIsPvpMode())
		{
			int curChallengeLevelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
			enemyInfo.initModule_npcEnmey(curChallengeLevelId);
		}
		else
		{
			enemyInfo.initModule_pvpEnemy(StoreManager.GetStore<KiboArenaStore>().GetEnemyName());
		}
	}

	private void OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		if (AzurWorld.KiboArenaSystemMgr.GetIsPvpMode())
		{
			ulong pvpEnemyPlayerId = StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyPlayerId();
			enemyInfo.initModule_pvpEnemy(StoreManager.GetStore<FriendStore>().GetPlayerBaseInfo((int)pvpEnemyPlayerId).playerName);
		}
	}

	public void OnUpdate(float time)
	{
		if (!Macro.IsKiboRingSimulator)
		{
			return;
		}
		if (BattleManager.kiBoFieldEntity == null || !BattleManager.kiBoFieldEntity.IsValid())
		{
			m_active.Value = false;
			return;
		}
		m_active.Value = true;
		m_timer?.AddTimer("simulatorCountDown", (float f) =>
		{
			simulatorTime -= f;
			m_txtCountDown.Value = Math.Ceiling(simulatorTime).ToString();
			if (simulatorTime < 0f)
			{
				RemoveTimerIfExists("simulatorCountDown");
				AzurWorld.KiboArenaSystemMgr.FinishInitPick();
			}
		}, 0.1f);
	}

	public void OnEsc()
	{
	}

	private void PlayEnterAnimation()
	{
		if (!isEnterAnimationPlayed)
		{
			isEnterAnimationPlayed = true;
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_09_Starter_In");
			PlayAnimation(m_pageAnimation, "anim_petduel_pick_in", "pickInEnd");
			PlayAnimation(m_fxCardlistAnimation, "anim_petduel_pick_cardlist_in", "cardlistInEnd");
			PlayAnimation(m_goPlayerCardAnimation, "anim_petduel_pick_playercard_in", "playerCardInEnd");
			PlayAnimation(m_fxTimeAnimation, "anim_petduel_pick_time_in", "timeInEnd");
		}
	}

	private void PlaySelfConfirmAnimation()
	{
		PlayLoadingPageSelfConfirm();
		PlayAnimation(m_fxCardlistAnimation, "anim_petduel_pick_cardlist_out", "cardlistOutEnd", () =>
		{
			m_activeList.Value = false;
			SetActive(m_fxCardlist, active: false);
		});
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_11_Starter_Confirm");
		PlayAnimation(m_selfCardAnimation, "anim_petduel_pick_playercard_Sconfirm", "selfCardConfirm");
		SetActive(m_fxText, active: true);
		PlayAnimation(m_fxTextAnimation, "anim_petduel_pick_text_in", "cardtextInEnd");
	}

	private void PlayEnemyShowAnimation(Action onComplete = null)
	{
		if (isEnemyShowAnimationPlayed)
		{
			onComplete?.Invoke();
			return;
		}
		isEnemyShowAnimationPlayed = true;
		PlayLoadingPageEnemyConfirm();
		SetActive(m_fxText, active: true);
		PlayAnimation(m_fxTextAnimation, "anim_petduel_pick_text_out", "cardtextOutEnd", () =>
		{
			SetActive(m_fxText, active: false);
		});
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_11_Starter_Confirm");
		PlayAnimation(m_enemyCardAnimation, "anim_petduel_pick_playercard_Econfirm", "enemyCardConfirm", onComplete);
	}

	private void PlayExitAnimation()
	{
		if (isExitAnimationPlaying)
		{
			return;
		}
		isExitAnimationPlaying = true;
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.EnterStoryPerform);
		m_timer.RemoveTimer("showEnd");
		m_timer.AddTimerOnce("showEnd", (float f) =>
		{
			RemoveTimerIfExists("openBattleCutin");
			m_timer.AddTimerOnce("openBattleCutin", (float _) =>
			{
				UIManager.OpenCutin(1, autoClose: true);
			}, 5f);
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_12_Starter_End");
			PlayAnimation(m_pageAnimation, "anim_petduel_pick_out", "pickOutEnd");
			PlayLoadingPageOut();
		}, 2f);
	}

	private void StopCountdownFx()
	{
		if (isCountdownFxPlaying)
		{
			isCountdownFxPlaying = false;
			RemoveTimerIfExists("timeCountdownFx");
			if (m_fxTimeCountdownAnimation != null)
			{
				m_fxTimeCountdownAnimation.Stop();
			}
		}
	}

	private void StopInitPickCountdown()
	{
		RemoveTimerIfExists("countDown");
		RemoveTimerIfExists("countDownZeroEnd");
		StopCountdownFx();
	}

	private void PlayTimeOutAnimation()
	{
		if (!isTimeOutAnimationPlayed)
		{
			isTimeOutAnimationPlayed = true;
			StopInitPickCountdown();
			PlayAnimation(m_fxTimeAnimation, "anim_petduel_pick_time_out", "timeOutEnd", () =>
			{
				SetActive(m_fxTime, active: false);
			});
		}
	}

	private void SetActive(RectTransform target, bool active)
	{
		if (target != null)
		{
			target.gameObject.SetActive(active);
		}
	}

	private void PlayLoadingPageSelfConfirm()
	{
		(UIManager.GetPage("pageKiboDuelPVPLoading") as PageKiboDuelPVPLoading)?.PlaySelfConfirmFx();
	}

	private void PlayLoadingPageEnemyConfirm()
	{
		(UIManager.GetPage("pageKiboDuelPVPLoading") as PageKiboDuelPVPLoading)?.PlayEnemyConfirmFx();
	}

	private void PlayLoadingPageOut()
	{
		(UIManager.GetPage("pageKiboDuelPVPLoading") as PageKiboDuelPVPLoading)?.PlayLoadingOut();
	}

	private void CloseInitPickAndLoadingPages()
	{
		UIManager.Close("pageKiboDuelPVPLoading");
		UIManager.Close<PageKiboArenaInitPick>();
	}

	private void RemoveTimerIfExists(string timerName)
	{
		if (m_timer != null && m_timer.FindTimer(timerName))
		{
			m_timer.RemoveTimer(timerName);
		}
	}

	private void PlayAnimation(Animation animation, string animationName, string timerName, Action onComplete = null)
	{
		RemoveTimerIfExists(timerName);
		if (animation == null)
		{
			MJLog.LogError("PageKiboArenaInitPick animation is null, animationName:{0}", animationName, ELogModule.KiboArena);
			return;
		}
		AnimationClip clip = animation.GetClip(animationName);
		if (clip == null)
		{
			MJLog.LogError("PageKiboArenaInitPick animation clip not found, animationName:{0}", animationName, ELogModule.KiboArena);
			return;
		}
		animation.Stop();
		animation.Rewind(animationName);
		animation.Play(animationName);
		animation.Sample();
		if (onComplete != null)
		{
			m_timer.AddTimerOnce(timerName, (float _) =>
			{
				onComplete();
			}, clip.length);
		}
	}
}
