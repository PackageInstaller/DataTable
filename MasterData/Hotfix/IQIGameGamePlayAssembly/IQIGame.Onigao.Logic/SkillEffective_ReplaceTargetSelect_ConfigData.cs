using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ReplaceTargetSelect_ConfigData : SkillCustomConfig
{
	public TargetSelectConfig select;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(select);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		select = _buf.DeSerializeObject<TargetSelectConfig>();
		OnDeSerialize(_buf);
	}
}
