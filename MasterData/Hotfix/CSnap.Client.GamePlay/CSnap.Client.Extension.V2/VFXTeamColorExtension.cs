using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXTeamColorExtension")]
public class VFXTeamColorExtension : VFXExtensionBase
{
	public TeamColorItem[] items;

	private VFXBaseSpawnParam _spawnParam;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		_spawnParam = spawnParam;
		if (items.Length != 0)
		{
			VFXSpawnerTeamFlag vFXSpawnerTeamFlag = VFXHelper.GetVFXSpawnerTeamFlag(owner.SpawnWorld, spawnParam);
			TeamColorItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInit(owner, spawnParam, vFXSpawnerTeamFlag);
			}
		}
	}

	public void SetSideViewCullEffect(bool active)
	{
		if (items.Length != 0)
		{
			TeamColorItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetSideViewCullEffect(active);
			}
		}
	}

	public override void OnDispose()
	{
	}
}
