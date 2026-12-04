namespace CustomGamePlay;

public struct PassiveGroupFromParams
{
	public PassiveCreateFromType CreateFromType = PassiveCreateFromType.Undefind;

	public int PassiveGroupID = 0;

	public uint CasterEntityId = 0u;

	public uint TargetEntityID = 0u;

	public BDSource BDSource = default;

	public int DebugIntParams1 = 0;

	public int DebugIntParams2 = 0;

	public string DebugStrParams1 = null;

	public string DebugStrParams2 = null;

	public PassiveGroupFromParams()
	{
	}

	public override string ToString()
	{
		return $"[PassiveGroupFromParams]: [PassiveGroupID:{PassiveGroupID}] | PassiveCreateFromType:{CreateFromType}  | [CasterEntityId:{CasterEntityId}] | [TargetEntityID:{TargetEntityID}] --|--  [DebugStrParams1:{DebugStrParams1}] | [DebugStrParams2:{DebugStrParams2} | [DebugIntParams1:{DebugIntParams1}] | [DebugIntParams2:{DebugIntParams2}] ]";
	}
}
