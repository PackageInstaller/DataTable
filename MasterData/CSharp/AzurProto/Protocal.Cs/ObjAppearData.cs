using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ObjAppearData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private FightObjType? __pbn__objType;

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

	[ProtoMember(2, Name = "obj_type")]
	[DefaultValue(FightObjType.FONone)]
	public FightObjType objType
	{
		get
		{
			return __pbn__objType.GetValueOrDefault();
		}
		set
		{
			__pbn__objType = value;
		}
	}

	[ProtoMember(3, Name = "obj_data")]
	public List<ObjAppearIndexData> objDatas { get; } = new List<ObjAppearIndexData>();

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

	public void SetObjType(FightObjType objType)
	{
		if (!ProtoPoolBase.CheckDefault(in objType))
		{
			this.objType = objType;
		}
	}

	public bool ShouldSerializeObjType()
	{
		return __pbn__objType.HasValue;
	}

	public void ResetObjType()
	{
		__pbn__objType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetObjType();
		foreach (ObjAppearIndexData objData in objDatas)
		{
			if (objData != null)
			{
				ProtoFactory.Recycle(objData);
			}
		}
		objDatas.Clear();
	}
}
