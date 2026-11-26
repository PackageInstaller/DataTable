using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Build : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildId;

	private uint? __pbn__totalNum;

	private uint? __pbn__usedNum;

	private bool? __pbn__unlock;

	[ProtoMember(1, Name = "build_id")]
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

	[ProtoMember(2, Name = "total_num")]
	public uint totalNum
	{
		get
		{
			return __pbn__totalNum.GetValueOrDefault();
		}
		set
		{
			__pbn__totalNum = value;
		}
	}

	[ProtoMember(3, Name = "used_num")]
	public uint usedNum
	{
		get
		{
			return __pbn__usedNum.GetValueOrDefault();
		}
		set
		{
			__pbn__usedNum = value;
		}
	}

	[ProtoMember(4, Name = "unlock")]
	public bool unlock
	{
		get
		{
			return __pbn__unlock == true;
		}
		set
		{
			__pbn__unlock = value;
		}
	}

	[ProtoMember(5, Name = "level_counts")]
	public List<BuildLevelCount> levelCounts { get; } = new List<BuildLevelCount>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetTotalNum(uint totalNum)
	{
		if (!ProtoPoolBase.CheckDefault(totalNum))
		{
			this.totalNum = totalNum;
		}
	}

	public bool ShouldSerializeTotalNum()
	{
		return __pbn__totalNum.HasValue;
	}

	public void ResetTotalNum()
	{
		__pbn__totalNum = null;
	}

	public void SetUsedNum(uint usedNum)
	{
		if (!ProtoPoolBase.CheckDefault(usedNum))
		{
			this.usedNum = usedNum;
		}
	}

	public bool ShouldSerializeUsedNum()
	{
		return __pbn__usedNum.HasValue;
	}

	public void ResetUsedNum()
	{
		__pbn__usedNum = null;
	}

	public void SetUnlock(bool unlock)
	{
		if (!ProtoPoolBase.CheckDefault(unlock))
		{
			this.unlock = unlock;
		}
	}

	public bool ShouldSerializeUnlock()
	{
		return __pbn__unlock.HasValue;
	}

	public void ResetUnlock()
	{
		__pbn__unlock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildId();
		ResetTotalNum();
		ResetUsedNum();
		ResetUnlock();
		foreach (BuildLevelCount levelCount in levelCounts)
		{
			if (levelCount != null)
			{
				ProtoFactory.Recycle(levelCount);
			}
		}
		levelCounts.Clear();
	}
}
