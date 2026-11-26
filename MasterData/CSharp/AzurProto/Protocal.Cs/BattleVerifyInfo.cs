using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleVerifyInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__battleIndex;

	private ulong? __pbn__relatedIndex;

	private ulong? __pbn__opTime;

	private SkillVerifyType? __pbn__sourceType;

	private long? __pbn__sourceId;

	[ProtoMember(1, Name = "battle_index")]
	public ulong battleIndex
	{
		get
		{
			return __pbn__battleIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__battleIndex = value;
		}
	}

	[ProtoMember(2, Name = "related_index")]
	public ulong relatedIndex
	{
		get
		{
			return __pbn__relatedIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__relatedIndex = value;
		}
	}

	[ProtoMember(3, Name = "op_time")]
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

	[ProtoMember(4, Name = "source_type")]
	[DefaultValue(SkillVerifyType.SkillVerifyTypeNone)]
	public SkillVerifyType sourceType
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

	[ProtoMember(5, Name = "source_id")]
	public long sourceId
	{
		get
		{
			return __pbn__sourceId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBattleIndex(ulong battleIndex)
	{
		if (!ProtoPoolBase.CheckDefault(battleIndex))
		{
			this.battleIndex = battleIndex;
		}
	}

	public bool ShouldSerializeBattleIndex()
	{
		return __pbn__battleIndex.HasValue;
	}

	public void ResetBattleIndex()
	{
		__pbn__battleIndex = null;
	}

	public void SetRelatedIndex(ulong relatedIndex)
	{
		if (!ProtoPoolBase.CheckDefault(relatedIndex))
		{
			this.relatedIndex = relatedIndex;
		}
	}

	public bool ShouldSerializeRelatedIndex()
	{
		return __pbn__relatedIndex.HasValue;
	}

	public void ResetRelatedIndex()
	{
		__pbn__relatedIndex = null;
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

	public void SetSourceType(SkillVerifyType sourceType)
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

	public void SetSourceId(long sourceId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceId))
		{
			this.sourceId = sourceId;
		}
	}

	public bool ShouldSerializeSourceId()
	{
		return __pbn__sourceId.HasValue;
	}

	public void ResetSourceId()
	{
		__pbn__sourceId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBattleIndex();
		ResetRelatedIndex();
		ResetOpTime();
		ResetSourceType();
		ResetSourceId();
	}
}
