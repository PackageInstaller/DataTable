namespace CustomGamePlay;

public sealed class HandlingRecordData
{
	public ulong Index;

	public uint CurHandlingTargetInteractId;

	public int CurHandlingStateId = -1;

	public float HandlingStartTime = -1f;

	public float RecordedHandlingTime;

	public HandlingRecordDataState State = HandlingRecordDataState.Create;

	public void Init(ulong _index, uint _targetInteractId, int _stateId, float _startTime, float _recordedHandlingTime)
	{
		Index = _index;
		CurHandlingTargetInteractId = _targetInteractId;
		CurHandlingStateId = _stateId;
		HandlingStartTime = _startTime;
		RecordedHandlingTime = _recordedHandlingTime;
		State = HandlingRecordDataState.Active;
	}

	public void Clear()
	{
		Index = 0uL;
		CurHandlingTargetInteractId = 0u;
		CurHandlingStateId = -1;
		RecordedHandlingTime = -1f;
		State = HandlingRecordDataState.Create;
	}
}
