using System;
using System.Collections.Generic;
using Lobby.World.Interact;
using UnityEngine;

namespace Lobby.World.Model;

[Serializable]
public class LobbyCommanderAnimOffset : ScriptableObject
{
	private const string AnimationsPath = "Assets/ArtsResource/Commander/CommanderMale/Animations/{0}.anim";

	private const string RoomMPath = "root/Root_M";

	public Dictionary<LobbyInteractController.JHKFCKEDPHH, string> AnimByState = new Dictionary<LobbyInteractController.JHKFCKEDPHH, string>
	{
		{
			LobbyInteractController.JHKFCKEDPHH.SitStart,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_Start"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.SitLoop,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_Loop"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.SitEnd,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_End"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.LieStart,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Lie_0_Start"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.LieLoop,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Lie_0_Loop"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.LieEnd,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Lie_0_End"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.KneelStart,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Kneel_0_Start"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.KneelLoop,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Kneel_0_Loop"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.KneelEnd,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Kneel_0_End"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.SitStart_R,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_Start_R"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.SitLoop_R,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_Loop"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.SitEnd_R,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Sit_0_End_R"
		},
		{
			LobbyInteractController.JHKFCKEDPHH.Interaction,
			"Lobby_" + NEHNHAKBBHB.FBJHJELNDKJ + "_Interaction_0_Loop"
		}
	};

	[SerializeField]
	public LobbyCommanderAnimOffsetData[] AnimOffset;

	public Vector3 JLPIEIJJJIC(HKAOFIKCLIO DELIPLNHMHH)
	{
		if (AnimOffset == null || AnimOffset.Length == 0)
		{
			return Vector3.zero;
		}
		LobbyCommanderAnimOffsetData[] animOffset = AnimOffset;
		foreach (LobbyCommanderAnimOffsetData lobbyCommanderAnimOffsetData in animOffset)
		{
			if (lobbyCommanderAnimOffsetData.ECommanderAnimState == DELIPLNHMHH)
			{
				return lobbyCommanderAnimOffsetData.Rotation;
			}
		}
		return Vector3.zero;
	}

	public Vector3 AFIPAKNMBNG(HKAOFIKCLIO DELIPLNHMHH)
	{
		if (AnimOffset == null || AnimOffset.Length == 0)
		{
			return Vector3.zero;
		}
		LobbyCommanderAnimOffsetData[] animOffset = AnimOffset;
		foreach (LobbyCommanderAnimOffsetData lobbyCommanderAnimOffsetData in animOffset)
		{
			if (lobbyCommanderAnimOffsetData.ECommanderAnimState == DELIPLNHMHH)
			{
				return lobbyCommanderAnimOffsetData.Offset;
			}
		}
		return Vector3.zero;
	}
}
