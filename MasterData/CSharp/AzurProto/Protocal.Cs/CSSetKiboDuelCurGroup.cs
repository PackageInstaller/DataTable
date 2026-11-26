using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetKiboDuelCurGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__curGroup;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "cur_group")]
	public uint curGroup
	{
		get
		{
			return __pbn__curGroup.GetValueOrDefault();
		}
		set
		{
			__pbn__curGroup = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetCurGroup(uint curGroup)
	{
		if (!ProtoPoolBase.CheckDefault(curGroup))
		{
			this.curGroup = curGroup;
		}
	}

	public bool ShouldSerializeCurGroup()
	{
		return __pbn__curGroup.HasValue;
	}

	public void ResetCurGroup()
	{
		__pbn__curGroup = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetCurGroup();
	}
}
