using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssDungeonInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__abyssLevel;

	private uint? __pbn__totalBattleTime;

	private bool? __pbn__isRetry;

	[ProtoMember(1, Name = "dungeon_id")]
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

	[ProtoMember(2, Name = "task_tags_list")]
	public List<ChallengeTaskNode> taskTagsLists { get; } = new List<ChallengeTaskNode>();

	[ProtoMember(3, Name = "abyss_level")]
	public uint abyssLevel
	{
		get
		{
			return __pbn__abyssLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__abyssLevel = value;
		}
	}

	[ProtoMember(4, Name = "total_battle_time")]
	public uint totalBattleTime
	{
		get
		{
			return __pbn__totalBattleTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalBattleTime = value;
		}
	}

	[ProtoMember(5, Name = "protect_enemy_list")]
	public List<ProtectEnemyNode> protectEnemyLists { get; } = new List<ProtectEnemyNode>();

	[ProtoMember(6, Name = "is_retry")]
	public bool isRetry
	{
		get
		{
			return __pbn__isRetry == true;
		}
		set
		{
			__pbn__isRetry = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetAbyssLevel(uint abyssLevel)
	{
		if (!ProtoPoolBase.CheckDefault(abyssLevel))
		{
			this.abyssLevel = abyssLevel;
		}
	}

	public bool ShouldSerializeAbyssLevel()
	{
		return __pbn__abyssLevel.HasValue;
	}

	public void ResetAbyssLevel()
	{
		__pbn__abyssLevel = null;
	}

	public void SetTotalBattleTime(uint totalBattleTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalBattleTime))
		{
			this.totalBattleTime = totalBattleTime;
		}
	}

	public bool ShouldSerializeTotalBattleTime()
	{
		return __pbn__totalBattleTime.HasValue;
	}

	public void ResetTotalBattleTime()
	{
		__pbn__totalBattleTime = null;
	}

	public void SetIsRetry(bool isRetry)
	{
		if (!ProtoPoolBase.CheckDefault(isRetry))
		{
			this.isRetry = isRetry;
		}
	}

	public bool ShouldSerializeIsRetry()
	{
		return __pbn__isRetry.HasValue;
	}

	public void ResetIsRetry()
	{
		__pbn__isRetry = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		foreach (ChallengeTaskNode taskTagsList in taskTagsLists)
		{
			if (taskTagsList != null)
			{
				ProtoFactory.Recycle(taskTagsList);
			}
		}
		taskTagsLists.Clear();
		ResetAbyssLevel();
		ResetTotalBattleTime();
		foreach (ProtectEnemyNode protectEnemyList in protectEnemyLists)
		{
			if (protectEnemyList != null)
			{
				ProtoFactory.Recycle(protectEnemyList);
			}
		}
		protectEnemyLists.Clear();
		ResetIsRetry();
	}
}
