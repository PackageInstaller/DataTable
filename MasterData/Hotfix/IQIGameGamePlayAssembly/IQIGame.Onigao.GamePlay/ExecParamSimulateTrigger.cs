using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamSimulateTrigger : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public ServiceTriggerType triggerType;

	public BaseServiceTriggerConfig triggerConfig;

	public override ServiceExecutionType execType => ServiceExecutionType.SimulateTrigger;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt((int)triggerType);
		_buf.WriteInt(BaseServiceTriggerConfigSubMap.GetEnumValue(triggerConfig));
		(triggerConfig as ISerializeByteBuf)?.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		triggerType = (ServiceTriggerType)_buf.ReadInt();
		ISerializeByteBuf serializeByteBuf = BaseServiceTriggerConfigSubMap.CreateObj(_buf.ReadInt());
		serializeByteBuf?.DeSerialize(_buf);
		triggerConfig = serializeByteBuf as BaseServiceTriggerConfig;
	}
}
