using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public enum EEEPIndexSourceType
{
	[Tooltip("用于移除上层（例如分小组Action）传来的序号限制")]
	NoConstraint,
	EntityGroup,
	FixedNumber,
	SingleIndex,
	Inverse
}
