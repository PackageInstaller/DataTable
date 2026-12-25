using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleLogInfo
{
	public TaiWuXiShuaiBattleLogType LogType;

	public int MatchIndex;

	public int Round;

	public TaiWuXiShuaiBattleWithoutFightType WithoutFightType;

	public long AttackerRuntimeId;

	public long DefenderRuntimeId;

	public TaiWuXiShuaiBattleDamageType DamageType;

	public TaiWuXiShuaiBattleAttackStatus AttackStatus;

	public TaiWuXiShuaiBattleDamage Damage;

	public TaiWuXiShuaiBattleSkillType SkillType;

	public TaiWuXiShuaiBattlePropertyType PropertyType;

	public TaiWuXiShuaiBattlePropertyModifyType PropertyModifyType;

	public int PropertyModifyValue;

	public TaiWuXiShuaiBattlePropertyModifyLifeCycle PropertyModifyLifeCycle;

	public bool SelfFirst;

	public bool IsSelfWin;
}
