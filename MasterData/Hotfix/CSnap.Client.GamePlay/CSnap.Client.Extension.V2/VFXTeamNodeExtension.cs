using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXTeamNodeExtension")]
public class VFXTeamNodeExtension : VFXExtensionBase
{
	public TeamNodeItem[] items;

	public override int Priority => -1000;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items.Length != 0)
		{
			VFXSpawnerTeamFlag vFXSpawnerTeamFlag = VFXHelper.GetVFXSpawnerTeamFlag(owner.SpawnWorld, spawnParam);
			TeamNodeItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInit(owner, spawnParam, vFXSpawnerTeamFlag);
			}
			owner.ReplayVFX();
		}
	}

	public override void OnDispose()
	{
	}
}
