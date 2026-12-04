using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamGenerateEntity : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cloneByType;

	public int configID;

	public int interactType;

	public Vector3Int pos;

	public bool bornNearPlayer;

	public int rotationY;

	public List<ushort> tags;

	public override ServiceExecutionType execType => ServiceExecutionType.GenerateEntity;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cloneByType);
		_buf.WriteInt(configID);
		_buf.WriteInt(interactType);
		pos.Serialize(_buf);
		_buf.WriteBool(bornNearPlayer);
		_buf.WriteInt(rotationY);
		_buf.SerializeListUshort(tags);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cloneByType = _buf.ReadInt();
		configID = _buf.ReadInt();
		interactType = _buf.ReadInt();
		pos = default;
		pos = pos.Deserialize(_buf);
		bornNearPlayer = _buf.ReadBool();
		rotationY = _buf.ReadInt();
		tags = _buf.DeSerializeListUshort();
	}
}
