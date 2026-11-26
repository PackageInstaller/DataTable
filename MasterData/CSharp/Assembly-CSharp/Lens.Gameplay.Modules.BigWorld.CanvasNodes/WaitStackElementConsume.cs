using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待消耗失序的攻击命中")]
[Name("等待消耗失序的攻击命中", 0)]
public class WaitStackElementConsume : WaitTriggerBase
{
	[Name("SkillSlot", 0)]
	public ESkillSlotType skillSlot;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnStackElementConsume, OnStackElementConsume);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnStackElementConsume, OnStackElementConsume);
	}

	private void OnStackElementConsume(BaseTriggerParams obj)
	{
		if (obj is ElementTriggerParams { element: ConsumePackElement element } && (skillSlot == ESkillSlotType.None || element.skillInfo.skillSlot == (int)skillSlot || TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(element.skillId).GetSkillTag().Contains((int)skillSlot)))
		{
			Trigger();
		}
	}
}
