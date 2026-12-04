using System;
using CSnap.Core;
using Flux;

namespace CSnap.Client;

[Serializable]
public class XCShaderEffectEvent : XCEvent
{
	public FOuterSetShaderEffectData Data;

	private FShaderEffectHandle EffectHandle;

	private IShaderEffectHolder ShaderEffectHolder;

	public XCShaderEffectEvent(FShaderEffectEvent fshaderEffectEvent)
	{
		Data = fshaderEffectEvent.Data;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		EffectHandle = default;
		ShaderEffectHolder = null;
		if (skillOwner.OwnerEntity != null)
		{
			ShaderEffectHolder = skillOwner.OwnerEntity.GetEntityActor<IEntityActor>() as IShaderEffectHolder;
			if (ShaderEffectHolder != null)
			{
				EffectHandle = ShaderEffectHolder.OuterSetShaderEffect(Data);
			}
		}
	}

	public override void OnFinish()
	{
		if (ShaderEffectHolder != null)
		{
			ShaderEffectHolder.AddRemovalShaderEffect(EffectHandle);
		}
		base.OnFinish();
	}
}
