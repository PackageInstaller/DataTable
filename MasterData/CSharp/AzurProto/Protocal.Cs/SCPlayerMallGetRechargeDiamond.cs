using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerMallGetRechargeDiamond : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__purchaseSdkId;

	private uint? __pbn__buyCount;

	private uint? __pbn__rechargeDiamondNum;

	private uint? __pbn__firstRechargeBonus;

	private uint? __pbn__rechargeBonus;

	private ulong? __pbn__firstRechargeTime;

	[ProtoMember(1, Name = "purchase_sdk_id_list")]
	public uint[] purchaseSdkIdLists { get; set; }

	[ProtoMember(2, Name = "first_recharge_time_list")]
	public ulong[] firstRechargeTimeLists { get; set; }

	[ProtoMember(3, Name = "purchase_sdk_id")]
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

	[ProtoMember(4, Name = "buy_count")]
	public uint buyCount
	{
		get
		{
			return __pbn__buyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__buyCount = value;
		}
	}

	[ProtoMember(5, Name = "recharge_diamond_num")]
	public uint rechargeDiamondNum
	{
		get
		{
			return __pbn__rechargeDiamondNum.GetValueOrDefault();
		}
		set
		{
			__pbn__rechargeDiamondNum = value;
		}
	}

	[ProtoMember(6, Name = "first_recharge_bonus")]
	public uint firstRechargeBonus
	{
		get
		{
			return __pbn__firstRechargeBonus.GetValueOrDefault();
		}
		set
		{
			__pbn__firstRechargeBonus = value;
		}
	}

	[ProtoMember(7, Name = "recharge_bonus")]
	public uint rechargeBonus
	{
		get
		{
			return __pbn__rechargeBonus.GetValueOrDefault();
		}
		set
		{
			__pbn__rechargeBonus = value;
		}
	}

	[ProtoMember(8, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(9, Name = "first_recharge_time")]
	public ulong firstRechargeTime
	{
		get
		{
			return __pbn__firstRechargeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__firstRechargeTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetBuyCount(uint buyCount)
	{
		if (!ProtoPoolBase.CheckDefault(buyCount))
		{
			this.buyCount = buyCount;
		}
	}

	public bool ShouldSerializeBuyCount()
	{
		return __pbn__buyCount.HasValue;
	}

	public void ResetBuyCount()
	{
		__pbn__buyCount = null;
	}

	public void SetRechargeDiamondNum(uint rechargeDiamondNum)
	{
		if (!ProtoPoolBase.CheckDefault(rechargeDiamondNum))
		{
			this.rechargeDiamondNum = rechargeDiamondNum;
		}
	}

	public bool ShouldSerializeRechargeDiamondNum()
	{
		return __pbn__rechargeDiamondNum.HasValue;
	}

	public void ResetRechargeDiamondNum()
	{
		__pbn__rechargeDiamondNum = null;
	}

	public void SetFirstRechargeBonus(uint firstRechargeBonus)
	{
		if (!ProtoPoolBase.CheckDefault(firstRechargeBonus))
		{
			this.firstRechargeBonus = firstRechargeBonus;
		}
	}

	public bool ShouldSerializeFirstRechargeBonus()
	{
		return __pbn__firstRechargeBonus.HasValue;
	}

	public void ResetFirstRechargeBonus()
	{
		__pbn__firstRechargeBonus = null;
	}

	public void SetRechargeBonus(uint rechargeBonus)
	{
		if (!ProtoPoolBase.CheckDefault(rechargeBonus))
		{
			this.rechargeBonus = rechargeBonus;
		}
	}

	public bool ShouldSerializeRechargeBonus()
	{
		return __pbn__rechargeBonus.HasValue;
	}

	public void ResetRechargeBonus()
	{
		__pbn__rechargeBonus = null;
	}

	public void SetFirstRechargeTime(ulong firstRechargeTime)
	{
		if (!ProtoPoolBase.CheckDefault(firstRechargeTime))
		{
			this.firstRechargeTime = firstRechargeTime;
		}
	}

	public bool ShouldSerializeFirstRechargeTime()
	{
		return __pbn__firstRechargeTime.HasValue;
	}

	public void ResetFirstRechargeTime()
	{
		__pbn__firstRechargeTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		purchaseSdkIdLists = null;
		firstRechargeTimeLists = null;
		ResetPurchaseSdkId();
		ResetBuyCount();
		ResetRechargeDiamondNum();
		ResetFirstRechargeBonus();
		ResetRechargeBonus();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetFirstRechargeTime();
	}
}
