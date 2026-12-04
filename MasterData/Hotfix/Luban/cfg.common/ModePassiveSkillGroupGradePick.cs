using Luban.Serialization;

namespace cfg.common;

public sealed class ModePassiveSkillGroupGradePick : BeanBase
{
	public readonly int ID;

	public readonly int ModeID;

	public readonly int BDGroup;

	public readonly int LobbyShow;

	public const int __ID__ = 1077243753;

	public ModePassiveSkillGroupGradePick(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		ModeID = _buf.ReadInt();
		BDGroup = _buf.ReadInt();
		LobbyShow = _buf.ReadInt();
	}

	public static ModePassiveSkillGroupGradePick DeserializeModePassiveSkillGroupGradePick(ByteBuf _buf)
	{
		return new ModePassiveSkillGroupGradePick(_buf);
	}

	public override int GetTypeId()
	{
		return 1077243753;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",ModeID:" + ModeID + ",BDGroup:" + BDGroup + ",LobbyShow:" + LobbyShow + ",}";
	}
}
