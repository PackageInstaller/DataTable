using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct AOIBaseInfo
{
	public bool isAlways;

	public Vector3 pos;

	public EAOILogicType logicType;

	public EAOIItemCreateSource createSource;

	public int createSourceExpandData;

	public float aoiRange;

	public bool ignoreAoiHeightLimit;

	public bool ignoreView;

	public bool isSilentPosChange;

	public IAOIItemRangeCallbacks itemRangeCallbacks;
}
