using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerCatchWorldBossInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class CatchRecord : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__petId;

		private ulong? __pbn__catchTime;

		[ProtoMember(1, Name = "pet_id")]
		public uint petId
		{
			get
			{
				return __pbn__petId.GetValueOrDefault();
			}
			set
			{
				__pbn__petId = value;
			}
		}

		[ProtoMember(2, Name = "catch_time")]
		public ulong catchTime
		{
			get
			{
				return __pbn__catchTime.GetValueOrDefault();
			}
			set
			{
				__pbn__catchTime = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetPetId(uint petId)
		{
			if (!ProtoPoolBase.CheckDefault(petId))
			{
				this.petId = petId;
			}
		}

		public bool ShouldSerializePetId()
		{
			return __pbn__petId.HasValue;
		}

		public void ResetPetId()
		{
			__pbn__petId = null;
		}

		public void SetCatchTime(ulong catchTime)
		{
			if (!ProtoPoolBase.CheckDefault(catchTime))
			{
				this.catchTime = catchTime;
			}
		}

		public bool ShouldSerializeCatchTime()
		{
			return __pbn__catchTime.HasValue;
		}

		public void ResetCatchTime()
		{
			__pbn__catchTime = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetPetId();
			ResetCatchTime();
		}
	}

	private IExtension __pbn__extensionData;

	private ulong? __pbn__lastUpdateTime;

	[ProtoMember(1, Name = "last_update_time")]
	public ulong lastUpdateTime
	{
		get
		{
			return __pbn__lastUpdateTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastUpdateTime = value;
		}
	}

	[ProtoMember(2, Name = "catch_records")]
	public List<CatchRecord> catchRecords { get; } = new List<CatchRecord>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLastUpdateTime(ulong lastUpdateTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastUpdateTime))
		{
			this.lastUpdateTime = lastUpdateTime;
		}
	}

	public bool ShouldSerializeLastUpdateTime()
	{
		return __pbn__lastUpdateTime.HasValue;
	}

	public void ResetLastUpdateTime()
	{
		__pbn__lastUpdateTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLastUpdateTime();
		foreach (CatchRecord catchRecord in catchRecords)
		{
			if (catchRecord != null)
			{
				ProtoFactory.Recycle(catchRecord);
			}
		}
		catchRecords.Clear();
	}
}
