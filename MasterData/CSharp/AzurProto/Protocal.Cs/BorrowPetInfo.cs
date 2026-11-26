using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BorrowPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__name;

	private byte[] __pbn__avatarUrl;

	private uint? __pbn__pid;

	[ProtoMember(1, Name = "name")]
	public byte[] name
	{
		get
		{
			return __pbn__name;
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(2, Name = "avatar_url")]
	public byte[] avatarUrl
	{
		get
		{
			return __pbn__avatarUrl;
		}
		set
		{
			__pbn__avatarUrl = value;
		}
	}

	[ProtoMember(3, Name = "show_pets")]
	public List<PetSimpleInfo> showPets { get; } = new List<PetSimpleInfo>();

	[ProtoMember(4, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetName(byte[] name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetAvatarUrl(byte[] avatarUrl)
	{
		if (!ProtoPoolBase.CheckDefault(avatarUrl))
		{
			this.avatarUrl = avatarUrl;
		}
	}

	public bool ShouldSerializeAvatarUrl()
	{
		return __pbn__avatarUrl != null;
	}

	public void ResetAvatarUrl()
	{
		__pbn__avatarUrl = null;
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetAvatarUrl();
		foreach (PetSimpleInfo showPet in showPets)
		{
			if (showPet != null)
			{
				ProtoFactory.Recycle(showPet);
			}
		}
		showPets.Clear();
		ResetPid();
	}
}
