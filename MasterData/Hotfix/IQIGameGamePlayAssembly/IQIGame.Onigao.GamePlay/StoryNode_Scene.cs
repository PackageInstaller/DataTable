using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Scene : SerializeCustomConfig
{
	public int sceneID;

	public float centerPosX;

	public float centerPosY;

	public float centerPosZ;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(sceneID);
		_buf.WriteFloat(centerPosX);
		_buf.WriteFloat(centerPosY);
		_buf.WriteFloat(centerPosZ);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		sceneID = _buf.ReadInt();
		centerPosX = _buf.ReadFloat();
		centerPosY = _buf.ReadFloat();
		centerPosZ = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}
