using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeEntityActivation : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public bool isActive;

	public int animActionId;

	public bool isSetRotation;

	public int rotationY;

	public Vector3Int pos;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeEntityActivation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
		_buf.WriteBool(isActive);
		_buf.WriteInt(animActionId);
		_buf.WriteBool(isSetRotation);
		_buf.WriteInt(rotationY);
		pos.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
		isActive = _buf.ReadBool();
		animActionId = _buf.ReadInt();
		isSetRotation = _buf.ReadBool();
		rotationY = _buf.ReadInt();
		pos = default;
		pos = pos.Deserialize(_buf);
	}
}
