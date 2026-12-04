using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXLaserExtension")]
public class VFXLaserExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public LaserItem[] items;

	public void SetStartPointAndEndPoint(Vector3 start, Vector3 end)
	{
		if (items != null)
		{
			LaserItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetStartPointAndEndPoint(start, end);
			}
		}
	}

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items != null)
		{
			LaserItem[] array = items;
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
			LaserItem[] array = items;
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
			LaserItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnUpdate(delta);
			}
		}
	}
}
