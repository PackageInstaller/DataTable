using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXWarheadExtension")]
public class VFXWarheadExtension : VFXExtensionBase
{
	public Renderer[] targets;

	public void OnHit()
	{
		if (targets != null)
		{
			Renderer[] array = targets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
		}
	}

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (targets != null)
		{
			Renderer[] array = targets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
		}
	}

	public override void OnDispose()
	{
	}
}
