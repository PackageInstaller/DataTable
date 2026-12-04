using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.ShaderEffectDurationEvent, typeof(LogicTimelineShaderEffectDurationTrack), 10)]
public class TimelineShaderEffectDurationEvent : LogicTimelineDurationEventBase
{
	public TimelineShaderEffectDurationEventParam Param;

	private uint EffectHandle;

	private IShaderEffectAbilityHolder ShaderEffectHolder;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineShaderEffectDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineShaderEffectDurationEvent>();
		oneObject.Param = Param;
		return oneObject;
	}

	protected override void OnTrigger(float timeSinceTrigger)
	{
		EffectHandle = 0u;
		ShaderEffectHolder = null;
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null)
		{
			ShaderEffectHolder = entity.GetEntityActor<IEntityActor>() as IShaderEffectAbilityHolder;
			if (ShaderEffectHolder != null)
			{
				EffectHandle = ShaderEffectHolder.OuterSetShaderEffectAbility(Param);
			}
		}
	}

	protected override void OnFinish()
	{
		if (ShaderEffectHolder != null)
		{
			ShaderEffectHolder.AddRemovalShaderEffectAbility(EffectHandle);
		}
		ShaderEffectHolder = null;
		EffectHandle = 0u;
	}

	public override void OnReset()
	{
		base.OnReset();
		Param = default;
		ShaderEffectHolder = null;
		EffectHandle = 0u;
	}
}
