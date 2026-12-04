using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Circle_ConfigData : SkillCustomConfig
{
	public long radius;

	public long centerRange;

	public bool excludeInputUnit;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(radius);
		_buf.WriteLong(centerRange);
		_buf.WriteBool(excludeInputUnit);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		radius = _buf.ReadLong();
		centerRange = _buf.ReadLong();
		excludeInputUnit = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
