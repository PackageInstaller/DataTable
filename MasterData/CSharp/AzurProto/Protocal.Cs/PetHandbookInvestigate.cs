using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetHandbookInvestigate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private uint? __pbn__count;

	private bool? __pbn__complete;

	[ProtoMember(1, Name = "task_id")]
	public uint taskId
	{
		get
		{
			return __pbn__taskId.GetValueOrDefault();
		}
		set
		{
			__pbn__taskId = value;
		}
	}

	[ProtoMember(2, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTaskId(uint taskId)
	{
		if (!ProtoPoolBase.CheckDefault(taskId))
		{
			this.taskId = taskId;
		}
	}

	public bool ShouldSerializeTaskId()
	{
		return __pbn__taskId.HasValue;
	}

	public void ResetTaskId()
	{
		__pbn__taskId = null;
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetCount();
		ResetComplete();
	}
}
