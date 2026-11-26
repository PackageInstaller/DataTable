using System;

namespace Lens.Gameplay.UI;

public struct CellPetDuelMapData
{
	public int mapId;

	public int selectMapId;

	public bool isRandom;

	public Action<CellPetDuelMap> onClickSelect;
}
