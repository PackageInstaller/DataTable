using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEventInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__optionalId;

	private bool? __pbn__isIdentifySuccess;

	[ProtoMember(1, Name = "optional_id")]
	public uint optionalId
	{
		get
		{
			return __pbn__optionalId.GetValueOrDefault();
		}
		set
		{
			__pbn__optionalId = value;
		}
	}

	[ProtoMember(2, Name = "is_identify_success")]
	public bool isIdentifySuccess
	{
		get
		{
			return __pbn__isIdentifySuccess == true;
		}
		set
		{
			__pbn__isIdentifySuccess = value;
		}
	}

	[ProtoMember(3, Name = "check_result")]
	public ATCheckResult checkResult { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOptionalId(uint optionalId)
	{
		if (!ProtoPoolBase.CheckDefault(optionalId))
		{
			this.optionalId = optionalId;
		}
	}

	public bool ShouldSerializeOptionalId()
	{
		return __pbn__optionalId.HasValue;
	}

	public void ResetOptionalId()
	{
		__pbn__optionalId = null;
	}

	public void SetIsIdentifySuccess(bool isIdentifySuccess)
	{
		if (!ProtoPoolBase.CheckDefault(isIdentifySuccess))
		{
			this.isIdentifySuccess = isIdentifySuccess;
		}
	}

	public bool ShouldSerializeIsIdentifySuccess()
	{
		return __pbn__isIdentifySuccess.HasValue;
	}

	public void ResetIsIdentifySuccess()
	{
		__pbn__isIdentifySuccess = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOptionalId();
		ResetIsIdentifySuccess();
		if (checkResult != null)
		{
			ProtoFactory.Recycle(checkResult);
			checkResult = null;
		}
	}
}
