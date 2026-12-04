using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCancelDelayService : BaseServiceExecConfig, ISerializeByteBuf
{
	public bool isByEntity;

	public int searchId;

	public override ServiceExecutionType execType => ServiceExecutionType.CancelDelayService;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isByEntity);
		_buf.WriteInt(searchId);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isByEntity = _buf.ReadBool();
		searchId = _buf.ReadInt();
	}
}
