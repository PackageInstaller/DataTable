using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamMonsterTeamGroup : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int cid;

	public override EntityDynamicParamType type => EntityDynamicParamType.MonsterTeamGroup;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
	}
}
