using Luban.Serialization;

namespace cfg.common;

public sealed class ModeLevelExp : BeanBase
{
	public readonly int Id;

	public readonly int Mode;

	public readonly int Level;

	public readonly int LevelUpExp;

	public readonly float IncreaseRespawnTime;

	public const int __ID__ = 1453518335;

	public ModeLevelExp(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Mode = _buf.ReadInt();
		Level = _buf.ReadInt();
		LevelUpExp = _buf.ReadInt();
		IncreaseRespawnTime = _buf.ReadFloat();
	}

	public static ModeLevelExp DeserializeModeLevelExp(ByteBuf _buf)
	{
		return new ModeLevelExp(_buf);
	}

	public override int GetTypeId()
	{
		return 1453518335;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",Mode:" + Mode + ",Level:" + Level + ",LevelUpExp:" + LevelUpExp + ",IncreaseRespawnTime:" + IncreaseRespawnTime + ",}";
	}
}
