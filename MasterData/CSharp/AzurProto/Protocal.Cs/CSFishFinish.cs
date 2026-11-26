using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFishFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__success;

	[ProtoMember(1, Name = "success")]
	public bool success
	{
		get
		{
			return __pbn__success == true;
		}
		set
		{
			__pbn__success = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSuccess(bool success)
	{
		if (!ProtoPoolBase.CheckDefault(success))
		{
			this.success = success;
		}
	}

	public bool ShouldSerializeSuccess()
	{
		return __pbn__success.HasValue;
	}

	public void ResetSuccess()
	{
		__pbn__success = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSuccess();
	}
}
