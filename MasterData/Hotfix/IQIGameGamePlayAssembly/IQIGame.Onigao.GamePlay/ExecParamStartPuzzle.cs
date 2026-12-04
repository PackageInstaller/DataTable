using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamStartPuzzle : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cid;

	public override ServiceExecutionType execType => ServiceExecutionType.StartPuzzle;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
	}
}
