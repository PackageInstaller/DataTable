using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(100)]
public class FxBehavior : SkillBehaviorBase
{
	private ConfigFxBehaviorData m_data;

	private EntityHandle m_unit;

	private int m_intParam1;

	private int m_intParam2;

	private int m_intParam3;

	private int m_intParam4;

	private int m_intParam5;

	private float m_floatParam1;

	private bool m_boolParam1;

	private string m_stringParam1 = string.Empty;

	private EFxBehaviorType m_fxBehaviorType;

	private Color m_colorParam = Color.black;

	private MyCurve m_curve1;

	private MyCurve m_curve2;

	private static readonly int _G_Darken_Params = Shader.PropertyToID("_G_Darken_Params");

	private static readonly int _G_Darken_Color = Shader.PropertyToID("_G_Darken_Color");

	private Vector4 m_defaultColor;

	private float m_defaultFactor;

	private bool m_hasTime;

	private ISkillBehavior _skillBehaviorImplementation;

	private RenderBevAgent m_renderBev;

	private int m_startFrame;

	private int m_curFrame;

	private int sceneDarkenIndex;

	private bool m_isHideUIActive;

	private HashSet<GameObject> m_hidden2DUIObjects;

	private PageStoryFreedom m_hiddenFreedomDialogPage;

	private bool m_isListeningFreedomDialogPageOpened;

	private IEventDispatcher<EUIStatus>.Listener m_onFreedomDialogPageOpened;

	private const string BattleDialogModuleName = "moduleBattleDialog";

	private const string BossHpModuleName = "moduleBossHpList";

	private const string BattleComboModuleName = "moduleBattleCombo";

	private const string BattleComboMobileModuleName = "moduleBattleComboMobile";

	private const string BattleTextInfoModuleName = "moduleBattleTextInfo";

	private const string BattleEffectModuleName = "moduleBattleEffect";

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "FxBehavior";

	public new int behaviorIndex { get; set; }

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigFxBehaviorData>();
		m_unit = unit;
		m_fxBehaviorType = m_data.fxBehaviorType;
		m_intParam1 = m_data.intParam1;
		m_intParam2 = m_data.intParam2;
		m_intParam3 = m_data.intParam3;
		m_intParam4 = m_data.intParam4;
		m_intParam5 = m_data.intParam5;
		m_isHideUIActive = false;
		m_floatParam1 = m_data.floatParam1;
		m_boolParam1 = m_data.boolParam1;
		m_stringParam1 = m_data.stringParam1;
		m_colorParam = new Color(m_data.paramVector3.x, m_data.paramVector3.y, m_data.paramVector3.z, 1f);
		m_curve1 = m_data.animationCurve1.ToMyCurve();
		m_curve2 = m_data.animationCurve2.ToMyCurve();
	}

	public override void Start()
	{
		base.Start();
		if (m_fxBehaviorType == EFxBehaviorType.Dimming)
		{
			m_defaultFactor = 0f;
			m_defaultColor = Vector4.one;
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideWeapon)
		{
			using (WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>())
			{
				weaponActiveTransmitArgs.hideEffect = m_intParam1 == 1;
				weaponActiveTransmitArgs.show = false;
				weaponActiveTransmitArgs.weaponIndex = m_intParam2;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideUnit)
		{
			EntityHandle unit = m_unit;
			if (unit == null)
			{
				return;
			}
			m_renderBev = unit.GetEntity<AliveEntity>().model.agentProxy.Get<RenderBevAgent>();
			m_startFrame = 0;
			m_hasTime = m_intParam1 >= 1 && m_intParam2 > 1;
			if (m_hasTime)
			{
				m_unit.entity.Invoke((float d) =>
				{
					m_renderBev.CancelFade(ERenderLayer.FxBehavior);
				}, (float)m_intParam2 * 0.001f);
			}
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.ShowWeapon)
		{
			using (WeaponActiveTransmitArgs weaponActiveTransmitArgs2 = ClassManager.Get<WeaponActiveTransmitArgs>())
			{
				weaponActiveTransmitArgs2.hideEffect = m_intParam1 == 1;
				weaponActiveTransmitArgs2.show = true;
				weaponActiveTransmitArgs2.weaponIndex = m_intParam2;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs2);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.SceneDarken)
		{
			sceneDarkenIndex = GlobalEffectManager.FadeInSceneDarken(m_intParam4, m_curve1, m_intParam1, m_colorParam, m_floatParam1);
			int index = sceneDarkenIndex;
			if (!m_boolParam1)
			{
				int num = m_intParam3;
				if (num < 0)
				{
					num = (int)((float)m_data.frameCount * TimeManager.fixedDeltaTime * 1000f);
				}
				TimerMgr.instance.Once((float d) =>
				{
					GlobalEffectManager.FadeOutSceneDarken(index, m_curve2, m_intParam2);
				}, (float)num * 0.001f);
			}
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.WeaponChangeBindPoint)
		{
			using (WeaponChangeBindPointTransmitArgs weaponChangeBindPointTransmitArgs = ClassManager.Get<WeaponChangeBindPointTransmitArgs>())
			{
				weaponChangeBindPointTransmitArgs.reset = false;
				weaponChangeBindPointTransmitArgs.weaponIndex = m_intParam2;
				weaponChangeBindPointTransmitArgs.bindPoint = m_stringParam1;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponBindPoint, weaponChangeBindPointTransmitArgs);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.UICharging)
		{
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_unit.entity.data.entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.UIChargingSkill;
			skillUIEventInfo.skillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.chargeCount = m_data.chargingCount;
			skillUIEventInfo.curIndex = m_data.chargingIndex;
			skillUIEventInfo.chargeProcess = 0f;
			skillUIEventInfo.chargeStatus = EChargingSkillStatus.Start;
			skillUIEventInfo.configId = m_unit.entity.data.configId;
			skillUIEventInfo.entityType = m_unit.entity.data.entityType;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.BoneShaker)
		{
			using (BoneShakeTransmitArgs boneShakeTransmitArgs = ClassManager.Get<BoneShakeTransmitArgs>())
			{
				boneShakeTransmitArgs.dir = m_unit.entity.data.transform.TransformDirection(m_data.paramVector3);
				boneShakeTransmitArgs.shakeTime = (float)m_intParam2 / 1000f;
				boneShakeTransmitArgs.shakeRange = m_floatParam1;
				boneShakeTransmitArgs.bodyPart = (EBodyPart)m_intParam1;
				m_unit?.entity.Transmit(ETransmitType.BoneShaker, boneShakeTransmitArgs);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideUI)
		{
			m_isHideUIActive = true;
			Set2DUIVisible(show: false);
		}
	}

	private float smoothstep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (m_fxBehaviorType == EFxBehaviorType.Dimming)
		{
			float value = (float)(frame - m_data.startFrame + 1) / (float)m_data.frameCount;
			value = Mathf.Clamp01(value);
			float num = Mathf.Clamp01((float)m_intParam1 / 10f);
			float value2 = smoothstep(0f, (1f - num) * 0.5f, value) * smoothstep(1f, 1f - (1f - num) * 0.5f, value);
			Shader.SetGlobalFloat(_G_Darken_Params, value2);
			Shader.SetGlobalColor(_G_Darken_Color, m_colorParam);
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideUnit)
		{
			float num2 = 0f;
			num2 = ((m_intParam3 == 0) ? 0f : Mathf.Max(0f, 1f - 1f * (float)(frame - m_data.startFrame) / (float)m_intParam3));
			m_renderBev.ApplyFade(num2, ERenderLayer.FxBehavior);
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideWeapon)
		{
			using (WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>())
			{
				weaponActiveTransmitArgs.hideEffect = m_intParam1 == 1;
				weaponActiveTransmitArgs.show = false;
				weaponActiveTransmitArgs.weaponIndex = m_intParam2;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.UICharging)
		{
			m_curFrame = frame;
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_unit.entity.data.entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.UIChargingSkill;
			skillUIEventInfo.skillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.chargeCount = m_data.chargingCount;
			skillUIEventInfo.curIndex = m_data.chargingIndex;
			skillUIEventInfo.chargeProcess = (float)(frame - ((ISkillBehavior)this).startFrame) / (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame);
			skillUIEventInfo.chargeStatus = EChargingSkillStatus.Update;
			skillUIEventInfo.configId = m_unit.entity.data.configId;
			skillUIEventInfo.entityType = m_unit.entity.data.entityType;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		}
	}

	private bool HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag flag)
	{
		return ((uint)m_intParam5 & (uint)flag) != 0;
	}

	private void Set2DUIVisible(bool show)
	{
		if (show)
		{
			SetFreedomDialogVisible(show: true);
			if (m_hidden2DUIObjects != null)
			{
				foreach (GameObject hidden2DUIObject in m_hidden2DUIObjects)
				{
					if (hidden2DUIObject != null && !hidden2DUIObject.activeSelf)
					{
						hidden2DUIObject.SetActive(value: true);
					}
				}
				m_hidden2DUIObjects.Clear();
			}
			if (HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.CameraCullingMask))
			{
				CameraManager.SetUIVisibleByCameraCulling(b: true);
			}
		}
		else
		{
			if (!HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.Enabled))
			{
				return;
			}
			ScriptablePageMode scriptablePageMode = UIManager.GetGroup(EUIGroup.Stack)?.showedTop;
			UIModulesCtrl uIModulesCtrl = scriptablePageMode?.page?.moduleCtrl;
			bool flag = HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.StoryDialogue);
			if (flag)
			{
				SetFreedomDialogVisible(show: false);
			}
			if (uIModulesCtrl?.curModules != null && scriptablePageMode.page.isShowed)
			{
				if (HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.BattleResource))
				{
					HideChargingSkillModules(uIModulesCtrl);
				}
				if (flag)
				{
					HideSubModule(uIModulesCtrl, "moduleBattleDialog");
				}
				if (HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.BossHp))
				{
					HideSubModule(uIModulesCtrl, "moduleBossHpList");
				}
				if (HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.BattleFeedback))
				{
					HideSubModule(uIModulesCtrl, "moduleBattleCombo");
					HideSubModule(uIModulesCtrl, "moduleBattleComboMobile");
					HideSubModule(uIModulesCtrl, "moduleBattleTextInfo");
					HideSubModule(uIModulesCtrl, "moduleBattleEffect");
				}
			}
			if (HasHide2DUIFlag(SkillTimelineData.EHide2DUIFlag.CameraCullingMask))
			{
				CameraManager.SetUIVisibleByCameraCulling(b: false);
			}
		}
	}

	private void HideChargingSkillModules(UIModulesCtrl moduleCtrl)
	{
		if (moduleCtrl?.curModules == null)
		{
			return;
		}
		foreach (KeyValuePair<string, UISubModule> curModule in moduleCtrl.curModules)
		{
			UISubModule value = curModule.Value;
			if (value?.script is ModuleChargingSkillBase)
			{
				HideUIObject(value.obj);
			}
			if (value?.script?.moduleCtrl != null)
			{
				HideChargingSkillModules(value.script.moduleCtrl);
			}
		}
	}

	private void HideSubModule(UIModulesCtrl moduleCtrl, string moduleName)
	{
		HideUIObject(moduleCtrl.GetSubModule(moduleName)?.obj);
	}

	private void SetFreedomDialogVisible(bool show)
	{
		if (show)
		{
			if (m_isListeningFreedomDialogPageOpened)
			{
				UIManager.UnregisterEvent(EUIStatus.Opened, m_onFreedomDialogPageOpened);
				m_isListeningFreedomDialogPageOpened = false;
			}
			if (UIManager.GetPage("dialogFreedomWindow_NewStory") == m_hiddenFreedomDialogPage && m_hiddenFreedomDialogPage?.gameObject != null && m_hiddenFreedomDialogPage.isShowed && !m_hiddenFreedomDialogPage.gameObject.activeSelf)
			{
				m_hiddenFreedomDialogPage.gameObject.SetActive(value: true);
			}
			m_hiddenFreedomDialogPage = null;
			return;
		}
		if (!m_isListeningFreedomDialogPageOpened)
		{
			if (m_onFreedomDialogPageOpened == null)
			{
				m_onFreedomDialogPageOpened = OnFreedomDialogPageOpened;
			}
			UIManager.RegisterEvent(EUIStatus.Opened, m_onFreedomDialogPageOpened);
			m_isListeningFreedomDialogPageOpened = true;
		}
		HideFreedomDialogPage();
	}

	private void OnFreedomDialogPageOpened(EUIStatus status, VarList args)
	{
		if (status == EUIStatus.Opened && args.GetString(0) == "dialogFreedomWindow_NewStory")
		{
			HideFreedomDialogPage();
		}
	}

	private void HideFreedomDialogPage()
	{
		PageStoryFreedom pageStoryFreedom = UIManager.GetPage("dialogFreedomWindow_NewStory") as PageStoryFreedom;
		if (!(pageStoryFreedom?.gameObject == null) && pageStoryFreedom.isShowed && pageStoryFreedom.gameObject.activeSelf)
		{
			m_hiddenFreedomDialogPage = pageStoryFreedom;
			pageStoryFreedom.gameObject.SetActive(value: false);
		}
	}

	private void HideUIObject(GameObject obj)
	{
		if (!(obj == null) && obj.activeSelf)
		{
			if (m_hidden2DUIObjects == null)
			{
				m_hidden2DUIObjects = new HashSet<GameObject>();
			}
			if (m_hidden2DUIObjects.Add(obj))
			{
				obj.SetActive(value: false);
			}
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		if (m_fxBehaviorType == EFxBehaviorType.Dimming)
		{
			Shader.SetGlobalFloat(_G_Darken_Params, m_defaultFactor);
			Shader.SetGlobalColor(_G_Darken_Color, m_defaultColor);
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideUI)
		{
			if (m_isHideUIActive)
			{
				Set2DUIVisible(show: true);
				m_isHideUIActive = false;
			}
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.HideUnit)
		{
			m_renderBev.CancelFade(ERenderLayer.FxBehavior);
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.SceneDarken)
		{
			if (m_boolParam1)
			{
				GlobalEffectManager.FadeOutSceneDarken(sceneDarkenIndex, m_curve2, m_intParam2);
			}
			return;
		}
		if (m_fxBehaviorType == EFxBehaviorType.WeaponChangeBindPoint)
		{
			using (WeaponChangeBindPointTransmitArgs weaponChangeBindPointTransmitArgs = ClassManager.Get<WeaponChangeBindPointTransmitArgs>())
			{
				weaponChangeBindPointTransmitArgs.reset = true;
				weaponChangeBindPointTransmitArgs.weaponIndex = m_intParam2;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponBindPoint, weaponChangeBindPointTransmitArgs);
				return;
			}
		}
		if (m_fxBehaviorType == EFxBehaviorType.UICharging)
		{
			SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
			skillUIEventInfo.entityId = m_unit.entity.data.entityId;
			skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.UIChargingSkill;
			skillUIEventInfo.chargeCount = m_data.chargingCount;
			skillUIEventInfo.curIndex = m_data.chargingIndex;
			skillUIEventInfo.skillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.chargeProcess = 1f;
			if (subSkillPlayer.GetCurrentFrame() >= ((ISkillBehavior)this).endFrame)
			{
				skillUIEventInfo.chargeStatus = EChargingSkillStatus.End;
			}
			else
			{
				skillUIEventInfo.chargeStatus = EChargingSkillStatus.Stop;
			}
			skillUIEventInfo.configId = m_unit.entity.data.configId;
			skillUIEventInfo.entityType = m_unit.entity.data.entityType;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		((ISkillBehavior)this).isStart = false;
		if (m_isHideUIActive)
		{
			Set2DUIVisible(show: true);
			m_isHideUIActive = false;
		}
		if (m_renderBev != null)
		{
			m_renderBev.CancelFade(ERenderLayer.FxBehavior);
			m_renderBev = null;
		}
	}
}
