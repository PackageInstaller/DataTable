using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCUploadClientLog : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__retCode;

	[ProtoMember(1, Name = "ret_code")]
	public uint retCode
	{
		get
		{
			return __pbn__retCode.GetValueOrDefault();
		}
		set
		{
			__pbn__retCode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRetCode(uint retCode)
	{
		if (!ProtoPoolBase.CheckDefault(retCode))
		{
			this.retCode = retCode;
		}
	}

	public bool ShouldSerializeRetCode()
	{
		return __pbn__retCode.HasValue;
	}

	public void ResetRetCode()
	{
		__pbn__retCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRetCode();
	}
}
