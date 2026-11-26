using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Effect")]
[Name("创建特效", 0)]
[Description("创建特效指定到entity的对应位置")]
public class CreateDynamicEffect : ActionTask
{
	[Name("特效绑定entity", 0)]
	public new BBParameter<EntityWrap> entity;

	[Name("特效偏移", 0)]
	public BBParameter<Vector3> offset;

	[Name("特效持续时间", 0)]
	public BBParameter<float> duration;

	[Name("特效绑定类型", 0)]
	public BBParameter<EEffectBindType> bindType = EEffectBindType.Local;

	[Name("是否是切人特效", 0)]
	public BBParameter<bool> isSwitchEffect = false;

	[Name("是否是退场特效", 0)]
	public BBParameter<bool> isSwitchExit = false;

	private int m_EffectRid;

	[Name("特效名字", 0)]
	public BBParameter<string> effectKey;

	private int m_callId;

	protected override void OnExecute()
	{
		if (m_EffectRid != 0)
		{
			EndAction(success: false);
			return;
		}
		if (unitId != 0)
		{
			CreateUnitEffect();
			return;
		}
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		if (entity.value.entity == null)
		{
			EndAction(success: false);
			return;
		}
		if (duration == null)
		{
			EndAction(success: false);
			return;
		}
		if (effectKey == null || string.IsNullOrEmpty(effectKey.value))
		{
			EndAction(success: true);
			return;
		}
		CreateEntityEffect(entity.value.entity);
		EndAction();
	}

	private void ClearEffect(float d)
	{
		m_EffectRid = 0;
		TimerMgr.instance.Stop(m_callId);
		m_callId = 0;
	}

	private void CreateEntityEffect(EntityHandle entityHandle)
	{
		EEffectBindType eEffectBindType = ((bindType == null) ? EEffectBindType.Local : bindType.value);
		m_EffectRid = PresentationUtility.SyncMediaPackPlay(entityHandle, effectKey.value, duration.value, eEffectBindType, offset.value);
		if (!isSwitchEffect.isNoneOrNull && isSwitchEffect.value)
		{
			HeroEntity heroEntity = entityHandle.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				heroEntity.data.SetSwitchEffectId(m_EffectRid);
				GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
				graduallyFadeArgs.duration = 0.4f;
				graduallyFadeArgs.resetProgress = true;
				graduallyFadeArgs.visible = !isSwitchExit.value;
				heroEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
				ClassManager.Free(graduallyFadeArgs);
			}
		}
		TimerMgr.instance.Stop(m_callId);
		m_callId = TimerMgr.instance.Once(ClearEffect, duration.value);
	}

	private void CreateUnitEffect()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			EndAction(success: false);
			return;
		}
		if (worldUnit.WorldInstance is WorldEntity worldEntity)
		{
			CreateEntityEffect(EntityManager.GetAliveEntity(worldEntity.data.entityId));
		}
		EndAction();
	}
}
