using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikePlayableTimerStartRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__errCode;

	[ProtoMember(1, Name = "err_code")]
	public int errCode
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrCode(int errCode)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrCode();
	}
}
