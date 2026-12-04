using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public class CFSMConditionCfg : ISerializeByteBuf
{
	public int id;

	public List<CFSMConditionPartCfg> parts = new List<CFSMConditionPartCfg>();

	public int nextStateId;

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		parts = _buf.DeSerializeList<CFSMConditionPartCfg>();
		nextStateId = _buf.ReadInt();
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.SerializeList(parts);
		_buf.WriteInt(nextStateId);
	}
}
