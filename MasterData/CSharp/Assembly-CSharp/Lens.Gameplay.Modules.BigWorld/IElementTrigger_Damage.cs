namespace Lens.Gameplay.Modules.BigWorld;

public interface IElementTrigger_Damage : IElementTrigger_Element
{
	EDamageType DamageType { get; set; }

	EDamageElementalType DamageElementalType { get; set; }
}
