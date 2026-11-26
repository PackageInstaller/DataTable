using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public interface IAreaCheck
{
	bool UpdateCheckIn_thread(Vector3 checkPos);

	bool IsAreaUnitCanCheck_thread(uint uid_area_inner);

	string GetUnitHierachyName();

	Vector3 GetAreaCenterPos();

	bool GetAreaUnitActionCfgId(out int cgfId);

	void UpdateAreaPos();

	int GetCheckPriority();

	int GetCallbackPriority();
}
