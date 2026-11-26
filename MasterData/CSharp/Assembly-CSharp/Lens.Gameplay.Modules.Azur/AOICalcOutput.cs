namespace Lens.Gameplay.Modules.Azur;

public struct AOICalcOutput(AOICalcData data)
{
	public int sId = data.sId;

	public float dist2D = data.dist2D;

	public float dist3D = data.dist3D;

	public float camDist2D = data.camDist2D;

	public float camDist3D = data.camDist3D;

	public EAOILevel aoiLevel = data.aoiLevel;

	public bool isExcluded = false;

	public bool isCacheExcluded = false;

	public EAOIExcludeType excludeType = EAOIExcludeType.None;

	public bool inViewCone = data.inViewCone;

	public float viewAngleDeg = data.viewAngleDeg;
}
