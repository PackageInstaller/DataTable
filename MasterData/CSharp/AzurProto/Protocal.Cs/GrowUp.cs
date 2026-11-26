using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curStage;

	private uint? __pbn__curGrowupStage;

	private uint? __pbn__curGrowupTrailStage;

	private uint? __pbn__curStartingId;

	private uint? __pbn__curCostExpeditionCount;

	private uint? __pbn__actionCount;

	private uint? __pbn__growupTrainExp;

	private uint? __pbn__selectTrailId;

	private uint? __pbn__outsideScore;

	private ulong? __pbn__finalScore;

	private uint? __pbn__restInteractPendingId;

	private ulong? __pbn__guid;

	private ulong? __pbn__archiveGuid;

	private uint? __pbn__curStartingDifficultLv;

	private uint? __pbn__isTouchHead;

	private uint? __pbn__restInteractChance;

	[ProtoMember(1, Name = "cur_stage")]
	public uint curStage
	{
		get
		{
			return __pbn__curStage.GetValueOrDefault();
		}
		set
		{
			__pbn__curStage = value;
		}
	}

	[ProtoMember(2, Name = "cur_growup_stage")]
	public uint curGrowupStage
	{
		get
		{
			return __pbn__curGrowupStage.GetValueOrDefault();
		}
		set
		{
			__pbn__curGrowupStage = value;
		}
	}

	[ProtoMember(3, Name = "cur_growup_trail_stage")]
	public uint curGrowupTrailStage
	{
		get
		{
			return __pbn__curGrowupTrailStage.GetValueOrDefault();
		}
		set
		{
			__pbn__curGrowupTrailStage = value;
		}
	}

	[ProtoMember(4, Name = "cur_starting_id")]
	public uint curStartingId
	{
		get
		{
			return __pbn__curStartingId.GetValueOrDefault();
		}
		set
		{
			__pbn__curStartingId = value;
		}
	}

	[ProtoMember(5, Name = "cur_cost_expedition_count")]
	public uint curCostExpeditionCount
	{
		get
		{
			return __pbn__curCostExpeditionCount.GetValueOrDefault();
		}
		set
		{
			__pbn__curCostExpeditionCount = value;
		}
	}

	[ProtoMember(6, Name = "event_datas")]
	public List<GrowUpEventData> eventDatas { get; } = new List<GrowUpEventData>();

	[ProtoMember(7, Name = "action_count")]
	public uint actionCount
	{
		get
		{
			return __pbn__actionCount.GetValueOrDefault();
		}
		set
		{
			__pbn__actionCount = value;
		}
	}

	[ProtoMember(8, Name = "growup_stamina")]
	public GrowUpStamina growupStamina { get; set; }

	[ProtoMember(9, Name = "growup_mood")]
	public GrowUpMood growupMood { get; set; }

	[ProtoMember(10, Name = "growup_status")]
	public List<GrowUpStatus> growupStatus { get; } = new List<GrowUpStatus>();

	[ProtoMember(11, Name = "growup_train_attr")]
	public List<GrowUpTrainAttr> growupTrainAttrs { get; } = new List<GrowUpTrainAttr>();

	[ProtoMember(12, Name = "growup_trait")]
	public List<GrowUpTrait> growupTraits { get; } = new List<GrowUpTrait>();

	[ProtoMember(13, Name = "trails")]
	public List<GrowUpTrailData> trails { get; } = new List<GrowUpTrailData>();

	[ProtoMember(14, Name = "train_options")]
	public List<GrowUpTrainOptionData> trainOptions { get; } = new List<GrowUpTrainOptionData>();

	[ProtoMember(15, Name = "assist_chars")]
	public List<GrowUpTrainAssistCharData> assistChars { get; } = new List<GrowUpTrainAssistCharData>();

	[ProtoMember(16, Name = "growup_train_exp")]
	public uint growupTrainExp
	{
		get
		{
			return __pbn__growupTrainExp.GetValueOrDefault();
		}
		set
		{
			__pbn__growupTrainExp = value;
		}
	}

	[ProtoMember(17, Name = "select_effects")]
	public List<GrowUpSelectEffectData> selectEffects { get; } = new List<GrowUpSelectEffectData>();

	[ProtoMember(18, Name = "final_wins")]
	public List<GrowUpFinalWinStartList> finalWins { get; } = new List<GrowUpFinalWinStartList>();

	[ProtoMember(19, Name = "select_trail_id")]
	public uint selectTrailId
	{
		get
		{
			return __pbn__selectTrailId.GetValueOrDefault();
		}
		set
		{
			__pbn__selectTrailId = value;
		}
	}

	[ProtoMember(21, Name = "skill_tree_data")]
	public GrowUpSkillTreeData skillTreeData { get; set; }

	[ProtoMember(22, Name = "outside_datas")]
	public List<GrowUpOutSideData> outsideDatas { get; } = new List<GrowUpOutSideData>();

	[ProtoMember(23, Name = "outside_score")]
	public uint outsideScore
	{
		get
		{
			return __pbn__outsideScore.GetValueOrDefault();
		}
		set
		{
			__pbn__outsideScore = value;
		}
	}

	[ProtoMember(24, Name = "endless_info")]
	public GrowUpEndlessInfo endlessInfo { get; set; }

	[ProtoMember(25, Name = "end_data")]
	public GrowUpEndBookData endData { get; set; }

	[ProtoMember(26, Name = "unlock_events")]
	public uint[] unlockEvents { get; set; }

	[ProtoMember(27, Name = "final_score")]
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

	[ProtoMember(28, Name = "evt_records")]
	public List<GrowUpEventRecord> evtRecords { get; } = new List<GrowUpEventRecord>();

	[ProtoMember(29, Name = "rest_interact_pending_id")]
	public uint restInteractPendingId
	{
		get
		{
			return __pbn__restInteractPendingId.GetValueOrDefault();
		}
		set
		{
			__pbn__restInteractPendingId = value;
		}
	}

	[ProtoMember(30, Name = "day_start_snapshot")]
	public GrowUpDayStartSnapshot dayStartSnapshot { get; set; }

	[ProtoMember(31, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(32, Name = "archive_guid")]
	public ulong archiveGuid
	{
		get
		{
			return __pbn__archiveGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__archiveGuid = value;
		}
	}

	[ProtoMember(33, Name = "cur_event_data")]
	public SCActivityGrowUpEventInfoRsp curEventData { get; set; }

	[ProtoMember(34, Name = "cur_starting_difficult_lv")]
	public uint curStartingDifficultLv
	{
		get
		{
			return __pbn__curStartingDifficultLv.GetValueOrDefault();
		}
		set
		{
			__pbn__curStartingDifficultLv = value;
		}
	}

	[ProtoMember(35, Name = "is_touch_head")]
	public uint isTouchHead
	{
		get
		{
			return __pbn__isTouchHead.GetValueOrDefault();
		}
		set
		{
			__pbn__isTouchHead = value;
		}
	}

	[ProtoMember(36, Name = "rand_info")]
	public List<GrowUpRandIdInfo> randInfoes { get; } = new List<GrowUpRandIdInfo>();

	[ProtoMember(37, Name = "last_check_result")]
	public ATCheckResult lastCheckResult { get; set; }

	[ProtoMember(38, Name = "cond_accum_data")]
	public GrowUpCondAccumData condAccumData { get; set; }

	[ProtoMember(39, Name = "cond_round_data")]
	public GrowUpCondRoundData condRoundData { get; set; }

	[ProtoMember(40, Name = "rest_interact_chance")]
	public uint restInteractChance
	{
		get
		{
			return __pbn__restInteractChance.GetValueOrDefault();
		}
		set
		{
			__pbn__restInteractChance = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurStage(uint curStage)
	{
		if (!ProtoPoolBase.CheckDefault(curStage))
		{
			this.curStage = curStage;
		}
	}

	public bool ShouldSerializeCurStage()
	{
		return __pbn__curStage.HasValue;
	}

	public void ResetCurStage()
	{
		__pbn__curStage = null;
	}

	public void SetCurGrowupStage(uint curGrowupStage)
	{
		if (!ProtoPoolBase.CheckDefault(curGrowupStage))
		{
			this.curGrowupStage = curGrowupStage;
		}
	}

	public bool ShouldSerializeCurGrowupStage()
	{
		return __pbn__curGrowupStage.HasValue;
	}

	public void ResetCurGrowupStage()
	{
		__pbn__curGrowupStage = null;
	}

	public void SetCurGrowupTrailStage(uint curGrowupTrailStage)
	{
		if (!ProtoPoolBase.CheckDefault(curGrowupTrailStage))
		{
			this.curGrowupTrailStage = curGrowupTrailStage;
		}
	}

	public bool ShouldSerializeCurGrowupTrailStage()
	{
		return __pbn__curGrowupTrailStage.HasValue;
	}

	public void ResetCurGrowupTrailStage()
	{
		__pbn__curGrowupTrailStage = null;
	}

	public void SetCurStartingId(uint curStartingId)
	{
		if (!ProtoPoolBase.CheckDefault(curStartingId))
		{
			this.curStartingId = curStartingId;
		}
	}

	public bool ShouldSerializeCurStartingId()
	{
		return __pbn__curStartingId.HasValue;
	}

	public void ResetCurStartingId()
	{
		__pbn__curStartingId = null;
	}

	public void SetCurCostExpeditionCount(uint curCostExpeditionCount)
	{
		if (!ProtoPoolBase.CheckDefault(curCostExpeditionCount))
		{
			this.curCostExpeditionCount = curCostExpeditionCount;
		}
	}

	public bool ShouldSerializeCurCostExpeditionCount()
	{
		return __pbn__curCostExpeditionCount.HasValue;
	}

	public void ResetCurCostExpeditionCount()
	{
		__pbn__curCostExpeditionCount = null;
	}

	public void SetActionCount(uint actionCount)
	{
		if (!ProtoPoolBase.CheckDefault(actionCount))
		{
			this.actionCount = actionCount;
		}
	}

	public bool ShouldSerializeActionCount()
	{
		return __pbn__actionCount.HasValue;
	}

	public void ResetActionCount()
	{
		__pbn__actionCount = null;
	}

	public void SetGrowupTrainExp(uint growupTrainExp)
	{
		if (!ProtoPoolBase.CheckDefault(growupTrainExp))
		{
			this.growupTrainExp = growupTrainExp;
		}
	}

	public bool ShouldSerializeGrowupTrainExp()
	{
		return __pbn__growupTrainExp.HasValue;
	}

	public void ResetGrowupTrainExp()
	{
		__pbn__growupTrainExp = null;
	}

	public void SetSelectTrailId(uint selectTrailId)
	{
		if (!ProtoPoolBase.CheckDefault(selectTrailId))
		{
			this.selectTrailId = selectTrailId;
		}
	}

	public bool ShouldSerializeSelectTrailId()
	{
		return __pbn__selectTrailId.HasValue;
	}

	public void ResetSelectTrailId()
	{
		__pbn__selectTrailId = null;
	}

	public void SetOutsideScore(uint outsideScore)
	{
		if (!ProtoPoolBase.CheckDefault(outsideScore))
		{
			this.outsideScore = outsideScore;
		}
	}

	public bool ShouldSerializeOutsideScore()
	{
		return __pbn__outsideScore.HasValue;
	}

	public void ResetOutsideScore()
	{
		__pbn__outsideScore = null;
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

	public void SetRestInteractPendingId(uint restInteractPendingId)
	{
		if (!ProtoPoolBase.CheckDefault(restInteractPendingId))
		{
			this.restInteractPendingId = restInteractPendingId;
		}
	}

	public bool ShouldSerializeRestInteractPendingId()
	{
		return __pbn__restInteractPendingId.HasValue;
	}

	public void ResetRestInteractPendingId()
	{
		__pbn__restInteractPendingId = null;
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetArchiveGuid(ulong archiveGuid)
	{
		if (!ProtoPoolBase.CheckDefault(archiveGuid))
		{
			this.archiveGuid = archiveGuid;
		}
	}

	public bool ShouldSerializeArchiveGuid()
	{
		return __pbn__archiveGuid.HasValue;
	}

	public void ResetArchiveGuid()
	{
		__pbn__archiveGuid = null;
	}

	public void SetCurStartingDifficultLv(uint curStartingDifficultLv)
	{
		if (!ProtoPoolBase.CheckDefault(curStartingDifficultLv))
		{
			this.curStartingDifficultLv = curStartingDifficultLv;
		}
	}

	public bool ShouldSerializeCurStartingDifficultLv()
	{
		return __pbn__curStartingDifficultLv.HasValue;
	}

	public void ResetCurStartingDifficultLv()
	{
		__pbn__curStartingDifficultLv = null;
	}

	public void SetIsTouchHead(uint isTouchHead)
	{
		if (!ProtoPoolBase.CheckDefault(isTouchHead))
		{
			this.isTouchHead = isTouchHead;
		}
	}

	public bool ShouldSerializeIsTouchHead()
	{
		return __pbn__isTouchHead.HasValue;
	}

	public void ResetIsTouchHead()
	{
		__pbn__isTouchHead = null;
	}

	public void SetRestInteractChance(uint restInteractChance)
	{
		if (!ProtoPoolBase.CheckDefault(restInteractChance))
		{
			this.restInteractChance = restInteractChance;
		}
	}

	public bool ShouldSerializeRestInteractChance()
	{
		return __pbn__restInteractChance.HasValue;
	}

	public void ResetRestInteractChance()
	{
		__pbn__restInteractChance = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurStage();
		ResetCurGrowupStage();
		ResetCurGrowupTrailStage();
		ResetCurStartingId();
		ResetCurCostExpeditionCount();
		foreach (GrowUpEventData eventData in eventDatas)
		{
			if (eventData != null)
			{
				ProtoFactory.Recycle(eventData);
			}
		}
		eventDatas.Clear();
		ResetActionCount();
		if (growupStamina != null)
		{
			ProtoFactory.Recycle(growupStamina);
			growupStamina = null;
		}
		if (growupMood != null)
		{
			ProtoFactory.Recycle(growupMood);
			growupMood = null;
		}
		foreach (GrowUpStatus item in growupStatus)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		growupStatus.Clear();
		foreach (GrowUpTrainAttr growupTrainAttr in growupTrainAttrs)
		{
			if (growupTrainAttr != null)
			{
				ProtoFactory.Recycle(growupTrainAttr);
			}
		}
		growupTrainAttrs.Clear();
		foreach (GrowUpTrait growupTrait in growupTraits)
		{
			if (growupTrait != null)
			{
				ProtoFactory.Recycle(growupTrait);
			}
		}
		growupTraits.Clear();
		foreach (GrowUpTrailData trail in trails)
		{
			if (trail != null)
			{
				ProtoFactory.Recycle(trail);
			}
		}
		trails.Clear();
		foreach (GrowUpTrainOptionData trainOption in trainOptions)
		{
			if (trainOption != null)
			{
				ProtoFactory.Recycle(trainOption);
			}
		}
		trainOptions.Clear();
		foreach (GrowUpTrainAssistCharData assistChar in assistChars)
		{
			if (assistChar != null)
			{
				ProtoFactory.Recycle(assistChar);
			}
		}
		assistChars.Clear();
		ResetGrowupTrainExp();
		foreach (GrowUpSelectEffectData selectEffect in selectEffects)
		{
			if (selectEffect != null)
			{
				ProtoFactory.Recycle(selectEffect);
			}
		}
		selectEffects.Clear();
		foreach (GrowUpFinalWinStartList finalWin in finalWins)
		{
			if (finalWin != null)
			{
				ProtoFactory.Recycle(finalWin);
			}
		}
		finalWins.Clear();
		ResetSelectTrailId();
		if (skillTreeData != null)
		{
			ProtoFactory.Recycle(skillTreeData);
			skillTreeData = null;
		}
		foreach (GrowUpOutSideData outsideData in outsideDatas)
		{
			if (outsideData != null)
			{
				ProtoFactory.Recycle(outsideData);
			}
		}
		outsideDatas.Clear();
		ResetOutsideScore();
		if (endlessInfo != null)
		{
			ProtoFactory.Recycle(endlessInfo);
			endlessInfo = null;
		}
		if (endData != null)
		{
			ProtoFactory.Recycle(endData);
			endData = null;
		}
		unlockEvents = null;
		ResetFinalScore();
		foreach (GrowUpEventRecord evtRecord in evtRecords)
		{
			if (evtRecord != null)
			{
				ProtoFactory.Recycle(evtRecord);
			}
		}
		evtRecords.Clear();
		ResetRestInteractPendingId();
		if (dayStartSnapshot != null)
		{
			ProtoFactory.Recycle(dayStartSnapshot);
			dayStartSnapshot = null;
		}
		ResetGuid();
		ResetArchiveGuid();
		if (curEventData != null)
		{
			ProtoFactory.Recycle(curEventData);
			curEventData = null;
		}
		ResetCurStartingDifficultLv();
		ResetIsTouchHead();
		foreach (GrowUpRandIdInfo randInfo in randInfoes)
		{
			if (randInfo != null)
			{
				ProtoFactory.Recycle(randInfo);
			}
		}
		randInfoes.Clear();
		if (lastCheckResult != null)
		{
			ProtoFactory.Recycle(lastCheckResult);
			lastCheckResult = null;
		}
		if (condAccumData != null)
		{
			ProtoFactory.Recycle(condAccumData);
			condAccumData = null;
		}
		if (condRoundData != null)
		{
			ProtoFactory.Recycle(condRoundData);
			condRoundData = null;
		}
		ResetRestInteractChance();
	}
}
