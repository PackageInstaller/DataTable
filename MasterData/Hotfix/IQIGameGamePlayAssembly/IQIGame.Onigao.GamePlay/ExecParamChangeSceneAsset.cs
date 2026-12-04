using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeSceneAsset : BaseServiceExecConfig, ISerializeByteBuf
{
	public int targetRegion;

	public int sceneId;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeSceneAsset;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(targetRegion);
		_buf.WriteInt(sceneId);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		targetRegion = _buf.ReadInt();
		sceneId = _buf.ReadInt();
	}
}
