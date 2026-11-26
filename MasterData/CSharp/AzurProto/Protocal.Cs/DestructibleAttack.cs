using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DestructibleAttack : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__bossUuid;

	[ProtoMember(4, Name = "boss_uuid")]
	public ulong bossUuid
	{
		get
		{
			return __pbn__bossUuid.GetValueOrDefault();
		}
		set
		{
			__pbn__bossUuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBossUuid(ulong bossUuid)
	{
		if (!ProtoPoolBase.CheckDefault(bossUuid))
		{
			this.bossUuid = bossUuid;
		}
	}

	public bool ShouldSerializeBossUuid()
	{
		return __pbn__bossUuid.HasValue;
	}

	public void ResetBossUuid()
	{
		__pbn__bossUuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBossUuid();
	}
}
