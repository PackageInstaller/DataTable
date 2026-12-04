using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class InteractEventReliable : BaseReliableMsg
{
	public uint InteractEntityId;

	public uint CollectorEntityId;

	public int HandlingStateId;

	public float Time;

	public int TeamId;

	public float CurrentProcess;

	public List<uint> CurrentHandleList = new List<uint>();

	public float LastHandleTime;

	public EInteractHanlingEventNotifyType EventType;

	public override void OnReset()
	{
		InteractEntityId = 0u;
		CollectorEntityId = 0u;
		HandlingStateId = -1;
		Time = -1f;
		TeamId = 0;
		CurrentProcess = 0f;
		CurrentHandleList.Clear();
		LastHandleTime = 0f;
		EventType = EInteractHanlingEventNotifyType.None;
	}
}
