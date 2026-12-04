using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public class CFSMStateCfg : ISerializeByteBuf
{
	public struct NamedParam : ISerializeByteBuf
	{
		public int nameType;

		public CFSMParamType type;

		public object value;

		public void DeSerialize(ByteBuf _buf)
		{
			nameType = _buf.ReadInt();
			type = (CFSMParamType)_buf.ReadByte();
			value = CFSMSerializeUtil.ReadValueByType(_buf, type);
		}

		public void Serialize(ByteBuf _buf)
		{
			_buf.WriteInt(nameType);
			_buf.WriteByte((byte)type);
			CFSMSerializeUtil.WriteValueByType(_buf, type, value);
		}
	}

	public int id;

	public string name;

	public List<int> conditions;

	public List<NamedParam> customParams;

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		name = _buf.ReadString();
		conditions = _buf.DeSerializeListInt();
		int num = _buf.ReadInt();
		customParams = new List<NamedParam>(num);
		for (int i = 0; i < num; i++)
		{
			NamedParam item = default;
			item.DeSerialize(_buf);
			customParams.Add(item);
		}
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteString(name);
		_buf.SerializeListInt(conditions);
		_buf.WriteInt(customParams.Count);
		for (int i = 0; i < customParams.Count; i++)
		{
			customParams.get_Item(i).Serialize(_buf);
		}
	}
}
