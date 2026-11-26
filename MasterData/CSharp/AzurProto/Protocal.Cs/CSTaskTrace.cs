using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTaskTrace : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__taskId;

	private bool? __pbn__isTrace;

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

	[ProtoMember(2, Name = "is_trace")]
	public bool isTrace
	{
		get
		{
			return __pbn__isTrace == true;
		}
		set
		{
			__pbn__isTrace = value;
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

	public void SetIsTrace(bool isTrace)
	{
		if (!ProtoPoolBase.CheckDefault(isTrace))
		{
			this.isTrace = isTrace;
		}
	}

	public bool ShouldSerializeIsTrace()
	{
		return __pbn__isTrace.HasValue;
	}

	public void ResetIsTrace()
	{
		__pbn__isTrace = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTaskId();
		ResetIsTrace();
	}
}
