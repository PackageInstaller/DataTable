using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeGiftInternalItemUIController : UIControllerBase
{
	public HomeTravelCharacterInfo HomeCharInfo;

	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./ImageGreen", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_imageGreen;

	[AutoBind("./ImageYellow", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_imageYellow;

	[AutoBind("./ImageRed", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_imageRed;

	public BagItem BagItem { get; private set; }

	public event Action<HomeGiftInternalItemUIController> OnEventItemClick;

	public void ShowView(StaticActor _1, HomeTravelCharacterInfo _1, BagItem _1)
	{
		HomeCharInfo = _1;
		BagItem = _1;
		m_itemCtrl.SetItemInfo(_1);
		ShowLikeImage();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null, true, true);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnClick);
	}

	private void ShowLikeImage()
	{
		m_imageGreen.SetActiveSafely(_1: false);
		m_imageYellow.SetActiveSafely(_1: false);
		m_imageRed.SetActiveSafely(_1: false);
		bool flag = HomeCharInfo.ReceivedGiftStatisticalInfo.ContainsKey(BagItem.m_itemId);
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(HomeCharInfo.CharacterId);
		if (!flag)
		{
			return;
		}
		if (configDataHomeCharacterGiveGiftInfo != null)
		{
			if (configDataHomeCharacterGiveGiftInfo.LoveList.Contains(BagItem.m_itemId))
			{
				m_imageGreen.SetActiveSafely(_1: true);
			}
			else if (configDataHomeCharacterGiveGiftInfo.DisagreeableList.Contains(BagItem.m_itemId))
			{
				m_imageRed.SetActiveSafely(_1: true);
			}
			else
			{
				m_imageYellow.SetActiveSafely(_1: true);
			}
		}
		else
		{
			m_imageYellow.SetActiveSafely(_1: true);
		}
	}

	private void OnClick(UIControllerBase _1)
	{
		if (OnEventItemClick != null)
		{
			OnEventItemClick(this);
		}
	}
}
