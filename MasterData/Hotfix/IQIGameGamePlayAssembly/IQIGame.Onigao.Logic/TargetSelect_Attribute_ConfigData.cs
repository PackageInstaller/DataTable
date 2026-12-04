using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_Attribute_ConfigData : SkillCustomConfig
{
	public EAttributeType attributeType;

	public bool isMax;

	public int count;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)attributeType);
		_buf.WriteBool(isMax);
		_buf.WriteInt(count);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		attributeType = (EAttributeType)_buf.ReadInt();
		isMax = _buf.ReadBool();
		count = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
