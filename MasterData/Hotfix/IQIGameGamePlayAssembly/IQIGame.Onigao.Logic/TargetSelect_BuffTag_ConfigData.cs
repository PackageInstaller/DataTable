using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_BuffTag_ConfigData : SkillCustomConfig
{
	public int tag;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(tag);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		tag = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
