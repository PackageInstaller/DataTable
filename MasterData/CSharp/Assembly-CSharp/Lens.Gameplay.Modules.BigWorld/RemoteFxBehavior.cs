using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RemoteFxBehavior : SkillBehaviorBase
{
	private ConfigFxBehaviorData m_data;

	private EntityHandle m_unit;

	private int m_intParam1;

	private int m_intParam2;

	private int m_intParam3;

	private string m_stringParam1 = string.Empty;

	private EFxBehaviorType m_fxBehaviorType;

	private Color m_colorParam = Color.black;

	private int _G_Darken_Params;

	private int _G_Darken_Color;

	private Vector4 m_defaultColor;

	private float m_defaultFactor;

	private bool m_hasTime;

	private ISkillBehavior _skillBehaviorImplementation;

	private RenderBevAgent m_renderBev;

	private int m_startFrame;

	private int m_curFrame;

	private int sceneDarkenIndex;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_data = data.ReadAs<ConfigFxBehaviorData>();
		m_unit = unit;
		if (m_unit.entity is AliveEntity aliveEntity)
		{
			m_renderBev = aliveEntity.avatarBehaviour.renderBev;
		}
		m_fxBehaviorType = m_data.fxBehaviorType;
		m_intParam1 = m_data.intParam1;
		m_intParam2 = m_data.intParam2;
		m_intParam3 = m_data.intParam3;
		m_stringParam1 = m_data.stringParam1;
		m_colorParam = new Color(m_data.paramVector3.x, m_data.paramVector3.y, m_data.paramVector3.z, 1f);
		_G_Darken_Params = Shader.PropertyToID("_G_Darken_Params");
		_G_Darken_Color = Shader.PropertyToID("_G_Darken_Color");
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
			if (!(m_unit.entity is AliveEntity))
			{
				return;
			}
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
		if (m_fxBehaviorType != EFxBehaviorType.WeaponChangeBindPoint)
		{
			return;
		}
		using WeaponChangeBindPointTransmitArgs weaponChangeBindPointTransmitArgs = ClassManager.Get<WeaponChangeBindPointTransmitArgs>();
		weaponChangeBindPointTransmitArgs.reset = false;
		weaponChangeBindPointTransmitArgs.weaponIndex = m_intParam2;
		weaponChangeBindPointTransmitArgs.bindPoint = m_stringParam1;
		m_unit.entity.Transmit(ETransmitType.ChangeWeaponBindPoint, weaponChangeBindPointTransmitArgs);
	}

	private float smoothstep(float a, float b, float x)
	{
		float num = Mathf.Clamp01((x - a) / (b - a));
		return num * num * (3f - 2f * num);
	}

	public override void Update(int frame)
	{
		base.Update(frame);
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
			float num2 = 0f;
			num2 = ((m_intParam3 == 0) ? 0f : Mathf.Max(0f, 1f - 1f * (float)m_startFrame / (float)m_intParam3));
			m_renderBev.ApplyFade(num2, ERenderLayer.FxBehavior);
			m_startFrame++;
		}
		else
		{
			_ = m_fxBehaviorType;
			_ = 6;
		}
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
			skillUIEventInfo.chargeCount = m_data.chargingCount;
			skillUIEventInfo.curIndex = m_data.chargingIndex;
			skillUIEventInfo.curSkillId = ((ISkillBehavior)this).skillId;
			skillUIEventInfo.chargeProcess = (float)(frame - ((ISkillBehavior)this).startFrame) / (float)(((ISkillBehavior)this).endFrame - ((ISkillBehavior)this).startFrame);
			skillUIEventInfo.chargeStatus = EChargingSkillStatus.Update;
			skillUIEventInfo.configId = m_unit.entity.data.configId;
			skillUIEventInfo.entityType = m_unit.entity.data.entityType;
			VarList varList = VarList.Get();
			varList.AddObject(skillUIEventInfo);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
		}
	}

	public override void End()
	{
		base.End();
		if (m_fxBehaviorType == EFxBehaviorType.Dimming)
		{
			Shader.SetGlobalFloat(_G_Darken_Params, m_defaultFactor);
			Shader.SetGlobalColor(_G_Darken_Color, m_defaultColor);
		}
		else if (m_fxBehaviorType == EFxBehaviorType.HideUnit)
		{
			m_renderBev.CancelFade(ERenderLayer.FxBehavior);
		}
		else if (m_fxBehaviorType == EFxBehaviorType.WeaponChangeBindPoint)
		{
			using (WeaponChangeBindPointTransmitArgs weaponChangeBindPointTransmitArgs = ClassManager.Get<WeaponChangeBindPointTransmitArgs>())
			{
				weaponChangeBindPointTransmitArgs.reset = true;
				weaponChangeBindPointTransmitArgs.weaponIndex = m_intParam2;
				m_unit.entity.Transmit(ETransmitType.ChangeWeaponBindPoint, weaponChangeBindPointTransmitArgs);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		((ISkillBehavior)this).isStart = false;
		if (m_renderBev != null)
		{
			m_renderBev.CancelFade(ERenderLayer.FxBehavior);
			m_renderBev = null;
		}
	}
}
