using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamShowSpeechBubble : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tag;

	public int groupID;

	public override ServiceExecutionType execType => ServiceExecutionType.ShowSpeechBubble;

	public void Serialize(ByteBuf _buf)
	{
		tag.Serialize(_buf);
		_buf.WriteInt(groupID);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tag = default;
		tag = tag.Deserialize(_buf);
		groupID = _buf.ReadInt();
	}
}
