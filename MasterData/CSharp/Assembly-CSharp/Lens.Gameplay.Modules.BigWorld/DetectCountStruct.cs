using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct DetectCountStruct
{
	[HideInInspector]
	public EDetectWorldType worldType;

	[HideInInspector]
	public int count;
}
