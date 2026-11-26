using System.Collections.Generic;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class WPPlantCellUnit
{
	public int CellIndex;

	public WPPlantCellData CellData;

	public List<PlantCell> PlantCells;

	public CellStatus Status;
}
