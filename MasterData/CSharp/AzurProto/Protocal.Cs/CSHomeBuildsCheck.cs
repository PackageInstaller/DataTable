using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeBuildsCheck : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errCode;

	private uint? __pbn__errLabel;

	private string __pbn__errUrl;

	[ProtoMember(1, Name = "err_code")]
	public uint errCode
	{
		get
		{
			return __pbn__errCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errCode = value;
		}
	}

	[ProtoMember(2, Name = "err_label")]
	public uint errLabel
	{
		get
		{
			return __pbn__errLabel.GetValueOrDefault();
		}
		set
		{
			__pbn__errLabel = value;
		}
	}

	[ProtoMember(3, Name = "err_url")]
	[DefaultValue("")]
	public string errUrl
	{
		get
		{
			return __pbn__errUrl ?? "";
		}
		set
		{
			__pbn__errUrl = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrCode(uint errCode)
	{
		if (!ProtoPoolBase.CheckDefault(errCode))
		{
			this.errCode = errCode;
		}
	}

	public bool ShouldSerializeErrCode()
	{
		return __pbn__errCode.HasValue;
	}

	public void ResetErrCode()
	{
		__pbn__errCode = null;
	}

	public void SetErrLabel(uint errLabel)
	{
		if (!ProtoPoolBase.CheckDefault(errLabel))
		{
			this.errLabel = errLabel;
		}
	}

	public bool ShouldSerializeErrLabel()
	{
		return __pbn__errLabel.HasValue;
	}

	public void ResetErrLabel()
	{
		__pbn__errLabel = null;
	}

	public void SetErrUrl(string errUrl)
	{
		if (!ProtoPoolBase.CheckDefault(errUrl))
		{
			this.errUrl = errUrl;
		}
	}

	public bool ShouldSerializeErrUrl()
	{
		return __pbn__errUrl != null;
	}

	public void ResetErrUrl()
	{
		__pbn__errUrl = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrCode();
		ResetErrLabel();
		ResetErrUrl();
	}
}
