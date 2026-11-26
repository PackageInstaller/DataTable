using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SummonInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__configId;

	private SummonType? __pbn__summonType;

	private uint? __pbn__skillId;

	private long? __pbn__skillTrackId;

	private uint? __pbn__elementId;

	private ulong? __pbn__opTime;

	private int? __pbn__posX;

	private int? __pbn__posY;

	private int? __pbn__posZ;

	private int? __pbn__dirX;

	private int? __pbn__dirY;

	private int? __pbn__dirZ;

	private uint? __pbn__skillStartFrame;

	private uint? __pbn__lv;

	private int? __pbn__hpOffsetY;

	private bool? __pbn__useHpBar;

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

	[ProtoMember(2, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	[ProtoMember(3, Name = "summon_type")]
	[DefaultValue(SummonType.Monster)]
	public SummonType summonType
	{
		get
		{
			return __pbn__summonType ?? SummonType.Monster;
		}
		set
		{
			__pbn__summonType = value;
		}
	}

	[ProtoMember(4, Name = "skill_id")]
	public uint skillId
	{
		get
		{
			return __pbn__skillId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillId = value;
		}
	}

	[ProtoMember(5, Name = "skill_track_id", DataFormat = DataFormat.ZigZag)]
	public long skillTrackId
	{
		get
		{
			return __pbn__skillTrackId.GetValueOrDefault();
		}
		set
		{
			__pbn__skillTrackId = value;
		}
	}

	[ProtoMember(6, Name = "element_id")]
	public uint elementId
	{
		get
		{
			return __pbn__elementId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementId = value;
		}
	}

	[ProtoMember(7, Name = "op_time")]
	public ulong opTime
	{
		get
		{
			return __pbn__opTime.GetValueOrDefault();
		}
		set
		{
			__pbn__opTime = value;
		}
	}

	[ProtoMember(8, Name = "pos_x", DataFormat = DataFormat.ZigZag)]
	public int posX
	{
		get
		{
			return __pbn__posX.GetValueOrDefault();
		}
		set
		{
			__pbn__posX = value;
		}
	}

	[ProtoMember(9, Name = "pos_y", DataFormat = DataFormat.ZigZag)]
	public int posY
	{
		get
		{
			return __pbn__posY.GetValueOrDefault();
		}
		set
		{
			__pbn__posY = value;
		}
	}

	[ProtoMember(10, Name = "pos_z", DataFormat = DataFormat.ZigZag)]
	public int posZ
	{
		get
		{
			return __pbn__posZ.GetValueOrDefault();
		}
		set
		{
			__pbn__posZ = value;
		}
	}

	[ProtoMember(11, Name = "dir_x", DataFormat = DataFormat.ZigZag)]
	public int dirX
	{
		get
		{
			return __pbn__dirX.GetValueOrDefault();
		}
		set
		{
			__pbn__dirX = value;
		}
	}

	[ProtoMember(12, Name = "dir_y", DataFormat = DataFormat.ZigZag)]
	public int dirY
	{
		get
		{
			return __pbn__dirY.GetValueOrDefault();
		}
		set
		{
			__pbn__dirY = value;
		}
	}

	[ProtoMember(13, Name = "dir_z", DataFormat = DataFormat.ZigZag)]
	public int dirZ
	{
		get
		{
			return __pbn__dirZ.GetValueOrDefault();
		}
		set
		{
			__pbn__dirZ = value;
		}
	}

	[ProtoMember(14)]
	public List<BattleAttrbuteChangeInfo> attrButeInfos { get; } = new List<BattleAttrbuteChangeInfo>();

	[ProtoMember(15, Name = "skill_start_frame")]
	public uint skillStartFrame
	{
		get
		{
			return __pbn__skillStartFrame.GetValueOrDefault();
		}
		set
		{
			__pbn__skillStartFrame = value;
		}
	}

	[ProtoMember(16, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(17, Name = "hp_offset_y", DataFormat = DataFormat.ZigZag)]
	public int hpOffsetY
	{
		get
		{
			return __pbn__hpOffsetY.GetValueOrDefault();
		}
		set
		{
			__pbn__hpOffsetY = value;
		}
	}

	[ProtoMember(18, Name = "use_hp_bar")]
	public bool useHpBar
	{
		get
		{
			return __pbn__useHpBar == true;
		}
		set
		{
			__pbn__useHpBar = value;
		}
	}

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

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
	}

	public void SetSummonType(SummonType summonType)
	{
		if (!ProtoPoolBase.CheckDefault(in summonType))
		{
			this.summonType = summonType;
		}
	}

	public bool ShouldSerializeSummonType()
	{
		return __pbn__summonType.HasValue;
	}

	public void ResetSummonType()
	{
		__pbn__summonType = null;
	}

	public void SetSkillId(uint skillId)
	{
		if (!ProtoPoolBase.CheckDefault(skillId))
		{
			this.skillId = skillId;
		}
	}

	public bool ShouldSerializeSkillId()
	{
		return __pbn__skillId.HasValue;
	}

	public void ResetSkillId()
	{
		__pbn__skillId = null;
	}

	public void SetSkillTrackId(long skillTrackId)
	{
		if (!ProtoPoolBase.CheckDefault(skillTrackId))
		{
			this.skillTrackId = skillTrackId;
		}
	}

	public bool ShouldSerializeSkillTrackId()
	{
		return __pbn__skillTrackId.HasValue;
	}

	public void ResetSkillTrackId()
	{
		__pbn__skillTrackId = null;
	}

	public void SetElementId(uint elementId)
	{
		if (!ProtoPoolBase.CheckDefault(elementId))
		{
			this.elementId = elementId;
		}
	}

	public bool ShouldSerializeElementId()
	{
		return __pbn__elementId.HasValue;
	}

	public void ResetElementId()
	{
		__pbn__elementId = null;
	}

	public void SetOpTime(ulong opTime)
	{
		if (!ProtoPoolBase.CheckDefault(opTime))
		{
			this.opTime = opTime;
		}
	}

	public bool ShouldSerializeOpTime()
	{
		return __pbn__opTime.HasValue;
	}

	public void ResetOpTime()
	{
		__pbn__opTime = null;
	}

	public void SetPosX(int posX)
	{
		if (!ProtoPoolBase.CheckDefault(posX))
		{
			this.posX = posX;
		}
	}

	public bool ShouldSerializePosX()
	{
		return __pbn__posX.HasValue;
	}

	public void ResetPosX()
	{
		__pbn__posX = null;
	}

	public void SetPosY(int posY)
	{
		if (!ProtoPoolBase.CheckDefault(posY))
		{
			this.posY = posY;
		}
	}

	public bool ShouldSerializePosY()
	{
		return __pbn__posY.HasValue;
	}

	public void ResetPosY()
	{
		__pbn__posY = null;
	}

	public void SetPosZ(int posZ)
	{
		if (!ProtoPoolBase.CheckDefault(posZ))
		{
			this.posZ = posZ;
		}
	}

	public bool ShouldSerializePosZ()
	{
		return __pbn__posZ.HasValue;
	}

	public void ResetPosZ()
	{
		__pbn__posZ = null;
	}

	public void SetDirX(int dirX)
	{
		if (!ProtoPoolBase.CheckDefault(dirX))
		{
			this.dirX = dirX;
		}
	}

	public bool ShouldSerializeDirX()
	{
		return __pbn__dirX.HasValue;
	}

	public void ResetDirX()
	{
		__pbn__dirX = null;
	}

	public void SetDirY(int dirY)
	{
		if (!ProtoPoolBase.CheckDefault(dirY))
		{
			this.dirY = dirY;
		}
	}

	public bool ShouldSerializeDirY()
	{
		return __pbn__dirY.HasValue;
	}

	public void ResetDirY()
	{
		__pbn__dirY = null;
	}

	public void SetDirZ(int dirZ)
	{
		if (!ProtoPoolBase.CheckDefault(dirZ))
		{
			this.dirZ = dirZ;
		}
	}

	public bool ShouldSerializeDirZ()
	{
		return __pbn__dirZ.HasValue;
	}

	public void ResetDirZ()
	{
		__pbn__dirZ = null;
	}

	public void SetSkillStartFrame(uint skillStartFrame)
	{
		if (!ProtoPoolBase.CheckDefault(skillStartFrame))
		{
			this.skillStartFrame = skillStartFrame;
		}
	}

	public bool ShouldSerializeSkillStartFrame()
	{
		return __pbn__skillStartFrame.HasValue;
	}

	public void ResetSkillStartFrame()
	{
		__pbn__skillStartFrame = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetHpOffsetY(int hpOffsetY)
	{
		if (!ProtoPoolBase.CheckDefault(hpOffsetY))
		{
			this.hpOffsetY = hpOffsetY;
		}
	}

	public bool ShouldSerializeHpOffsetY()
	{
		return __pbn__hpOffsetY.HasValue;
	}

	public void ResetHpOffsetY()
	{
		__pbn__hpOffsetY = null;
	}

	public void SetUseHpBar(bool useHpBar)
	{
		if (!ProtoPoolBase.CheckDefault(useHpBar))
		{
			this.useHpBar = useHpBar;
		}
	}

	public bool ShouldSerializeUseHpBar()
	{
		return __pbn__useHpBar.HasValue;
	}

	public void ResetUseHpBar()
	{
		__pbn__useHpBar = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetConfigId();
		ResetSummonType();
		ResetSkillId();
		ResetSkillTrackId();
		ResetElementId();
		ResetOpTime();
		ResetPosX();
		ResetPosY();
		ResetPosZ();
		ResetDirX();
		ResetDirY();
		ResetDirZ();
		foreach (BattleAttrbuteChangeInfo attrButeInfo in attrButeInfos)
		{
			if (attrButeInfo != null)
			{
				ProtoFactory.Recycle(attrButeInfo);
			}
		}
		attrButeInfos.Clear();
		ResetSkillStartFrame();
		ResetLv();
		ResetHpOffsetY();
		ResetUseHpBar();
	}
}
