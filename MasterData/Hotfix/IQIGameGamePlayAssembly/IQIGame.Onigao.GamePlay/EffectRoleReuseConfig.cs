using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleEffectConfig)]
public class EffectRoleReuseConfig : SerializeCustomConfig
{
	public Dictionary<string, string> effects = new Dictionary<string, string>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		SerializeByteBufUtilExt.SerializeDictStringString(_buf, effects);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		effects = SerializeByteBufUtilExt.DeserializeDictStringString(_buf);
		OnDeSerialize(_buf);
	}
}
