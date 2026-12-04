using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RepalceBuffDotType_ConfigData : SkillCustomConfig
{
	public int dotType;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(dotType);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		dotType = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
