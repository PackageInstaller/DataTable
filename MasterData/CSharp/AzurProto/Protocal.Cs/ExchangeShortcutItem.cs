using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExchangeShortcutItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__favoriteItemId;

	private bool? __pbn__isFavorite;

	[ProtoMember(1, Name = "src_item")]
	public ShortcutItemInfo srcItem { get; set; }

	[ProtoMember(2, Name = "tar_item")]
	public ShortcutItemInfo tarItem { get; set; }

	[ProtoMember(3, Name = "favorite_item_id")]
	public uint favoriteItemId
	{
		get
		{
			return __pbn__favoriteItemId.GetValueOrDefault();
		}
		set
		{
			__pbn__favoriteItemId = value;
		}
	}

	[ProtoMember(4, Name = "is_favorite")]
	public bool isFavorite
	{
		get
		{
			return __pbn__isFavorite == true;
		}
		set
		{
			__pbn__isFavorite = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFavoriteItemId(uint favoriteItemId)
	{
		if (!ProtoPoolBase.CheckDefault(favoriteItemId))
		{
			this.favoriteItemId = favoriteItemId;
		}
	}

	public bool ShouldSerializeFavoriteItemId()
	{
		return __pbn__favoriteItemId.HasValue;
	}

	public void ResetFavoriteItemId()
	{
		__pbn__favoriteItemId = null;
	}

	public void SetIsFavorite(bool isFavorite)
	{
		if (!ProtoPoolBase.CheckDefault(isFavorite))
		{
			this.isFavorite = isFavorite;
		}
	}

	public bool ShouldSerializeIsFavorite()
	{
		return __pbn__isFavorite.HasValue;
	}

	public void ResetIsFavorite()
	{
		__pbn__isFavorite = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (srcItem != null)
		{
			ProtoFactory.Recycle(srcItem);
			srcItem = null;
		}
		if (tarItem != null)
		{
			ProtoFactory.Recycle(tarItem);
			tarItem = null;
		}
		ResetFavoriteItemId();
		ResetIsFavorite();
	}
}
