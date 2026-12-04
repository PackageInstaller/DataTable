using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_FanRing_ConfigData : SkillCustomConfig
{
	public long innerRadius;

	public long outerRadius;

	public long centerRange;

	public long angle;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(innerRadius);
		_buf.WriteLong(outerRadius);
		_buf.WriteLong(centerRange);
		_buf.WriteLong(angle);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		innerRadius = _buf.ReadLong();
		outerRadius = _buf.ReadLong();
		centerRange = _buf.ReadLong();
		angle = _buf.ReadLong();
		OnDeSerialize(_buf);
	}
}
