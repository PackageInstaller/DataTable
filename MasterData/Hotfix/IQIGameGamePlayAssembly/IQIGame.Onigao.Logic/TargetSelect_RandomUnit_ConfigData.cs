using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_RandomUnit_ConfigData : SkillCustomConfig
{
	public int num;

	public bool repeat;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(num);
		_buf.WriteBool(repeat);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		num = _buf.ReadInt();
		repeat = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
