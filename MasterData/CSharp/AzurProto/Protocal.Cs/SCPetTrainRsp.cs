using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetTrainRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isSuccess;

	[ProtoMember(1, Name = "is_success")]
	public bool isSuccess
	{
		get
		{
			return __pbn__isSuccess == true;
		}
		set
		{
			__pbn__isSuccess = value;
		}
	}

	[ProtoMember(2, Name = "reward")]
	public Rewards reward { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsSuccess(bool isSuccess)
	{
		if (!ProtoPoolBase.CheckDefault(isSuccess))
		{
			this.isSuccess = isSuccess;
		}
	}

	public bool ShouldSerializeIsSuccess()
	{
		return __pbn__isSuccess.HasValue;
	}

	public void ResetIsSuccess()
	{
		__pbn__isSuccess = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsSuccess();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
	}
}
