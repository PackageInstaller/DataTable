using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AvatarPair : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__avatarType;

	private string __pbn__avatarUrl;

	[ProtoMember(1, Name = "avatar_type")]
	[DefaultValue("")]
	public string avatarType
	{
		get
		{
			return __pbn__avatarType ?? "";
		}
		set
		{
			__pbn__avatarType = value;
		}
	}

	[ProtoMember(2, Name = "avatar_url")]
	[DefaultValue("")]
	public string avatarUrl
	{
		get
		{
			return __pbn__avatarUrl ?? "";
		}
		set
		{
			__pbn__avatarUrl = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAvatarType(string avatarType)
	{
		if (!ProtoPoolBase.CheckDefault(avatarType))
		{
			this.avatarType = avatarType;
		}
	}

	public bool ShouldSerializeAvatarType()
	{
		return __pbn__avatarType != null;
	}

	public void ResetAvatarType()
	{
		__pbn__avatarType = null;
	}

	public void SetAvatarUrl(string avatarUrl)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAvatarType();
		ResetAvatarUrl();
	}
}
