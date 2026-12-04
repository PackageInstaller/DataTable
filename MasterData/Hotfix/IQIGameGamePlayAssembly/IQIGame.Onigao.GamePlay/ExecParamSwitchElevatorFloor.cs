using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamSwitchElevatorFloor : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public Dictionary<int, bool> floors;

	public override ServiceExecutionType execType => ServiceExecutionType.SwitchElevatorFloor;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		SerializeByteBufUtilExt.SerializeDictInt32Boolean(_buf, floors);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		floors = SerializeByteBufUtilExt.DeserializeDictInt32Boolean(_buf);
	}
}
