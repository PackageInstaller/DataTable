using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeCurrency : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__currencyId;

	private uint? __pbn__currencyNum;

	[ProtoMember(1, Name = "currency_id")]
	public uint currencyId
	{
		get
		{
			return __pbn__currencyId.GetValueOrDefault();
		}
		set
		{
			__pbn__currencyId = value;
		}
	}

	[ProtoMember(2, Name = "currency_num")]
	public uint currencyNum
	{
		get
		{
			return __pbn__currencyNum.GetValueOrDefault();
		}
		set
		{
			__pbn__currencyNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurrencyId(uint currencyId)
	{
		if (!ProtoPoolBase.CheckDefault(currencyId))
		{
			this.currencyId = currencyId;
		}
	}

	public bool ShouldSerializeCurrencyId()
	{
		return __pbn__currencyId.HasValue;
	}

	public void ResetCurrencyId()
	{
		__pbn__currencyId = null;
	}

	public void SetCurrencyNum(uint currencyNum)
	{
		if (!ProtoPoolBase.CheckDefault(currencyNum))
		{
			this.currencyNum = currencyNum;
		}
	}

	public bool ShouldSerializeCurrencyNum()
	{
		return __pbn__currencyNum.HasValue;
	}

	public void ResetCurrencyNum()
	{
		__pbn__currencyNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurrencyId();
		ResetCurrencyNum();
	}
}
