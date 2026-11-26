using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RefreshProgress : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__groupId;

	private bool? __pbn__isUnlock;

	private ulong? __pbn__unlockTime;

	[ProtoMember(1, Name = "group_id")]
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

	[ProtoMember(2, Name = "proposal_progress")]
	public List<MapRefreshProgress> proposalProgresses { get; } = new List<MapRefreshProgress>();

	[ProtoMember(3, Name = "is_unlock")]
	public bool isUnlock
	{
		get
		{
			return __pbn__isUnlock == true;
		}
		set
		{
			__pbn__isUnlock = value;
		}
	}

	[ProtoMember(4)]
	public ulong unlockTime
	{
		get
		{
			return __pbn__unlockTime.GetValueOrDefault();
		}
		set
		{
			__pbn__unlockTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetIsUnlock(bool isUnlock)
	{
		if (!ProtoPoolBase.CheckDefault(isUnlock))
		{
			this.isUnlock = isUnlock;
		}
	}

	public bool ShouldSerializeIsUnlock()
	{
		return __pbn__isUnlock.HasValue;
	}

	public void ResetIsUnlock()
	{
		__pbn__isUnlock = null;
	}

	public void SetUnlockTime(ulong unlockTime)
	{
		if (!ProtoPoolBase.CheckDefault(unlockTime))
		{
			this.unlockTime = unlockTime;
		}
	}

	public bool ShouldSerializeUnlockTime()
	{
		return __pbn__unlockTime.HasValue;
	}

	public void ResetUnlockTime()
	{
		__pbn__unlockTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGroupId();
		foreach (MapRefreshProgress proposalProgress in proposalProgresses)
		{
			if (proposalProgress != null)
			{
				ProtoFactory.Recycle(proposalProgress);
			}
		}
		proposalProgresses.Clear();
		ResetIsUnlock();
		ResetUnlockTime();
	}
}
