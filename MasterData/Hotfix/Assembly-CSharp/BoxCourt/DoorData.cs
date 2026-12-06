using System;
using System.Collections.Generic;
using UnityEngine;

namespace BoxCourt;

[Serializable]
public struct DoorData
{
	public Bounds bounds;

	public List<uint> roomIds;
}
