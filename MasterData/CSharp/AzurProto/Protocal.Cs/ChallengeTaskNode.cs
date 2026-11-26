using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChallengeTaskNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__tagType;

	private long? __pbn__tagProgress;

	private ChallengeTaskStatus? __pbn__status;

	[ProtoMember(1, Name = "tag_type")]
	public int tagType
	{
		get
		{
			return __pbn__tagType.GetValueOrDefault();
		}
		set
		{
			__pbn__tagType = value;
		}
	}

	[ProtoMember(2, Name = "tag_progress")]
	public long tagProgress
	{
		get
		{
			return __pbn__tagProgress.GetValueOrDefault();
		}
		set
		{
			__pbn__tagProgress = value;
		}
	}

	[ProtoMember(3, Name = "status")]
	[DefaultValue(ChallengeTaskStatus.ChallengeTaskStatusNone)]
	public ChallengeTaskStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTagType(int tagType)
	{
		if (!ProtoPoolBase.CheckDefault(tagType))
		{
			this.tagType = tagType;
		}
	}

	public bool ShouldSerializeTagType()
	{
		return __pbn__tagType.HasValue;
	}

	public void ResetTagType()
	{
		__pbn__tagType = null;
	}

	public void SetTagProgress(long tagProgress)
	{
		if (!ProtoPoolBase.CheckDefault(tagProgress))
		{
			this.tagProgress = tagProgress;
		}
	}

	public bool ShouldSerializeTagProgress()
	{
		return __pbn__tagProgress.HasValue;
	}

	public void ResetTagProgress()
	{
		__pbn__tagProgress = null;
	}

	public void SetStatus(ChallengeTaskStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTagType();
		ResetTagProgress();
		ResetStatus();
	}
}
