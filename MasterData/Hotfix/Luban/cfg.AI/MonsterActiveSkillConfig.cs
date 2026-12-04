using Luban.Serialization;

namespace cfg.AI;

public sealed class MonsterActiveSkillConfig : BeanBase
{
	public readonly int Id;

	public readonly float InitCooldown;

	public readonly float Cooldown;

	public readonly float MinDistance;

	public readonly float MaxDistance;

	public readonly float ExecuteRate;

	public readonly int MinExecutionCount;

	public readonly int MaxExecutionCount;

	public readonly float TimeLimit;

	public const int __ID__ = -1090684807;

	public MonsterActiveSkillConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		InitCooldown = _buf.ReadFloat();
		Cooldown = _buf.ReadFloat();
		MinDistance = _buf.ReadFloat();
		MaxDistance = _buf.ReadFloat();
		ExecuteRate = _buf.ReadFloat();
		MinExecutionCount = _buf.ReadInt();
		MaxExecutionCount = _buf.ReadInt();
		TimeLimit = _buf.ReadFloat();
	}

	public static MonsterActiveSkillConfig DeserializeMonsterActiveSkillConfig(ByteBuf _buf)
	{
		return new MonsterActiveSkillConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1090684807;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",initCooldown:" + InitCooldown + ",cooldown:" + Cooldown + ",minDistance:" + MinDistance + ",maxDistance:" + MaxDistance + ",executeRate:" + ExecuteRate + ",minExecutionCount:" + MinExecutionCount + ",maxExecutionCount:" + MaxExecutionCount + ",timeLimit:" + TimeLimit + ",}";
	}
}
