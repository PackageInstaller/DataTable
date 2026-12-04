namespace CustomGamePlay;

public struct PassiveFromParams
{
	public int PassiveID;

	public uint CasterId;

	public uint OwnerId;

	public int DebugIntParams1;

	public int DebugIntParams2;

	public string DebugStrParams1;

	public string DebugStrParams2;

	public override string ToString()
	{
		return $"[PassiveFromParams]: [PassiveID:{PassiveID}]  | [CasterId:{CasterId}] | [OwnerId:{OwnerId}] --|--  [DebugStrParams1:{DebugStrParams1}] | [DebugStrParams2:{DebugStrParams2} | [DebugIntParams1:{DebugIntParams1}] | [DebugIntParams2:{DebugIntParams2}] ]";
	}
}
