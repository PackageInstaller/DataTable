using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCUpdateOrnament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__smeltNum;

	[ProtoMember(1, Name = "ornaments")]
	public List<Ornament> ornaments { get; } = new List<Ornament>();

	[ProtoMember(2, Name = "guid")]
	public uint[] guids { get; set; }

	[ProtoMember(3, Name = "smelt_num")]
	public uint smeltNum
	{
		get
		{
			return __pbn__smeltNum.GetValueOrDefault();
		}
		set
		{
			__pbn__smeltNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSmeltNum(uint smeltNum)
	{
		if (!ProtoPoolBase.CheckDefault(smeltNum))
		{
			this.smeltNum = smeltNum;
		}
	}

	public bool ShouldSerializeSmeltNum()
	{
		return __pbn__smeltNum.HasValue;
	}

	public void ResetSmeltNum()
	{
		__pbn__smeltNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Ornament ornament in ornaments)
		{
			if (ornament != null)
			{
				ProtoFactory.Recycle(ornament);
			}
		}
		ornaments.Clear();
		guids = null;
		ResetSmeltNum();
	}
}
