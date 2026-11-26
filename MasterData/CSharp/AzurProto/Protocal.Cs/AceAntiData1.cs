using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AceAntiData1 : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__data;

	[ProtoMember(1, Name = "account_info")]
	public AceAccountInfo accountInfo { get; set; }

	[ProtoMember(2, Name = "data")]
	public byte[] data
	{
		get
		{
			return __pbn__data;
		}
		set
		{
			__pbn__data = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetData(byte[] data)
	{
		if (!ProtoPoolBase.CheckDefault(data))
		{
			this.data = data;
		}
	}

	public bool ShouldSerializeData()
	{
		return __pbn__data != null;
	}

	public void ResetData()
	{
		__pbn__data = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (accountInfo != null)
		{
			ProtoFactory.Recycle(accountInfo);
			accountInfo = null;
		}
		ResetData();
	}
}
