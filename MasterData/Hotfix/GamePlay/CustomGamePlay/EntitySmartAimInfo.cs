using Entitas;

namespace CustomGamePlay;

public class EntitySmartAimInfo : IResetable
{
	public uint entityId;

	public float sliderValue;

	public float time;

	public bool WaitingClear;

	public void Reset()
	{
		entityId = 0u;
		sliderValue = 0f;
		time = 0f;
		WaitingClear = false;
	}
}
