using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamFollowHero : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public bool isFollow;

	public bool isSetRotation;

	public int stopRotationY;

	public Vector3Int pos;

	public override ServiceExecutionType execType => ServiceExecutionType.FollowHero;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteBool(isFollow);
		_buf.WriteBool(isSetRotation);
		_buf.WriteInt(stopRotationY);
		pos.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		isFollow = _buf.ReadBool();
		isSetRotation = _buf.ReadBool();
		stopRotationY = _buf.ReadInt();
		pos = default;
		pos = pos.Deserialize(_buf);
	}
}
