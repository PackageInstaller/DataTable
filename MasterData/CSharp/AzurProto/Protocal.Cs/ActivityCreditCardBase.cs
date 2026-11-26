using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityCreditCardBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curMoney;

	private uint? __pbn__curLiability;

	private uint? __pbn__totalLoanMoney;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "cur_money")]
	public uint curMoney
	{
		get
		{
			return __pbn__curMoney.GetValueOrDefault();
		}
		set
		{
			__pbn__curMoney = value;
		}
	}

	[ProtoMember(2, Name = "card_base")]
	public List<CardBase> cardBases { get; } = new List<CardBase>();

	[ProtoMember(3, Name = "cur_liability")]
	public uint curLiability
	{
		get
		{
			return __pbn__curLiability.GetValueOrDefault();
		}
		set
		{
			__pbn__curLiability = value;
		}
	}

	[ProtoMember(4, Name = "history")]
	public List<ActivityCreditCardUseHistory> histories { get; } = new List<ActivityCreditCardUseHistory>();

	[ProtoMember(5, Name = "total_loan_money")]
	public uint totalLoanMoney
	{
		get
		{
			return __pbn__totalLoanMoney.GetValueOrDefault();
		}
		set
		{
			__pbn__totalLoanMoney = value;
		}
	}

	[ProtoMember(6, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurMoney(uint curMoney)
	{
		if (!ProtoPoolBase.CheckDefault(curMoney))
		{
			this.curMoney = curMoney;
		}
	}

	public bool ShouldSerializeCurMoney()
	{
		return __pbn__curMoney.HasValue;
	}

	public void ResetCurMoney()
	{
		__pbn__curMoney = null;
	}

	public void SetCurLiability(uint curLiability)
	{
		if (!ProtoPoolBase.CheckDefault(curLiability))
		{
			this.curLiability = curLiability;
		}
	}

	public bool ShouldSerializeCurLiability()
	{
		return __pbn__curLiability.HasValue;
	}

	public void ResetCurLiability()
	{
		__pbn__curLiability = null;
	}

	public void SetTotalLoanMoney(uint totalLoanMoney)
	{
		if (!ProtoPoolBase.CheckDefault(totalLoanMoney))
		{
			this.totalLoanMoney = totalLoanMoney;
		}
	}

	public bool ShouldSerializeTotalLoanMoney()
	{
		return __pbn__totalLoanMoney.HasValue;
	}

	public void ResetTotalLoanMoney()
	{
		__pbn__totalLoanMoney = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurMoney();
		foreach (CardBase cardBasis in cardBases)
		{
			if (cardBasis != null)
			{
				ProtoFactory.Recycle(cardBasis);
			}
		}
		cardBases.Clear();
		ResetCurLiability();
		foreach (ActivityCreditCardUseHistory history in histories)
		{
			if (history != null)
			{
				ProtoFactory.Recycle(history);
			}
		}
		histories.Clear();
		ResetTotalLoanMoney();
		ResetType();
	}
}
