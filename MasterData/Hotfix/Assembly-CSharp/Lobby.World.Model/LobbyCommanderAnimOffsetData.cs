using System;
using UnityEngine;

namespace Lobby.World.Model;

[Serializable]
public class LobbyCommanderAnimOffsetData
{
	public HKAOFIKCLIO ECommanderAnimState;

	public Vector3 Offset;

	public Vector3 Rotation;

	public LobbyCommanderAnimOffsetData(HKAOFIKCLIO ICKGMPDNAEI, float MKEMAJFGGCH)
	{
		ECommanderAnimState = ICKGMPDNAEI;
		Offset = new Vector3(MKEMAJFGGCH, 0f, 0f);
	}
}
