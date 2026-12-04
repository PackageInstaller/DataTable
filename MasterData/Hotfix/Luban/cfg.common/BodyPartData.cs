using Luban.Serialization;

namespace cfg.common;

public sealed class BodyPartData : BeanBase
{
	public readonly int Id;

	public readonly int OffsetNum;

	public readonly int MaterialIndex;

	public readonly bool IsLeft;

	public readonly int HealthNum;

	public readonly int HitEffectIndex;

	public readonly int DestroyEffectIndex;

	public readonly float HurtRate;

	public readonly string ColliderName;

	public readonly string DestroySocketName;

	public const int __ID__ = 1563655490;

	public BodyPartData(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		OffsetNum = _buf.ReadInt();
		MaterialIndex = _buf.ReadInt();
		IsLeft = _buf.ReadBool();
		HealthNum = _buf.ReadInt();
		HitEffectIndex = _buf.ReadInt();
		DestroyEffectIndex = _buf.ReadInt();
		HurtRate = _buf.ReadFloat();
		ColliderName = _buf.ReadString();
		DestroySocketName = _buf.ReadString();
	}

	public static BodyPartData DeserializeBodyPartData(ByteBuf _buf)
	{
		return new BodyPartData(_buf);
	}

	public override int GetTypeId()
	{
		return 1563655490;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",OffsetNum:" + OffsetNum + ",MaterialIndex:" + MaterialIndex + ",isLeft:" + IsLeft + ",HealthNum:" + HealthNum + ",HitEffectIndex:" + HitEffectIndex + ",DestroyEffectIndex:" + DestroyEffectIndex + ",hurtRate:" + HurtRate + ",ColliderName:" + ColliderName + ",DestroySocketName:" + DestroySocketName + ",}";
	}
}
