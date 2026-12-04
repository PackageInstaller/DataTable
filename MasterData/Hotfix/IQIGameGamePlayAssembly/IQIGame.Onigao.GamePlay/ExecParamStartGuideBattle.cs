using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamStartGuideBattle : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cid;

	public int conectingLoadingType;

	public override ServiceExecutionType execType => ServiceExecutionType.StartGuideBattle;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
		_buf.WriteInt(conectingLoadingType);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
		conectingLoadingType = _buf.ReadInt();
	}
}
