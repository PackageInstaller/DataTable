using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamAddCollectionVirtualItem : BaseServiceExecConfig, ISerializeByteBuf
{
	public int index;

	public int count;

	public override ServiceExecutionType execType => ServiceExecutionType.AddCollectionVirtualItem;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(index);
		_buf.WriteInt(count);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		index = _buf.ReadInt();
		count = _buf.ReadInt();
	}
}
