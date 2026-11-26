using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCreateSummon : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__unitId;

	private ulong? __pbn__battleIndex;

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

	[ProtoMember(2, Name = "battle_index")]
	public ulong battleIndex
	{
		get
		{
			return __pbn__battleIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__battleIndex = value;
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

	public void SetBattleIndex(ulong battleIndex)
	{
		if (!ProtoPoolBase.CheckDefault(battleIndex))
		{
			this.battleIndex = battleIndex;
		}
	}

	public bool ShouldSerializeBattleIndex()
	{
		return __pbn__battleIndex.HasValue;
	}

	public void ResetBattleIndex()
	{
		__pbn__battleIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnitId();
		ResetBattleIndex();
	}
}
