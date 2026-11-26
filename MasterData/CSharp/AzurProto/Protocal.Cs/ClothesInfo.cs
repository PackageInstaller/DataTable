using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ClothesInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sex;

	private uint? __pbn__present;

	private uint? __pbn__clothesid;

	private bool? __pbn__wear;

	[ProtoMember(1, Name = "parts")]
	public List<PartInfo> parts { get; } = new List<PartInfo>();

	[ProtoMember(2, Name = "sex")]
	public uint sex
	{
		get
		{
			return __pbn__sex.GetValueOrDefault();
		}
		set
		{
			__pbn__sex = value;
		}
	}

	[ProtoMember(3, Name = "present")]
	public uint present
	{
		get
		{
			return __pbn__present.GetValueOrDefault();
		}
		set
		{
			__pbn__present = value;
		}
	}

	[ProtoMember(4, Name = "clothesid")]
	public uint clothesid
	{
		get
		{
			return __pbn__clothesid.GetValueOrDefault();
		}
		set
		{
			__pbn__clothesid = value;
		}
	}

	[ProtoMember(5, Name = "wear")]
	public bool wear
	{
		get
		{
			return __pbn__wear == true;
		}
		set
		{
			__pbn__wear = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSex(uint sex)
	{
		if (!ProtoPoolBase.CheckDefault(sex))
		{
			this.sex = sex;
		}
	}

	public bool ShouldSerializeSex()
	{
		return __pbn__sex.HasValue;
	}

	public void ResetSex()
	{
		__pbn__sex = null;
	}

	public void SetPresent(uint present)
	{
		if (!ProtoPoolBase.CheckDefault(present))
		{
			this.present = present;
		}
	}

	public bool ShouldSerializePresent()
	{
		return __pbn__present.HasValue;
	}

	public void ResetPresent()
	{
		__pbn__present = null;
	}

	public void SetClothesid(uint clothesid)
	{
		if (!ProtoPoolBase.CheckDefault(clothesid))
		{
			this.clothesid = clothesid;
		}
	}

	public bool ShouldSerializeClothesid()
	{
		return __pbn__clothesid.HasValue;
	}

	public void ResetClothesid()
	{
		__pbn__clothesid = null;
	}

	public void SetWear(bool wear)
	{
		if (!ProtoPoolBase.CheckDefault(wear))
		{
			this.wear = wear;
		}
	}

	public bool ShouldSerializeWear()
	{
		return __pbn__wear.HasValue;
	}

	public void ResetWear()
	{
		__pbn__wear = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PartInfo part in parts)
		{
			if (part != null)
			{
				ProtoFactory.Recycle(part);
			}
		}
		parts.Clear();
		ResetSex();
		ResetPresent();
		ResetClothesid();
		ResetWear();
	}
}
