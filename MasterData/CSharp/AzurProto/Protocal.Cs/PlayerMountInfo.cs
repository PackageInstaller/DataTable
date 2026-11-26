using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerMountInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__rideId;

	private ulong? __pbn__lastFlyRideId;

	private ulong? __pbn__lastRideId;

	[ProtoMember(1, Name = "ride_id")]
	public ulong rideId
	{
		get
		{
			return __pbn__rideId.GetValueOrDefault();
		}
		set
		{
			__pbn__rideId = value;
		}
	}

	[ProtoMember(2, Name = "mount_saddlerys")]
	public uint[] mountSaddlerys { get; set; }

	[ProtoMember(3, Name = "pet_2_ids")]
	public List<Pet2Guids> pet2Ids { get; } = new List<Pet2Guids>();

	[ProtoMember(4, Name = "last_fly_ride_id")]
	public ulong lastFlyRideId
	{
		get
		{
			return __pbn__lastFlyRideId.GetValueOrDefault();
		}
		set
		{
			__pbn__lastFlyRideId = value;
		}
	}

	[ProtoMember(5, Name = "last_ride_id")]
	public ulong lastRideId
	{
		get
		{
			return __pbn__lastRideId.GetValueOrDefault();
		}
		set
		{
			__pbn__lastRideId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRideId(ulong rideId)
	{
		if (!ProtoPoolBase.CheckDefault(rideId))
		{
			this.rideId = rideId;
		}
	}

	public bool ShouldSerializeRideId()
	{
		return __pbn__rideId.HasValue;
	}

	public void ResetRideId()
	{
		__pbn__rideId = null;
	}

	public void SetLastFlyRideId(ulong lastFlyRideId)
	{
		if (!ProtoPoolBase.CheckDefault(lastFlyRideId))
		{
			this.lastFlyRideId = lastFlyRideId;
		}
	}

	public bool ShouldSerializeLastFlyRideId()
	{
		return __pbn__lastFlyRideId.HasValue;
	}

	public void ResetLastFlyRideId()
	{
		__pbn__lastFlyRideId = null;
	}

	public void SetLastRideId(ulong lastRideId)
	{
		if (!ProtoPoolBase.CheckDefault(lastRideId))
		{
			this.lastRideId = lastRideId;
		}
	}

	public bool ShouldSerializeLastRideId()
	{
		return __pbn__lastRideId.HasValue;
	}

	public void ResetLastRideId()
	{
		__pbn__lastRideId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRideId();
		mountSaddlerys = null;
		foreach (Pet2Guids pet2Id in pet2Ids)
		{
			if (pet2Id != null)
			{
				ProtoFactory.Recycle(pet2Id);
			}
		}
		pet2Ids.Clear();
		ResetLastFlyRideId();
		ResetLastRideId();
	}
}
