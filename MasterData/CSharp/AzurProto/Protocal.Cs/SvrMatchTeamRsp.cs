using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrMatchTeamRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errcode;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrcode();
	}
}
