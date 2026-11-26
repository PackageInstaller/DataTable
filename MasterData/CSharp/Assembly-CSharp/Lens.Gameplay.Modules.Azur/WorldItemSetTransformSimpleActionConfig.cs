using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemSetTransformSimpleActionConfig : WorldItemSimpleActionConfigBase
{
	public bool applyPosition;

	public Vector3 localPosition;

	public bool applyRotation;

	public Vector3 localEulerAngles;
}
