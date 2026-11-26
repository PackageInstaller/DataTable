using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ITransformSetProvider
{
	void SetPosition(Vector3 pos);

	void SetRotation(Quaternion rot);

	void Translate(Vector3 delta);

	void Rotate(Quaternion delta);
}
