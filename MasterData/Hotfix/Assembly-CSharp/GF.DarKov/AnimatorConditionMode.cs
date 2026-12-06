using System;

namespace GF.DarKov;

[Serializable]
public enum AnimatorConditionMode
{
	If = 1,
	IfNot = 2,
	Greater = 3,
	Less = 4,
	Equals = 6,
	NotEqual = 7
}
