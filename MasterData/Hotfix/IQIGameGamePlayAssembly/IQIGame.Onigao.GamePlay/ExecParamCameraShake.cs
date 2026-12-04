using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCameraShake : BaseServiceExecConfig, ISerializeByteBuf
{
	public int index;

	public int duration;

	public override ServiceExecutionType execType => ServiceExecutionType.CameraShake;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(index);
		_buf.WriteInt(duration);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		index = _buf.ReadInt();
		duration = _buf.ReadInt();
	}
}
