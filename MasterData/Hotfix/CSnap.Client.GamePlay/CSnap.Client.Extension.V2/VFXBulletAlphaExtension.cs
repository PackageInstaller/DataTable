using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXBulletAlphaExtension")]
public class VFXBulletAlphaExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public BulletAlphaItem[] items;

	public override int Priority => 10;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items != null)
		{
			BulletAlphaItem[] array = items;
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
			BulletAlphaItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDispose();
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (items != null)
		{
			BulletAlphaItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnUpdate(deltaTime);
			}
		}
	}
}
