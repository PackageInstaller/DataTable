using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySoulEssenceTipsNew : UIModule
{
	protected const string MODULE_BASE_INFO = "module_base_info";

	protected const string ON_CLICK_EQUIP = "on_click_equip";

	protected const string ON_CLICK_UPDATE = "on_click_update";

	protected const string TXT_EQUIP = "txt_equip";

	protected const string ACTIVE_BTN_CHAKAN = "active_btn_chakan";

	protected const string ON_CLICK_CHAKAN = "on_click_chakan";

	protected const string ACTIVE_BOTTOM = "active_bottom";

	protected const string POS_BG = "pos_bg";

	protected UIBindingBinderWrap<ModuleAccessorySoulEssenceBaseInfo> m_moduleBaseInfo;

	protected LButtonBinderWrap<UnityAction> m_onClickEquip;

	protected LButtonBinderWrap<UnityAction> m_onClickUpdate;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEquip;

	protected GameObjectBinderWrapBool m_activeBtnChakan;

	protected LButtonBinderWrap<UnityAction> m_onClickChakan;

	protected GameObjectBinderWrapBool m_activeBottom;

	protected RectTransformBinderWrapVector3 m_posBg;

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string DYNAMIC = "dynamic";

	protected const string ANI_TIPS_SWITCH = "ani_tips_switch";

	protected RectTransform m_reddotNormal;

	protected LDynamicModule m_dynamic;

	protected Animation m_aniTipsSwitch;

	private ModuleAccessorySoulEssenceTipsNewParams m_param;

	private bool m_showCompare;

	private bool m_showSkill;

	private List<CellAttItemParams> m_soulEssenceData = new List<CellAttItemParams>();

	private List<CellAttItemParams> m_accessoryData = new List<CellAttItemParams>();

	private bool m_bShowRecommendTips;

	private Action<int> m_onRecommendSoulEssenceClick;

	private UIModule m_uiModule;

	private bool m_isOpeningAccessoryStrength;

	private bool m_strengthCaptureCancelled;

	private RenderTexture m_strengthBlurTexture;

	private UniTaskCompletionSource<bool> m_strengthCaptureCompletion;

	private UniTaskCompletionSource<bool> m_strengthOpenCompletion;

	private UnityAction m_onStrengthBlurCaptured;

	private Action m_prepareStrengthBlur;

	private Action<bool> m_onStrengthOpened;

	private Action<ScriptableRenderContext, Camera> m_onBeforeStrengthBlurRender;

	private LuaUIOptions m_strengthOpenOptions;

	private int m_strengthBlurTargetId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_dynamic = bind.GetComponent<LDynamicModule>("dynamic");
		m_aniTipsSwitch = bind.GetComponent<Animation>("ani_tips_switch");
		m_moduleBaseInfo = new UIBindingBinderWrap<ModuleAccessorySoulEssenceBaseInfo>("module_base_info", bind, this);
		m_onClickEquip = new LButtonBinderWrap<UnityAction>("on_click_equip", bind);
		m_onClickUpdate = new LButtonBinderWrap<UnityAction>("on_click_update", bind);
		m_txtEquip = new LTextMeshProUGUIBinderWrap<string>("txt_equip", bind);
		m_activeBtnChakan = new GameObjectBinderWrapBool("active_btn_chakan", bind);
		m_onClickChakan = new LButtonBinderWrap<UnityAction>("on_click_chakan", bind);
		m_activeBottom = new GameObjectBinderWrapBool("active_bottom", bind);
		m_posBg = new RectTransformBinderWrapVector3("pos_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBaseInfo.Dispose();
	}

	public override void Created()
	{
		m_onClickEquip.Add = _OnClickEquip;
		m_onClickUpdate.Add = _OnClickUpgrade;
		m_onClickChakan.Add = _OnClickChaKan;
	}

	public override void OnClose()
	{
		m_strengthCaptureCancelled = true;
		m_strengthCaptureCompletion?.TrySetResult(result: false);
		m_onClickEquip.Remove = _OnClickEquip;
		m_onClickUpdate.Remove = _OnClickUpgrade;
		m_onClickChakan.Remove = _OnClickChaKan;
		m_onRecommendSoulEssenceClick = null;
	}

	public void RefreshData()
	{
		_RefreshBasicInfo();
		_RefreshCompareInfo();
		_RefreshBtnText();
	}

	public void SetData(ModuleAccessorySoulEssenceTipsNewParams param)
	{
		m_param = param;
		RefreshData();
	}

	public void SetCompareInfo(bool showCompare, bool showSkill)
	{
		if ((m_showCompare || m_showSkill) != (showCompare | showSkill))
		{
			_PlayBgAnim(showCompare | showSkill);
		}
		m_showCompare = showCompare;
		m_showSkill = showSkill;
		_RefreshCompareInfo();
	}

	public void RegisterOnRecommendSoulEssenceClick(Action<int> callback)
	{
		m_onRecommendSoulEssenceClick = callback;
	}

	private void _RefreshBasicInfo()
	{
		m_moduleBaseInfo.Value.InitData(m_param);
		m_activeBtnChakan.Value = m_param.itemType == 9;
		m_activeBottom.Value = m_param.guid != 0;
		_RefreshStarUpRedDot();
	}

	private void _RefreshStarUpRedDot()
	{
		if (!(m_reddotNormal == null))
		{
			if (m_param.itemType == 15 && m_param.guid != 0)
			{
				AzurWorld.AccessoryMgr.EnsureAccessoryStarUpRedDot(m_param.guid);
				AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.AccessoryMgr.GetAccessoryStarUpRedDotKey(m_param.guid), m_reddotNormal.gameObject);
			}
			else
			{
				m_reddotNormal.gameObject.SetActive(value: false);
			}
		}
	}

	private void _RefreshCompareInfo()
	{
		m_posBg.Value = ((m_showCompare || m_showSkill) ? new Vector3(-1700f, 0f, 0f) : new Vector3(-1100f, 0f, 0f));
		if (m_showCompare)
		{
			_RefreshCompareEquipInfo();
		}
		else if (m_showSkill)
		{
			_RefreshCompareSkillInfo();
		}
		else
		{
			m_dynamic.SetCurrentModule(null);
		}
	}

	private void _RefreshCompareEquipInfo()
	{
		m_dynamic.SetCurrentModule(this, "moduleAccessorySoulEssenceEquip", "UI/Pages/SoulEssence/moduleAccessorySoulEssenceEquip", ELPrefabLoadType.ForceSync, (ModuleAccessorySoulEssenceBaseInfo model) =>
		{
			int num = _GetEquipGuid(m_param.itemType);
			model.InitData(new ModuleAccessorySoulEssenceTipsNewParams
			{
				selectHero = m_param.selectHero,
				itemType = m_param.itemType,
				itemId = ((num > 0) ? ((m_param.itemType == 9) ? AzurWorld.SoulEssenceMgr.getsoulessenceItem(num).soulEssenceId : AzurWorld.AccessoryMgr.getAccessory(num).accessoryId) : 0),
				guid = num
			});
		});
	}

	private void _RefreshCompareSkillInfo()
	{
		m_dynamic.SetCurrentModule(this, "moduleAccessorySoulEssenceSkillCompareInfo", "UI/Pages/SoulEssence/moduleAccessorySoulEssenceSkillCompareInfo", ELPrefabLoadType.ForceSync, (ModuleAccessorySoulEssenceSkillCompareInfo model) =>
		{
			model.InitData(m_param);
		});
	}

	private void _RefreshBtnText()
	{
		if (m_param.guid != 0)
		{
			int num = _GetEquipGuid(m_param.itemType);
			if (num != 0)
			{
				m_txtEquip.Value = TDWordsTable.GetValue((num == m_param.guid) ? "ui_pageQui_ckEditRoulette_04" : "ui_pageQui_ckEditRoulette_03");
			}
			else
			{
				m_txtEquip.Value = TDWordsTable.GetValue("ui_soulessence_equip_btn");
			}
		}
	}

	private int _GetEquipGuid(int itemType)
	{
		switch (itemType)
		{
		case 15:
		{
			List<int> accessoryGuidList = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.selectHero).accessoryGuidList;
			int num = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_param.itemId).type - 1;
			if (num >= 0 && num < accessoryGuidList.Count)
			{
				return accessoryGuidList.get_Item(num);
			}
			break;
		}
		case 9:
			return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_param.selectHero).soulEssenceGuid;
		}
		return 0;
	}

	private void _OnClickEquip()
	{
		if (m_param.itemType == 15)
		{
			if (_GetEquipGuid(m_param.itemType) == m_param.guid)
			{
				AzurWorld.AccessoryMgr.req_removeAccessory(m_param.selectHero, (uint)TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_param.itemId).type, remove_all: false);
			}
			else
			{
				AzurWorld.AccessoryMgr.req_equipAccessory(m_param.selectHero, m_param.guid);
			}
		}
		else if (m_param.itemType == 9)
		{
			if (_GetEquipGuid(m_param.itemType) == m_param.guid)
			{
				AzurWorld.SoulEssenceMgr.req_equipSoulEssence(m_param.selectHero, 0u);
			}
			else
			{
				AzurWorld.SoulEssenceMgr.req_equipSoulEssence(m_param.selectHero, (uint)m_param.guid);
			}
		}
	}

	private void _OnClickUpgrade()
	{
		if (m_param.itemType == 15)
		{
			if (m_isOpeningAccessoryStrength || !AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(251))
			{
				return;
			}
			if (GetParentPage() is PageAccessorySoulEssenceEquipment source)
			{
				_OpenAccessoryStrengthWithBlur(source).Forget();
				return;
			}
			(GetParentPage() as PageAccessorySoulEssenceEquipment)?.RecordAccessoryStrengthSelectGuid((ulong)m_param.guid);
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("accessoryId", m_param.guid);
			luaOptions.table.Set("isShowBg", value: true);
			if (SourcePageBlockJump())
			{
				luaOptions.table.Set("notShowAccess", value: true);
			}
			UIManager.Open("pageAccessoryStrength", luaOptions);
		}
		else if (m_param.itemType == 9)
		{
			pageSoulEssenceUpgradeOptions pageSoulEssenceUpgradeOptions2 = ClassManager.Get<pageSoulEssenceUpgradeOptions>();
			pageSoulEssenceUpgradeOptions2.OnReset();
			pageSoulEssenceUpgradeOptions2.soulEssenceGuid = m_param.guid;
			pageSoulEssenceUpgradeOptions2.jumpMode = "moduleSoulEssenceLevelUp";
			pageSoulEssenceUpgradeOptions2.isBlockJump = SourcePageBlockJump();
			UIManager.Open<PageSoulEssenceUpgrade>(pageSoulEssenceUpgradeOptions2);
		}
	}

	private async UniTask _OpenAccessoryStrengthWithBlur(PageAccessorySoulEssenceEquipment source)
	{
		m_isOpeningAccessoryStrength = true;
		m_strengthCaptureCancelled = false;
		m_strengthBlurTargetId = 0;
		int accessoryGuid = m_param.guid;
		ulong heroGuid = m_param.selectHero;
		bool blockJump = SourcePageBlockJump();
		try
		{
			Camera uiCamera = CameraManager.uiCamera;
			if (!uiCamera || !uiCamera.isActiveAndEnabled || !source.gameObject || !source.isShowed)
			{
				return;
			}
			m_strengthBlurTexture = RTManager.Get(ERTTier.Tier4, "pageAccessoryStrength", temp: true, -1, RenderTextureFormat.RGB565);
			m_strengthCaptureCompletion = new UniTaskCompletionSource<bool>();
			if (m_onStrengthBlurCaptured == null)
			{
				m_onStrengthBlurCaptured = _OnStrengthBlurCaptured;
			}
			UniversalRenderPipeline.CaptureFrame(uiCamera, m_strengthBlurTexture, _capture3D: false, _linear: false, m_onStrengthBlurCaptured);
			(bool, bool) tuple = await m_strengthCaptureCompletion.Task.TimeoutWithoutException(TimeSpan.FromSeconds(3.0), DelayType.Realtime);
			_ = tuple.Item1;
			if (!tuple.Item1 && tuple.Item2 && !m_strengthCaptureCancelled && (bool)source.gameObject && source.isShowed && (source.isOnTop || UIManager.GetTopPage(EUIGroup.Stack) == source) && m_param.itemType == 15 && m_param.guid == accessoryGuid && m_param.selectHero == heroGuid)
			{
				source.RecordAccessoryStrengthSelectGuid((ulong)accessoryGuid);
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("accessoryId", accessoryGuid);
				luaOptions.table.Set("isShowBg", value: true);
				if (blockJump)
				{
					luaOptions.table.Set("notShowAccess", value: true);
				}
				if (m_prepareStrengthBlur == null)
				{
					m_prepareStrengthBlur = _PrepareStrengthBlur;
				}
				if (m_onStrengthOpened == null)
				{
					m_onStrengthOpened = _OnStrengthOpened;
				}
				if (m_onBeforeStrengthBlurRender == null)
				{
					m_onBeforeStrengthBlurRender = _OnBeforeStrengthBlurRender;
				}
				luaOptions.table.Set("prepareStrengthBlur", m_prepareStrengthBlur);
				m_strengthOpenOptions = luaOptions;
				RenderPipelineManager.beginCameraRendering += m_onBeforeStrengthBlurRender;
				m_strengthOpenCompletion = new UniTaskCompletionSource<bool>();
				UIManager.Open("pageAccessoryStrength", luaOptions, m_onStrengthOpened);
				if (await m_strengthOpenCompletion.Task && !m_strengthCaptureCancelled && m_strengthBlurTexture != null)
				{
					_PrepareStrengthBlur();
				}
			}
		}
		finally
		{
			RenderPipelineManager.beginCameraRendering -= m_onBeforeStrengthBlurRender;
			m_strengthOpenOptions = null;
			m_strengthBlurTargetId = 0;
			m_strengthCaptureCompletion = null;
			m_strengthOpenCompletion = null;
			if (m_strengthBlurTexture != null)
			{
				List<UniversalRenderPipeline.CaptureParameter> captureParameters = UniversalRenderPipeline.captureParameters;
				for (int num = captureParameters.Count - 1; num >= 0; num--)
				{
					if (captureParameters.get_Item(num).target == m_strengthBlurTexture)
					{
						captureParameters.RemoveAt(num);
					}
				}
				RTManager.Release(ref m_strengthBlurTexture);
			}
			m_isOpeningAccessoryStrength = false;
		}
	}

	private void _OnStrengthBlurCaptured()
	{
		m_strengthCaptureCompletion?.TrySetResult(result: true);
	}

	private void _PrepareStrengthBlur()
	{
		LuaPage page = UIManager.GetPage<LuaPage>("pageAccessoryStrength");
		if (page == null || !page.blurBackground)
		{
			throw new InvalidOperationException("Accessory strength blur background is missing.");
		}
		if (m_strengthCaptureCancelled || page.options != m_strengthOpenOptions)
		{
			throw new InvalidOperationException("Accessory strength background capture was cancelled.");
		}
		int instanceID = page.gameObject.GetInstanceID();
		if (m_strengthBlurTexture == null)
		{
			if (m_strengthBlurTargetId != instanceID)
			{
				throw new InvalidOperationException("Accessory strength background capture is missing.");
			}
			return;
		}
		UnityAction unityAction = _CancelDefaultStrengthBlurCapture(page);
		BlurBackgroundFeatureStack.UpdateStaticBlur();
		BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(instanceID);
		m_strengthBlurTexture.name = instanceID.ToString();
		BlurBackgroundFeatureStack.GetRenderTexture(instanceID, m_strengthBlurTexture);
		m_strengthBlurTexture = null;
		m_strengthBlurTargetId = instanceID;
		BlurBackgroundFeatureStack.UpdateStaticBlur(page.blurBackground);
		unityAction?.Invoke();
		RenderPipelineManager.beginCameraRendering -= m_onBeforeStrengthBlurRender;
	}

	private void _OnBeforeStrengthBlurRender(ScriptableRenderContext context, Camera camera)
	{
		if (!m_strengthCaptureCancelled)
		{
			LuaPage page = UIManager.GetPage<LuaPage>("pageAccessoryStrength");
			if (page != null && page.options == m_strengthOpenOptions && (bool)page.gameObject && (bool)page.blurBackground)
			{
				_PrepareStrengthBlur();
			}
		}
	}

	private UnityAction _CancelDefaultStrengthBlurCapture(LuaPage target)
	{
		int instanceID = target.gameObject.GetInstanceID();
		if (!BlurBackgroundFeatureStack.IsRenderTextureExists(instanceID))
		{
			return null;
		}
		RenderTexture renderTexture = BlurBackgroundFeatureStack.GetRenderTexture(instanceID);
		Page parentPage = GetParentPage();
		if (parentPage != null && (bool)parentPage.gameObject && BlurBackgroundFeatureStack.IsRenderTextureExists(parentPage.gameObject.GetInstanceID()) && BlurBackgroundFeatureStack.GetRenderTexture(parentPage.gameObject.GetInstanceID()) == renderTexture)
		{
			return null;
		}
		UnityAction result = null;
		List<UniversalRenderPipeline.CaptureParameter> captureParameters = UniversalRenderPipeline.captureParameters;
		for (int num = captureParameters.Count - 1; num >= 0; num--)
		{
			UniversalRenderPipeline.CaptureParameter captureParameter = captureParameters.get_Item(num);
			if (captureParameter.target == renderTexture && captureParameter.camera == CameraManager.uiCamera && !captureParameter.is3D && captureParameter.ignoreUITop)
			{
				result = captureParameter.onCapture;
				captureParameters.RemoveAt(num);
			}
		}
		return result;
	}

	private void _OnStrengthOpened(bool result)
	{
		m_strengthOpenCompletion?.TrySetResult(result);
	}

	private void _OnClickChaKan()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("id", m_param.itemId);
		UIManager.Open("pageSoulEssenceInfo", luaOptions);
	}

	private void _PlayBgAnim(bool isFadeIn)
	{
		foreach (AnimationState item in m_aniTipsSwitch)
		{
			m_aniTipsSwitch.Stop(item.name);
			item.time = 0f;
		}
		m_aniTipsSwitch.Play(isFadeIn ? "anim_accessoryTipsCompare_module_in" : "anim_accessoryTipsCompare_module_out");
	}
}
