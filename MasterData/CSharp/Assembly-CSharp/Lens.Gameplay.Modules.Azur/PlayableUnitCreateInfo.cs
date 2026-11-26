using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct PlayableUnitCreateInfo(int id, Vector3 pos = default(Vector3), EPlayableCreateReason createReason = EPlayableCreateReason.Worldmap, int worldMapId = 0, bool isDisableNodeAoiMode = false, bool alwaysShow = false)
{
	public int id = id;

	public Vector3 pos = pos;

	public EPlayableCreateReason createReason = createReason;

	public int worldMapId = worldMapId;

	public bool isDisableNodeAoiMode = isDisableNodeAoiMode;

	public bool alwaysShow = alwaysShow;
}
