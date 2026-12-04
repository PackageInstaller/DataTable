using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.PushMeshConfig)]
public class PushMeshPointConfig : SerializeCustomConfig
{
	public int xIndex;

	public int yIndex;

	public byte CloseOrOpen;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(xIndex);
		_buf.WriteInt(yIndex);
		_buf.WriteByte(CloseOrOpen);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		xIndex = _buf.ReadInt();
		yIndex = _buf.ReadInt();
		CloseOrOpen = _buf.ReadByte();
		OnDeSerialize(_buf);
	}
}
