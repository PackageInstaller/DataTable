using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopSiteInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__siteId;

	private uint? __pbn__siteLevel;

	private uint? __pbn__status;

	[ProtoMember(1, Name = "site_id")]
	public uint siteId
	{
		get
		{
			return __pbn__siteId.GetValueOrDefault();
		}
		set
		{
			__pbn__siteId = value;
		}
	}

	[ProtoMember(2, Name = "site_level")]
	public uint siteLevel
	{
		get
		{
			return __pbn__siteLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__siteLevel = value;
		}
	}

	[ProtoMember(3, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSiteId(uint siteId)
	{
		if (!ProtoPoolBase.CheckDefault(siteId))
		{
			this.siteId = siteId;
		}
	}

	public bool ShouldSerializeSiteId()
	{
		return __pbn__siteId.HasValue;
	}

	public void ResetSiteId()
	{
		__pbn__siteId = null;
	}

	public void SetSiteLevel(uint siteLevel)
	{
		if (!ProtoPoolBase.CheckDefault(siteLevel))
		{
			this.siteLevel = siteLevel;
		}
	}

	public bool ShouldSerializeSiteLevel()
	{
		return __pbn__siteLevel.HasValue;
	}

	public void ResetSiteLevel()
	{
		__pbn__siteLevel = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSiteId();
		ResetSiteLevel();
		ResetStatus();
	}
}
