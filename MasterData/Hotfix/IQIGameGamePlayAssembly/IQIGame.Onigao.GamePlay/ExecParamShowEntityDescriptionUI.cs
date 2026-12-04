using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamShowEntityDescriptionUI : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cid;

	public override ServiceExecutionType execType => ServiceExecutionType.ShowEntityDescriptionUI;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
	}
}
