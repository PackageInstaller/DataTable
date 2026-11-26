using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjAppearIndexData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objIndex;

	[ProtoMember(1, Name = "obj_index")]
	public uint objIndex
	{
		get
		{
			return __pbn__objIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__objIndex = value;
		}
	}

	[ProtoMember(2, Name = "cli_battle_data")]
	public BattleEntitySyncInfo cliBattleData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjIndex(uint objIndex)
	{
		if (!ProtoPoolBase.CheckDefault(objIndex))
		{
			this.objIndex = objIndex;
		}
	}

	public bool ShouldSerializeObjIndex()
	{
		return __pbn__objIndex.HasValue;
	}

	public void ResetObjIndex()
	{
		__pbn__objIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjIndex();
		if (cliBattleData != null)
		{
			ProtoFactory.Recycle(cliBattleData);
			cliBattleData = null;
		}
	}
}
