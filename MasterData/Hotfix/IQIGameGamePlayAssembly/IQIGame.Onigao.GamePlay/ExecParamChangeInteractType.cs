using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeInteractType : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public byte interactType;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeInteractType;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
		_buf.WriteByte(interactType);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
		interactType = _buf.ReadByte();
	}
}
