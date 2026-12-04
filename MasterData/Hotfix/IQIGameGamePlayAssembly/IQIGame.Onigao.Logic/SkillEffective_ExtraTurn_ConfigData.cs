using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraTurn_ConfigData : SkillCustomConfig
{
	public int count;

	public bool remove;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(count);
		_buf.WriteBool(remove);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		count = _buf.ReadInt();
		remove = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
