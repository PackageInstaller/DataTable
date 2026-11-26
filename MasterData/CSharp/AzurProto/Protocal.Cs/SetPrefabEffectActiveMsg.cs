using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SetPrefabEffectActiveMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private bool? __pbn__active;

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

	[ProtoMember(2, Name = "active")]
	public bool active
	{
		get
		{
			return __pbn__active == true;
		}
		set
		{
			__pbn__active = value;
		}
	}

	[ProtoMember(3)]
	public List<string> effectNames { get; } = new List<string>();

	[ProtoMember(4)]
	public List<string> meshNames { get; } = new List<string>();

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

	public void SetActive(bool active)
	{
		if (!ProtoPoolBase.CheckDefault(active))
		{
			this.active = active;
		}
	}

	public bool ShouldSerializeActive()
	{
		return __pbn__active.HasValue;
	}

	public void ResetActive()
	{
		__pbn__active = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetActive();
		effectNames.Clear();
		meshNames.Clear();
	}
}
