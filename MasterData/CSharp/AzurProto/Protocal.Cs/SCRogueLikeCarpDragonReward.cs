using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeCarpDragonReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__selectFlag;

	[ProtoMember(1, Name = "rewards")]
	public List<CarpDragonRewardCell> rewards { get; } = new List<CarpDragonRewardCell>();

	[ProtoMember(2, Name = "select_flag")]
	public int selectFlag
	{
		get
		{
			return __pbn__selectFlag.GetValueOrDefault();
		}
		set
		{
			__pbn__selectFlag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSelectFlag(int selectFlag)
	{
		if (!ProtoPoolBase.CheckDefault(selectFlag))
		{
			this.selectFlag = selectFlag;
		}
	}

	public bool ShouldSerializeSelectFlag()
	{
		return __pbn__selectFlag.HasValue;
	}

	public void ResetSelectFlag()
	{
		__pbn__selectFlag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CarpDragonRewardCell reward in rewards)
		{
			if (reward != null)
			{
				ProtoFactory.Recycle(reward);
			}
		}
		rewards.Clear();
		ResetSelectFlag();
	}
}
