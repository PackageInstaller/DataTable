using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StopPerformActionMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private int? __pbn__performID;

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
	public int performID
	{
		get
		{
			return __pbn__performID.GetValueOrDefault();
		}
		set
		{
			__pbn__performID = value;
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

	public void SetPerformID(int performID)
	{
		if (!ProtoPoolBase.CheckDefault(performID))
		{
			this.performID = performID;
		}
	}

	public bool ShouldSerializePerformID()
	{
		return __pbn__performID.HasValue;
	}

	public void ResetPerformID()
	{
		__pbn__performID = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetPerformID();
	}
}
