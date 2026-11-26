using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility;

public class ModuleToEntityTagAbilityChange : ITransmitArgs
{
	public enum ETagAbilityChangeModule
	{
		Dialogue = 1,
		StartTask = 12,
		RunningTask = 13,
		TaskSubmitItem = 14,
		TaskChat = 15,
		Shop = 1000,
		Stp = 10001,
		Interact = 10002,
		Graph = 10003,
		Story = 10004,
		WorldRandomEvt = 10005,
		Ecology = 10006,
		EEP = 10007,
		All = 10008,
		GM = 10009,
		Monster = 10010
	}

	public int moduleRid;

	public string abilityPath;

	public ETagAbilityChangeModule module;

	public int interactId;

	public void OnReset()
	{
		moduleRid = 0;
		abilityPath = string.Empty;
	}
}
