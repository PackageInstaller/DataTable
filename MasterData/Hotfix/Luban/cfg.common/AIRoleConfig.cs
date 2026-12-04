using Luban.Serialization;
using cfg.Bot;

namespace cfg.common;

public sealed class AIRoleConfig : BeanBase
{
	public readonly int Id;

	public readonly int Level;

	public readonly cfg.Bot.Level BotLevel;

	public readonly int AttrId;

	public readonly int RoleId;

	public readonly int HighJump;

	public const int __ID__ = 596363459;

	public AIRoleConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Level = _buf.ReadInt();
		BotLevel = (cfg.Bot.Level)_buf.ReadInt();
		AttrId = _buf.ReadInt();
		RoleId = _buf.ReadInt();
		HighJump = _buf.ReadInt();
	}

	public static AIRoleConfig DeserializeAIRoleConfig(ByteBuf _buf)
	{
		return new AIRoleConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 596363459;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",level:" + Level + ",BotLevel:" + BotLevel.ToString() + ",attrId:" + AttrId + ",roleId:" + RoleId + ",highJump:" + HighJump + ",}";
	}
}
