using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SettingVideoItemController : SettingChildItemBase
{
	public UITextMeshPro title;

	public RawImage video;

	public UITextMeshPro desc;

	public UIButton button;

	private SettingVideoItemData currentData;

	private UIImageCarousel imageCarousel;

	public override void Init(int index, SettingChildItemData childItemData, GameObject window)
	{
		currentData = childItemData as SettingVideoItemData;
		title.SetText(currentData.TitleName);
		desc.SetText(currentData.contentStr);
		SettingVideoItemData settingVideoItemData = currentData;
		if (settingVideoItemData != null && settingVideoItemData.onClick != null)
		{
			button.customOnClick = OnClickFunc;
		}
		if ((object)imageCarousel == null)
		{
			imageCarousel = video.GetComponent<UIImageCarousel>();
		}
		if (currentData != null)
		{
			imageCarousel?.SetIconList(currentData.iconList);
		}
	}

	public void OnClickFunc(bool click)
	{
		currentData.onClick(click);
		imageCarousel?.StartPlaying();
	}

	public override void Reset()
	{
	}
}
