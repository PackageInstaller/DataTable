using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MassKiboObjToExpand : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objectId;

	private uint? __pbn__expandId;

	[ProtoMember(1, Name = "object_id")]
	public uint objectId
	{
		get
		{
			return __pbn__objectId.GetValueOrDefault();
		}
		set
		{
			__pbn__objectId = value;
		}
	}

	[ProtoMember(2, Name = "expand_id")]
	public uint expandId
	{
		get
		{
			return __pbn__expandId.GetValueOrDefault();
		}
		set
		{
			__pbn__expandId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjectId(uint objectId)
	{
		if (!ProtoPoolBase.CheckDefault(objectId))
		{
			this.objectId = objectId;
		}
	}

	public bool ShouldSerializeObjectId()
	{
		return __pbn__objectId.HasValue;
	}

	public void ResetObjectId()
	{
		__pbn__objectId = null;
	}

	public void SetExpandId(uint expandId)
	{
		if (!ProtoPoolBase.CheckDefault(expandId))
		{
			this.expandId = expandId;
		}
	}

	public bool ShouldSerializeExpandId()
	{
		return __pbn__expandId.HasValue;
	}

	public void ResetExpandId()
	{
		__pbn__expandId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjectId();
		ResetExpandId();
	}
}
