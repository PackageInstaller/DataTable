using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyGroupUICtrl : UIControllerBase
{
	public bool mbCareerMatch;

	public Action<int> EventRecommendBtClick;

	public Action<int> EventSuitBtClick;

	private List<Image> mListCareerImg = new List<Image>();

	private UIItemList<PropertyUICtrl> propCtrlPool = new UIItemList<PropertyUICtrl>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController muiStateCtrl;

	[AutoBind("./TitleGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image mQualityImg;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text mTxtName;

	[AutoBind("./EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController mEquipState;

	[AutoBind("./EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipGroup;

	[AutoBind("./EquipGroup/LimitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_limitGroup;

	[AutoBind("./EquipGroup/LimitGroup/IconGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public Transform mEquipCareerIconRoot;

	[AutoBind("./EquipGroup/RecommendButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recommendButton;

	[AutoBind("./PropertyGroup/BGImage/ViewPort/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText mTxtDes;

	[AutoBind("./PropertyGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image mImgIcon;

	[AutoBind("./UnloadButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mbtnUnload;

	[AutoBind("./SetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mSuitButton;

	private int m_scrollInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recommendButton.AddClickListener(OnRecommendBtClick);
		mSuitButton.AddClickListener(OnSuitButtonClick);
		mTxtDes.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void Initialize()
	{
	}

	public void Show(CharacterEquipInfo _1, IStaticActor _1)
	{
		mSuitButton.SetActiveSafely(_1: false);
		propCtrlPool.ClearItem();
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<InstanceBagItem>(_1.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		if (mbtnUnload != null)
		{
			mbtnUnload.gameObject.SetActiveSafely(configDataEnchantmentScrollInfo != null);
		}
		if (configDataEnchantmentScrollInfo == null)
		{
			muiStateCtrl.SetToUIStateExtra("None");
			return;
		}
		muiStateCtrl.SetToUIStateExtra("Normal");
		ShowBaseInfo(configDataEnchantmentScrollInfo, _1);
	}

	public void ShowNext(CharacterEquipInfo _1, BagItem _1, IStaticActor _1)
	{
		mSuitButton.SetActiveSafely(_1: false);
		if (mbtnUnload != null)
		{
			mbtnUnload.gameObject.SetActiveSafely(_1: false);
		}
		if (_1 == null)
		{
			muiStateCtrl.SetToUIStateExtra("None");
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			muiStateCtrl.SetToUIStateExtra("None");
			return;
		}
		propCtrlPool.ClearItem();
		if (_1 == null)
		{
			muiStateCtrl.SetToUIStateExtra("None");
			return;
		}
		muiStateCtrl.SetToUIStateExtra("Normal");
		ShowBaseInfo(configDataEnchantmentScrollInfo, _1);
	}

	public void ShowBaseInfo(ConfigDataEnchantmentScrollInfo _1, IStaticActor _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ID);
		UIUtility.SetRareImg(mQualityImg, configDataItemInfo.Rarity);
		mTxtName.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		if (mTxtDes != null)
		{
			string text = ConfigDataUtils._0024kGb(_1.DescStrKey);
			if ((object)mTxtDes != null)
			{
				mTxtDes.SetContentText(text);
			}
			else
			{
				mTxtDes.text = UnderscoreLinkText.ReplaceLink(text);
			}
		}
		mImgIcon.SetSpriteSafely(AssetUtility.GetSprite(_1.Icon));
		mbCareerMatch = true;
		if (_1.Careers.Count > mEquipCareerIconRoot.childCount)
		{
			mEquipState.SetToUIStateExtra("Nothing");
			m_equipGroup.SetActiveSafely(_1: true);
			m_limitGroup.SetActiveSafely(_1: false);
			m_recommendButton.SetActiveSafely(_1: true);
		}
		else
		{
			m_limitGroup.SetActiveSafely(_1: true);
			for (int i = 0; i < mEquipCareerIconRoot.childCount; i++)
			{
				Transform child = mEquipCareerIconRoot.GetChild(i);
				if (i >= _1.Careers.Count)
				{
					child.SetActiveSafely(_1: false);
					continue;
				}
				child.SetActiveSafely(_1: true);
				Transform child2 = child.GetChild(0);
				if (!(child2 != null))
				{
					continue;
				}
				Image component = child2.GetComponent<Image>();
				if (component != null)
				{
					ConfigDataCareerShowInfo careerShowInfo = ConfigDataLoader.Instance.GetCareerShowInfo(_1.Careers.get_Item(i));
					if (careerShowInfo != null && !string.IsNullOrEmpty(careerShowInfo.CareerImg))
					{
						component.SetSpriteSafely(AssetUtility.GetSprite(careerShowInfo.CareerImg));
					}
				}
			}
			if (_1.Careers.Contains(_1._0024ibC()))
			{
				mEquipState.SetToUIStateExtra("Yellow");
			}
			else
			{
				mbCareerMatch = false;
				mEquipState.SetToUIStateExtra("Red");
			}
		}
		m_recommendButton.SetActiveSafely(_1: true);
		m_scrollInfo = _1.ID;
		ConfigDataJewelrySuitInfo configDataJewelrySuitInfo = ConfigDataLoader.Instance.JewelrySuitInfoGet(_1.ID);
		mSuitButton.SetActiveSafely(configDataJewelrySuitInfo != null);
	}

	private void OnRecommendBtClick()
	{
		if (EventRecommendBtClick != null)
		{
			EventRecommendBtClick(m_scrollInfo);
		}
	}

	private void OnSuitButtonClick()
	{
		if (EventSuitBtClick != null)
		{
			EventSuitBtClick(m_scrollInfo);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, mTxtDes.gameObject);
	}
}
