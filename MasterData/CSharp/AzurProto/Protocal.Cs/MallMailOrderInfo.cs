using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MallMailOrderInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailGuid;

	[ProtoMember(1, Name = "mail_guid")]
	public ulong mailGuid
	{
		get
		{
			return __pbn__mailGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__mailGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailGuid(ulong mailGuid)
	{
		if (!ProtoPoolBase.CheckDefault(mailGuid))
		{
			this.mailGuid = mailGuid;
		}
	}

	public bool ShouldSerializeMailGuid()
	{
		return __pbn__mailGuid.HasValue;
	}

	public void ResetMailGuid()
	{
		__pbn__mailGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailGuid();
	}
}
