using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ItemQualityItemView : AUIItemView
{
	[SerializeField]
	private Image imgSideBg;

	[SerializeField]
	private UIList_New listStar;

	[SerializeField]
	private bool isBig;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void SetQuality(int quality, bool isBig = false)
	{
		RefreshSideBg(quality);
		RefreshStarList(quality, isBig);
	}

	private void RefreshSideBg(int quality)
	{
		if (imgSideBg != null)
		{
			UIUtils.SetImageQuality(imgSideBg, quality);
		}
	}

	private void RefreshStarList(int quality, bool isBig = false)
	{
		if (listStar == null)
		{
			return;
		}
		listStar.IdleAll();
		for (int i = 1; i <= quality; i++)
		{
			Image image = listStar.AddListItem()?.transform.GetChild(0)?.GetComponent<Image>();
			if (!(image == null))
			{
				UIUtils.SetImageStarQuality(image, quality, isBig);
			}
		}
	}
}
