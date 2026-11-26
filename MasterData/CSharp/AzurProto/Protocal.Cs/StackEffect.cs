using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StackEffect : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__elementId;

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

	[ProtoMember(2, Name = "element_id")]
	public uint elementId
	{
		get
		{
			return __pbn__elementId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementId = value;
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

	public void SetElementId(uint elementId)
	{
		if (!ProtoPoolBase.CheckDefault(elementId))
		{
			this.elementId = elementId;
		}
	}

	public bool ShouldSerializeElementId()
	{
		return __pbn__elementId.HasValue;
	}

	public void ResetElementId()
	{
		__pbn__elementId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetElementId();
	}
}
