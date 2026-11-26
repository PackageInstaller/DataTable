using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TechnologyTypeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "list")]
	public List<Technology> lists { get; } = new List<Technology>();

	[ProtoMember(2, Name = "type")]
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Technology list in lists)
		{
			if (list != null)
			{
				ProtoFactory.Recycle(list);
			}
		}
		lists.Clear();
		ResetType();
	}
}
