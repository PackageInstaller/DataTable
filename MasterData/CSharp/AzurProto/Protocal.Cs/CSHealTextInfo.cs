using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHealTextInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__receiveUid;

	[ProtoMember(1)]
	public List<HealTextInfo> healTextInfos { get; } = new List<HealTextInfo>();

	[ProtoMember(2, Name = "receive_uid")]
	public ulong receiveUid
	{
		get
		{
			return __pbn__receiveUid.GetValueOrDefault();
		}
		set
		{
			__pbn__receiveUid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReceiveUid(ulong receiveUid)
	{
		if (!ProtoPoolBase.CheckDefault(receiveUid))
		{
			this.receiveUid = receiveUid;
		}
	}

	public bool ShouldSerializeReceiveUid()
	{
		return __pbn__receiveUid.HasValue;
	}

	public void ResetReceiveUid()
	{
		__pbn__receiveUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HealTextInfo healTextInfo in healTextInfos)
		{
			if (healTextInfo != null)
			{
				ProtoFactory.Recycle(healTextInfo);
			}
		}
		healTextInfos.Clear();
		ResetReceiveUid();
	}
}
