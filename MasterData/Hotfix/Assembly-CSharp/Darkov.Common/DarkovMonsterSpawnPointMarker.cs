using System;
using UnityEngine;

namespace Darkov.Common;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class DarkovMonsterSpawnPointMarker : MonoBehaviour
{
	public uint spawnPointId;

	public uint spawnGroupId;

	[NonSerialized]
	private bool KNDCFLDMPOF = true;

	private void OnDrawGizmos()
	{
		if (KNDCFLDMPOF && gameObject.activeInHierarchy)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawWireSphere(transform.position, 0.35f);
		}
	}

	public void AEOPIOEMIGK(bool KGLHBNLBMMA)
	{
		KNDCFLDMPOF = KGLHBNLBMMA;
	}

	public void BFIMBNNDIOD(uint MAPBNAFHLBB, uint DONIJOKCEHD)
	{
		spawnPointId = MAPBNAFHLBB;
		spawnGroupId = DONIJOKCEHD;
	}
}
