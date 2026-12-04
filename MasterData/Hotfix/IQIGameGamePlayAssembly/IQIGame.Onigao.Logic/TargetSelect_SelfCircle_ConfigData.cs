using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_SelfCircle_ConfigData : SkillCustomConfig
{
	public long radius;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(radius);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		radius = _buf.ReadLong();
		OnDeSerialize(_buf);
	}
}
