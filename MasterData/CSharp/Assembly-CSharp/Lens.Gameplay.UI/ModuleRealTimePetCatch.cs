using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleRealTimePetCatch : UIModule
{
	private enum EBattletStatus
	{
		None,
		PC,
		Mobile
	}

	private const string BIND_MODULE_BONUS_HUD = "moduleRealTimePetCatchBonusHud";

	private const string BIND_PET_CATCH_HUD = "moduleRealTimePetCatchHud";

	private const string BIND_REJECT_HUD = "cellRealTimeCatchRejectHud";

	private const string BIND_LAYOUT_CARD = "Layout_card";

	private const string LAYOUT_CARD_PATH = "PetCatchRoot/CaptureCardFig/Panel_card/Layout_card";

	private static readonly float[] ZeroCatchRateInfos = new float[8];

	private ModuleRealTimePetCatchBonusHud m_bonusHudModule;

	private ModuleRealTimePetCatchHud m_aimHudModule;

	private CellRealTimeCatchRejectHud m_rejectHudModule;

	private SkillCdTimer skillCDTimer = new SkillCdTimer();

	private TextMeshProUGUI m_txtCountdown;

	private Image m_imgCooldownMask;

	private GameObject m_pressPetCatchMobileGo;

	private RectTransform m_layoutCard;

	private GameObject m_cardCellTemplateGo;

	private LScrollView m_scrollView;

	private readonly List<CellRealTimeCaptureCardInfo> m_cardCells = new List<CellRealTimeCaptureCardInfo>();

	private bool m_needRefreshCardsOnEnter;

	private GameObject m_tabPage1On;

	private GameObject m_tabPage1Off;

	private GameObject m_tabPage2On;

	private GameObject m_tabPage2Off;

	private GameObject m_goCardTabs;

	private GameObject m_pageFlipHint;

	private GameObject m_layoutTip;

	private GameObject m_btnCancel;

	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	private readonly List<int> m_cardAnimTimers = new List<int>();

	private Vector2 m_scrollStartPos;

	private Vector2 m_scrollRestPos;

	private bool m_isResettingScroll;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutCard = bind.GetComponent<RectTransform>("layoutCard");
		m_cardCellTemplateGo = bind.GetComponent<RectTransform>("cell")?.gameObject;
		m_scrollView = bind.GetComponent<LScrollView>("scrollView");
		if (m_scrollView != null)
		{
			m_scrollRestPos = m_scrollView.content.anchoredPosition;
		}
		m_txtCountdown = bind.GetComponent<TextMeshProUGUI>("txtCountdown");
		m_imgCooldownMask = bind.GetComponent<Image>("imgCooldownMask");
		m_pressPetCatchMobileGo = bind.GetComponent<RectTransform>("modulePressPetCatchMobile")?.gameObject ?? bind.GetComponent<UIBinding>("modulePressPetCatchMobile")?.gameObject;
		if (m_txtCountdown != null)
		{
			m_txtCountdown.gameObject.SetActive(value: false);
		}
		if (m_imgCooldownMask != null)
		{
			m_imgCooldownMask.gameObject.SetActive(value: false);
		}
		m_tabPage1On = bind.Get<RectTransform>("tabPage1On").gameObject;
		m_tabPage1Off = bind.Get<RectTransform>("tabPage1Off").gameObject;
		m_tabPage2On = bind.Get<RectTransform>("tabPage2On").gameObject;
		m_tabPage2Off = bind.Get<RectTransform>("tabPage2Off").gameObject;
		m_goCardTabs = bind.Get<RectTransform>("goCardTabs")?.gameObject;
		m_pageFlipHint = bind.Get<RectTransform>("pageFlipHint")?.gameObject;
		m_layoutTip = bind.GetComponent<RectTransform>("layoutTip")?.gameObject;
		m_btnCancel = bind.Get<RectTransform>("btnCancel")?.gameObject;
		if (m_btnCancel != null)
		{
			m_btnCancel.SetActive(value: false);
		}
	}

	private static void SetActionByLabel(UIBinding uiBinding, string label, UnityAction action)
	{
		if (uiBinding == null || uiBinding.labels == null)
		{
			return;
		}
		for (int i = 0; i < uiBinding.labels.Length; i++)
		{
			if (uiBinding.labels[i] == label)
			{
				uiBinding.LinkerSetAction(i, action);
				break;
			}
		}
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleRealTimeCatchSkillControlPc", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleRealTimeCatchControlPC));
		moduleCtrl.AddSubModule(2, "moduleRealTimeCatchSkillControlMobile", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleRealTimeCatchControlMobile));
	}

	private void OnRefreshSkillPanel()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		EBattletStatus index = ((!AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount()) ? (isPcPlatformForUI ? EBattletStatus.PC : EBattletStatus.Mobile) : EBattletStatus.None);
		moduleCtrl.OpenSubModulesByIndex((int)index);
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	public override void Created()
	{
		bind.SetAction("onClose", OnCloseClick);
		bind.SetAction("onCancelClick", OnCancelClick);
		UIBinding component = bind.GetComponent<UIBinding>("moduleRealTimePetCatchBonusHud");
		if (component != null)
		{
			m_bonusHudModule = AddModule<ModuleRealTimePetCatchBonusHud, GameObject>(this, component.gameObject);
		}
		UIBinding component2 = bind.GetComponent<UIBinding>("moduleRealTimePetCatchHud");
		if (component2 != null)
		{
			m_aimHudModule = AddModule<ModuleRealTimePetCatchHud, GameObject>(this, component2.gameObject);
		}
		UIBinding component3 = bind.GetComponent<UIBinding>("cellRealTimeCatchRejectHud");
		if (component3 != null)
		{
			m_rejectHudModule = AddModule<CellRealTimeCatchRejectHud, GameObject>(this, component3.gameObject);
		}
		BindTimer();
		RegisterModule();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
		OnRefreshSkillPanel();
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if (m_pressPetCatchMobileGo != null)
		{
			m_pressPetCatchMobileGo.SetActive(!isPcPlatformForUI);
		}
		if (m_layoutTip != null)
		{
			m_layoutTip.SetActive(isPcPlatformForUI || (isMobilePlatformForUI & isEnableGamePad));
		}
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PetCatch);
		skillCDTimer.StartTimer();
		skillCDTimer.RegisterTimerCallback(OnTimerTick);
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		m_needRefreshCardsOnEnter = realTimePetCatchInstance != null && !realTimePetCatchInstance.IsActive;
		if (realTimePetCatchInstance != null)
		{
			realTimePetCatchInstance.OnCatchRateInfosChanged += OnCatchRateInfosChanged;
			realTimePetCatchInstance.OnFireButtonHeldStateChanged += OnFireButtonHeldStateChanged;
			realTimePetCatchInstance.OnPageChanged += OnPageChanged;
			realTimePetCatchInstance.OnBallCountsChanged += RefreshCardCounts;
			OnCatchRateInfosChanged(realTimePetCatchInstance.HasAimedTarget, realTimePetCatchInstance.CurrentCatchRateInfos);
		}
		if (m_btnCancel != null)
		{
			m_btnCancel.SetActive(realTimePetCatchInstance != null && realTimePetCatchInstance.IsFireButtonHeld && !AppConfigManager.IsPcPlatformForUI);
		}
		RefreshCardList();
		RefreshTabIndicator(realTimePetCatchInstance?.CurrentPage ?? 0, realTimePetCatchInstance?.TotalPages ?? 1);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnEnterRealTimeCatch);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.CatchBallChangeRealTime, OnSelectedBallChanged);
		if (m_scrollView != null)
		{
			m_scrollView.content.anchoredPosition = m_scrollRestPos;
			m_scrollView.StopMovement();
			m_scrollView.onValueChanged.AddListener(OnScrollValueChanged);
			m_scrollStartPos = m_scrollRestPos;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		OnRefreshSkillPanel();
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if (m_pressPetCatchMobileGo != null)
		{
			m_pressPetCatchMobileGo.SetActive(!isPcPlatformForUI);
		}
		if (m_layoutTip != null)
		{
			m_layoutTip.SetActive(isPcPlatformForUI || (isMobilePlatformForUI & isEnableGamePad));
		}
	}

	public override void OnClose()
	{
		skillCDTimer.UnRegisterTimerCallback(OnTimerTick);
		skillCDTimer.StopTimer();
		if (m_scrollView != null)
		{
			m_scrollView.onValueChanged.RemoveListener(OnScrollValueChanged);
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			realTimePetCatchInstance.OnCatchRateInfosChanged -= OnCatchRateInfosChanged;
			realTimePetCatchInstance.OnFireButtonHeldStateChanged -= OnFireButtonHeldStateChanged;
			realTimePetCatchInstance.OnPageChanged -= OnPageChanged;
			realTimePetCatchInstance.OnBallCountsChanged -= RefreshCardCounts;
		}
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnEnterRealTimeCatch);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.CatchBallChangeRealTime, OnSelectedBallChanged);
		m_needRefreshCardsOnEnter = false;
		m_rejectHudModule?.Hide();
		InterruptCardAnimation();
		RemoveListeners();
		base.OnClose();
	}

	private void OnCatchRateInfosChanged(bool hasTarget, float[] infos)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		bool flag = hasTarget && HasAimedUpperLimit(realTimePetCatchInstance);
		bool flag2 = PetCatchManager.TryGetFixedCatchSuccessRate(realTimePetCatchInstance?.CurrentBallType ?? 0, out var _);
		m_bonusHudModule?.Refresh((!flag && !flag2) ? infos : null);
		bool isPressed = realTimePetCatchInstance?.IsFireButtonHeld ?? false;
		float[] infos2;
		if (hasTarget)
		{
			infos2 = (flag ? ZeroCatchRateInfos : infos);
		}
		else
		{
			infos2 = null;
		}
		m_aimHudModule?.Refresh(hasTarget, infos2, isPressed, ModuleRealTimePetCatchHud.RefreshReason.CatchInfoChange, flag);
		if (hasTarget && ShouldShow2DRejectForAimedMonster(realTimePetCatchInstance))
		{
			m_rejectHudModule?.SetMonster(realTimePetCatchInstance.AimedMonster);
		}
		else
		{
			m_rejectHudModule?.Hide();
		}
	}

	private static bool HasAimedUpperLimit(RealTimePetCatchInstance instance)
	{
		if (instance == null || instance.AimedMonster == null || !instance.AimedMonster.IsValid())
		{
			return false;
		}
		MonsterData monsterData = instance.AimedMonster.GetEntity<MonsterEntity>()?.data;
		if (monsterData == null)
		{
			return false;
		}
		if (PetCatchManager.CheckCatchRejectReason(monsterData) == PetCatchManager.ECatchRejectReason.None)
		{
			return PetCatchManager.CheckStarshineCatchRejectReason(monsterData, instance.CurrentBallType) != PetCatchManager.EStarshineCatchRejectReason.None;
		}
		return true;
	}

	private static bool ShouldShow2DRejectForAimedMonster(RealTimePetCatchInstance instance)
	{
		if (instance == null || instance.AimedMonster == null || !instance.AimedMonster.IsValid())
		{
			return false;
		}
		MonsterEntity entity = instance.AimedMonster.GetEntity<MonsterEntity>();
		if (entity == null || entity.data == null)
		{
			return false;
		}
		if (entity.data.monsterType != EMonsterType.BOSS || !entity.IsInBattle)
		{
			return false;
		}
		return PetCatchManager.ShouldShowCatchRejectHud(PetCatchManager.CheckCatchRejectReason(entity.data));
	}

	private void OnFireButtonHeldStateChanged(bool held)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			bool hasAimedTarget = realTimePetCatchInstance.HasAimedTarget;
			bool flag = hasAimedTarget && HasAimedUpperLimit(realTimePetCatchInstance);
			m_aimHudModule?.Refresh(hasAimedTarget, (!hasAimedTarget) ? null : (flag ? ZeroCatchRateInfos : realTimePetCatchInstance.CurrentCatchRateInfos), held, ModuleRealTimePetCatchHud.RefreshReason.HeldStateChange, flag);
		}
		if (m_btnCancel != null)
		{
			bool active = held && !AppConfigManager.IsPcPlatformForUI;
			m_btnCancel.SetActive(active);
		}
	}

	private void InterruptCardAnimation()
	{
		foreach (int cardAnimTimer in m_cardAnimTimers)
		{
			TimerMgr.instance.Stop(cardAnimTimer);
		}
		m_cardAnimTimers.Clear();
	}

	private void EnsureCardCellsCreated()
	{
		if (m_cardCellTemplateGo == null)
		{
			return;
		}
		Transform transform = m_cardCellTemplateGo.transform.parent;
		if (transform == null)
		{
			return;
		}
		m_cardCellTemplateGo.SetActive(value: true);
		if (m_cardCells.Count == 0)
		{
			CellRealTimeCaptureCardInfo cellRealTimeCaptureCardInfo = UIEntityRegistry.CreateAndAddEntity<CellRealTimeCaptureCardInfo, GameObject>(m_cardCellTemplateGo, this);
			if (cellRealTimeCaptureCardInfo != null)
			{
				m_cardCells.Add(cellRealTimeCaptureCardInfo);
			}
		}
		int num = 5;
		while (m_cardCells.Count < num)
		{
			CellRealTimeCaptureCardInfo cellRealTimeCaptureCardInfo2 = UIEntityRegistry.CreateAndAddEntity<CellRealTimeCaptureCardInfo, GameObject>(Object.Instantiate(m_cardCellTemplateGo, transform), this);
			if (cellRealTimeCaptureCardInfo2 != null)
			{
				m_cardCells.Add(cellRealTimeCaptureCardInfo2);
			}
		}
		for (int i = 0; i < m_cardCells.Count; i++)
		{
			int cellIndex = i;
			m_cardCells.get_Item(i)?.bind.SetAction("onClick", () =>
			{
				OnUICardClick(cellIndex);
			});
		}
	}

	private void PlayCardEntranceSequence(int startIndex, int endIndex, int selectedIndex, IReadOnlyList<BagManager.CapturePetBallInfo> ballList)
	{
		InterruptCardAnimation();
		for (int i = 0; i < 5; i++)
		{
			int num = i;
			int num2 = startIndex + num;
			bool flag = num2 < endIndex;
			CellRealTimeCaptureCardInfo cell = m_cardCells.get_Item(num);
			if (cell == null)
			{
				continue;
			}
			if (flag)
			{
				BagManager.CapturePetBallInfo capturePetBallInfo = ballList.get_Item(num2);
				cell.SetData(capturePetBallInfo.id, capturePetBallInfo.num, num, num2 == selectedIndex);
				cell.SetShow(show: false);
				float interval = (float)num * 0.033f;
				int item = TimerMgr.instance.Once((float dt) =>
				{
					cell.SetShow(show: true);
				}, interval);
				m_cardAnimTimers.Add(item);
			}
			else
			{
				cell.SetStatus(2);
			}
		}
	}

	private void PlayPageChangeSequence()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null || m_cardCellTemplateGo == null)
		{
			return;
		}
		IReadOnlyList<BagManager.CapturePetBallInfo> ballList = realTimePetCatchInstance.BallList;
		int selectedIndex = realTimePetCatchInstance.SelectedBallIndex;
		int currentPage = realTimePetCatchInstance.CurrentPage;
		int num = 5;
		int startIndex = currentPage * num;
		int endIndex = Mathf.Min(startIndex + num, ballList.Count);
		InterruptCardAnimation();
		EnsureCardCellsCreated();
		for (int i = 0; i < 5; i++)
		{
			if (i < m_cardCells.Count && m_cardCells.get_Item(i) != null)
			{
				m_cardCells.get_Item(i).SetStatus(2);
				m_cardCells.get_Item(i).SetSelect(select: false);
			}
		}
		int item = TimerMgr.instance.Once((float dt) =>
		{
			PlayCardEntranceSequence(startIndex, endIndex, selectedIndex, ballList);
		}, 0.02f);
		m_cardAnimTimers.Add(item);
	}

	private void RefreshCardList()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null && !(m_cardCellTemplateGo == null))
		{
			EnsureCardCellsCreated();
			IReadOnlyList<BagManager.CapturePetBallInfo> ballList = realTimePetCatchInstance.BallList;
			int selectedBallIndex = realTimePetCatchInstance.SelectedBallIndex;
			int currentPage = realTimePetCatchInstance.CurrentPage;
			int num = 5;
			int num2 = currentPage * num;
			int endIndex = Mathf.Min(num2 + num, ballList.Count);
			PlayCardEntranceSequence(num2, endIndex, selectedBallIndex, ballList);
		}
	}

	private void OnPageChanged(int currentPage, int totalPages)
	{
		PlayPageChangeSequence();
		RefreshTabIndicator(currentPage, totalPages);
		GameAudioManager.PlaySound(AzurWorld.PetCatchManagerMgr.SwitchPageSound);
	}

	private void RefreshCardCounts()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null)
		{
			return;
		}
		IReadOnlyList<BagManager.CapturePetBallInfo> ballList = realTimePetCatchInstance.BallList;
		int selectedBallIndex = realTimePetCatchInstance.SelectedBallIndex;
		int currentPage = realTimePetCatchInstance.CurrentPage;
		int num = 5;
		int num2 = currentPage * num;
		int num3 = Mathf.Min(num2 + num, ballList.Count);
		for (int i = 0; i < m_cardCells.Count; i++)
		{
			int num4 = num2 + i;
			if (num4 < num3)
			{
				CellRealTimeCaptureCardInfo cellRealTimeCaptureCardInfo = m_cardCells.get_Item(i);
				if (cellRealTimeCaptureCardInfo != null)
				{
					BagManager.CapturePetBallInfo capturePetBallInfo = ballList.get_Item(num4);
					cellRealTimeCaptureCardInfo.SetData(capturePetBallInfo.id, capturePetBallInfo.num, i, num4 == selectedBallIndex);
				}
				continue;
			}
			break;
		}
	}

	private void RefreshTabIndicator(int currentPage, int totalPages)
	{
		bool flag = totalPages > 1;
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		if (m_goCardTabs != null)
		{
			m_goCardTabs.gameObject.SetActive(flag);
		}
		if (m_pageFlipHint != null)
		{
			m_pageFlipHint.SetActive(flag & isPcPlatformForUI);
		}
		bool flag2 = currentPage == 0;
		bool flag3 = currentPage == 1;
		if (m_tabPage1On != null)
		{
			m_tabPage1On.gameObject.SetActive(flag2);
		}
		if (m_tabPage1Off != null)
		{
			m_tabPage1Off.gameObject.SetActive(!flag2);
		}
		if (m_tabPage2On != null)
		{
			m_tabPage2On.gameObject.SetActive(flag3);
		}
		if (m_tabPage2Off != null)
		{
			m_tabPage2Off.gameObject.SetActive(!flag3);
		}
	}

	private void OnScrollValueChanged(Vector2 position)
	{
		if (m_isResettingScroll || m_scrollView == null)
		{
			return;
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null)
		{
			return;
		}
		float num = m_scrollView.content.anchoredPosition.y - m_scrollStartPos.y;
		float num2 = m_scrollView.viewport.rect.height * 0.08f;
		if (!(Mathf.Abs(num) > num2))
		{
			return;
		}
		m_isResettingScroll = true;
		if (num > 0f)
		{
			if (realTimePetCatchInstance.CurrentPage < realTimePetCatchInstance.TotalPages - 1)
			{
				realTimePetCatchInstance.NextPage();
			}
		}
		else if (realTimePetCatchInstance.CurrentPage > 0)
		{
			realTimePetCatchInstance.PrevPage();
		}
		m_scrollView.content.anchoredPosition = m_scrollStartPos;
		m_scrollView.StopMovement();
		m_isResettingScroll = false;
	}

	private void OnUICardClick(int cellIndex)
	{
		(AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance())?.SelectBallOnCurrentPage(cellIndex);
	}

	private void OnEnterRealTimeCatch(EPetCatchEvent id, VarList args)
	{
		if (m_needRefreshCardsOnEnter)
		{
			m_needRefreshCardsOnEnter = false;
			RefreshCardList();
			RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
			if (realTimePetCatchInstance != null)
			{
				RefreshTabIndicator(realTimePetCatchInstance.CurrentPage, realTimePetCatchInstance.TotalPages);
			}
		}
	}

	private void OnSelectedBallChanged(EPetCatchEvent id, VarList args)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null)
		{
			int selectedBallIndex = realTimePetCatchInstance.SelectedBallIndex;
			int currentPage = realTimePetCatchInstance.CurrentPage;
			for (int i = 0; i < m_cardCells.Count; i++)
			{
				m_cardCells.get_Item(i).RefreshSelected(currentPage * 5 + i == selectedBallIndex);
			}
			bool flag = realTimePetCatchInstance.HasAimedTarget && HasAimedUpperLimit(realTimePetCatchInstance);
			bool flag2 = PetCatchManager.TryGetFixedCatchSuccessRate(realTimePetCatchInstance.CurrentBallType, out var _);
			m_bonusHudModule?.Refresh((!flag && !flag2) ? realTimePetCatchInstance.CurrentCatchRateInfos : null);
			m_aimHudModule?.Refresh(realTimePetCatchInstance.HasAimedTarget, (!realTimePetCatchInstance.HasAimedTarget) ? null : (flag ? ZeroCatchRateInfos : realTimePetCatchInstance.CurrentCatchRateInfos), realTimePetCatchInstance.IsFireButtonHeld, ModuleRealTimePetCatchHud.RefreshReason.SelectBallChange, flag);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindTimer()
	{
		if (modules == null)
		{
			return;
		}
		foreach (UIEntity value in modules.Values)
		{
			if (value is ISkillCdTimerListener skillCdTimerListener)
			{
				skillCdTimerListener.BindTimer(skillCDTimer);
			}
		}
	}

	private void OnTimerTick(float deltaTime)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance == null)
		{
			if (m_txtCountdown != null && m_txtCountdown.gameObject.activeSelf)
			{
				m_txtCountdown.gameObject.SetActive(value: false);
			}
			if (m_imgCooldownMask != null && m_imgCooldownMask.gameObject.activeSelf)
			{
				m_imgCooldownMask.gameObject.SetActive(value: false);
			}
			return;
		}
		float fireCooldown = realTimePetCatchInstance.FireCooldown;
		float fireCooldownDuration = realTimePetCatchInstance.FireCooldownDuration;
		if (fireCooldown > 0f && fireCooldownDuration > 0f)
		{
			if (m_txtCountdown != null)
			{
				if (!m_txtCountdown.gameObject.activeSelf)
				{
					m_txtCountdown.gameObject.SetActive(value: true);
				}
				if (fireCooldown >= 1f)
				{
					m_txtCountdown.text = $"{fireCooldown:F0}";
				}
				else
				{
					m_txtCountdown.text = $"{fireCooldown:F1}";
				}
			}
			if (m_imgCooldownMask != null)
			{
				if (!m_imgCooldownMask.gameObject.activeSelf)
				{
					m_imgCooldownMask.gameObject.SetActive(value: true);
				}
				m_imgCooldownMask.fillAmount = fireCooldown / fireCooldownDuration;
			}
		}
		else
		{
			if (m_txtCountdown != null && m_txtCountdown.gameObject.activeSelf)
			{
				m_txtCountdown.gameObject.SetActive(value: false);
			}
			if (m_imgCooldownMask != null && m_imgCooldownMask.gameObject.activeSelf)
			{
				m_imgCooldownMask.gameObject.SetActive(value: false);
			}
		}
	}

	private void OnCloseClick()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
		{
			realTimePetCatchInstance.Exit();
		}
	}

	private void OnCancelClick()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.CancelFireButtonHeld();
	}
}
