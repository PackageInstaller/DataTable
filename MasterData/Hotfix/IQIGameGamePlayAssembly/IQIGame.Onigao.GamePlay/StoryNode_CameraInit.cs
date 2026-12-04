using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_CameraInit : SerializeCustomConfig
{
	public float posX;

	public float posY;

	public float posZ;

	public float rot;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteFloat(posX);
		_buf.WriteFloat(posY);
		_buf.WriteFloat(posZ);
		_buf.WriteFloat(rot);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		posX = _buf.ReadFloat();
		posY = _buf.ReadFloat();
		posZ = _buf.ReadFloat();
		rot = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}
