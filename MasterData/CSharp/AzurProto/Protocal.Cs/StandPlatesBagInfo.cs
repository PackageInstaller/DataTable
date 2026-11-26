using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StandPlatesBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__config;

	private string __pbn__url;

	private uint? __pbn__num;

	private uint? __pbn__deadtime;

	private bool? __pbn__deleted;

	[ProtoMember(1, Name = "config")]
	public uint config
	{
		get
		{
			return __pbn__config.GetValueOrDefault();
		}
		set
		{
			__pbn__config = value;
		}
	}

	[ProtoMember(2, Name = "url")]
	[DefaultValue("")]
	public string url
	{
		get
		{
			return __pbn__url ?? "";
		}
		set
		{
			__pbn__url = value;
		}
	}

	[ProtoMember(3, Name = "num")]
	public uint num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	[ProtoMember(4, Name = "deadtime")]
	public uint deadtime
	{
		get
		{
			return __pbn__deadtime.GetValueOrDefault();
		}
		set
		{
			__pbn__deadtime = value;
		}
	}

	[ProtoMember(5, Name = "deleted")]
	public bool deleted
	{
		get
		{
			return __pbn__deleted == true;
		}
		set
		{
			__pbn__deleted = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetConfig(uint config)
	{
		if (!ProtoPoolBase.CheckDefault(config))
		{
			this.config = config;
		}
	}

	public bool ShouldSerializeConfig()
	{
		return __pbn__config.HasValue;
	}

	public void ResetConfig()
	{
		__pbn__config = null;
	}

	public void SetUrl(string url)
	{
		if (!ProtoPoolBase.CheckDefault(url))
		{
			this.url = url;
		}
	}

	public bool ShouldSerializeUrl()
	{
		return __pbn__url != null;
	}

	public void ResetUrl()
	{
		__pbn__url = null;
	}

	public void SetNum(uint num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public void SetDeadtime(uint deadtime)
	{
		if (!ProtoPoolBase.CheckDefault(deadtime))
		{
			this.deadtime = deadtime;
		}
	}

	public bool ShouldSerializeDeadtime()
	{
		return __pbn__deadtime.HasValue;
	}

	public void ResetDeadtime()
	{
		__pbn__deadtime = null;
	}

	public void SetDeleted(bool deleted)
	{
		if (!ProtoPoolBase.CheckDefault(deleted))
		{
			this.deleted = deleted;
		}
	}

	public bool ShouldSerializeDeleted()
	{
		return __pbn__deleted.HasValue;
	}

	public void ResetDeleted()
	{
		__pbn__deleted = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConfig();
		ResetUrl();
		ResetNum();
		ResetDeadtime();
		ResetDeleted();
	}
}
