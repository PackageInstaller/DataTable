using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopSiteData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__full;

	private uint? __pbn__tairGuarantee;

	[ProtoMember(1, Name = "sites")]
	public List<NestCoopSiteInfo> sites { get; } = new List<NestCoopSiteInfo>();

	[ProtoMember(2, Name = "full")]
	public bool full
	{
		get
		{
			return __pbn__full == true;
		}
		set
		{
			__pbn__full = value;
		}
	}

	[ProtoMember(3, Name = "limit_info")]
	public NestLimitInfo limitInfo { get; set; }

	[ProtoMember(4, Name = "team_heros")]
	public uint[] teamHeros { get; set; }

	[ProtoMember(5, Name = "tair_guarantee")]
	public uint tairGuarantee
	{
		get
		{
			return __pbn__tairGuarantee.GetValueOrDefault();
		}
		set
		{
			__pbn__tairGuarantee = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFull(bool full)
	{
		if (!ProtoPoolBase.CheckDefault(full))
		{
			this.full = full;
		}
	}

	public bool ShouldSerializeFull()
	{
		return __pbn__full.HasValue;
	}

	public void ResetFull()
	{
		__pbn__full = null;
	}

	public void SetTairGuarantee(uint tairGuarantee)
	{
		if (!ProtoPoolBase.CheckDefault(tairGuarantee))
		{
			this.tairGuarantee = tairGuarantee;
		}
	}

	public bool ShouldSerializeTairGuarantee()
	{
		return __pbn__tairGuarantee.HasValue;
	}

	public void ResetTairGuarantee()
	{
		__pbn__tairGuarantee = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NestCoopSiteInfo site in sites)
		{
			if (site != null)
			{
				ProtoFactory.Recycle(site);
			}
		}
		sites.Clear();
		ResetFull();
		if (limitInfo != null)
		{
			ProtoFactory.Recycle(limitInfo);
			limitInfo = null;
		}
		teamHeros = null;
		ResetTairGuarantee();
	}
}
