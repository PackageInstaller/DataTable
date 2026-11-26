using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetNewGuaranteeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guaranteeId;

	[ProtoMember(1, Name = "guarantee_id")]
	public uint guaranteeId
	{
		get
		{
			return __pbn__guaranteeId.GetValueOrDefault();
		}
		set
		{
			__pbn__guaranteeId = value;
		}
	}

	[ProtoMember(2, Name = "info")]
	public List<GuaranteeInfo> infoes { get; } = new List<GuaranteeInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuaranteeId(uint guaranteeId)
	{
		if (!ProtoPoolBase.CheckDefault(guaranteeId))
		{
			this.guaranteeId = guaranteeId;
		}
	}

	public bool ShouldSerializeGuaranteeId()
	{
		return __pbn__guaranteeId.HasValue;
	}

	public void ResetGuaranteeId()
	{
		__pbn__guaranteeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuaranteeId();
		foreach (GuaranteeInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
	}
}
