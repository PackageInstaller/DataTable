using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public struct MeshUnit(bool isEmpty = true, MeshUnitState state = MeshUnitState.Empty)
{
	public bool isEmpty = isEmpty;

	public MeshUnitState state = state;

	public List<int> OccupiedEntityIds = null;
}
