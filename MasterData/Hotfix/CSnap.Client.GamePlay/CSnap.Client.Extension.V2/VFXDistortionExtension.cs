using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXDistortionExtension")]
public class VFXDistortionExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public DistortionItem[] items;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items != null)
		{
			DistortionItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInit(owner, spawnParam);
			}
		}
	}

	public override void OnDispose()
	{
		if (items != null)
		{
			DistortionItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDispose();
			}
		}
	}

	public void OnUpdate(float delta)
	{
		if (items != null)
		{
			DistortionItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnUpdate(delta);
			}
		}
	}
}
