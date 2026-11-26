using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSComposeSoulEssence : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "costs")]
	public uint[] costs { get; set; }

	[ProtoMember(3, Name = "cost_items")]
	public List<SoulEssenceAddLvCost> costItems { get; } = new List<SoulEssenceAddLvCost>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		costs = null;
		foreach (SoulEssenceAddLvCost costItem in costItems)
		{
			if (costItem != null)
			{
				ProtoFactory.Recycle(costItem);
			}
		}
		costItems.Clear();
	}
}
