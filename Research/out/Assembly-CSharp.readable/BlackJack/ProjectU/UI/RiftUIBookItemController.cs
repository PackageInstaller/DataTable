using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftUIBookItemController : EnhanceItem
{
	public int m_index;

	private ConfigDataRiftBookInfo m_riftBookConf;

	public bool m_isCenter;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemButton;

	[AutoBind("./SelectImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selImage;

	[AutoBind("./NormalImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_norImage;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	public int IndexCtrl => m_index;

	public ConfigDataRiftBookInfo RiftBookConf => m_riftBookConf;

	public event Action<RiftUIBookItemController> EventOnBookItemClick;

	public event Action<RiftUIBookItemController> EventOnBookItemSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		gameObject.GetOrAddComponent<UDragEnhanceView>();
		SetButtonClickListener("m_itemButton", OnChapterItemClick);
	}

	public void Initialize(ConfigDataRiftBookInfo p1, int p2)
	{
		m_index = p2;
		m_riftBookConf = p1;
		m_isCenter = false;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		m_selImage.sprite = AssetUtility.GetSprite(m_riftBookConf.LogoImage);
		m_norImage.sprite = AssetUtility.GetSprite(m_riftBookConf.LogoDarkImage);
		m_selImage.SetNativeSize();
		m_norImage.SetNativeSize();
		m_image.SetActiveSafely(m_isCenter);
		m_selImage.SetActiveSafely(m_isCenter);
	}

	private void OnChapterItemClick(UIControllerBase p1)
	{
		if (EventOnBookItemClick != null)
		{
			EventOnBookItemClick(this);
		}
	}

	public override void SetSelectState(bool p1)
	{
		if (p1 != m_isCenter)
		{
			m_isCenter = p1;
			UpdateInfo();
			if (p1 && EventOnBookItemSelect != null)
			{
				EventOnBookItemSelect(this);
			}
		}
	}
}
