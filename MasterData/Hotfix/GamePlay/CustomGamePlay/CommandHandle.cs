using Entitas;

namespace CustomGamePlay;

public class CommandHandle : IResetable
{
	public int Priority;

	public CommandCallBackHandle? CallBackHandle;

	public void Init(int priority, CommandCallBackHandle callBackHandle)
	{
		Priority = priority;
		CallBackHandle = callBackHandle;
	}

	public void Reset()
	{
		Priority = 0;
		CallBackHandle = null;
	}
}
