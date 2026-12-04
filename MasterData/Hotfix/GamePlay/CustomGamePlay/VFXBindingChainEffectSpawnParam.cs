using UnityEngine;

namespace CustomGamePlay;

[PreallocateVFXParam(10)]
public class VFXBindingChainEffectSpawnParam : VFXBaseSpawnParam
{
	public uint startEntityId;

	public uint endEntityId;

	public Transform? StartPointTrans;

	public Transform? EndPointTrans;

	public override void Reset()
	{
		base.Reset();
		startEntityId = 0u;
		endEntityId = 0u;
		StartPointTrans = null;
		EndPointTrans = null;
	}
}
