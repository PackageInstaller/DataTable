using Luban.Serialization;

namespace cfg.common;

public sealed class VaultMove : BeanBase
{
	public readonly int Id;

	public readonly int CrossingEffectsIndex;

	public readonly string EffectsHangingPoint;

	public readonly string CrossingOccursSoundEffects;

	public readonly string CrossingEndSoundEffects;

	public const int __ID__ = 933063872;

	public VaultMove(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		CrossingEffectsIndex = _buf.ReadInt();
		EffectsHangingPoint = _buf.ReadString();
		CrossingOccursSoundEffects = _buf.ReadString();
		CrossingEndSoundEffects = _buf.ReadString();
	}

	public static VaultMove DeserializeVaultMove(ByteBuf _buf)
	{
		return new VaultMove(_buf);
	}

	public override int GetTypeId()
	{
		return 933063872;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",CrossingEffectsIndex:" + CrossingEffectsIndex + ",EffectsHangingPoint:" + EffectsHangingPoint + ",CrossingOccursSoundEffects:" + CrossingOccursSoundEffects + ",CrossingEndSoundEffects:" + CrossingEndSoundEffects + ",}";
	}
}
