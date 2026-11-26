using System;
using UnityEngine;

namespace Lens.Gameplay.Home;

public interface IHomeAOI : IFrameUpdate, IComparable<IHomeAOI>
{
	EAOIGroupType GroupType { get; }

	EAOIEntityType EntityType { get; }

	int ObjectId { get; set; }

	Vector3 Position { get; }

	Vector2Int CellPosition { get; set; }

	bool IsInAOIRange { get; set; }

	int LastUpdateFrame { get; set; }

	IAOIHandler AOIHandler { get; set; }

	float DistanceToPlayer { get; set; }

	int MaxDistanceAOI { get; set; }

	EAOILodLevel LodLevel { get; set; }

	void OnInitAOIRange();

	void OnEnterAOIRange();

	void OnExitAOIRange();

	void OnCellChanged(Vector2Int oldCell, Vector2Int newCell);

	void OnLodLevelChanged(EAOILodLevel oldLod, EAOILodLevel newLod);
}
