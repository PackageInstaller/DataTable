using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class AllAntiCheatStateComponent : BaseComponent
{
	public AntiCheatCollection<VELOCITYCheatData> cheatDatas_velocity = new AntiCheatCollection<VELOCITYCheatData>();

	public AntiCheatCollection<INPUTCheatData> cheatDatas_input = new AntiCheatCollection<INPUTCheatData>();

	public AntiCheatCollection<STATECheatData> cheatDatas_state = new AntiCheatCollection<STATECheatData>();

	public AntiCheatCollection<WEAPONCheatData> cheatDatas_weapon = new AntiCheatCollection<WEAPONCheatData>();

	public HashSet<FireToken> AllBlacklistedFireTokens = new HashSet<FireToken>();

	public override void OnReset()
	{
		AllBlacklistedFireTokens.Clear();
		cheatDatas_velocity.Clear();
		cheatDatas_input.Clear();
		cheatDatas_weapon.Clear();
	}

	public void AddRecord(ClientBaseAntiCheatStateReliable requestMsg)
	{
		uint requestFrame = requestMsg.RequestFrame;
		uint playerEntityID = requestMsg.PlayerEntityID;
		if (requestMsg is ClientAntiCheatStateReliable_VELOCITY clientAntiCheatStateReliable_VELOCITY)
		{
			cheatDatas_velocity.AddRecord(playerEntityID, requestFrame, clientAntiCheatStateReliable_VELOCITY.CheatData);
		}
		else if (requestMsg is ClientAntiCheatStateReliable_INPUT clientAntiCheatStateReliable_INPUT)
		{
			cheatDatas_input.AddRecord(playerEntityID, requestFrame, clientAntiCheatStateReliable_INPUT.CheatData);
		}
		else if (requestMsg is ClientAntiCheatStateReliable_STATE clientAntiCheatStateReliable_STATE)
		{
			cheatDatas_state.AddRecord(playerEntityID, requestFrame, clientAntiCheatStateReliable_STATE.CheatData);
		}
		else if (requestMsg is ClientAntiCheatStateReliable_WEAPON clientAntiCheatStateReliable_WEAPON)
		{
			cheatDatas_weapon.AddRecord(playerEntityID, requestFrame, clientAntiCheatStateReliable_WEAPON.CheatData);
		}
	}
}
