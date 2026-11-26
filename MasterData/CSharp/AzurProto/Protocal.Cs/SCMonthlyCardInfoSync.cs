using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMonthlyCardInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isFirst;

	[ProtoMember(1, Name = "monthly_card_info")]
	public MonthlyCardInfo monthlyCardInfo { get; set; }

	[ProtoMember(2, Name = "is_first")]
	public bool isFirst
	{
		get
		{
			return __pbn__isFirst == true;
		}
		set
		{
			__pbn__isFirst = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsFirst(bool isFirst)
	{
		if (!ProtoPoolBase.CheckDefault(isFirst))
		{
			this.isFirst = isFirst;
		}
	}

	public bool ShouldSerializeIsFirst()
	{
		return __pbn__isFirst.HasValue;
	}

	public void ResetIsFirst()
	{
		__pbn__isFirst = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (monthlyCardInfo != null)
		{
			ProtoFactory.Recycle(monthlyCardInfo);
			monthlyCardInfo = null;
		}
		ResetIsFirst();
	}
}
