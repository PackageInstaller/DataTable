using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class FormulaConfig : ISerializeByteBuf
{
	public bool isFormula;

	public int value;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(value);
		_buf.WriteBool(isFormula);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		value = _buf.ReadInt();
		isFormula = _buf.ReadBool();
	}
}
