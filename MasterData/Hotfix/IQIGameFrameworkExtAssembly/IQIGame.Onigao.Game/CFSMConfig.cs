using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public class CFSMConfig : ISerializeByteBuf
{
	public string name;

	public List<CFSMConditionCfg> conditions;

	public List<CFSMStateCfg> states;

	public void DeSerialize(ByteBuf _buf)
	{
		name = _buf.ReadString();
		conditions = _buf.DeSerializeList<CFSMConditionCfg>();
		states = _buf.DeSerializeList<CFSMStateCfg>();
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(name);
		_buf.SerializeList(conditions);
		_buf.SerializeList(states);
	}
}
