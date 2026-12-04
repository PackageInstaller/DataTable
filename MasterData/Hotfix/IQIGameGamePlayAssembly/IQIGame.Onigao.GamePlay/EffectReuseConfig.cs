using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleEffectConfig)]
public class EffectReuseConfig : SerializeCustomConfig
{
	public Dictionary<string, EffectRoleReuseConfig> roles = new Dictionary<string, EffectRoleReuseConfig>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		SerializeByteBufUtilExt.SerializeDictStringEffectRoleReuseConfig(_buf, roles);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		roles = SerializeByteBufUtilExt.DeserializeDictStringEffectRoleReuseConfig(_buf);
		OnDeSerialize(_buf);
	}
}
