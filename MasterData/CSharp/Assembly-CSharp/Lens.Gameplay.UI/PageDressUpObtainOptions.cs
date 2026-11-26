using System;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class PageDressUpObtainOptions : UIOptions
{
	public string itemName = string.Empty;

	public string tagText = string.Empty;

	public string imagePath = string.Empty;

	public DataConst.ResType resType = DataConst.ResType.petSkin;

	public int itemId;

	public string wearGrayText = string.Empty;

	public bool useFullImage;

	public bool isDynamicPortrait;

	public bool showShare = true;

	public bool showGo = true;

	public bool canGo = true;

	public Action onClickGo;

	public Action onClickShare;

	public Action onClose;

	public PageDressUpObtainOptions Init(string itemName, string tagText, string imagePath, DataConst.ResType resType, int itemId, Action onClickGo = null, Action onClickShare = null, Action onClose = null, bool showShare = true, bool showGo = true, bool canGo = true, string wearGrayText = "", bool useFullImage = false, bool isDynamicPortrait = false)
	{
		this.itemName = itemName ?? string.Empty;
		this.tagText = tagText ?? string.Empty;
		this.imagePath = imagePath ?? string.Empty;
		this.resType = resType;
		this.itemId = itemId;
		this.wearGrayText = wearGrayText ?? string.Empty;
		this.useFullImage = useFullImage;
		this.isDynamicPortrait = isDynamicPortrait;
		this.onClickGo = onClickGo;
		this.onClickShare = onClickShare;
		this.onClose = onClose;
		this.showShare = showShare;
		this.showGo = showGo;
		this.canGo = canGo;
		return this;
	}

	public override void OnReset()
	{
		base.OnReset();
		itemName = string.Empty;
		tagText = string.Empty;
		imagePath = string.Empty;
		itemId = 0;
		wearGrayText = string.Empty;
		useFullImage = false;
		isDynamicPortrait = false;
		showShare = true;
		showGo = true;
		canGo = true;
		onClickGo = null;
		onClickShare = null;
		onClose = null;
	}

	public static PageDressUpObtainOptions Get()
	{
		return ClassManager.Get<PageDressUpObtainOptions>();
	}
}
