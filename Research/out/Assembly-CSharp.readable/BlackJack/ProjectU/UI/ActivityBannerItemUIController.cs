using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityBannerItemUIController : UIControllerBase
{
	private ConfigDataActivitySmallBanner m_config;

	[SerializeField]
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[SerializeField]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollItemBaseUIController m_scrollItem;

	public event Action<ConfigDataActivitySmallBanner> EventOnBannerClicked;

	public event Action<int, ActivityBannerItemUIController> EventOnUIItemNeedFill;

	public void Init()
	{
		m_scrollItem.Init(this);
		ScrollItemBaseUIController scrollItem = m_scrollItem;
		scrollItem.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItem.EventOnUIItemNeedFill, (Action<UIControllerBase>)((UIControllerBase p1) =>
		{
			if (EventOnUIItemNeedFill != null)
			{
				EventOnUIItemNeedFill(m_scrollItem.ItemIndex, this);
			}
		}));
		ScrollItemBaseUIController scrollItem2 = m_scrollItem;
		scrollItem2.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(scrollItem2.EventOnUIItemClick, (Action<UIControllerBase>)((UIControllerBase p1) =>
		{
			if (m_config != null && EventOnBannerClicked != null)
			{
				EventOnBannerClicked(m_config);
			}
		}));
	}

	public void UpdateView(ConfigDataActivitySmallBanner p1)
	{
		m_config = p1;
		m_iconImage.sprite = AssetUtility.GetSprite(p1.Image);
	}
}
