using UnityEngine;

namespace Lens.Gameplay.UI;

public class NodeTargetInfo
{
	public uint sceneId;

	public int nodeType;

	public int id;

	public string icon;

	public Vector3 pos;

	public string iconBg;

	public string name;

	public string desc;

	public float deltaHeight;

	public int worldMapId;

	public int filterMarkId;

	public int param;

	public float battleExploreMaxDistance;

	public float battleExploreExpireAtRealtime;

	public bool battleExploreDisableProximityDispose;

	public bool battleExploreSnapshot;

	public bool useSnapshotPosOnly;

	public bool specialPetLivePositionResolved;

	public bool isTracing = true;

	public void InitOrUpdate(uint mapId, MapNodeBase data)
	{
		sceneId = mapId;
		nodeType = data.type;
		id = data.id;
		icon = data.iconPath;
		pos = data.GetNodePos();
		iconBg = data.iconBg;
		name = data.name;
		desc = data.desc;
		worldMapId = data.worldMapId;
		filterMarkId = data.filterMarkId;
		param = data.param;
		battleExploreMaxDistance = 0f;
		battleExploreExpireAtRealtime = 0f;
		battleExploreDisableProximityDispose = false;
		battleExploreSnapshot = false;
		useSnapshotPosOnly = false;
		specialPetLivePositionResolved = false;
		isTracing = true;
	}

	public void Dispose()
	{
		sceneId = 0u;
		nodeType = 0;
		id = 0;
		icon = "";
		pos = Vector3.zero;
		iconBg = "";
		name = "";
		desc = "";
		worldMapId = 0;
		filterMarkId = 0;
		param = 0;
		battleExploreMaxDistance = 0f;
		battleExploreExpireAtRealtime = 0f;
		battleExploreDisableProximityDispose = false;
		battleExploreSnapshot = false;
		useSnapshotPosOnly = false;
		specialPetLivePositionResolved = false;
		isTracing = false;
	}
}
