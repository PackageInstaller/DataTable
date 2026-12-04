using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeCustomBGM : BaseServiceExecConfig, ISerializeByteBuf
{
	public int regionCid;

	public int audioCid;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeCustomBGM;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(regionCid);
		_buf.WriteInt(audioCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		regionCid = _buf.ReadInt();
		audioCid = _buf.ReadInt();
	}
}
