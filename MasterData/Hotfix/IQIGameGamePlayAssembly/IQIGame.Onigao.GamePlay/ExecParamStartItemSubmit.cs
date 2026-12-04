using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamStartItemSubmit : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cid;

	public override ServiceExecutionType execType => ServiceExecutionType.StartItemSubmit;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
	}
}
