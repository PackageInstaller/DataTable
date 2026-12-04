using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class LevelServiceUnitConfig : ISerializeByteBuf
{
	public int delay;

	public bool disabled;

	public bool keyDelay;

	public ServiceBreakType breakType;

	public int conditionID;

	public List<BaseServiceExecConfig> preExecution = new List<BaseServiceExecConfig>();

	public List<BaseServiceExecConfig> execution = new List<BaseServiceExecConfig>();

	public List<BaseServiceExecConfig> vetoExecution = new List<BaseServiceExecConfig>();

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(delay);
		_buf.WriteBool(disabled);
		_buf.WriteBool(keyDelay);
		_buf.WriteInt((int)breakType);
		_buf.WriteInt(conditionID);
		int num = preExecution?.Count ?? 0;
		_buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			BaseServiceExecConfig baseServiceExecConfig = preExecution.get_Item(i);
			_buf.WriteInt(BaseServiceExecConfigSubMap.GetEnumValue(baseServiceExecConfig));
			(baseServiceExecConfig as ISerializeByteBuf)?.Serialize(_buf);
		}
		int num2 = execution?.Count ?? 0;
		_buf.WriteInt(num2);
		for (int j = 0; j < num2; j++)
		{
			BaseServiceExecConfig baseServiceExecConfig2 = execution.get_Item(j);
			_buf.WriteInt(BaseServiceExecConfigSubMap.GetEnumValue(baseServiceExecConfig2));
			(baseServiceExecConfig2 as ISerializeByteBuf)?.Serialize(_buf);
		}
		int num3 = vetoExecution?.Count ?? 0;
		_buf.WriteInt(num3);
		for (int k = 0; k < num3; k++)
		{
			BaseServiceExecConfig baseServiceExecConfig3 = vetoExecution.get_Item(k);
			_buf.WriteInt(BaseServiceExecConfigSubMap.GetEnumValue(baseServiceExecConfig3));
			(baseServiceExecConfig3 as ISerializeByteBuf)?.Serialize(_buf);
		}
	}

	public void DeSerialize(ByteBuf _buf)
	{
		delay = _buf.ReadInt();
		disabled = _buf.ReadBool();
		keyDelay = _buf.ReadBool();
		breakType = (ServiceBreakType)_buf.ReadInt();
		conditionID = _buf.ReadInt();
		int num = _buf.ReadInt();
		preExecution = new List<BaseServiceExecConfig>(num);
		for (int i = 0; i < num; i++)
		{
			ISerializeByteBuf serializeByteBuf = BaseServiceExecConfigSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf?.DeSerialize(_buf);
			preExecution.Add(serializeByteBuf as BaseServiceExecConfig);
		}
		int num2 = _buf.ReadInt();
		execution = new List<BaseServiceExecConfig>(num2);
		for (int j = 0; j < num2; j++)
		{
			ISerializeByteBuf serializeByteBuf2 = BaseServiceExecConfigSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf2?.DeSerialize(_buf);
			execution.Add(serializeByteBuf2 as BaseServiceExecConfig);
		}
		int num3 = _buf.ReadInt();
		vetoExecution = new List<BaseServiceExecConfig>(num3);
		for (int k = 0; k < num3; k++)
		{
			ISerializeByteBuf serializeByteBuf3 = BaseServiceExecConfigSubMap.CreateObj(_buf.ReadInt());
			serializeByteBuf3?.DeSerialize(_buf);
			vetoExecution.Add(serializeByteBuf3 as BaseServiceExecConfig);
		}
	}
}
