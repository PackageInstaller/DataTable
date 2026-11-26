using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonItemData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private DungeonItemType? __pbn__type;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(DungeonItemType.DitInvalid)]
	public DungeonItemType type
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

	[ProtoMember(2, Name = "kibo_card")]
	public PartyKiboCard kiboCard { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(DungeonItemType type)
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
		if (kiboCard != null)
		{
			ProtoFactory.Recycle(kiboCard);
			kiboCard = null;
		}
	}
}
