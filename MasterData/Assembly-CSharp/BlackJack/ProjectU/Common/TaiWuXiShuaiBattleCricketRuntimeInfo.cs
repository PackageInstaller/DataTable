using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleCricketRuntimeInfo
{
	public long RuntimeId;

	public long CricketUid;

	public TaiWuXiShuaiCricketType CricketType;

	public int ColorId;

	public int PartId;

	public int SpecialId;

	public bool IsTrash;

	public TaiWuXiShuaiBattleCore Core;

	public TaiWuXiShuaiBattleInjury Injury;

	public TaiWuXiShuaiBattleSkillType SkillType;

	public int Hp;

	public int Sp;

	public int Durability;

	public int MaxDurability;

	public int DurabilityInjury;

	public List<TaiWuXiShuaiBattlePropertyModify> PropertyModifies;

	public TaiWuXiShuaiBattleCricketRuntimeInfo()
	{
		PropertyModifies = new List<TaiWuXiShuaiBattlePropertyModify>();
	}
}
