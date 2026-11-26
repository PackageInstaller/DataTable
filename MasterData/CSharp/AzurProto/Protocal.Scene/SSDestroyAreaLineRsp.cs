using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSDestroyAreaLineRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__err;

	[ProtoMember(1, Name = "err")]
	public uint err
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

	public void SetErr(uint err)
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
