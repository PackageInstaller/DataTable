using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRescueObj : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class RescueInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private ulong? __pbn__fromUuid;

		private ulong? __pbn__tarUuid;

		private uint? __pbn__val;

		[ProtoMember(1, Name = "from_uuid")]
		public ulong fromUuid
		{
			get
			{
				return __pbn__fromUuid.GetValueOrDefault();
			}
			set
			{
				__pbn__fromUuid = value;
			}
		}

		[ProtoMember(2, Name = "tar_uuid")]
		public ulong tarUuid
		{
			get
			{
				return __pbn__tarUuid.GetValueOrDefault();
			}
			set
			{
				__pbn__tarUuid = value;
			}
		}

		[ProtoMember(3, Name = "val")]
		public uint val
		{
			get
			{
				return __pbn__val.GetValueOrDefault();
			}
			set
			{
				__pbn__val = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetFromUuid(ulong fromUuid)
		{
			if (!ProtoPoolBase.CheckDefault(fromUuid))
			{
				this.fromUuid = fromUuid;
			}
		}

		public bool ShouldSerializeFromUuid()
		{
			return __pbn__fromUuid.HasValue;
		}

		public void ResetFromUuid()
		{
			__pbn__fromUuid = null;
		}

		public void SetTarUuid(ulong tarUuid)
		{
			if (!ProtoPoolBase.CheckDefault(tarUuid))
			{
				this.tarUuid = tarUuid;
			}
		}

		public bool ShouldSerializeTarUuid()
		{
			return __pbn__tarUuid.HasValue;
		}

		public void ResetTarUuid()
		{
			__pbn__tarUuid = null;
		}

		public void SetVal(uint val)
		{
			if (!ProtoPoolBase.CheckDefault(val))
			{
				this.val = val;
			}
		}

		public bool ShouldSerializeVal()
		{
			return __pbn__val.HasValue;
		}

		public void ResetVal()
		{
			__pbn__val = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetFromUuid();
			ResetTarUuid();
			ResetVal();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rescue_infos")]
	public List<RescueInfo> rescueInfos { get; } = new List<RescueInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RescueInfo rescueInfo in rescueInfos)
		{
			if (rescueInfo != null)
			{
				ProtoFactory.Recycle(rescueInfo);
			}
		}
		rescueInfos.Clear();
	}
}
