using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_PrefabSource_ConfigData : SkillCustomConfig
{
	public string key;

	public string prefabPath;

	public SkillEffective_Package_ConfigData prefab;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(key);
		_buf.WriteString(prefabPath);
		_buf.SerializeObject(prefab);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		key = _buf.ReadString();
		prefabPath = _buf.ReadString();
		prefab = _buf.DeSerializeObject<SkillEffective_Package_ConfigData>();
		OnDeSerialize(_buf);
	}
}
