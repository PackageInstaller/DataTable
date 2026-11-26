using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldObj : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class BattleGroup : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__specialIndex;

		private uint? __pbn__specialType;

		private uint? __pbn__color;

		private uint? __pbn__colorful;

		[ProtoMember(1, Name = "monsters")]
		public List<FObjInfo> monsters { get; } = new List<FObjInfo>();

		[ProtoMember(2, Name = "world_indexes")]
		public uint[] worldIndexes { get; set; }

		[ProtoMember(3, Name = "special_index")]
		public uint specialIndex
		{
			get
			{
				return __pbn__specialIndex.GetValueOrDefault();
			}
			set
			{
				__pbn__specialIndex = value;
			}
		}

		[ProtoMember(4, Name = "special_type")]
		public uint specialType
		{
			get
			{
				return __pbn__specialType.GetValueOrDefault();
			}
			set
			{
				__pbn__specialType = value;
			}
		}

		[ProtoMember(5, Name = "color")]
		public uint color
		{
			get
			{
				return __pbn__color.GetValueOrDefault();
			}
			set
			{
				__pbn__color = value;
			}
		}

		[ProtoMember(6, Name = "colorful")]
		public uint colorful
		{
			get
			{
				return __pbn__colorful.GetValueOrDefault();
			}
			set
			{
				__pbn__colorful = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetSpecialIndex(uint specialIndex)
		{
			if (!ProtoPoolBase.CheckDefault(specialIndex))
			{
				this.specialIndex = specialIndex;
			}
		}

		public bool ShouldSerializeSpecialIndex()
		{
			return __pbn__specialIndex.HasValue;
		}

		public void ResetSpecialIndex()
		{
			__pbn__specialIndex = null;
		}

		public void SetSpecialType(uint specialType)
		{
			if (!ProtoPoolBase.CheckDefault(specialType))
			{
				this.specialType = specialType;
			}
		}

		public bool ShouldSerializeSpecialType()
		{
			return __pbn__specialType.HasValue;
		}

		public void ResetSpecialType()
		{
			__pbn__specialType = null;
		}

		public void SetColor(uint color)
		{
			if (!ProtoPoolBase.CheckDefault(color))
			{
				this.color = color;
			}
		}

		public bool ShouldSerializeColor()
		{
			return __pbn__color.HasValue;
		}

		public void ResetColor()
		{
			__pbn__color = null;
		}

		public void SetColorful(uint colorful)
		{
			if (!ProtoPoolBase.CheckDefault(colorful))
			{
				this.colorful = colorful;
			}
		}

		public bool ShouldSerializeColorful()
		{
			return __pbn__colorful.HasValue;
		}

		public void ResetColorful()
		{
			__pbn__colorful = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			foreach (FObjInfo monster in monsters)
			{
				if (monster != null)
				{
					ProtoFactory.Recycle(monster);
				}
			}
			monsters.Clear();
			worldIndexes = null;
			ResetSpecialIndex();
			ResetSpecialType();
			ResetColor();
			ResetColorful();
		}
	}

	[ProtoContract]
	public class RandomBattleGroup : ProtoPoolBase, IExtensible
	{
		[ProtoContract]
		public class GroupWithType : ProtoPoolBase, IExtensible
		{
			private IExtension __pbn__extensionData;

			private uint? __pbn__type;

			private uint? __pbn__groupId;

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

			[ProtoMember(2, Name = "group_id")]
			public uint groupId
			{
				get
				{
					return __pbn__groupId.GetValueOrDefault();
				}
				set
				{
					__pbn__groupId = value;
				}
			}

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

			public void SetGroupId(uint groupId)
			{
				if (!ProtoPoolBase.CheckDefault(groupId))
				{
					this.groupId = groupId;
				}
			}

			public bool ShouldSerializeGroupId()
			{
				return __pbn__groupId.HasValue;
			}

			public void ResetGroupId()
			{
				__pbn__groupId = null;
			}

			public override void Reset()
			{
				__pbn__extensionData = null;
				ResetType();
				ResetGroupId();
			}
		}

		private IExtension __pbn__extensionData;

		private uint? __pbn__recordGroupId;

		private uint? __pbn__specialIndex;

		private uint? __pbn__specialType;

		private uint? __pbn__color;

		private uint? __pbn__colorful;

		[ProtoMember(1, Name = "random_groups")]
		public List<GroupWithType> randomGroups { get; } = new List<GroupWithType>();

		[ProtoMember(2, Name = "record_group_id")]
		public uint recordGroupId
		{
			get
			{
				return __pbn__recordGroupId.GetValueOrDefault();
			}
			set
			{
				__pbn__recordGroupId = value;
			}
		}

		[ProtoMember(3, Name = "monsters")]
		public List<FObjInfo> monsters { get; } = new List<FObjInfo>();

		[ProtoMember(4, Name = "world_indexes")]
		public uint[] worldIndexes { get; set; }

		[ProtoMember(5, Name = "special_index")]
		public uint specialIndex
		{
			get
			{
				return __pbn__specialIndex.GetValueOrDefault();
			}
			set
			{
				__pbn__specialIndex = value;
			}
		}

		[ProtoMember(6, Name = "special_type")]
		public uint specialType
		{
			get
			{
				return __pbn__specialType.GetValueOrDefault();
			}
			set
			{
				__pbn__specialType = value;
			}
		}

		[ProtoMember(7, Name = "color")]
		public uint color
		{
			get
			{
				return __pbn__color.GetValueOrDefault();
			}
			set
			{
				__pbn__color = value;
			}
		}

		[ProtoMember(8, Name = "colorful")]
		public uint colorful
		{
			get
			{
				return __pbn__colorful.GetValueOrDefault();
			}
			set
			{
				__pbn__colorful = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetRecordGroupId(uint recordGroupId)
		{
			if (!ProtoPoolBase.CheckDefault(recordGroupId))
			{
				this.recordGroupId = recordGroupId;
			}
		}

		public bool ShouldSerializeRecordGroupId()
		{
			return __pbn__recordGroupId.HasValue;
		}

		public void ResetRecordGroupId()
		{
			__pbn__recordGroupId = null;
		}

		public void SetSpecialIndex(uint specialIndex)
		{
			if (!ProtoPoolBase.CheckDefault(specialIndex))
			{
				this.specialIndex = specialIndex;
			}
		}

		public bool ShouldSerializeSpecialIndex()
		{
			return __pbn__specialIndex.HasValue;
		}

		public void ResetSpecialIndex()
		{
			__pbn__specialIndex = null;
		}

		public void SetSpecialType(uint specialType)
		{
			if (!ProtoPoolBase.CheckDefault(specialType))
			{
				this.specialType = specialType;
			}
		}

		public bool ShouldSerializeSpecialType()
		{
			return __pbn__specialType.HasValue;
		}

		public void ResetSpecialType()
		{
			__pbn__specialType = null;
		}

		public void SetColor(uint color)
		{
			if (!ProtoPoolBase.CheckDefault(color))
			{
				this.color = color;
			}
		}

		public bool ShouldSerializeColor()
		{
			return __pbn__color.HasValue;
		}

		public void ResetColor()
		{
			__pbn__color = null;
		}

		public void SetColorful(uint colorful)
		{
			if (!ProtoPoolBase.CheckDefault(colorful))
			{
				this.colorful = colorful;
			}
		}

		public bool ShouldSerializeColorful()
		{
			return __pbn__colorful.HasValue;
		}

		public void ResetColorful()
		{
			__pbn__colorful = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			foreach (GroupWithType randomGroup in randomGroups)
			{
				if (randomGroup != null)
				{
					ProtoFactory.Recycle(randomGroup);
				}
			}
			randomGroups.Clear();
			ResetRecordGroupId();
			foreach (FObjInfo monster in monsters)
			{
				if (monster != null)
				{
					ProtoFactory.Recycle(monster);
				}
			}
			monsters.Clear();
			worldIndexes = null;
			ResetSpecialIndex();
			ResetSpecialType();
			ResetColor();
			ResetColorful();
		}
	}

	[ProtoContract]
	public class StateData : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__step;

		private bool? __pbn__complete;

		private uint? __pbn__curHp;

		[ProtoMember(1, Name = "step")]
		public uint step
		{
			get
			{
				return __pbn__step.GetValueOrDefault();
			}
			set
			{
				__pbn__step = value;
			}
		}

		[ProtoMember(2, Name = "complete")]
		public bool complete
		{
			get
			{
				return __pbn__complete == true;
			}
			set
			{
				__pbn__complete = value;
			}
		}

		[ProtoMember(3, Name = "children")]
		public List<StateData> childrens { get; } = new List<StateData>();

		[ProtoMember(4, Name = "cur_hp")]
		public uint curHp
		{
			get
			{
				return __pbn__curHp.GetValueOrDefault();
			}
			set
			{
				__pbn__curHp = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetStep(uint step)
		{
			if (!ProtoPoolBase.CheckDefault(step))
			{
				this.step = step;
			}
		}

		public bool ShouldSerializeStep()
		{
			return __pbn__step.HasValue;
		}

		public void ResetStep()
		{
			__pbn__step = null;
		}

		public void SetComplete(bool complete)
		{
			if (!ProtoPoolBase.CheckDefault(complete))
			{
				this.complete = complete;
			}
		}

		public bool ShouldSerializeComplete()
		{
			return __pbn__complete.HasValue;
		}

		public void ResetComplete()
		{
			__pbn__complete = null;
		}

		public void SetCurHp(uint curHp)
		{
			if (!ProtoPoolBase.CheckDefault(curHp))
			{
				this.curHp = curHp;
			}
		}

		public bool ShouldSerializeCurHp()
		{
			return __pbn__curHp.HasValue;
		}

		public void ResetCurHp()
		{
			__pbn__curHp = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetStep();
			ResetComplete();
			foreach (StateData children in childrens)
			{
				if (children != null)
				{
					ProtoFactory.Recycle(children);
				}
			}
			childrens.Clear();
			ResetCurHp();
		}
	}

	[ProtoContract]
	public class BattleCampaignEntry : ProtoPoolBase, IExtensible
	{
		[ProtoContract]
		public class Box : ProtoPoolBase, IExtensible
		{
			private IExtension __pbn__extensionData;

			private uint? __pbn__startTime;

			private uint? __pbn__dungeonId;

			private uint? __pbn__boxId;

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

			[ProtoMember(2, Name = "dungeon_id")]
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

			[ProtoMember(3, Name = "box_id")]
			public uint boxId
			{
				get
				{
					return __pbn__boxId.GetValueOrDefault();
				}
				set
				{
					__pbn__boxId = value;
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

			public void SetBoxId(uint boxId)
			{
				if (!ProtoPoolBase.CheckDefault(boxId))
				{
					this.boxId = boxId;
				}
			}

			public bool ShouldSerializeBoxId()
			{
				return __pbn__boxId.HasValue;
			}

			public void ResetBoxId()
			{
				__pbn__boxId = null;
			}

			public override void Reset()
			{
				__pbn__extensionData = null;
				ResetStartTime();
				ResetDungeonId();
				ResetBoxId();
			}
		}

		private IExtension __pbn__extensionData;

		private bool? __pbn__open;

		[ProtoMember(1)]
		public Box box { get; set; }

		[ProtoMember(2, Name = "open")]
		public bool open
		{
			get
			{
				return __pbn__open == true;
			}
			set
			{
				__pbn__open = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetOpen(bool open)
		{
			if (!ProtoPoolBase.CheckDefault(open))
			{
				this.open = open;
			}
		}

		public bool ShouldSerializeOpen()
		{
			return __pbn__open.HasValue;
		}

		public void ResetOpen()
		{
			__pbn__open = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			if (box != null)
			{
				ProtoFactory.Recycle(box);
				box = null;
			}
			ResetOpen();
		}
	}

	[ProtoContract]
	public class CollectBuild : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__buildLevel;

		private uint? __pbn__buildId;

		[ProtoMember(1, Name = "build_level")]
		public uint buildLevel
		{
			get
			{
				return __pbn__buildLevel.GetValueOrDefault();
			}
			set
			{
				__pbn__buildLevel = value;
			}
		}

		[ProtoMember(2, Name = "build_id")]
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

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetBuildLevel(uint buildLevel)
		{
			if (!ProtoPoolBase.CheckDefault(buildLevel))
			{
				this.buildLevel = buildLevel;
			}
		}

		public bool ShouldSerializeBuildLevel()
		{
			return __pbn__buildLevel.HasValue;
		}

		public void ResetBuildLevel()
		{
			__pbn__buildLevel = null;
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

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetBuildLevel();
			ResetBuildId();
		}
	}

	[ProtoContract]
	public class DynamicObjInfo : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__refreshPosId;

		private uint? __pbn__spawnerId;

		private uint? __pbn__expandId;

		private DynamicObjSourceType? __pbn__sourceType;

		private uint? __pbn__areaId;

		private uint? __pbn__ruleId;

		private uint? __pbn__rebornPosId;

		private uint? __pbn__refreshId;

		[ProtoMember(1, Name = "refresh_pos_id")]
		public uint refreshPosId
		{
			get
			{
				return __pbn__refreshPosId.GetValueOrDefault();
			}
			set
			{
				__pbn__refreshPosId = value;
			}
		}

		[ProtoMember(2, Name = "spawner_id")]
		public uint spawnerId
		{
			get
			{
				return __pbn__spawnerId.GetValueOrDefault();
			}
			set
			{
				__pbn__spawnerId = value;
			}
		}

		[ProtoMember(3, Name = "expand_id")]
		public uint expandId
		{
			get
			{
				return __pbn__expandId.GetValueOrDefault();
			}
			set
			{
				__pbn__expandId = value;
			}
		}

		[ProtoMember(4, Name = "source_type")]
		[DefaultValue(DynamicObjSourceType.DostUnknown)]
		public DynamicObjSourceType sourceType
		{
			get
			{
				return __pbn__sourceType.GetValueOrDefault();
			}
			set
			{
				__pbn__sourceType = value;
			}
		}

		[ProtoMember(5, Name = "area_id")]
		public uint areaId
		{
			get
			{
				return __pbn__areaId.GetValueOrDefault();
			}
			set
			{
				__pbn__areaId = value;
			}
		}

		[ProtoMember(6, Name = "rule_id")]
		public uint ruleId
		{
			get
			{
				return __pbn__ruleId.GetValueOrDefault();
			}
			set
			{
				__pbn__ruleId = value;
			}
		}

		[ProtoMember(7, Name = "reborn_pos_id")]
		public uint rebornPosId
		{
			get
			{
				return __pbn__rebornPosId.GetValueOrDefault();
			}
			set
			{
				__pbn__rebornPosId = value;
			}
		}

		[ProtoMember(8, Name = "refresh_id")]
		public uint refreshId
		{
			get
			{
				return __pbn__refreshId.GetValueOrDefault();
			}
			set
			{
				__pbn__refreshId = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetRefreshPosId(uint refreshPosId)
		{
			if (!ProtoPoolBase.CheckDefault(refreshPosId))
			{
				this.refreshPosId = refreshPosId;
			}
		}

		public bool ShouldSerializeRefreshPosId()
		{
			return __pbn__refreshPosId.HasValue;
		}

		public void ResetRefreshPosId()
		{
			__pbn__refreshPosId = null;
		}

		public void SetSpawnerId(uint spawnerId)
		{
			if (!ProtoPoolBase.CheckDefault(spawnerId))
			{
				this.spawnerId = spawnerId;
			}
		}

		public bool ShouldSerializeSpawnerId()
		{
			return __pbn__spawnerId.HasValue;
		}

		public void ResetSpawnerId()
		{
			__pbn__spawnerId = null;
		}

		public void SetExpandId(uint expandId)
		{
			if (!ProtoPoolBase.CheckDefault(expandId))
			{
				this.expandId = expandId;
			}
		}

		public bool ShouldSerializeExpandId()
		{
			return __pbn__expandId.HasValue;
		}

		public void ResetExpandId()
		{
			__pbn__expandId = null;
		}

		public void SetSourceType(DynamicObjSourceType sourceType)
		{
			if (!ProtoPoolBase.CheckDefault(in sourceType))
			{
				this.sourceType = sourceType;
			}
		}

		public bool ShouldSerializeSourceType()
		{
			return __pbn__sourceType.HasValue;
		}

		public void ResetSourceType()
		{
			__pbn__sourceType = null;
		}

		public void SetAreaId(uint areaId)
		{
			if (!ProtoPoolBase.CheckDefault(areaId))
			{
				this.areaId = areaId;
			}
		}

		public bool ShouldSerializeAreaId()
		{
			return __pbn__areaId.HasValue;
		}

		public void ResetAreaId()
		{
			__pbn__areaId = null;
		}

		public void SetRuleId(uint ruleId)
		{
			if (!ProtoPoolBase.CheckDefault(ruleId))
			{
				this.ruleId = ruleId;
			}
		}

		public bool ShouldSerializeRuleId()
		{
			return __pbn__ruleId.HasValue;
		}

		public void ResetRuleId()
		{
			__pbn__ruleId = null;
		}

		public void SetRebornPosId(uint rebornPosId)
		{
			if (!ProtoPoolBase.CheckDefault(rebornPosId))
			{
				this.rebornPosId = rebornPosId;
			}
		}

		public bool ShouldSerializeRebornPosId()
		{
			return __pbn__rebornPosId.HasValue;
		}

		public void ResetRebornPosId()
		{
			__pbn__rebornPosId = null;
		}

		public void SetRefreshId(uint refreshId)
		{
			if (!ProtoPoolBase.CheckDefault(refreshId))
			{
				this.refreshId = refreshId;
			}
		}

		public bool ShouldSerializeRefreshId()
		{
			return __pbn__refreshId.HasValue;
		}

		public void ResetRefreshId()
		{
			__pbn__refreshId = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetRefreshPosId();
			ResetSpawnerId();
			ResetExpandId();
			ResetSourceType();
			ResetAreaId();
			ResetRuleId();
			ResetRebornPosId();
			ResetRefreshId();
		}
	}

	[ProtoContract]
	public class ExpandData : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		[ProtoMember(1, Name = "battle_group")]
		public BattleGroup battleGroup { get; set; }

		[ProtoMember(2, Name = "state_data")]
		public StateData stateData { get; set; }

		[ProtoMember(3, Name = "random_battle_group")]
		public RandomBattleGroup randomBattleGroup { get; set; }

		[ProtoMember(4, Name = "battle_entry")]
		public BattleCampaignEntry battleEntry { get; set; }

		[ProtoMember(5, Name = "collect_build")]
		public CollectBuild collectBuild { get; set; }

		[ProtoMember(6, Name = "dynamic_obj")]
		public DynamicObjInfo dynamicObj { get; set; }

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			if (battleGroup != null)
			{
				ProtoFactory.Recycle(battleGroup);
				battleGroup = null;
			}
			if (stateData != null)
			{
				ProtoFactory.Recycle(stateData);
				stateData = null;
			}
			if (randomBattleGroup != null)
			{
				ProtoFactory.Recycle(randomBattleGroup);
				randomBattleGroup = null;
			}
			if (battleEntry != null)
			{
				ProtoFactory.Recycle(battleEntry);
				battleEntry = null;
			}
			if (collectBuild != null)
			{
				ProtoFactory.Recycle(collectBuild);
				collectBuild = null;
			}
			if (dynamicObj != null)
			{
				ProtoFactory.Recycle(dynamicObj);
				dynamicObj = null;
			}
		}
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private bool? __pbn__active;

	private bool? __pbn__complete;

	private uint? __pbn__time;

	private uint? __pbn__nextTime;

	private uint? __pbn__lastRewardStep;

	private bool? __pbn__acrossDay;

	private uint? __pbn__gmLevel;

	private uint? __pbn__gmDungeonId;

	private uint? __pbn__gmDungeonGroupIdx;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(2, Name = "active")]
	public bool active
	{
		get
		{
			return __pbn__active == true;
		}
		set
		{
			__pbn__active = value;
		}
	}

	[ProtoMember(3, Name = "complete")]
	public bool complete
	{
		get
		{
			return __pbn__complete == true;
		}
		set
		{
			__pbn__complete = value;
		}
	}

	[ProtoMember(4, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(5, Name = "next_time")]
	public uint nextTime
	{
		get
		{
			return __pbn__nextTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextTime = value;
		}
	}

	[ProtoMember(6)]
	public ExpandData expand_data { get; set; }

	[ProtoMember(7)]
	public StateData state_data { get; set; }

	[ProtoMember(8, Name = "last_reward_step")]
	public uint lastRewardStep
	{
		get
		{
			return __pbn__lastRewardStep.GetValueOrDefault();
		}
		set
		{
			__pbn__lastRewardStep = value;
		}
	}

	[ProtoMember(9, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(10, Name = "across_day")]
	public bool acrossDay
	{
		get
		{
			return __pbn__acrossDay == true;
		}
		set
		{
			__pbn__acrossDay = value;
		}
	}

	[ProtoMember(11, Name = "gm_level")]
	public uint gmLevel
	{
		get
		{
			return __pbn__gmLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__gmLevel = value;
		}
	}

	[ProtoMember(12, Name = "gm_dungeon_id")]
	public uint gmDungeonId
	{
		get
		{
			return __pbn__gmDungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__gmDungeonId = value;
		}
	}

	[ProtoMember(13, Name = "gm_dungeon_group_idx")]
	public uint gmDungeonGroupIdx
	{
		get
		{
			return __pbn__gmDungeonGroupIdx.GetValueOrDefault();
		}
		set
		{
			__pbn__gmDungeonGroupIdx = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetActive(bool active)
	{
		if (!ProtoPoolBase.CheckDefault(active))
		{
			this.active = active;
		}
	}

	public bool ShouldSerializeActive()
	{
		return __pbn__active.HasValue;
	}

	public void ResetActive()
	{
		__pbn__active = null;
	}

	public void SetComplete(bool complete)
	{
		if (!ProtoPoolBase.CheckDefault(complete))
		{
			this.complete = complete;
		}
	}

	public bool ShouldSerializeComplete()
	{
		return __pbn__complete.HasValue;
	}

	public void ResetComplete()
	{
		__pbn__complete = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetNextTime(uint nextTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextTime))
		{
			this.nextTime = nextTime;
		}
	}

	public bool ShouldSerializeNextTime()
	{
		return __pbn__nextTime.HasValue;
	}

	public void ResetNextTime()
	{
		__pbn__nextTime = null;
	}

	public void SetLastRewardStep(uint lastRewardStep)
	{
		if (!ProtoPoolBase.CheckDefault(lastRewardStep))
		{
			this.lastRewardStep = lastRewardStep;
		}
	}

	public bool ShouldSerializeLastRewardStep()
	{
		return __pbn__lastRewardStep.HasValue;
	}

	public void ResetLastRewardStep()
	{
		__pbn__lastRewardStep = null;
	}

	public void SetAcrossDay(bool acrossDay)
	{
		if (!ProtoPoolBase.CheckDefault(acrossDay))
		{
			this.acrossDay = acrossDay;
		}
	}

	public bool ShouldSerializeAcrossDay()
	{
		return __pbn__acrossDay.HasValue;
	}

	public void ResetAcrossDay()
	{
		__pbn__acrossDay = null;
	}

	public void SetGmLevel(uint gmLevel)
	{
		if (!ProtoPoolBase.CheckDefault(gmLevel))
		{
			this.gmLevel = gmLevel;
		}
	}

	public bool ShouldSerializeGmLevel()
	{
		return __pbn__gmLevel.HasValue;
	}

	public void ResetGmLevel()
	{
		__pbn__gmLevel = null;
	}

	public void SetGmDungeonId(uint gmDungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(gmDungeonId))
		{
			this.gmDungeonId = gmDungeonId;
		}
	}

	public bool ShouldSerializeGmDungeonId()
	{
		return __pbn__gmDungeonId.HasValue;
	}

	public void ResetGmDungeonId()
	{
		__pbn__gmDungeonId = null;
	}

	public void SetGmDungeonGroupIdx(uint gmDungeonGroupIdx)
	{
		if (!ProtoPoolBase.CheckDefault(gmDungeonGroupIdx))
		{
			this.gmDungeonGroupIdx = gmDungeonGroupIdx;
		}
	}

	public bool ShouldSerializeGmDungeonGroupIdx()
	{
		return __pbn__gmDungeonGroupIdx.HasValue;
	}

	public void ResetGmDungeonGroupIdx()
	{
		__pbn__gmDungeonGroupIdx = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetActive();
		ResetComplete();
		ResetTime();
		ResetNextTime();
		if (expand_data != null)
		{
			ProtoFactory.Recycle(expand_data);
			expand_data = null;
		}
		if (state_data != null)
		{
			ProtoFactory.Recycle(state_data);
			state_data = null;
		}
		ResetLastRewardStep();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAcrossDay();
		ResetGmLevel();
		ResetGmDungeonId();
		ResetGmDungeonGroupIdx();
	}
}
