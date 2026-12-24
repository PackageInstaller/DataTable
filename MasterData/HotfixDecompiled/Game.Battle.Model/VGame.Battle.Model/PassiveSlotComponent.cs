namespace VGame.Battle.Model
{
	public class PassiveSlotComponent : Entity, IAwake, IDestroy, IBattleLogicComponent
	{
		[fsHideInInspector]
		public Dictionary<EPSkillSlotType, PassiveSlot> PassiveSlots;

		public Dictionary<EPSkillSlotType, PassiveSlot> Slots => PassiveSlots;
	}
}
