using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSReportOnPlayer : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__reportID;

	private uint? __pbn__reportEntryID;

	private string __pbn__reason;

	private string __pbn__specialData;

	[ProtoMember(1, Name = "playerID")]
	public uint[] playerIDs { get; set; }

	[ProtoMember(2)]
	public uint reportID
	{
		get
		{
			return __pbn__reportID.GetValueOrDefault();
		}
		set
		{
			__pbn__reportID = value;
		}
	}

	[ProtoMember(3)]
	public uint reportEntryID
	{
		get
		{
			return __pbn__reportEntryID.GetValueOrDefault();
		}
		set
		{
			__pbn__reportEntryID = value;
		}
	}

	[ProtoMember(4, Name = "reason")]
	[DefaultValue("")]
	public string reason
	{
		get
		{
			return __pbn__reason ?? "";
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(5)]
	public ulong[] kiboGuids { get; set; }

	[ProtoMember(6, Name = "special_data")]
	[DefaultValue("")]
	public string specialData
	{
		get
		{
			return __pbn__specialData ?? "";
		}
		set
		{
			__pbn__specialData = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReportID(uint reportID)
	{
		if (!ProtoPoolBase.CheckDefault(reportID))
		{
			this.reportID = reportID;
		}
	}

	public bool ShouldSerializeReportID()
	{
		return __pbn__reportID.HasValue;
	}

	public void ResetReportID()
	{
		__pbn__reportID = null;
	}

	public void SetReportEntryID(uint reportEntryID)
	{
		if (!ProtoPoolBase.CheckDefault(reportEntryID))
		{
			this.reportEntryID = reportEntryID;
		}
	}

	public bool ShouldSerializeReportEntryID()
	{
		return __pbn__reportEntryID.HasValue;
	}

	public void ResetReportEntryID()
	{
		__pbn__reportEntryID = null;
	}

	public void SetReason(string reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason != null;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetSpecialData(string specialData)
	{
		if (!ProtoPoolBase.CheckDefault(specialData))
		{
			this.specialData = specialData;
		}
	}

	public bool ShouldSerializeSpecialData()
	{
		return __pbn__specialData != null;
	}

	public void ResetSpecialData()
	{
		__pbn__specialData = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		playerIDs = null;
		ResetReportID();
		ResetReportEntryID();
		ResetReason();
		kiboGuids = null;
		ResetSpecialData();
	}
}
