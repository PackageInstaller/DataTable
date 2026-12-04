using Luban.Serialization;

namespace cfg.XGameplay;

public sealed class PhysicMaterialConfig : BeanBase
{
	public readonly int Id;

	public readonly string Name;

	public readonly string DefaultBulletHitEvent;

	public readonly bool CanPene;

	public readonly int PeneLevel;

	public readonly float MinPene;

	public readonly bool CanAvoidFallDamage;

	public readonly float BaseDecay;

	public readonly float ExtraDecay;

	public const int __ID__ = -806568059;

	public PhysicMaterialConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadString();
		DefaultBulletHitEvent = _buf.ReadString();
		CanPene = _buf.ReadBool();
		PeneLevel = _buf.ReadInt();
		MinPene = _buf.ReadFloat();
		CanAvoidFallDamage = _buf.ReadBool();
		BaseDecay = _buf.ReadFloat();
		ExtraDecay = _buf.ReadFloat();
	}

	public static PhysicMaterialConfig DeserializePhysicMaterialConfig(ByteBuf _buf)
	{
		return new PhysicMaterialConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -806568059;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",defaultBulletHitEvent:" + DefaultBulletHitEvent + ",canPene:" + CanPene + ",PeneLevel:" + PeneLevel + ",minPene:" + MinPene + ",canAvoidFallDamage:" + CanAvoidFallDamage + ",baseDecay:" + BaseDecay + ",extraDecay:" + ExtraDecay + ",}";
	}
}
