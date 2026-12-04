using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeEntityAudio : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int loopAudioCid;

	public int shortLivedAudioCid;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeEntityAudio;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(loopAudioCid);
		_buf.WriteInt(shortLivedAudioCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		loopAudioCid = _buf.ReadInt();
		shortLivedAudioCid = _buf.ReadInt();
	}
}
