using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildsCheckCallbackData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__area;

	private uint? __pbn__partition;

	private uint? __pbn__platid;

	private string __pbn__openid;

	private uint? __pbn__timestamp;

	private uint? __pbn__buildId;

	private string __pbn__clientVersion;

	[ProtoMember(1, Name = "area")]
	public uint area
	{
		get
		{
			return __pbn__area.GetValueOrDefault();
		}
		set
		{
			__pbn__area = value;
		}
	}

	[ProtoMember(2, Name = "partition")]
	public uint partition
	{
		get
		{
			return __pbn__partition.GetValueOrDefault();
		}
		set
		{
			__pbn__partition = value;
		}
	}

	[ProtoMember(3, Name = "platid")]
	public uint platid
	{
		get
		{
			return __pbn__platid.GetValueOrDefault();
		}
		set
		{
			__pbn__platid = value;
		}
	}

	[ProtoMember(4, Name = "openid")]
	[DefaultValue("")]
	public string openid
	{
		get
		{
			return __pbn__openid ?? "";
		}
		set
		{
			__pbn__openid = value;
		}
	}

	[ProtoMember(5, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(6, Name = "build_id")]
	public uint buildId
	{
		get
		{
			return __pbn__buildId.GetValueOrDefault();
		}
		set
		{
			__pbn__buildId = value;
		}
	}

	[ProtoMember(7, Name = "client_version")]
	[DefaultValue("")]
	public string clientVersion
	{
		get
		{
			return __pbn__clientVersion ?? "";
		}
		set
		{
			__pbn__clientVersion = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetArea(uint area)
	{
		if (!ProtoPoolBase.CheckDefault(area))
		{
			this.area = area;
		}
	}

	public bool ShouldSerializeArea()
	{
		return __pbn__area.HasValue;
	}

	public void ResetArea()
	{
		__pbn__area = null;
	}

	public void SetPartition(uint partition)
	{
		if (!ProtoPoolBase.CheckDefault(partition))
		{
			this.partition = partition;
		}
	}

	public bool ShouldSerializePartition()
	{
		return __pbn__partition.HasValue;
	}

	public void ResetPartition()
	{
		__pbn__partition = null;
	}

	public void SetPlatid(uint platid)
	{
		if (!ProtoPoolBase.CheckDefault(platid))
		{
			this.platid = platid;
		}
	}

	public bool ShouldSerializePlatid()
	{
		return __pbn__platid.HasValue;
	}

	public void ResetPlatid()
	{
		__pbn__platid = null;
	}

	public void SetOpenid(string openid)
	{
		if (!ProtoPoolBase.CheckDefault(openid))
		{
			this.openid = openid;
		}
	}

	public bool ShouldSerializeOpenid()
	{
		return __pbn__openid != null;
	}

	public void ResetOpenid()
	{
		__pbn__openid = null;
	}

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetBuildId(uint buildId)
	{
		if (!ProtoPoolBase.CheckDefault(buildId))
		{
			this.buildId = buildId;
		}
	}

	public bool ShouldSerializeBuildId()
	{
		return __pbn__buildId.HasValue;
	}

	public void ResetBuildId()
	{
		__pbn__buildId = null;
	}

	public void SetClientVersion(string clientVersion)
	{
		if (!ProtoPoolBase.CheckDefault(clientVersion))
		{
			this.clientVersion = clientVersion;
		}
	}

	public bool ShouldSerializeClientVersion()
	{
		return __pbn__clientVersion != null;
	}

	public void ResetClientVersion()
	{
		__pbn__clientVersion = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetArea();
		ResetPartition();
		ResetPlatid();
		ResetOpenid();
		ResetTimestamp();
		ResetBuildId();
		ResetClientVersion();
	}
}
