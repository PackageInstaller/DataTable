using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Cub_ConfigData : SkillCustomConfig
{
	public long width;

	public long length;

	public bool back;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(width);
		_buf.WriteLong(length);
		_buf.WriteBool(back);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		width = _buf.ReadLong();
		length = _buf.ReadLong();
		back = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
