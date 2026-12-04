using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeCurPlayerCamera : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cameraCid;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeCurPlayerCamera;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cameraCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cameraCid = _buf.ReadInt();
	}
}
