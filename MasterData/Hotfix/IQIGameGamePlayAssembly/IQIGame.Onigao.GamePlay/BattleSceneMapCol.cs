using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleSceneConfig)]
public class BattleSceneMapCol : SerializeCustomConfig
{
	public List<bool> nodes = new List<bool>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeListBool(nodes);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		nodes = _buf.DeSerializeListBool();
		OnDeSerialize(_buf);
	}
}
