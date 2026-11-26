using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CustomMediaPackPlayMsg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private uint? __pbn__battleEvent;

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
	public uint battleEvent
	{
		get
		{
			return __pbn__battleEvent.GetValueOrDefault();
		}
		set
		{
			__pbn__battleEvent = value;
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

	public void SetBattleEvent(uint battleEvent)
	{
		if (!ProtoPoolBase.CheckDefault(battleEvent))
		{
			this.battleEvent = battleEvent;
		}
	}

	public bool ShouldSerializeBattleEvent()
	{
		return __pbn__battleEvent.HasValue;
	}

	public void ResetBattleEvent()
	{
		__pbn__battleEvent = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetBattleEvent();
	}
}
