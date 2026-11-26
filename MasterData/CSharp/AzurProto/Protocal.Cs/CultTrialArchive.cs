using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CultTrialArchive : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__archiveId;

	private ulong? __pbn__finalScore;

	private uint? __pbn__startingId;

	private ulong? __pbn__archiveTime;

	private uint? __pbn__endingId;

	private string __pbn__guid;

	[ProtoMember(1, Name = "archive_id")]
	public uint archiveId
	{
		get
		{
			return __pbn__archiveId.GetValueOrDefault();
		}
		set
		{
			__pbn__archiveId = value;
		}
	}

	[ProtoMember(2, Name = "skill_tree_data")]
	public GrowUpSkillTreeData skillTreeData { get; set; }

	[ProtoMember(3, Name = "growup_train_attr")]
	public List<GrowUpTrainAttr> growupTrainAttrs { get; } = new List<GrowUpTrainAttr>();

	[ProtoMember(4, Name = "final_score")]
	public ulong finalScore
	{
		get
		{
			return __pbn__finalScore.GetValueOrDefault();
		}
		set
		{
			__pbn__finalScore = value;
		}
	}

	[ProtoMember(5, Name = "starting_id")]
	public uint startingId
	{
		get
		{
			return __pbn__startingId.GetValueOrDefault();
		}
		set
		{
			__pbn__startingId = value;
		}
	}

	[ProtoMember(6, Name = "archive_time")]
	public ulong archiveTime
	{
		get
		{
			return __pbn__archiveTime.GetValueOrDefault();
		}
		set
		{
			__pbn__archiveTime = value;
		}
	}

	[ProtoMember(7, Name = "assist_chars")]
	public List<GrowUpTrainAssistCharData> assistChars { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(8, Name = "ending_id")]
	public uint endingId
	{
		get
		{
			return __pbn__endingId.GetValueOrDefault();
		}
		set
		{
			__pbn__endingId = value;
		}
	}

	[ProtoMember(9, Name = "guid")]
	[DefaultValue("")]
	public string guid
	{
		get
		{
			return __pbn__guid ?? "";
		}
		set
		{
			__pbn__guid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetArchiveId(uint archiveId)
	{
		if (!ProtoPoolBase.CheckDefault(archiveId))
		{
			this.archiveId = archiveId;
		}
	}

	public bool ShouldSerializeArchiveId()
	{
		return __pbn__archiveId.HasValue;
	}

	public void ResetArchiveId()
	{
		__pbn__archiveId = null;
	}

	public void SetFinalScore(ulong finalScore)
	{
		if (!ProtoPoolBase.CheckDefault(finalScore))
		{
			this.finalScore = finalScore;
		}
	}

	public bool ShouldSerializeFinalScore()
	{
		return __pbn__finalScore.HasValue;
	}

	public void ResetFinalScore()
	{
		__pbn__finalScore = null;
	}

	public void SetStartingId(uint startingId)
	{
		if (!ProtoPoolBase.CheckDefault(startingId))
		{
			this.startingId = startingId;
		}
	}

	public bool ShouldSerializeStartingId()
	{
		return __pbn__startingId.HasValue;
	}

	public void ResetStartingId()
	{
		__pbn__startingId = null;
	}

	public void SetArchiveTime(ulong archiveTime)
	{
		if (!ProtoPoolBase.CheckDefault(archiveTime))
		{
			this.archiveTime = archiveTime;
		}
	}

	public bool ShouldSerializeArchiveTime()
	{
		return __pbn__archiveTime.HasValue;
	}

	public void ResetArchiveTime()
	{
		__pbn__archiveTime = null;
	}

	public void SetEndingId(uint endingId)
	{
		if (!ProtoPoolBase.CheckDefault(endingId))
		{
			this.endingId = endingId;
		}
	}

	public bool ShouldSerializeEndingId()
	{
		return __pbn__endingId.HasValue;
	}

	public void ResetEndingId()
	{
		__pbn__endingId = null;
	}

	public void SetGuid(string guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid != null;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetArchiveId();
		if (skillTreeData != null)
		{
			ProtoFactory.Recycle(skillTreeData);
			skillTreeData = null;
		}
		foreach (GrowUpTrainAttr growupTrainAttr in growupTrainAttrs)
		{
			if (growupTrainAttr != null)
			{
				ProtoFactory.Recycle(growupTrainAttr);
			}
		}
		growupTrainAttrs.Clear();
		ResetFinalScore();
		ResetStartingId();
		ResetArchiveTime();
		foreach (GrowUpTrainAssistCharData assistChar in assistChars)
		{
			if (assistChar != null)
			{
				ProtoFactory.Recycle(assistChar);
			}
		}
		assistChars.Clear();
		ResetEndingId();
		ResetGuid();
	}
}
