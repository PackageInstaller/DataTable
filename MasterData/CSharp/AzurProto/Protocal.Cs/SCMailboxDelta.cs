using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMailboxDelta : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__capacityFullNotice;

	[ProtoMember(1, Name = "delta")]
	public MailboxDelta delta { get; set; }

	[ProtoMember(2, Name = "capacity_full_notice")]
	public bool capacityFullNotice
	{
		get
		{
			return __pbn__capacityFullNotice == true;
		}
		set
		{
			__pbn__capacityFullNotice = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCapacityFullNotice(bool capacityFullNotice)
	{
		if (!ProtoPoolBase.CheckDefault(capacityFullNotice))
		{
			this.capacityFullNotice = capacityFullNotice;
		}
	}

	public bool ShouldSerializeCapacityFullNotice()
	{
		return __pbn__capacityFullNotice.HasValue;
	}

	public void ResetCapacityFullNotice()
	{
		__pbn__capacityFullNotice = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (delta != null)
		{
			ProtoFactory.Recycle(delta);
			delta = null;
		}
		ResetCapacityFullNotice();
	}
}
