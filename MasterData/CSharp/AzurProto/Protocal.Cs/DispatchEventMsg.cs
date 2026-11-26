using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DispatchEventMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__eventType;

	private int? __pbn__intValue1;

	private int? __pbn__intValue2;

	[ProtoMember(1, Name = "unit_id")]
	public ulong unitId
	{
		get
		{
			return __pbn__unitId.GetValueOrDefault();
		}
		set
		{
			__pbn__unitId = value;
		}
	}

	[ProtoMember(2)]
	public uint eventType
	{
		get
		{
			return __pbn__eventType.GetValueOrDefault();
		}
		set
		{
			__pbn__eventType = value;
		}
	}

	[ProtoMember(3, DataFormat = DataFormat.ZigZag)]
	public int intValue1
	{
		get
		{
			return __pbn__intValue1.GetValueOrDefault();
		}
		set
		{
			__pbn__intValue1 = value;
		}
	}

	[ProtoMember(4, DataFormat = DataFormat.ZigZag)]
	public int intValue2
	{
		get
		{
			return __pbn__intValue2.GetValueOrDefault();
		}
		set
		{
			__pbn__intValue2 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnitId(ulong unitId)
	{
		if (!ProtoPoolBase.CheckDefault(unitId))
		{
			this.unitId = unitId;
		}
	}

	public bool ShouldSerializeUnitId()
	{
		return __pbn__unitId.HasValue;
	}

	public void ResetUnitId()
	{
		__pbn__unitId = null;
	}

	public void SetEventType(uint eventType)
	{
		if (!ProtoPoolBase.CheckDefault(eventType))
		{
			this.eventType = eventType;
		}
	}

	public bool ShouldSerializeEventType()
	{
		return __pbn__eventType.HasValue;
	}

	public void ResetEventType()
	{
		__pbn__eventType = null;
	}

	public void SetIntValue1(int intValue1)
	{
		if (!ProtoPoolBase.CheckDefault(intValue1))
		{
			this.intValue1 = intValue1;
		}
	}

	public bool ShouldSerializeIntValue1()
	{
		return __pbn__intValue1.HasValue;
	}

	public void ResetIntValue1()
	{
		__pbn__intValue1 = null;
	}

	public void SetIntValue2(int intValue2)
	{
		if (!ProtoPoolBase.CheckDefault(intValue2))
		{
			this.intValue2 = intValue2;
		}
	}

	public bool ShouldSerializeIntValue2()
	{
		return __pbn__intValue2.HasValue;
	}

	public void ResetIntValue2()
	{
		__pbn__intValue2 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetEventType();
		ResetIntValue1();
		ResetIntValue2();
	}
}
