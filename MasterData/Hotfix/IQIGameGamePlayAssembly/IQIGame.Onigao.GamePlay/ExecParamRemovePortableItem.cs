using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamRemovePortableItem : BaseServiceExecConfig, ISerializeByteBuf
{
	public int itemCid;

	public override ServiceExecutionType execType => ServiceExecutionType.RemovePortableItem;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(itemCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		itemCid = _buf.ReadInt();
	}
}
