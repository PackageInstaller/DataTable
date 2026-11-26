using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHomeCropHud : UIModule
{
	private TimerComponent m_timerComponent;

	private bool m_isShowShortCut;

	private AnimationCurve m_waterCurve;

	private BaseHomeBuild m_buildingEntity;

	private HomeBuildCropData m_oldHomeBuildCropData;

	private HomeBuildCropData m_homeBuildCropData;

	private bool m_isHiding;

	private HomeCropState m_cropState;

	private HomeCropState m_oldCropState;

	private int m_curSeedWaterNum;

	private int m_curTreeWaterNum;

	private Tween m_waterTween;

	private bool m_isPlayLoopWater;

	private RectTransform m_contentTrans;

	private LAnimation m_contentAnim;

	private LTextMeshProUGUI m_cropNameText;

	private LTextMeshProUGUI m_growStepText;

	private RectTransform m_waterTrans;

	private LSlider m_waterSlider;

	private LTextMeshProUGUI m_waterNumText;

	private RectTransform m_growTrans;

	private LTextMeshProUGUI m_growProgressText;

	private LSlider m_growSlider;

	private RectTransform m_eradicateBtnTrans;

	private LButton m_eradicateBtn;

	private LList m_cropStarList;

	private LAnimationCurveHolder m_curveHolder;

	private RectTransform m_offset;

	private RectTransform m_root;

	private Animation m_anim;

	private Animation m_waterAnim;

	private Animation m_harvestAnim;

	public override void Created()
	{
		InitBindComponents();
		m_timerComponent = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		m_isShowShortCut = false;
		m_waterCurve = m_curveHolder.curves.get_Item(0);
		LuaShitManager.L_HomeManager.DoMgrAddListenerFunc("triggerBuilding", RefreshLookingCrop);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		RefreshLookingCrop();
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			LuaShitManager.ShortCutManager.DoMgrAddListenerFunc("ShortCutManager_KeyCodeR", OnPressKeyCodeR);
		}
	}

	public void ShowViewSet()
	{
		m_isShowShortCut = true;
		if ((status == EUIStatus.Opened || status == EUIStatus.Showed) && AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoMgrAddListenerFunc("ShortCutManager_KeyCodeR", OnPressKeyCodeR);
			ShowShortCut(6, isAdd: true);
		}
	}

	public override void OnShow()
	{
		if (AppConfigManager.IsPcPlatformForUI && m_isShowShortCut)
		{
			LuaShitManager.ShortCutManager.DoMgrAddListenerFunc("ShortCutManager_KeyCodeR", OnPressKeyCodeR);
			ShowShortCut(6, isAdd: true);
		}
	}

	public override void OnHide()
	{
		HideViewSet();
	}

	public void HideViewSet()
	{
		m_isShowShortCut = false;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
			ShowShortCut(6, isAdd: false);
		}
	}

	public void ShowShortCut(int id, bool isAdd)
	{
		ModuleShortcutGuideEventArgs e = ClassManager.Get<ModuleShortcutGuideEventArgs>();
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = false;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}

	public void RefreshMobileEradicateBtnActive()
	{
		if (m_homeBuildCropData.GetState() == HomeCropState.NONE)
		{
			m_eradicateBtnTrans.ActiveTrans(isActive: false);
			return;
		}
		int systemId = 156;
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(systemId);
		m_eradicateBtnTrans.ActiveTrans(systemIsOpen);
	}

	public override void OnClose()
	{
		LuaShitManager.L_HomeManager.DoMgrRemoveListenerFunc("triggerBuilding", RefreshLookingCrop);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			LuaShitManager.ShortCutManager.DoMgrRemoveListenerFunc("ShortCutManager_KeyCodeR", OnPressKeyCodeR);
		}
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		ClearDataCache();
		m_isShowShortCut = false;
		m_timerComponent = null;
		DisposeComponent();
	}

	private void OnHomeBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		RefreshLookingCrop();
	}

	public void RefreshLookingCrop()
	{
		uint currentInteractBuildGuid = AzurWorld.HomeMgr.GetCurrentInteractBuildGuid();
		BaseHomeBuild homeBuild = AzurWorld.HomeMgr.GetHomeBuild(currentInteractBuildGuid);
		HomeBuildData homeBuildData = homeBuild?.GetStoreData();
		uint? num = homeBuildData?.crop?.homeBuildCropNxNData?.mainBuildGuid;
		if (num > 0)
		{
			currentInteractBuildGuid = num.Value;
			homeBuild = AzurWorld.HomeMgr.GetHomeBuild(currentInteractBuildGuid);
			homeBuildData = homeBuild?.GetStoreData();
		}
		if (homeBuildData?.crop == null)
		{
			HideContent();
			return;
		}
		if (!homeBuildData.IsFieldBuild())
		{
			HideContent();
			return;
		}
		RefreshData(homeBuild);
		RefreshView();
	}

	public void HideContent(Action callback = null)
	{
		if (m_isHiding)
		{
			return;
		}
		m_isHiding = true;
		ClearDataCache();
		if (callback == null)
		{
			m_contentAnim.playAnimation = "anim_home_crop_close";
			m_timerComponent.AddTimerOnce("hideCrop", (float deltaTime) =>
			{
				m_contentTrans.ActiveTrans(isActive: false);
				HideViewSet();
			}, 0.134f);
		}
		else
		{
			callback();
		}
	}

	public void RefreshData(BaseHomeBuild baseHomeBuild)
	{
		m_buildingEntity = baseHomeBuild;
		HomeBuildCropData crop = m_buildingEntity.GetStoreData().crop;
		m_oldHomeBuildCropData = m_homeBuildCropData;
		m_homeBuildCropData = crop;
		if (m_homeBuildCropData.waterNum < m_curSeedWaterNum)
		{
			m_curSeedWaterNum = (int)m_homeBuildCropData.waterNum;
		}
		if (m_homeBuildCropData.homeBuildCropTreeData?.curWaterNum < m_curTreeWaterNum)
		{
			m_curTreeWaterNum = m_homeBuildCropData.homeBuildCropTreeData.curWaterNum;
		}
		m_oldCropState = m_cropState;
		m_cropState = m_homeBuildCropData.GetState();
	}

	private void RefreshView()
	{
		if (m_homeBuildCropData == null || m_homeBuildCropData.GetState() == HomeCropState.NONE)
		{
			HideContent();
			return;
		}
		m_timerComponent.RemoveTimer("hideCrop");
		m_timerComponent.AddTimer("UpdateUI", (float deltaTime) =>
		{
			UpdateUI();
		}, 0.25f);
		UpdateUI();
		RefreshCrossStageAnim();
	}

	private void UpdateUI()
	{
		if (m_isHiding)
		{
			m_contentTrans.ActiveTrans(isActive: true);
			ShowViewSet();
			m_contentAnim.playAnimation = "anim_home_crop_open";
			m_isHiding = false;
		}
		if (m_cropState != HomeCropState.NONE)
		{
			TDHomeSeeds seedTable = m_homeBuildCropData.GetSeedTable();
			m_cropNameText.text = seedTable.cropName.value;
			m_cropStarList.totalCount = seedTable.cropStar;
			m_cropStarList.ReloadData();
			if (string.IsNullOrEmpty(HomeConst.HomeCropStateName.get_Item(m_cropState)))
			{
				m_growStepText.text = "";
			}
			else
			{
				m_growStepText.text = TDWordsTable.Get(HomeConst.HomeCropStateName.get_Item(m_cropState));
			}
			if (m_cropState == HomeCropState.SEED)
			{
				RefreshSeedWater();
			}
			else if (m_cropState == HomeCropState.GROW1)
			{
				RefreshGrow();
			}
			else if (m_cropState == HomeCropState.GROW2)
			{
				if (m_homeBuildCropData.homeBuildCropTreeData != null && m_homeBuildCropData.homeBuildCropTreeData.IsNeedWater())
				{
					RefreshTreeWater();
				}
				else
				{
					RefreshGrow();
				}
			}
			else if (m_cropState == HomeCropState.HARVEST)
			{
				RefreshHarvest();
			}
		}
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			RefreshMobileEradicateBtnActive();
		}
	}

	public void ClearDataCache()
	{
		m_curSeedWaterNum = 0;
		m_curTreeWaterNum = 0;
		m_oldHomeBuildCropData = null;
		m_homeBuildCropData = null;
		m_cropState = HomeCropState.NONE;
		m_buildingEntity = null;
		m_waterTween?.Kill();
		m_waterTween = null;
		StopWaterLoopAnim();
		m_timerComponent?.ClearTimer();
	}

	public void RefreshCrossStageAnim()
	{
		if (m_oldHomeBuildCropData != m_homeBuildCropData || m_cropState == m_oldCropState)
		{
			return;
		}
		if (m_cropState == HomeCropState.GROW1 && m_oldCropState == HomeCropState.SEED)
		{
			m_anim.Play("anim_home_crop_watertogrow");
		}
		else if (m_cropState == HomeCropState.HARVEST && m_oldCropState == HomeCropState.GROW2)
		{
			m_anim.Play("anim_home_crop_grow_finish");
		}
		else if (m_cropState == HomeCropState.NONE && m_oldCropState == HomeCropState.HARVEST)
		{
			HideContent(() =>
			{
				m_anim.Play("anim_home_crop_pick");
				m_timerComponent.AddTimerOnce("hideCrop", (float deltaTime) =>
				{
					HideContent();
				}, 1f);
			});
		}
		else if (m_cropState == HomeCropState.GROW2 && m_oldCropState == HomeCropState.HARVEST)
		{
			m_anim.Play("anim_home_crop_pick_2");
		}
	}

	public void RefreshSeedWater()
	{
		if (!m_waterTrans.gameObject.activeSelf)
		{
			m_anim.Play("anim_home_crop_normal");
		}
		m_waterTrans.ActiveTrans(isActive: true);
		m_growTrans.ActiveTrans(isActive: false);
		int waterNum = (int)m_homeBuildCropData.waterNum;
		int waterNumMax = (int)m_homeBuildCropData.waterMax;
		if (m_curSeedWaterNum < waterNum)
		{
			m_anim.Play("anim_home_crop_water_star");
			m_waterTween = DOTween.To(() => m_curSeedWaterNum, (int v) =>
			{
				m_curSeedWaterNum = v;
				m_waterSlider.value = (float)m_curSeedWaterNum / (float)waterNumMax;
				m_waterNumText.text = TDWordsTable.Get("ui_moduleHomeCropHud_01", m_curSeedWaterNum, waterNumMax);
			}, waterNum, 0.225f).SetTarget(gameObject).SetEase(m_waterCurve);
			m_waterTween.SetAutoKill(autoKillOnCompletion: true);
			m_waterTween.OnComplete(() =>
			{
				m_waterTween?.Kill();
				m_waterTween = null;
			});
			PlayWaterLoopAnim();
		}
		else
		{
			if (m_isPlayLoopWater)
			{
				m_waterTween?.Kill();
				m_waterTween = null;
				StopWaterLoopAnim();
			}
			m_waterSlider.value = (float)m_curSeedWaterNum / (float)waterNumMax;
			m_waterNumText.text = TDWordsTable.Get("ui_moduleHomeCropHud_01", m_curSeedWaterNum, waterNumMax);
		}
	}

	private void RefreshTreeWater()
	{
		if (!m_waterTrans.gameObject.activeSelf)
		{
			m_anim.Play("anim_home_crop_normal");
		}
		m_waterTrans.ActiveTrans(isActive: true);
		m_growTrans.ActiveTrans(isActive: false);
		int curWaterNum = m_homeBuildCropData.homeBuildCropTreeData.curWaterNum;
		int waterNumMax = m_homeBuildCropData.homeBuildCropTreeData.maxWaterNum;
		if (m_curTreeWaterNum < curWaterNum)
		{
			m_anim.Play("anim_home_crop_water_star");
			m_waterTween = DOTween.To(() => m_curTreeWaterNum, (int v) =>
			{
				m_curTreeWaterNum = v;
				m_waterSlider.value = (float)m_curTreeWaterNum / (float)waterNumMax;
				m_waterNumText.text = TDWordsTable.Get("ui_moduleHomeCropHud_01", m_curTreeWaterNum, waterNumMax);
			}, curWaterNum, 0.225f).SetTarget(gameObject).SetEase(m_waterCurve);
			m_waterTween.SetAutoKill(autoKillOnCompletion: true);
			m_waterTween.OnComplete(() =>
			{
				m_waterTween?.Kill();
				m_waterTween = null;
			});
			PlayWaterLoopAnim();
		}
		else
		{
			if (m_isPlayLoopWater)
			{
				m_waterTween?.Kill();
				m_waterTween = null;
				StopWaterLoopAnim();
			}
			m_waterSlider.value = (float)m_curTreeWaterNum / (float)waterNumMax;
			m_waterNumText.text = TDWordsTable.Get("ui_moduleHomeCropHud_01", m_curTreeWaterNum, waterNumMax);
		}
	}

	private void RefreshGrow()
	{
		m_waterTrans.ActiveTrans(isActive: false);
		if (!m_growTrans.gameObject.activeSelf)
		{
			m_anim.Play("anim_home_crop_grow_normal");
		}
		m_growTrans.ActiveTrans(isActive: true);
		double num = math.max(0.0, math.ceil((double)(int)m_homeBuildCropData.finishTime - TimeUtility.NowServer));
		string arg = TimeUtility.SecondToString((float)num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_growProgressText.text = TDWordsTable.Get("ui_moduleHomeCropHud_03", arg);
		int num2 = (int)(m_homeBuildCropData.growTime + m_homeBuildCropData.preTime);
		m_growSlider.value = 1f - (float)num / (float)num2;
		m_harvestAnim.Stop();
	}

	private void RefreshHarvest()
	{
		if (!m_growTrans.gameObject.activeSelf)
		{
			m_anim.Play("anim_home_crop_grow_normal");
		}
		m_waterTrans.ActiveTrans(isActive: false);
		m_growTrans.ActiveTrans(isActive: true);
		m_growProgressText.text = TDWordsTable.Get("ui_moduleHomeCropHud_02");
		m_growSlider.value = 1f;
		m_harvestAnim.Play("anim_home_crop_grow_finish_loop");
	}

	public void PlayWaterLoopAnim()
	{
		if (!m_isPlayLoopWater)
		{
			m_waterAnim.Play("anim_home_crop_water_loop");
			m_isPlayLoopWater = true;
		}
	}

	public void StopWaterLoopAnim()
	{
		m_waterAnim?.Stop();
		m_isPlayLoopWater = false;
	}

	public void OnPressKeyCodeR()
	{
		OnEventBtnEradicate();
	}

	public void OnEventBtnEradicate()
	{
		if (m_buildingEntity != null && m_buildingEntity is HomeCropBuild homeCropBuild)
		{
			homeCropBuild.OnEradicateCrop();
		}
	}

	private void InitBindComponents()
	{
		m_contentTrans = bind.GetComponent<RectTransform>("contentTrans");
		m_contentAnim = bind.GetComponent<LAnimation>("contentAnim");
		m_cropNameText = bind.GetComponent<LTextMeshProUGUI>("cropNameText");
		m_growStepText = bind.GetComponent<LTextMeshProUGUI>("growStepText");
		m_waterTrans = bind.GetComponent<RectTransform>("waterTrans");
		m_waterSlider = bind.GetComponent<LSlider>("waterSlider");
		m_waterNumText = bind.GetComponent<LTextMeshProUGUI>("waterNumText");
		m_growTrans = bind.GetComponent<RectTransform>("growTrans");
		m_growProgressText = bind.GetComponent<LTextMeshProUGUI>("growProgressText");
		m_growSlider = bind.GetComponent<LSlider>("growSlider");
		m_eradicateBtnTrans = bind.GetComponent<RectTransform>("eradicateBtnTrans");
		m_eradicateBtn = bind.GetComponent<LButton>("eradicateBtn");
		m_curveHolder = bind.GetComponent<LAnimationCurveHolder>("curveHolder");
		m_offset = bind.GetComponent<RectTransform>("offset");
		m_root = bind.GetComponent<RectTransform>("root");
		m_anim = bind.GetComponent<Animation>("anim");
		m_waterAnim = bind.GetComponent<Animation>("waterAnim");
		m_harvestAnim = bind.GetComponent<Animation>("harvestAnim");
		m_cropStarList = bind.GetComponent<LList>("cropStarList");
		m_contentTrans.ActiveTrans(isActive: false);
		m_contentAnim.playAnimation = "";
		m_cropNameText.text = "";
		m_growStepText.text = "";
		m_waterTrans.ActiveTrans(isActive: false);
		m_waterSlider.value = 0f;
		m_waterNumText.text = "";
		m_growTrans.ActiveTrans(isActive: false);
		m_growProgressText.text = "";
		m_growSlider.value = 0f;
		m_eradicateBtnTrans.ActiveTrans(isActive: false);
		m_eradicateBtn.onClick.AddListener(() =>
		{
			OnEventBtnEradicate();
		});
	}

	private void DisposeComponent()
	{
		m_contentTrans = null;
		m_contentAnim = null;
		m_cropNameText = null;
		m_growStepText = null;
		m_waterTrans = null;
		m_waterSlider = null;
		m_waterNumText = null;
		m_growTrans = null;
		m_growProgressText = null;
		m_growSlider = null;
		m_eradicateBtnTrans = null;
		m_eradicateBtn = null;
		m_curveHolder = null;
		m_offset = null;
		m_root = null;
		m_anim = null;
		m_waterAnim = null;
		m_harvestAnim = null;
		m_cropStarList = null;
	}
}
