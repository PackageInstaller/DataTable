using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTaskRandomAreaSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(2, Name = "areas_ids")]
	public uint[] areasIds { get; set; }

	[ProtoMember(3, Name = "task_ids")]
	public uint[] taskIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTime();
		areasIds = null;
		taskIds = null;
	}
}
