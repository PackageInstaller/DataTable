using Entitas;

namespace CustomGamePlay;

public class PassiveTriggerRecord : IResetable
{
	public int CurFrameTriggerNum;

	public int MaxTriggerNumOneFrame;

	public uint MaxTriggerFrame;

	public int TotalTriggerNum;

	public void Reset()
	{
		CurFrameTriggerNum = 0;
		MaxTriggerNumOneFrame = 0;
		MaxTriggerFrame = 0u;
		TotalTriggerNum = 0;
	}
}
