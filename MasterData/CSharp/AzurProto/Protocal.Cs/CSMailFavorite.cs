using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMailFavorite : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__mailId;

	private bool? __pbn__favorite;

	[ProtoMember(1, Name = "mail_id")]
	public ulong mailId
	{
		get
		{
			return __pbn__mailId.GetValueOrDefault();
		}
		set
		{
			__pbn__mailId = value;
		}
	}

	[ProtoMember(2, Name = "favorite")]
	public bool favorite
	{
		get
		{
			return __pbn__favorite == true;
		}
		set
		{
			__pbn__favorite = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMailId(ulong mailId)
	{
		if (!ProtoPoolBase.CheckDefault(mailId))
		{
			this.mailId = mailId;
		}
	}

	public bool ShouldSerializeMailId()
	{
		return __pbn__mailId.HasValue;
	}

	public void ResetMailId()
	{
		__pbn__mailId = null;
	}

	public void SetFavorite(bool favorite)
	{
		if (!ProtoPoolBase.CheckDefault(favorite))
		{
			this.favorite = favorite;
		}
	}

	public bool ShouldSerializeFavorite()
	{
		return __pbn__favorite.HasValue;
	}

	public void ResetFavorite()
	{
		__pbn__favorite = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMailId();
		ResetFavorite();
	}
}
