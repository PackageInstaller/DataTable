using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Fan_ConfigData : SkillCustomConfig
{
	public long radius;

	public long centerRange;

	public long angle;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(radius);
		_buf.WriteLong(centerRange);
		_buf.WriteLong(angle);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		radius = _buf.ReadLong();
		centerRange = _buf.ReadLong();
		angle = _buf.ReadLong();
		OnDeSerialize(_buf);
	}
}
