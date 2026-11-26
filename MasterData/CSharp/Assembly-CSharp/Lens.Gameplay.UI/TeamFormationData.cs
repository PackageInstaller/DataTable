using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class TeamFormationData : IClass
{
	public int HeroId { get; private set; }

	public float HeroHp { get; private set; }

	public float HeroMaxHp { get; private set; }

	public float HeroEnergy { get; private set; }

	public int HeroAliveState { get; private set; }

	public float HeroMaxEnergy { get; private set; }

	public int TeamPos { get; private set; }

	public int HeroLevel { get; private set; }

	public int KiboId { get; private set; }

	public int KiboSpecial { get; private set; }

	public int KiboStarColorId { get; private set; }

	public bool KiboIsFlashed { get; private set; }

	public int KiboLevel { get; private set; }

	public int ClothingId { get; private set; }

	public ClothesInfo clothesInfo { get; private set; }

	public WardrobeInfo wardrobe { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		HeroId = 0;
		TeamPos = 0;
		HeroLevel = 0;
		KiboId = 0;
		KiboLevel = 0;
		KiboStarColorId = 0;
		ClothingId = 0;
		clothesInfo = null;
		wardrobe = null;
	}

	public TeamFormationData(int heroId, int heroLevel, int kiboId, int kiboLevel, int special, int starColorId, bool isFlashed, int clothingId = 0, ClothesInfo clothesInfo = null, WardrobeInfo wardrobe = null)
	{
		HeroId = heroId;
		HeroLevel = heroLevel;
		KiboId = kiboId;
		KiboLevel = kiboLevel;
		KiboSpecial = special;
		KiboIsFlashed = isFlashed;
		KiboStarColorId = starColorId;
		ClothingId = clothingId;
		this.clothesInfo = clothesInfo;
		this.wardrobe = wardrobe;
	}

	public void Clear()
	{
		HeroId = 0;
		TeamPos = 0;
		HeroLevel = 0;
		KiboId = 0;
		KiboLevel = 0;
		KiboStarColorId = 0;
		ClothingId = 0;
		clothesInfo = null;
		wardrobe = null;
	}

	public void ChangeHeroId(int newHeroId)
	{
		HeroId = newHeroId;
	}

	public void ChangeClothingId(int newClothingId)
	{
		ClothingId = newClothingId;
	}

	public void ChangeClothesInfo(ClothesInfo clothesInfo)
	{
		this.clothesInfo = clothesInfo;
	}

	public void ChangeWardrobe(WardrobeInfo wardrobe)
	{
		this.wardrobe = wardrobe;
	}

	public void SetKiboSpecial(int sp)
	{
		KiboSpecial = sp;
	}

	public void SetKiboStarColorId(int starColorId)
	{
		KiboStarColorId = starColorId;
	}

	public void SetKiboIsFlashed(bool isFlashed)
	{
		KiboIsFlashed = isFlashed;
	}

	public void ChangeKiboId(int newKiboId)
	{
		KiboId = newKiboId;
	}

	public void ChangeTeamPos(int heroPos)
	{
		TeamPos = heroPos;
	}

	public void ChangeHeroLevel(int newLevel)
	{
		HeroLevel = newLevel;
	}

	public void ChangeKiboLevel(int newLevel)
	{
		KiboLevel = newLevel;
	}

	public void ChangeHp(float newHp)
	{
		HeroHp = newHp;
	}

	public void ChangeMaxHp(float newMaxHp)
	{
		HeroMaxHp = newMaxHp;
	}

	public void ChangeHeroAliveState(int aliveState)
	{
		HeroAliveState = aliveState;
	}

	public void ChangeEnergy(float newEnergy)
	{
		HeroEnergy = newEnergy;
	}

	public void ChangeMaxEnergy(float newMaxEnergy)
	{
		HeroMaxEnergy = newMaxEnergy;
	}
}
