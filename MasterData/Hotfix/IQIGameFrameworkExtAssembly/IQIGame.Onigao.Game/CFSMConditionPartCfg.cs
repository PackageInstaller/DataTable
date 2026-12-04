using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Game;

public class CFSMConditionPartCfg : ISerializeByteBuf
{
	public string funcName;

	public bool isPublic;

	public List<CFSMParamType> paramTypes;

	public List<object> paramValues;

	public CompareOperation compareOPeration;

	public CFSMParamType targetType;

	public object targetValue;

	public LogicOperation prevLogicOperation;

	public virtual void DeSerialize(ByteBuf _buf)
	{
		funcName = _buf.ReadString();
		isPublic = _buf.ReadBool();
		int num = _buf.ReadInt();
		paramTypes = new List<CFSMParamType>(num);
		paramValues = new List<object>(num);
		for (int i = 0; i < num; i++)
		{
			CFSMParamType cFSMParamType = (CFSMParamType)_buf.ReadByte();
			object item = CFSMSerializeUtil.ReadValueByType(_buf, cFSMParamType);
			paramTypes.Add(cFSMParamType);
			paramValues.Add(item);
		}
		compareOPeration = (CompareOperation)_buf.ReadByte();
		targetType = (CFSMParamType)_buf.ReadByte();
		targetValue = CFSMSerializeUtil.ReadValueByType(_buf, targetType);
		prevLogicOperation = (LogicOperation)_buf.ReadByte();
	}

	public virtual void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(funcName);
		_buf.WriteBool(isPublic);
		_buf.WriteInt(paramValues.Count);
		for (int i = 0; i < paramValues.Count; i++)
		{
			CFSMParamType cFSMParamType = paramTypes.get_Item(i);
			object value = paramValues.get_Item(i);
			_buf.WriteByte((byte)cFSMParamType);
			CFSMSerializeUtil.WriteValueByType(_buf, cFSMParamType, value);
		}
		_buf.WriteByte((byte)compareOPeration);
		_buf.WriteByte((byte)targetType);
		CFSMSerializeUtil.WriteValueByType(_buf, targetType, targetValue);
		_buf.WriteByte((byte)prevLogicOperation);
	}
}
