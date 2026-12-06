using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.ECS;

[Serializable]
public struct DecoChildCtrlParam
{
	public uint state;

	public List<Transform> ShowChilds;

	public List<Transform> HideChilds;
}
