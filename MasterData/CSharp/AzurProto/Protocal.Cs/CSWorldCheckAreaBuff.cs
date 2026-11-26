using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldCheckAreaBuff : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private bool? __pbn__bIn;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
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

	[ProtoMember(2)]
	public bool bIn
	{
		get
		{
			return __pbn__bIn == true;
		}
		set
		{
			__pbn__bIn = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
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

	public void SetBIn(bool bIn)
	{
		if (!ProtoPoolBase.CheckDefault(bIn))
		{
			this.bIn = bIn;
		}
	}

	public bool ShouldSerializeBIn()
	{
		return __pbn__bIn.HasValue;
	}

	public void ResetBIn()
	{
		__pbn__bIn = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetBIn();
	}
}
