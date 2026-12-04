using System;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class TeamNodeItem : VFXExtensionItemBase
{
	public GameObject node;

	public VFXSpawnerTeamFlag flag;

	public void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam, VFXSpawnerTeamFlag teamFlag)
	{
		base.OnInit(owner, spawnParam);
		using (new AutoProfiler("TeamNodeItem.OnInit"))
		{
			bool active = CheckNodeVisible(teamFlag, flag);
			if (!(node == null))
			{
				node.SetActive(active);
			}
		}
	}

	private bool CheckNodeVisible(VFXSpawnerTeamFlag teamFlag, VFXSpawnerTeamFlag nodeFlag)
	{
		switch (teamFlag)
		{
		case VFXSpawnerTeamFlag.Player:
			if ((nodeFlag & VFXSpawnerTeamFlag.Player) == 0)
			{
				return false;
			}
			break;
		case VFXSpawnerTeamFlag.Teammate:
			if ((nodeFlag & VFXSpawnerTeamFlag.Teammate) == 0)
			{
				return false;
			}
			break;
		case VFXSpawnerTeamFlag.Enemy:
			if ((nodeFlag & VFXSpawnerTeamFlag.Enemy) == 0)
			{
				return false;
			}
			break;
		}
		return true;
	}
}
