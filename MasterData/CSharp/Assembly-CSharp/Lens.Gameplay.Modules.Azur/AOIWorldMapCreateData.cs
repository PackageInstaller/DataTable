using System;

namespace Lens.Gameplay.Modules.Azur;

public struct AOIWorldMapCreateData
{
	public int worldMapId;

	public bool isFromServerSync;

	public Action<AOIWorldMapCreateData> createCb;
}
