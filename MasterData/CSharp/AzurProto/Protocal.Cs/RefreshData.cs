using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RefreshData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private RogueSelectionType? __pbn__type;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(RogueSelectionType.RstNormal)]
	public RogueSelectionType type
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

	[ProtoMember(2, Name = "infos")]
	public List<RefreshInfo> infos { get; } = new List<RefreshInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(RogueSelectionType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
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
		ResetType();
		foreach (RefreshInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
	}
}
