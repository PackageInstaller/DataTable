using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeUIMapIcon : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int mapUIEntityCid;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeUIMapIcon;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(mapUIEntityCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		mapUIEntityCid = _buf.ReadInt();
	}
}
