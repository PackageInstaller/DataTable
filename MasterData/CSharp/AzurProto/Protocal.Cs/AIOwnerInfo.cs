using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AIOwnerInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class OwnerInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private ulong? __pbn__uuid;

		private uint? __pbn__owner;

		[ProtoMember(1, Name = "uuid")]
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

		[ProtoMember(2, Name = "owner")]
		public uint owner
		{
			get
			{
				return __pbn__owner.GetValueOrDefault();
			}
			set
			{
				__pbn__owner = value;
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

		public void SetOwner(uint owner)
		{
			if (!ProtoPoolBase.CheckDefault(owner))
			{
				this.owner = owner;
			}
		}

		public bool ShouldSerializeOwner()
		{
			return __pbn__owner.HasValue;
		}

		public void ResetOwner()
		{
			__pbn__owner = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetUuid();
			ResetOwner();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<OwnerInfo> infos { get; } = new List<OwnerInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (OwnerInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
