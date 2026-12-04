using System;

namespace CSnap.Core;

[Serializable]
[Flags]
public enum EEnvQueryPostModifyMethod
{
	None = 0,
	AbsoluteArea = 1,
	Role = 2,
	SceneArea = 4
}
