using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXBulletStartPosExtension")]
public class VFXBulletStartPosExtension : VFXExtensionBase
{
	public BulletStartPosItem[] items;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items != null)
		{
			BulletStartPosItem[] array = items;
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
			BulletStartPosItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDispose();
			}
		}
	}
}
