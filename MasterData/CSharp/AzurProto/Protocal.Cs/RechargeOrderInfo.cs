using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RechargeOrderInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__gameOrderNo;

	private string __pbn__productId;

	private uint? __pbn__amount;

	private uint? __pbn__status;

	[ProtoMember(1, Name = "game_order_no")]
	[DefaultValue("")]
	public string gameOrderNo
	{
		get
		{
			return __pbn__gameOrderNo ?? "";
		}
		set
		{
			__pbn__gameOrderNo = value;
		}
	}

	[ProtoMember(2, Name = "product_id")]
	[DefaultValue("")]
	public string productId
	{
		get
		{
			return __pbn__productId ?? "";
		}
		set
		{
			__pbn__productId = value;
		}
	}

	[ProtoMember(3, Name = "amount")]
	public uint amount
	{
		get
		{
			return __pbn__amount.GetValueOrDefault();
		}
		set
		{
			__pbn__amount = value;
		}
	}

	[ProtoMember(4, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGameOrderNo(string gameOrderNo)
	{
		if (!ProtoPoolBase.CheckDefault(gameOrderNo))
		{
			this.gameOrderNo = gameOrderNo;
		}
	}

	public bool ShouldSerializeGameOrderNo()
	{
		return __pbn__gameOrderNo != null;
	}

	public void ResetGameOrderNo()
	{
		__pbn__gameOrderNo = null;
	}

	public void SetProductId(string productId)
	{
		if (!ProtoPoolBase.CheckDefault(productId))
		{
			this.productId = productId;
		}
	}

	public bool ShouldSerializeProductId()
	{
		return __pbn__productId != null;
	}

	public void ResetProductId()
	{
		__pbn__productId = null;
	}

	public void SetAmount(uint amount)
	{
		if (!ProtoPoolBase.CheckDefault(amount))
		{
			this.amount = amount;
		}
	}

	public bool ShouldSerializeAmount()
	{
		return __pbn__amount.HasValue;
	}

	public void ResetAmount()
	{
		__pbn__amount = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGameOrderNo();
		ResetProductId();
		ResetAmount();
		ResetStatus();
	}
}
