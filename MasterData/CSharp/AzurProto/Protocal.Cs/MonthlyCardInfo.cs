using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonthlyCardInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__monthlyCardEndtime;

	private ulong? __pbn__monthlyCardClientRewardEndtime;

	[ProtoMember(1, Name = "monthly_card_endtime")]
	public ulong monthlyCardEndtime
	{
		get
		{
			return __pbn__monthlyCardEndtime.GetValueOrDefault();
		}
		set
		{
			__pbn__monthlyCardEndtime = value;
		}
	}

	[ProtoMember(2, Name = "monthly_card_client_reward_endtime")]
	public ulong monthlyCardClientRewardEndtime
	{
		get
		{
			return __pbn__monthlyCardClientRewardEndtime.GetValueOrDefault();
		}
		set
		{
			__pbn__monthlyCardClientRewardEndtime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMonthlyCardEndtime(ulong monthlyCardEndtime)
	{
		if (!ProtoPoolBase.CheckDefault(monthlyCardEndtime))
		{
			this.monthlyCardEndtime = monthlyCardEndtime;
		}
	}

	public bool ShouldSerializeMonthlyCardEndtime()
	{
		return __pbn__monthlyCardEndtime.HasValue;
	}

	public void ResetMonthlyCardEndtime()
	{
		__pbn__monthlyCardEndtime = null;
	}

	public void SetMonthlyCardClientRewardEndtime(ulong monthlyCardClientRewardEndtime)
	{
		if (!ProtoPoolBase.CheckDefault(monthlyCardClientRewardEndtime))
		{
			this.monthlyCardClientRewardEndtime = monthlyCardClientRewardEndtime;
		}
	}

	public bool ShouldSerializeMonthlyCardClientRewardEndtime()
	{
		return __pbn__monthlyCardClientRewardEndtime.HasValue;
	}

	public void ResetMonthlyCardClientRewardEndtime()
	{
		__pbn__monthlyCardClientRewardEndtime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMonthlyCardEndtime();
		ResetMonthlyCardClientRewardEndtime();
	}
}
