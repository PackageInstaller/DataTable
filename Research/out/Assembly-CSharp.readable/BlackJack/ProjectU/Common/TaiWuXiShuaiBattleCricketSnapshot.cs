using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleCricketSnapshot
{
	public long RuntimeId;

	public long CricketUid;

	public TaiWuXiShuaiCricketType CricketType;

	public int ColorId;

	public int PartId;

	public int SpecialId;

	public int Grade;

	public TaiWuXiShuaiBattleSkillType SkillType;

	public bool IsTrash;

	public TaiWuXiShuaiBattleCore Core;

	public TaiWuXiShuaiBattleInjury Injury;

	public int MaxHp;

	public int MaxSp;

	public int InitialHp;

	public int InitialSp;

	public int InitialDurability;

	public int MaxDurability;

	public int DurabilityInjury;

	public string Name;

	public string Icon;
}
