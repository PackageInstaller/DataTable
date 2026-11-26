using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapPlayer : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__status;

	private bool? __pbn__host;

	private uint? __pbn__zone;

	private byte[] __pbn__name;

	private ulong? __pbn__mount;

	private uint? __pbn__mountStatus;

	private uint? __pbn__reason;

	private uint? __pbn__skinId;

	private uint? __pbn__platformType;

	private string __pbn__platformAccountId;

	private string __pbn__platformOnlineId;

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

	[ProtoMember(2, Name = "move")]
	public List<MoveInfo> moves { get; } = new List<MoveInfo>();

	[ProtoMember(3, Name = "status")]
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

	[ProtoMember(4, Name = "host")]
	public bool host
	{
		get
		{
			return __pbn__host == true;
		}
		set
		{
			__pbn__host = value;
		}
	}

	[ProtoMember(5, Name = "zone")]
	public uint zone
	{
		get
		{
			return __pbn__zone.GetValueOrDefault();
		}
		set
		{
			__pbn__zone = value;
		}
	}

	[ProtoMember(6, Name = "face")]
	public WardrobeInfo face { get; set; }

	[ProtoMember(7, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(8, Name = "group")]
	public WorldMapGroup group { get; set; }

	[ProtoMember(9, Name = "mount")]
	public ulong mount
	{
		get
		{
			return __pbn__mount.GetValueOrDefault();
		}
		set
		{
			__pbn__mount = value;
		}
	}

	[ProtoMember(10, Name = "mount_status")]
	public uint mountStatus
	{
		get
		{
			return __pbn__mountStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__mountStatus = value;
		}
	}

	[ProtoMember(11, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(12, Name = "mount_move")]
	public MoveInfo mountMove { get; set; }

	[ProtoMember(13, Name = "pet_move")]
	public MoveInfo petMove { get; set; }

	[ProtoMember(14, Name = "apparel_info")]
	public ApparelInfo apparelInfo { get; set; }

	[ProtoMember(15, Name = "clothes_info")]
	public ClothesInfo clothesInfo { get; set; }

	[ProtoMember(16, Name = "skin_id")]
	public uint skinId
	{
		get
		{
			return __pbn__skinId.GetValueOrDefault();
		}
		set
		{
			__pbn__skinId = value;
		}
	}

	[ProtoMember(17, Name = "platform_type")]
	public uint platformType
	{
		get
		{
			return __pbn__platformType.GetValueOrDefault();
		}
		set
		{
			__pbn__platformType = value;
		}
	}

	[ProtoMember(18, Name = "platform_account_id")]
	[DefaultValue("")]
	public string platformAccountId
	{
		get
		{
			return __pbn__platformAccountId ?? "";
		}
		set
		{
			__pbn__platformAccountId = value;
		}
	}

	[ProtoMember(19, Name = "platform_online_id")]
	[DefaultValue("")]
	public string platformOnlineId
	{
		get
		{
			return __pbn__platformOnlineId ?? "";
		}
		set
		{
			__pbn__platformOnlineId = value;
		}
	}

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

	public void SetHost(bool host)
	{
		if (!ProtoPoolBase.CheckDefault(host))
		{
			this.host = host;
		}
	}

	public bool ShouldSerializeHost()
	{
		return __pbn__host.HasValue;
	}

	public void ResetHost()
	{
		__pbn__host = null;
	}

	public void SetZone(uint zone)
	{
		if (!ProtoPoolBase.CheckDefault(zone))
		{
			this.zone = zone;
		}
	}

	public bool ShouldSerializeZone()
	{
		return __pbn__zone.HasValue;
	}

	public void ResetZone()
	{
		__pbn__zone = null;
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetMount(ulong mount)
	{
		if (!ProtoPoolBase.CheckDefault(mount))
		{
			this.mount = mount;
		}
	}

	public bool ShouldSerializeMount()
	{
		return __pbn__mount.HasValue;
	}

	public void ResetMount()
	{
		__pbn__mount = null;
	}

	public void SetMountStatus(uint mountStatus)
	{
		if (!ProtoPoolBase.CheckDefault(mountStatus))
		{
			this.mountStatus = mountStatus;
		}
	}

	public bool ShouldSerializeMountStatus()
	{
		return __pbn__mountStatus.HasValue;
	}

	public void ResetMountStatus()
	{
		__pbn__mountStatus = null;
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetSkinId(uint skinId)
	{
		if (!ProtoPoolBase.CheckDefault(skinId))
		{
			this.skinId = skinId;
		}
	}

	public bool ShouldSerializeSkinId()
	{
		return __pbn__skinId.HasValue;
	}

	public void ResetSkinId()
	{
		__pbn__skinId = null;
	}

	public void SetPlatformType(uint platformType)
	{
		if (!ProtoPoolBase.CheckDefault(platformType))
		{
			this.platformType = platformType;
		}
	}

	public bool ShouldSerializePlatformType()
	{
		return __pbn__platformType.HasValue;
	}

	public void ResetPlatformType()
	{
		__pbn__platformType = null;
	}

	public void SetPlatformAccountId(string platformAccountId)
	{
		if (!ProtoPoolBase.CheckDefault(platformAccountId))
		{
			this.platformAccountId = platformAccountId;
		}
	}

	public bool ShouldSerializePlatformAccountId()
	{
		return __pbn__platformAccountId != null;
	}

	public void ResetPlatformAccountId()
	{
		__pbn__platformAccountId = null;
	}

	public void SetPlatformOnlineId(string platformOnlineId)
	{
		if (!ProtoPoolBase.CheckDefault(platformOnlineId))
		{
			this.platformOnlineId = platformOnlineId;
		}
	}

	public bool ShouldSerializePlatformOnlineId()
	{
		return __pbn__platformOnlineId != null;
	}

	public void ResetPlatformOnlineId()
	{
		__pbn__platformOnlineId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		foreach (MoveInfo move in moves)
		{
			if (move != null)
			{
				ProtoFactory.Recycle(move);
			}
		}
		moves.Clear();
		ResetStatus();
		ResetHost();
		ResetZone();
		if (face != null)
		{
			ProtoFactory.Recycle(face);
			face = null;
		}
		ResetName();
		if (group != null)
		{
			ProtoFactory.Recycle(group);
			group = null;
		}
		ResetMount();
		ResetMountStatus();
		ResetReason();
		if (mountMove != null)
		{
			ProtoFactory.Recycle(mountMove);
			mountMove = null;
		}
		if (petMove != null)
		{
			ProtoFactory.Recycle(petMove);
			petMove = null;
		}
		if (apparelInfo != null)
		{
			ProtoFactory.Recycle(apparelInfo);
			apparelInfo = null;
		}
		if (clothesInfo != null)
		{
			ProtoFactory.Recycle(clothesInfo);
			clothesInfo = null;
		}
		ResetSkinId();
		ResetPlatformType();
		ResetPlatformAccountId();
		ResetPlatformOnlineId();
	}
}
