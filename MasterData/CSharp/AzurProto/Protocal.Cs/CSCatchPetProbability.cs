using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCatchPetProbability : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cardId;

	private ulong? __pbn__objId;

	[ProtoMember(1)]
	public uint cardId
	{
		get
		{
			return __pbn__cardId.GetValueOrDefault();
		}
		set
		{
			__pbn__cardId = value;
		}
	}

	[ProtoMember(2)]
	public ulong objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCardId(uint cardId)
	{
		if (!ProtoPoolBase.CheckDefault(cardId))
		{
			this.cardId = cardId;
		}
	}

	public bool ShouldSerializeCardId()
	{
		return __pbn__cardId.HasValue;
	}

	public void ResetCardId()
	{
		__pbn__cardId = null;
	}

	public void SetObjId(ulong objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCardId();
		ResetObjId();
	}
}
