using System.Collections.Generic;
using UnityEngine;

namespace BoxCourt;

public class BoxCourtData : ScriptableObject
{
	public List<RoomData> roomDataList = new List<RoomData>();

	public List<DoorData> doorDataList = new List<DoorData>();
}
