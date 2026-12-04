using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamStartStoryDialog : BaseServiceExecConfig, ISerializeByteBuf
{
	public int dialogCid;

	public bool isGlobal;

	public int startCid;

	public override ServiceExecutionType execType => ServiceExecutionType.StartStoryDialog;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(dialogCid);
		_buf.WriteBool(isGlobal);
		_buf.WriteInt(startCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		dialogCid = _buf.ReadInt();
		isGlobal = _buf.ReadBool();
		startCid = _buf.ReadInt();
	}
}
