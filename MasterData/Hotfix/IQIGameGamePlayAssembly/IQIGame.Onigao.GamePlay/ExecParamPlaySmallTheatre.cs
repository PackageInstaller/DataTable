using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamPlaySmallTheatre : BaseServiceExecConfig, ISerializeByteBuf
{
	public int smallTheatreCid;

	public override ServiceExecutionType execType => ServiceExecutionType.PlaySmallTheatre;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(smallTheatreCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		smallTheatreCid = _buf.ReadInt();
	}
}
