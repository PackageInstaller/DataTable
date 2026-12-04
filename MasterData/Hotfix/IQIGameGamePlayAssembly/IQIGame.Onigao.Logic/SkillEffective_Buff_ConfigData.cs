using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Buff_ConfigData : SkillCustomConfig
{
	public FormulaConfig buffID;

	public FormulaConfig stack;

	public FormulaConfig param;

	public bool remove;

	public bool activeToExecutor;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(buffID);
		_buf.SerializeObject(stack);
		_buf.SerializeObject(param);
		_buf.WriteBool(remove);
		_buf.WriteBool(activeToExecutor);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.DeSerializeObject<FormulaConfig>();
		stack = _buf.DeSerializeObject<FormulaConfig>();
		param = _buf.DeSerializeObject<FormulaConfig>();
		remove = _buf.ReadBool();
		activeToExecutor = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
