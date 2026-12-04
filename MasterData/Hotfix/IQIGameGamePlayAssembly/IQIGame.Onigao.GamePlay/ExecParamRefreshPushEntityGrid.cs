using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamRefreshPushEntityGrid : BaseServiceExecConfig, ISerializeByteBuf
{
	public override ServiceExecutionType execType => ServiceExecutionType.RefreshPushEntityGrid;

	public void Serialize(ByteBuf _buf)
	{
	}

	public void DeSerialize(ByteBuf _buf)
	{
	}
}
