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

	public void ShowView(StaticActor p1, HomeTravelCharacterInfo p2, BagItem p3)
	{
		HomeCharInfo = p2;
		BagItem = p3;
		m_itemCtrl.SetItemInfo(p3);
		ShowLikeImage();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null, p3: true, p4: true);
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnClick);
	}

	private void ShowLikeImage()
	{
		m_imageGreen.SetActiveSafely(p2: false);
		m_imageYellow.SetActiveSafely(p2: false);
		m_imageRed.SetActiveSafely(p2: false);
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
				m_imageGreen.SetActiveSafely(p2: true);
			}
			else if (configDataHomeCharacterGiveGiftInfo.DisagreeableList.Contains(BagItem.m_itemId))
			{
				m_imageRed.SetActiveSafely(p2: true);
			}
			else
			{
				m_imageYellow.SetActiveSafely(p2: true);
			}
		}
		else
		{
			m_imageYellow.SetActiveSafely(p2: true);
		}
	}

	private void OnClick(UIControllerBase p1)
	{
		if (OnEventItemClick != null)
		{
			OnEventItemClick(this);
		}
	}
}
