using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamAutoNavigation : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public bool needWaitHero;

	public List<Vector3Int> pos;

	public override ServiceExecutionType execType => ServiceExecutionType.AutoNavigation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteBool(needWaitHero);
		pos.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		needWaitHero = _buf.ReadBool();
		pos = null;
		pos = pos.DeserializeList(_buf);
	}
}
