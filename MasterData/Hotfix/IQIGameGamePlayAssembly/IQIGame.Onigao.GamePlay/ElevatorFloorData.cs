using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ElevatorFloorData : ISerializeByteBuf
{
	public Vector3Int position;

	public long fenceOffset;

	public long fenceWidth;

	public bool isActive;

	public ushort GetFenceOffset(byte dirIndex)
	{
		return GetQuarterIntFromLong(fenceOffset, dirIndex);
	}

	public ushort GetFenceWidth(byte dirIndex)
	{
		return GetQuarterIntFromLong(fenceWidth, dirIndex);
	}

	private ushort GetQuarterIntFromLong(long l, byte index)
	{
		if (index != 0 && index != 1 && index != 2 && index != 3)
		{
			LogGame.LogError("[Share] index只支持0-3");
			return 0;
		}
		int num = index * 16;
		return (ushort)((l >> num) & 0xFFFF);
	}

	public void Serialize(ByteBuf _buf)
	{
		position.Serialize(_buf);
		_buf.WriteLong(fenceOffset);
		_buf.WriteLong(fenceWidth);
		_buf.WriteBool(isActive);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		position = default;
		position = position.Deserialize(_buf);
		fenceOffset = _buf.ReadLong();
		fenceWidth = _buf.ReadLong();
		isActive = _buf.ReadBool();
	}
}
