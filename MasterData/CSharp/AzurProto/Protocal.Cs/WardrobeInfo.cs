using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WardrobeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sex;

	private uint? __pbn__height;

	private uint? __pbn__complexion;

	private uint? __pbn__present;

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

	[ProtoMember(3, Name = "height")]
	public uint height
	{
		get
		{
			return __pbn__height.GetValueOrDefault();
		}
		set
		{
			__pbn__height = value;
		}
	}

	[ProtoMember(4, Name = "avatars")]
	public List<AvatarPair> avatars { get; } = new List<AvatarPair>();

	[ProtoMember(5, Name = "complexion")]
	public uint complexion
	{
		get
		{
			return __pbn__complexion.GetValueOrDefault();
		}
		set
		{
			__pbn__complexion = value;
		}
	}

	[ProtoMember(6, Name = "present")]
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

	public void SetHeight(uint height)
	{
		if (!ProtoPoolBase.CheckDefault(height))
		{
			this.height = height;
		}
	}

	public bool ShouldSerializeHeight()
	{
		return __pbn__height.HasValue;
	}

	public void ResetHeight()
	{
		__pbn__height = null;
	}

	public void SetComplexion(uint complexion)
	{
		if (!ProtoPoolBase.CheckDefault(complexion))
		{
			this.complexion = complexion;
		}
	}

	public bool ShouldSerializeComplexion()
	{
		return __pbn__complexion.HasValue;
	}

	public void ResetComplexion()
	{
		__pbn__complexion = null;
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
		ResetHeight();
		foreach (AvatarPair avatar in avatars)
		{
			if (avatar != null)
			{
				ProtoFactory.Recycle(avatar);
			}
		}
		avatars.Clear();
		ResetComplexion();
		ResetPresent();
	}
}
