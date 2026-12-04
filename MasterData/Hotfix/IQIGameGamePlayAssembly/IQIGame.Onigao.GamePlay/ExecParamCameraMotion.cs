using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCameraMotion : BaseServiceExecConfig, ISerializeByteBuf
{
	public int screenSwitchCid;

	public override ServiceExecutionType execType => ServiceExecutionType.CameraMotion;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(screenSwitchCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		screenSwitchCid = _buf.ReadInt();
	}
}
