using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleEntitySyncInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2, Name = "element_infos")]
	public List<BufChgInfo> elementInfos { get; } = new List<BufChgInfo>();

	[ProtoMember(3, Name = "fsm_info")]
	public CSFsmInfo fsmInfo { get; set; }

	[ProtoMember(4, Name = "attr_infos")]
	public List<BattleAttrbuteChangeInfo> attrInfos { get; } = new List<BattleAttrbuteChangeInfo>();

	[ProtoMember(5, Name = "entry_infos")]
	public List<AttributeEntry> entryInfos { get; } = new List<AttributeEntry>();

	[ProtoMember(6, Name = "summon_base_data")]
	public SummonerBaseData summonBaseData { get; set; }

	[ProtoMember(7, Name = "common_key_values")]
	public List<WorldSyncCommonValue> commonKeyValues { get; } = new List<WorldSyncCommonValue>();

	[ProtoMember(8, Name = "presentation_info")]
	public PresentationInfoData presentationInfo { get; set; }

	[ProtoMember(9, Name = "fobj_base_data")]
	public FightObjBaseData fobjBaseData { get; set; }

	[ProtoMember(10, Name = "mon_base_data")]
	public MonsterBaseData monBaseData { get; set; }

	[ProtoMember(11, Name = "animator_sync_info")]
	public CSAnimatorSyncInfo animatorSyncInfo { get; set; }

	[ProtoMember(12, Name = "pet_base_data")]
	public PetBaseData petBaseData { get; set; }

	[ProtoMember(13, Name = "dungeon_item_data")]
	public DungeonItemData dungeonItemData { get; set; }

	[ProtoMember(15, Name = "skill_points")]
	public List<SkillMovePoint> skillPoints { get; } = new List<SkillMovePoint>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		foreach (BufChgInfo elementInfo in elementInfos)
		{
			if (elementInfo != null)
			{
				ProtoFactory.Recycle(elementInfo);
			}
		}
		elementInfos.Clear();
		if (fsmInfo != null)
		{
			ProtoFactory.Recycle(fsmInfo);
			fsmInfo = null;
		}
		foreach (BattleAttrbuteChangeInfo attrInfo in attrInfos)
		{
			if (attrInfo != null)
			{
				ProtoFactory.Recycle(attrInfo);
			}
		}
		attrInfos.Clear();
		foreach (AttributeEntry entryInfo in entryInfos)
		{
			if (entryInfo != null)
			{
				ProtoFactory.Recycle(entryInfo);
			}
		}
		entryInfos.Clear();
		if (summonBaseData != null)
		{
			ProtoFactory.Recycle(summonBaseData);
			summonBaseData = null;
		}
		foreach (WorldSyncCommonValue commonKeyValue in commonKeyValues)
		{
			if (commonKeyValue != null)
			{
				ProtoFactory.Recycle(commonKeyValue);
			}
		}
		commonKeyValues.Clear();
		if (presentationInfo != null)
		{
			ProtoFactory.Recycle(presentationInfo);
			presentationInfo = null;
		}
		if (fobjBaseData != null)
		{
			ProtoFactory.Recycle(fobjBaseData);
			fobjBaseData = null;
		}
		if (monBaseData != null)
		{
			ProtoFactory.Recycle(monBaseData);
			monBaseData = null;
		}
		if (animatorSyncInfo != null)
		{
			ProtoFactory.Recycle(animatorSyncInfo);
			animatorSyncInfo = null;
		}
		if (petBaseData != null)
		{
			ProtoFactory.Recycle(petBaseData);
			petBaseData = null;
		}
		if (dungeonItemData != null)
		{
			ProtoFactory.Recycle(dungeonItemData);
			dungeonItemData = null;
		}
		foreach (SkillMovePoint skillPoint in skillPoints)
		{
			if (skillPoint != null)
			{
				ProtoFactory.Recycle(skillPoint);
			}
		}
		skillPoints.Clear();
	}
}
