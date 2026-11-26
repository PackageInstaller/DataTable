using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelKillEvent : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class Detail : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private ulong? __pbn__uuid;

		private uint? __pbn__confId;

		private uint? __pbn__camp;

		private uint? __pbn__foType;

		private uint? __pbn__level;

		[ProtoMember(4, Name = "uuid")]
		public ulong uuid
		{
			get
			{
				return __pbn__uuid.GetValueOrDefault();
			}
			set
			{
				__pbn__uuid = value;
			}
		}

		[ProtoMember(1, Name = "conf_id")]
		public uint confId
		{
			get
			{
				return __pbn__confId.GetValueOrDefault();
			}
			set
			{
				__pbn__confId = value;
			}
		}

		[ProtoMember(2, Name = "camp")]
		public uint camp
		{
			get
			{
				return __pbn__camp.GetValueOrDefault();
			}
			set
			{
				__pbn__camp = value;
			}
		}

		[ProtoMember(3, Name = "fo_type")]
		public uint foType
		{
			get
			{
				return __pbn__foType.GetValueOrDefault();
			}
			set
			{
				__pbn__foType = value;
			}
		}

		[ProtoMember(5, Name = "level")]
		public uint level
		{
			get
			{
				return __pbn__level.GetValueOrDefault();
			}
			set
			{
				__pbn__level = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetUuid(ulong uuid)
		{
			if (!ProtoPoolBase.CheckDefault(uuid))
			{
				this.uuid = uuid;
			}
		}

		public bool ShouldSerializeUuid()
		{
			return __pbn__uuid.HasValue;
		}

		public void ResetUuid()
		{
			__pbn__uuid = null;
		}

		public void SetConfId(uint confId)
		{
			if (!ProtoPoolBase.CheckDefault(confId))
			{
				this.confId = confId;
			}
		}

		public bool ShouldSerializeConfId()
		{
			return __pbn__confId.HasValue;
		}

		public void ResetConfId()
		{
			__pbn__confId = null;
		}

		public void SetCamp(uint camp)
		{
			if (!ProtoPoolBase.CheckDefault(camp))
			{
				this.camp = camp;
			}
		}

		public bool ShouldSerializeCamp()
		{
			return __pbn__camp.HasValue;
		}

		public void ResetCamp()
		{
			__pbn__camp = null;
		}

		public void SetFoType(uint foType)
		{
			if (!ProtoPoolBase.CheckDefault(foType))
			{
				this.foType = foType;
			}
		}

		public bool ShouldSerializeFoType()
		{
			return __pbn__foType.HasValue;
		}

		public void ResetFoType()
		{
			__pbn__foType = null;
		}

		public void SetLevel(uint level)
		{
			if (!ProtoPoolBase.CheckDefault(level))
			{
				this.level = level;
			}
		}

		public bool ShouldSerializeLevel()
		{
			return __pbn__level.HasValue;
		}

		public void ResetLevel()
		{
			__pbn__level = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetUuid();
			ResetConfId();
			ResetCamp();
			ResetFoType();
			ResetLevel();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "from")]
	public Detail from { get; set; }

	[ProtoMember(2, Name = "to")]
	public Detail to { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (from != null)
		{
			ProtoFactory.Recycle(from);
			from = null;
		}
		if (to != null)
		{
			ProtoFactory.Recycle(to);
			to = null;
		}
	}
}
