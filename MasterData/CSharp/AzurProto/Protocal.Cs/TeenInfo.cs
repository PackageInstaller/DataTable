using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeenInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__endTime;

	[ProtoMember(1, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEndTime();
	}
}
