using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeScienceInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__researchId;

	private uint? __pbn__finishTime;

	[ProtoMember(1, Name = "unlock_science")]
	public List<UnlockScience> unlockSciences { get; } = new List<UnlockScience>();

	[ProtoMember(2, Name = "research_id")]
	public uint researchId
	{
		get
		{
			return __pbn__researchId.GetValueOrDefault();
		}
		set
		{
			__pbn__researchId = value;
		}
	}

	[ProtoMember(3, Name = "finish_time")]
	public uint finishTime
	{
		get
		{
			return __pbn__finishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__finishTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetResearchId(uint researchId)
	{
		if (!ProtoPoolBase.CheckDefault(researchId))
		{
			this.researchId = researchId;
		}
	}

	public bool ShouldSerializeResearchId()
	{
		return __pbn__researchId.HasValue;
	}

	public void ResetResearchId()
	{
		__pbn__researchId = null;
	}

	public void SetFinishTime(uint finishTime)
	{
		if (!ProtoPoolBase.CheckDefault(finishTime))
		{
			this.finishTime = finishTime;
		}
	}

	public bool ShouldSerializeFinishTime()
	{
		return __pbn__finishTime.HasValue;
	}

	public void ResetFinishTime()
	{
		__pbn__finishTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (UnlockScience unlockScience in unlockSciences)
		{
			if (unlockScience != null)
			{
				ProtoFactory.Recycle(unlockScience);
			}
		}
		unlockSciences.Clear();
		ResetResearchId();
		ResetFinishTime();
	}
}
