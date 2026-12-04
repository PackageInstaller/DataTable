using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillConditionConfig : ISerializeByteBuf
{
	public long falsePart;

	public int formulaID;

	public long guid;

	public long truePart;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(guid);
		_buf.WriteInt(formulaID);
		_buf.WriteLong(truePart);
		_buf.WriteLong(falsePart);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		guid = _buf.ReadLong();
		formulaID = _buf.ReadInt();
		truePart = _buf.ReadLong();
		falsePart = _buf.ReadLong();
	}
}
