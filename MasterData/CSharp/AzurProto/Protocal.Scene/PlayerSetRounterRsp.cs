using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class PlayerSetRounterRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__err;

	[ProtoMember(1, Name = "err")]
	public int err
	{
		get
		{
			return __pbn__err.GetValueOrDefault();
		}
		set
		{
			__pbn__err = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErr(int err)
	{
		if (!ProtoPoolBase.CheckDefault(err))
		{
			this.err = err;
		}
	}

	public bool ShouldSerializeErr()
	{
		return __pbn__err.HasValue;
	}

	public void ResetErr()
	{
		__pbn__err = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErr();
	}
}
