using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public interface IAreaUint
{
	void RegisterArea();

	void UnRegisterArea();

	bool CanCheckAreaPre();

	bool CheckPassGamePlayTagCheck(string tag);

	Vector3 GetPosition();

	string GetDebugMonoShowName();

	int GetLogShowId();
}
