using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandEditChangeSet
{
	public readonly List<HomeEntityPOD> addEntities = new List<HomeEntityPOD>();

	public readonly List<HomeEntityPOD> updateEntities = new List<HomeEntityPOD>();

	public readonly List<int> deleteEntityIds = new List<int>();

	public readonly List<HomeNPCPOD> updateNpcs = new List<HomeNPCPOD>();

	public readonly Dictionary<int, int> floorTiles = new Dictionary<int, int>();

	public bool HasEntityChanges
	{
		get
		{
			if (addEntities.Count <= 0 && updateEntities.Count <= 0)
			{
				return deleteEntityIds.Count > 0;
			}
			return true;
		}
	}

	public bool HasNpcChanges => updateNpcs.Count > 0;

	public bool HasFloorTileChanges => floorTiles.Count > 0;

	public bool IsEmpty
	{
		get
		{
			if (!HasEntityChanges && !HasNpcChanges)
			{
				return !HasFloorTileChanges;
			}
			return false;
		}
	}
}
