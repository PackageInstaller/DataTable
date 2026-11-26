using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public struct AttachInfo
{
	public Transform Target;

	public string boneName;

	public Vector3 PosOffset;

	public Quaternion RotOffset;

	public bool AutoDestroy;

	public void Reset()
	{
		Target = null;
		PosOffset = Vector3.zero;
		RotOffset = Quaternion.identity;
		AutoDestroy = false;
	}
}
