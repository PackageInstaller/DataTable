using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ServerDebugInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__time;

	private string __pbn__info;

	[ProtoMember(1, Name = "time")]
	public ulong time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(2, Name = "info")]
	[DefaultValue("")]
	public string info
	{
		get
		{
			return __pbn__info ?? "";
		}
		set
		{
			__pbn__info = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTime(ulong time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetInfo(string info)
	{
		if (!ProtoPoolBase.CheckDefault(info))
		{
			this.info = info;
		}
	}

	public bool ShouldSerializeInfo()
	{
		return __pbn__info != null;
	}

	public void ResetInfo()
	{
		__pbn__info = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTime();
		ResetInfo();
	}
}
