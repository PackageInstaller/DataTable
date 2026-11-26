using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AITreeInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class AIInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private ulong? __pbn__uuid;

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

		[ProtoMember(2, Name = "params")]
		public uint[] @params { get; set; }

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

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetUuid();
			@params = null;
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<AIInfo> infos { get; } = new List<AIInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AIInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
