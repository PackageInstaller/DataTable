using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamEnableQuickBar : BaseServiceExecConfig, ISerializeByteBuf
{
	public bool isEnabled;

	public override ServiceExecutionType execType => ServiceExecutionType.EnableQuickBar;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isEnabled);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isEnabled = _buf.ReadBool();
	}
}
