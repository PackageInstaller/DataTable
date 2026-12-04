using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamTeleport : BaseServiceExecConfig, ISerializeByteBuf
{
	public int regionCid;

	public int portalTagOrMcid;

	public bool isSetRotation;

	public int rotationY;

	public Vector3Int position;

	public bool disableEffect;

	public override ServiceExecutionType execType => ServiceExecutionType.Teleport;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(regionCid);
		_buf.WriteInt(portalTagOrMcid);
		_buf.WriteBool(isSetRotation);
		_buf.WriteInt(rotationY);
		position.Serialize(_buf);
		_buf.WriteBool(disableEffect);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		regionCid = _buf.ReadInt();
		portalTagOrMcid = _buf.ReadInt();
		isSetRotation = _buf.ReadBool();
		rotationY = _buf.ReadInt();
		position = default;
		position = position.Deserialize(_buf);
		disableEffect = _buf.ReadBool();
	}
}
