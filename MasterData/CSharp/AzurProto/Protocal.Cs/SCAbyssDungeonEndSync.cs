using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssDungeonEndSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private CampaignStatusType? __pbn__state;

	private uint? __pbn__star;

	private uint? __pbn__costTime;

	private uint? __pbn__totalCostTime;

	private bool? __pbn__lastDungeon;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	[DefaultValue(CampaignStatusType.CstNone)]
	public CampaignStatusType state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(3, Name = "star")]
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

	[ProtoMember(4, Name = "cost_time")]
	public uint costTime
	{
		get
		{
			return __pbn__costTime.GetValueOrDefault();
		}
		set
		{
			__pbn__costTime = value;
		}
	}

	[ProtoMember(5, Name = "total_cost_time")]
	public uint totalCostTime
	{
		get
		{
			return __pbn__totalCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalCostTime = value;
		}
	}

	[ProtoMember(6, Name = "heros")]
	public List<AbyssHeroUnitHP> heros { get; } = new List<AbyssHeroUnitHP>();

	[ProtoMember(7, Name = "last_dungeon")]
	public bool lastDungeon
	{
		get
		{
			return __pbn__lastDungeon == true;
		}
		set
		{
			__pbn__lastDungeon = value;
		}
	}

	[ProtoMember(8, Name = "task_tags_list")]
	public List<ChallengeTaskNode> taskTagsLists { get; } = new List<ChallengeTaskNode>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetState(CampaignStatusType state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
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

	public void SetCostTime(uint costTime)
	{
		if (!ProtoPoolBase.CheckDefault(costTime))
		{
			this.costTime = costTime;
		}
	}

	public bool ShouldSerializeCostTime()
	{
		return __pbn__costTime.HasValue;
	}

	public void ResetCostTime()
	{
		__pbn__costTime = null;
	}

	public void SetTotalCostTime(uint totalCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalCostTime))
		{
			this.totalCostTime = totalCostTime;
		}
	}

	public bool ShouldSerializeTotalCostTime()
	{
		return __pbn__totalCostTime.HasValue;
	}

	public void ResetTotalCostTime()
	{
		__pbn__totalCostTime = null;
	}

	public void SetLastDungeon(bool lastDungeon)
	{
		if (!ProtoPoolBase.CheckDefault(lastDungeon))
		{
			this.lastDungeon = lastDungeon;
		}
	}

	public bool ShouldSerializeLastDungeon()
	{
		return __pbn__lastDungeon.HasValue;
	}

	public void ResetLastDungeon()
	{
		__pbn__lastDungeon = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetState();
		ResetStar();
		ResetCostTime();
		ResetTotalCostTime();
		foreach (AbyssHeroUnitHP hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetLastDungeon();
		foreach (ChallengeTaskNode taskTagsList in taskTagsLists)
		{
			if (taskTagsList != null)
			{
				ProtoFactory.Recycle(taskTagsList);
			}
		}
		taskTagsLists.Clear();
	}
}
