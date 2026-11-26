using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RechargePopupData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__popupId;

	private uint? __pbn__paySource;

	private uint? __pbn__purchaseSdkId;

	[ProtoMember(1, Name = "popup_id")]
	public uint popupId
	{
		get
		{
			return __pbn__popupId.GetValueOrDefault();
		}
		set
		{
			__pbn__popupId = value;
		}
	}

	[ProtoMember(2, Name = "mall_data")]
	public SCPlayerMallPaySuccessNtf mallData { get; set; }

	[ProtoMember(3, Name = "non_mall_data")]
	public SCPlayerNoMallPaySuccessNtf nonMallData { get; set; }

	[ProtoMember(4, Name = "battlepass_data")]
	public SCBattlePassPayRewards battlepassData { get; set; }

	[ProtoMember(5, Name = "recharge_diamond")]
	public SCPlayerMallGetRechargeDiamond rechargeDiamond { get; set; }

	[ProtoMember(6, Name = "monthly_card_data")]
	public SCPlayerMonthlyCardSuccessNtf monthlyCardData { get; set; }

	[ProtoMember(7, Name = "pay_source")]
	public uint paySource
	{
		get
		{
			return __pbn__paySource.GetValueOrDefault();
		}
		set
		{
			__pbn__paySource = value;
		}
	}

	[ProtoMember(8, Name = "purchase_sdk_id")]
	public uint purchaseSdkId
	{
		get
		{
			return __pbn__purchaseSdkId.GetValueOrDefault();
		}
		set
		{
			__pbn__purchaseSdkId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPopupId(uint popupId)
	{
		if (!ProtoPoolBase.CheckDefault(popupId))
		{
			this.popupId = popupId;
		}
	}

	public bool ShouldSerializePopupId()
	{
		return __pbn__popupId.HasValue;
	}

	public void ResetPopupId()
	{
		__pbn__popupId = null;
	}

	public void SetPaySource(uint paySource)
	{
		if (!ProtoPoolBase.CheckDefault(paySource))
		{
			this.paySource = paySource;
		}
	}

	public bool ShouldSerializePaySource()
	{
		return __pbn__paySource.HasValue;
	}

	public void ResetPaySource()
	{
		__pbn__paySource = null;
	}

	public void SetPurchaseSdkId(uint purchaseSdkId)
	{
		if (!ProtoPoolBase.CheckDefault(purchaseSdkId))
		{
			this.purchaseSdkId = purchaseSdkId;
		}
	}

	public bool ShouldSerializePurchaseSdkId()
	{
		return __pbn__purchaseSdkId.HasValue;
	}

	public void ResetPurchaseSdkId()
	{
		__pbn__purchaseSdkId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPopupId();
		if (mallData != null)
		{
			ProtoFactory.Recycle(mallData);
			mallData = null;
		}
		if (nonMallData != null)
		{
			ProtoFactory.Recycle(nonMallData);
			nonMallData = null;
		}
		if (battlepassData != null)
		{
			ProtoFactory.Recycle(battlepassData);
			battlepassData = null;
		}
		if (rechargeDiamond != null)
		{
			ProtoFactory.Recycle(rechargeDiamond);
			rechargeDiamond = null;
		}
		if (monthlyCardData != null)
		{
			ProtoFactory.Recycle(monthlyCardData);
			monthlyCardData = null;
		}
		ResetPaySource();
		ResetPurchaseSdkId();
	}
}
