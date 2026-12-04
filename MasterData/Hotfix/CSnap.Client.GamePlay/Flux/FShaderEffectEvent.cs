using CSnap.Client;
using UnityEngine;

namespace Flux;

[FEvent("Effect/ShaderEffect", typeof(FShaderEffectTrack))]
public class FShaderEffectEvent : FEvent
{
	[SerializeField]
	public FOuterSetShaderEffectData Data;
}
