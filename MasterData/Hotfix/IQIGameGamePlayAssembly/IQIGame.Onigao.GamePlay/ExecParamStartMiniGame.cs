using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamStartMiniGame : BaseServiceExecConfig, ISerializeByteBuf
{
	public int type;

	public int cid;

	public override ServiceExecutionType execType => ServiceExecutionType.StartMiniGame;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteInt(cid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		cid = _buf.ReadInt();
	}
}
