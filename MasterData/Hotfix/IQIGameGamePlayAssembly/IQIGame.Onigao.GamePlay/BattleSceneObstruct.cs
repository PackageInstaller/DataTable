using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleSceneConfig)]
public class BattleSceneObstruct : SerializeCustomConfig
{
	public ECollisionType type;

	public BattleSceneVector2Config pos = new BattleSceneVector2Config();

	public List<long> param = new List<long>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)type);
		_buf.SerializeObject(pos);
		_buf.SerializeListLong(param);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		type = (ECollisionType)_buf.ReadInt();
		pos = _buf.DeSerializeObject<BattleSceneVector2Config>();
		param = _buf.DeSerializeListLong();
		OnDeSerialize(_buf);
	}
}
