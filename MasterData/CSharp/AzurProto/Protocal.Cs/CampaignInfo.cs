using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__startTime;

	private CampaignStatusType? __pbn__status;

	private uint? __pbn__star;

	private uint? __pbn__curSceneId;

	private uint? __pbn__endTime;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonInstanceId;

	private uint? __pbn__realStartTime;

	private uint? __pbn__score;

	private ulong? __pbn__totalElapseTime;

	private ulong? __pbn__cacheRealStartTime;

	private uint? __pbn__waves;

	[ProtoMember(1, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(2, Name = "star_values")]
	public uint[] starValues { get; set; }

	[ProtoMember(3, Name = "status")]
	[DefaultValue(CampaignStatusType.CstNone)]
	public CampaignStatusType status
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

	[ProtoMember(4, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(5, Name = "win_values")]
	public uint[] winValues { get; set; }

	[ProtoMember(6, Name = "lose_values")]
	public uint[] loseValues { get; set; }

	[ProtoMember(7, Name = "cur_scene_id")]
	public uint curSceneId
	{
		get
		{
			return __pbn__curSceneId.GetValueOrDefault();
		}
		set
		{
			__pbn__curSceneId = value;
		}
	}

	[ProtoMember(8, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(9, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(10, Name = "dungeon_instance_id")]
	public uint dungeonInstanceId
	{
		get
		{
			return __pbn__dungeonInstanceId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonInstanceId = value;
		}
	}

	[ProtoMember(11, Name = "scene_datas")]
	public List<CampaignSceneData> sceneDatas { get; } = new List<CampaignSceneData>();

	[ProtoMember(12, Name = "real_start_time")]
	public uint realStartTime
	{
		get
		{
			return __pbn__realStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__realStartTime = value;
		}
	}

	[ProtoMember(13, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(14, Name = "total_elapse_time")]
	public ulong totalElapseTime
	{
		get
		{
			return __pbn__totalElapseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalElapseTime = value;
		}
	}

	[ProtoMember(15, Name = "cache_real_start_time")]
	public ulong cacheRealStartTime
	{
		get
		{
			return __pbn__cacheRealStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__cacheRealStartTime = value;
		}
	}

	[ProtoMember(16, Name = "waves")]
	public uint waves
	{
		get
		{
			return __pbn__waves.GetValueOrDefault();
		}
		set
		{
			__pbn__waves = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetStatus(CampaignStatusType status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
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

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetCurSceneId(uint curSceneId)
	{
		if (!ProtoPoolBase.CheckDefault(curSceneId))
		{
			this.curSceneId = curSceneId;
		}
	}

	public bool ShouldSerializeCurSceneId()
	{
		return __pbn__curSceneId.HasValue;
	}

	public void ResetCurSceneId()
	{
		__pbn__curSceneId = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetDungeonInstanceId(uint dungeonInstanceId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonInstanceId))
		{
			this.dungeonInstanceId = dungeonInstanceId;
		}
	}

	public bool ShouldSerializeDungeonInstanceId()
	{
		return __pbn__dungeonInstanceId.HasValue;
	}

	public void ResetDungeonInstanceId()
	{
		__pbn__dungeonInstanceId = null;
	}

	public void SetRealStartTime(uint realStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(realStartTime))
		{
			this.realStartTime = realStartTime;
		}
	}

	public bool ShouldSerializeRealStartTime()
	{
		return __pbn__realStartTime.HasValue;
	}

	public void ResetRealStartTime()
	{
		__pbn__realStartTime = null;
	}

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetTotalElapseTime(ulong totalElapseTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalElapseTime))
		{
			this.totalElapseTime = totalElapseTime;
		}
	}

	public bool ShouldSerializeTotalElapseTime()
	{
		return __pbn__totalElapseTime.HasValue;
	}

	public void ResetTotalElapseTime()
	{
		__pbn__totalElapseTime = null;
	}

	public void SetCacheRealStartTime(ulong cacheRealStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(cacheRealStartTime))
		{
			this.cacheRealStartTime = cacheRealStartTime;
		}
	}

	public bool ShouldSerializeCacheRealStartTime()
	{
		return __pbn__cacheRealStartTime.HasValue;
	}

	public void ResetCacheRealStartTime()
	{
		__pbn__cacheRealStartTime = null;
	}

	public void SetWaves(uint waves)
	{
		if (!ProtoPoolBase.CheckDefault(waves))
		{
			this.waves = waves;
		}
	}

	public bool ShouldSerializeWaves()
	{
		return __pbn__waves.HasValue;
	}

	public void ResetWaves()
	{
		__pbn__waves = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStartTime();
		starValues = null;
		ResetStatus();
		ResetStar();
		winValues = null;
		loseValues = null;
		ResetCurSceneId();
		ResetEndTime();
		ResetDungeonId();
		ResetDungeonInstanceId();
		foreach (CampaignSceneData sceneData in sceneDatas)
		{
			if (sceneData != null)
			{
				ProtoFactory.Recycle(sceneData);
			}
		}
		sceneDatas.Clear();
		ResetRealStartTime();
		ResetScore();
		ResetTotalElapseTime();
		ResetCacheRealStartTime();
		ResetWaves();
	}
}
