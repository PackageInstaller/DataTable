using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Prefab_ConfigData : SkillCustomConfig
{
	public string prefab;

	public long guid;

	public SkillEffective_Package_ConfigData package;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(prefab);
		_buf.WriteLong(guid);
		_buf.SerializeObject(package);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		prefab = _buf.ReadString();
		guid = _buf.ReadLong();
		package = _buf.DeSerializeObject<SkillEffective_Package_ConfigData>();
		OnDeSerialize(_buf);
	}
}
