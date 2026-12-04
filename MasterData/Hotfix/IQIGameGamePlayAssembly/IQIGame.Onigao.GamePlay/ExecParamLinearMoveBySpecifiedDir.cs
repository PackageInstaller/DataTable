using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamLinearMoveBySpecifiedDir : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int moveDis;

	public Vector3Int dir;

	public override ServiceExecutionType execType => ServiceExecutionType.LinearMoveBySpecifiedDir;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(moveDis);
		dir.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		moveDis = _buf.ReadInt();
		dir = default;
		dir = dir.Deserialize(_buf);
	}
}
