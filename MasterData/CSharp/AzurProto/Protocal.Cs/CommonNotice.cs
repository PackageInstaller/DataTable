using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonNotice : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__proto;

	private byte[] __pbn__notice;

	[ProtoMember(1, Name = "proto")]
	public int proto
	{
		get
		{
			return __pbn__proto.GetValueOrDefault();
		}
		set
		{
			__pbn__proto = value;
		}
	}

	[ProtoMember(2, Name = "notice")]
	public byte[] notice
	{
		get
		{
			return __pbn__notice;
		}
		set
		{
			__pbn__notice = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProto(int proto)
	{
		if (!ProtoPoolBase.CheckDefault(proto))
		{
			this.proto = proto;
		}
	}

	public bool ShouldSerializeProto()
	{
		return __pbn__proto.HasValue;
	}

	public void ResetProto()
	{
		__pbn__proto = null;
	}

	public void SetNotice(byte[] notice)
	{
		if (!ProtoPoolBase.CheckDefault(notice))
		{
			this.notice = notice;
		}
	}

	public bool ShouldSerializeNotice()
	{
		return __pbn__notice != null;
	}

	public void ResetNotice()
	{
		__pbn__notice = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProto();
		ResetNotice();
	}
}
