using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class JourneyGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__groupId;

	private bool? __pbn__groupIsUnlock;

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

	[ProtoMember(2, Name = "group_progress")]
	public List<ProgressVal> groupProgresses { get; } = new List<ProgressVal>();

	[ProtoMember(3, Name = "group_is_unlock")]
	public bool groupIsUnlock
	{
		get
		{
			return __pbn__groupIsUnlock == true;
		}
		set
		{
			__pbn__groupIsUnlock = value;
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

	public void SetGroupIsUnlock(bool groupIsUnlock)
	{
		if (!ProtoPoolBase.CheckDefault(groupIsUnlock))
		{
			this.groupIsUnlock = groupIsUnlock;
		}
	}

	public bool ShouldSerializeGroupIsUnlock()
	{
		return __pbn__groupIsUnlock.HasValue;
	}

	public void ResetGroupIsUnlock()
	{
		__pbn__groupIsUnlock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGroupId();
		foreach (ProgressVal groupProgress in groupProgresses)
		{
			if (groupProgress != null)
			{
				ProtoFactory.Recycle(groupProgress);
			}
		}
		groupProgresses.Clear();
		ResetGroupIsUnlock();
	}
}
