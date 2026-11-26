using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCReputationInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sendType;

	[ProtoMember(1, Name = "infos")]
	public List<ReputationInfo> infos { get; } = new List<ReputationInfo>();

	[ProtoMember(2, Name = "send_type")]
	public uint sendType
	{
		get
		{
			return __pbn__sendType.GetValueOrDefault();
		}
		set
		{
			__pbn__sendType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSendType(uint sendType)
	{
		if (!ProtoPoolBase.CheckDefault(sendType))
		{
			this.sendType = sendType;
		}
	}

	public bool ShouldSerializeSendType()
	{
		return __pbn__sendType.HasValue;
	}

	public void ResetSendType()
	{
		__pbn__sendType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ReputationInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		ResetSendType();
	}
}
