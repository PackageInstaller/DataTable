using Lens.Framework;

namespace Lens.Gameplay.UI;

public class BattleStatHeroData : IClass
{
	public ulong HeroGuid;

	public int HeroId;

	public string HeroName;

	public int HeroLevel;

	public float HeroDamage;

	public float HeroShield;

	public float HeroHeal;

	public bool HasKibo;

	public int KiboId;

	public string KiboName;

	public int KiboLevel;

	public string KiboIcon;

	public float KiboDamage;

	public float KiboShield;

	public float KiboHeal;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		HeroId = 0;
		HeroName = null;
		HeroLevel = 0;
		HeroDamage = 0f;
		HeroShield = 0f;
		HeroHeal = 0f;
		HasKibo = false;
		KiboId = 0;
		KiboName = null;
		KiboLevel = 0;
		KiboIcon = null;
		KiboDamage = 0f;
		KiboShield = 0f;
		KiboHeal = 0f;
	}
}
