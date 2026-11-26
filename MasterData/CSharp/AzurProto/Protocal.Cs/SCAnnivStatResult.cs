using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAnnivStatResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errcode;

	private string __pbn__dataJson;

	private uint? __pbn__total;

	[ProtoMember(1, Name = "errcode")]
	public uint errcode
	{
		get
		{
			return __pbn__errcode.GetValueOrDefault();
		}
		set
		{
			__pbn__errcode = value;
		}
	}

	[ProtoMember(2, Name = "data_json")]
	[DefaultValue("")]
	public string dataJson
	{
		get
		{
			return __pbn__dataJson ?? "";
		}
		set
		{
			__pbn__dataJson = value;
		}
	}

	[ProtoMember(3, Name = "total")]
	public uint total
	{
		get
		{
			return __pbn__total.GetValueOrDefault();
		}
		set
		{
			__pbn__total = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrcode(uint errcode)
	{
		if (!ProtoPoolBase.CheckDefault(errcode))
		{
			this.errcode = errcode;
		}
	}

	public bool ShouldSerializeErrcode()
	{
		return __pbn__errcode.HasValue;
	}

	public void ResetErrcode()
	{
		__pbn__errcode = null;
	}

	public void SetDataJson(string dataJson)
	{
		if (!ProtoPoolBase.CheckDefault(dataJson))
		{
			this.dataJson = dataJson;
		}
	}

	public bool ShouldSerializeDataJson()
	{
		return __pbn__dataJson != null;
	}

	public void ResetDataJson()
	{
		__pbn__dataJson = null;
	}

	public void SetTotal(uint total)
	{
		if (!ProtoPoolBase.CheckDefault(total))
		{
			this.total = total;
		}
	}

	public bool ShouldSerializeTotal()
	{
		return __pbn__total.HasValue;
	}

	public void ResetTotal()
	{
		__pbn__total = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrcode();
		ResetDataJson();
		ResetTotal();
	}
}
