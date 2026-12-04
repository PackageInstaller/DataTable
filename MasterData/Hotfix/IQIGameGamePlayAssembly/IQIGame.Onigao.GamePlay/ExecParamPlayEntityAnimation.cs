using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamPlayEntityAnimation : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public int actionID;

	public bool isOneTime;

	public override ServiceExecutionType execType => ServiceExecutionType.PlayEntityAnimation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
		_buf.WriteInt(actionID);
		_buf.WriteBool(isOneTime);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
		actionID = _buf.ReadInt();
		isOneTime = _buf.ReadBool();
	}
}
