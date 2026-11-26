namespace Lens.Gameplay.Modules.BigWorld;

public struct PriorityData
{
	public bool isActive;

	public int overrideTypeId;

	public StateModeTypeMask modeTypeMask;

	public static PriorityData Default => new PriorityData
	{
		isActive = false,
		overrideTypeId = 0,
		modeTypeMask = StateModeTypeMask.None
	};

	public PriorityData(int overrideTypeId, StateModeTypeMask modeTypeMask)
	{
		isActive = true;
		this.overrideTypeId = overrideTypeId;
		this.modeTypeMask = modeTypeMask;
	}

	public PriorityData(StateModeTypeMask modeTypeMask)
	{
		isActive = true;
		overrideTypeId = 0;
		this.modeTypeMask = modeTypeMask;
	}
}
