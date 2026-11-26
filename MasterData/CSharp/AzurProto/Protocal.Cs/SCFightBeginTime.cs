using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightBeginTime : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__beginTime;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetBeginTime();
	}
}
