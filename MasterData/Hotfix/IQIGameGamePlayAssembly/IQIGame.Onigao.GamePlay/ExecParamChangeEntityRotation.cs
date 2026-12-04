using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeEntityRotation : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int rotationY;

	public bool isIncrement;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeEntityRotation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(rotationY);
		_buf.WriteBool(isIncrement);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		rotationY = _buf.ReadInt();
		isIncrement = _buf.ReadBool();
	}
}
