using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RemoveBuff_ConfigData : SkillCustomConfig
{
	public FormulaConfig buffID;

	public FormulaConfig stack;

	public FormulaConfig tag;

	public FormulaConfig group;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(buffID);
		_buf.SerializeObject(stack);
		_buf.SerializeObject(tag);
		_buf.SerializeObject(group);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.DeSerializeObject<FormulaConfig>();
		stack = _buf.DeSerializeObject<FormulaConfig>();
		tag = _buf.DeSerializeObject<FormulaConfig>();
		group = _buf.DeSerializeObject<FormulaConfig>();
		OnDeSerialize(_buf);
	}
}
