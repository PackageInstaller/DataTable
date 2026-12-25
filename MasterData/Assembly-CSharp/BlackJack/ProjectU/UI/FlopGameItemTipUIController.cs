using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameItemTipUIController : UIControllerBase
{
	private BagItem m_item;

	private GameObjectPoolIns m_bufPoolIns = new GameObjectPoolIns();

	public List<ConfigDataTearlessGateBufInfo> m_bufConfLst = new List<ConfigDataTearlessGateBufInfo>();

	[AutoBind("./Item/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconFrame;

	[AutoBind("./Range/Image/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeText;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyGroup;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./PaperImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public ConfigDataTearlessGateItemInfo ConfGateItemInfo { get; private set; }

	public event Action<BagItem> EventOnBuffClick;

	public void ShowView(BagItem p1)
	{
		m_item = p1;
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(m_item.m_itemId);
		FlopGameUtils.GetItemBuff(p1.m_itemId, m_bufConfLst);
		gameObject.SetActiveSafely(p2: true);
		ShowInternal();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		m_itemNameText.text = ConfigDataUtils._0024Shb(m_item.ItemConfig.ItemNameStrKey);
		m_iconImage.sprite = AssetUtility.GetSprite(m_item.ItemConfig.ItemIcon);
		m_descText.text = FlopGameUtils.GetArtifactDesc(m_item.m_itemId);
		m_rangeText.text = ConfGateItemInfo.Field;
		CharacterUIUtility.ShowSign(ConfGateItemInfo.Sign, m_propertyGroup);
	}

	private void OnBufClick()
	{
		if (EventOnBuffClick != null)
		{
			EventOnBuffClick(m_item);
		}
	}
}
