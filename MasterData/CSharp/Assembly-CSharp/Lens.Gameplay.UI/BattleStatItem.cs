namespace Lens.Gameplay.UI;

public class BattleStatItem
{
	public float Damage;

	public float Shield;

	public float Heal;

	public void Clear()
	{
		Damage = 0f;
		Shield = 0f;
		Heal = 0f;
	}

	public float Get(EBattleStatType type)
	{
		return type switch
		{
			EBattleStatType.Damage => Damage, 
			EBattleStatType.Shield => Shield, 
			EBattleStatType.Heal => Heal, 
			_ => 0f, 
		};
	}
}
