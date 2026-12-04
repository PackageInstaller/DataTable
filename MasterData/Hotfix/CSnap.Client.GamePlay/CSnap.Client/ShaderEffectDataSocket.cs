using System.Collections.Generic;
using CSnap.Gameplay;
using CustomGamePlay;

namespace CSnap.Client;

public class ShaderEffectDataSocket : EntityActorLogicSocket
{
	public List<FOuterSetShaderEffectDataSO> EffectDataSo;

	private FShaderEffectHandle EffectHandle;

	private IShaderEffectHolder ShaderEffectHolder;

	private void PlayEntranceVFX()
	{
		EffectHandle = default;
		ShaderEffectHolder = null;
		ShaderEffectHolder = EntityActor as IShaderEffectHolder;
		if (ShaderEffectHolder != null)
		{
			FOuterSetShaderEffectDataSO fOuterSetShaderEffectDataSO = EffectDataSo.Find((FOuterSetShaderEffectDataSO x) => x.Data.EffectType == EffectType.Entrance);
			if (!(fOuterSetShaderEffectDataSO == null))
			{
				EffectHandle = ShaderEffectHolder.OuterSetShaderEffect(fOuterSetShaderEffectDataSO.Data);
			}
		}
	}

	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
		_ = ShaderEffectHolder;
	}

	public void PlayMaterialEffect(EMaterialEffectType effectType, string param)
	{
		if (effectType == EMaterialEffectType.EntranceEffect)
		{
			PlayEntranceVFX();
		}
	}
}
