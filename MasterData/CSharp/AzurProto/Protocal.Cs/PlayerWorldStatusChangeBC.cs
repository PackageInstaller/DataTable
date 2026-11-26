using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerWorldStatusChangeBC : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__status;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(3, Name = "mount")]
	public MountItemInfo mount { get; set; }

	[ProtoMember(4, Name = "mount_attr")]
	public HeroAttrInfo mountAttr { get; set; }

	[ProtoMember(5, Name = "mount_full_attr")]
	public PetAttrInfo mountFullAttr { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetStatus();
		if (mount != null)
		{
			ProtoFactory.Recycle(mount);
			mount = null;
		}
		if (mountAttr != null)
		{
			ProtoFactory.Recycle(mountAttr);
			mountAttr = null;
		}
		if (mountFullAttr != null)
		{
			ProtoFactory.Recycle(mountFullAttr);
			mountFullAttr = null;
		}
	}
}
