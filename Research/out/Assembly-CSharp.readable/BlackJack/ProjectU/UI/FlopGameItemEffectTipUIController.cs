using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameItemEffectTipUIController : UIControllerBase
{
	public enum TipType
	{
		Item,
		FaBao
	}

	private BagItem m_item;

	public ConfigDataTearlessGateFaBaoFacultyInfo m_faBaoConf;

	public List<ConfigDataTearlessGateBufInfo> m_bufConfLst = new List<ConfigDataTearlessGateBufInfo>();

	public GameObjectPoolIns m_poolIns = new GameObjectPoolIns();

	[AutoBind("./Item/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./Range/Image/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeText;

	[AutoBind("./Range/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeDescText;

	[AutoBind("./PaperImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buffGroup;

	[AutoBind("./BuffGroup/Buff", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buff;

	public TipType UITipType { get; set; }

	public ConfigDataTearlessGateItemInfo ConfGateItemInfo { get; private set; }

	public event Action<BagItem> EventOnBuffClick;

	public void ShowView(BagItem p1)
	{
		m_item = p1;
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(m_item.m_itemId);
		FlopGameUtils.GetItemBuff(p1.m_itemId, m_bufConfLst);
		UITipType = TipType.Item;
		m_faBaoConf = null;
		ShowInternal();
	}

	public void ShowView(ConfigDataTearlessGateFaBaoFacultyInfo p1)
	{
		m_panelState.SetToUIStateExtra("Show");
		UITipType = TipType.FaBao;
		m_faBaoConf = p1;
		int num = GameStaticVar.gamePlayer._0024mde(p1.ID);
		m_item = new BagItem(ItemType.ItemType_TearlessGateSecret, num);
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(m_item.m_itemId);
		FlopGameUtils.GetItemBuff(num, m_bufConfLst);
		ShowInternal();
	}

	public void HideView()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_poolIns.Setup(m_buff.gameObject, m_buffGroup.gameObject);
		m_buff.SetActiveSafely(p2: false);
		m_buffGroup.onClick.AddListener(OnBufClick);
	}

	private void ShowInternal()
	{
		m_itemNameText.text = ConfigDataUtils._0024Shb(m_item.ItemConfig.ItemNameStrKey);
		m_skillImage.sprite = AssetUtility.GetSprite(m_item.ItemConfig.ItemIcon);
		m_descText.text = FlopGameUtils.GetArtifactDesc(m_item.m_itemId);
		if (UITipType == TipType.FaBao)
		{
			m_descText.text = FlopGameUtils.GetFaBaoDesc(m_faBaoConf.ID);
		}
		m_rangeText.text = ConfGateItemInfo.Field;
		m_rangeDescText.text = ConfGateItemInfo.FieldTip;
		m_panelState.SetToUIStateExtra("Show");
		m_poolIns.Deactive();
		foreach (ConfigDataTearlessGateBufInfo item in m_bufConfLst)
		{
			bool p = false;
			GameObject p2 = m_poolIns.Allocate(out p);
			UpdateBufIcon(p2, item);
		}
	}

	private void UpdateBufIcon(GameObject p1, ConfigDataTearlessGateBufInfo p2)
	{
		Image image = UIUtility.FindChildComponent<Image>(p1, "ImageIcon");
		Image image2 = UIUtility.FindChildComponent<Image>(p1, "ImageBG");
		if (image == null || image2 == null)
		{
			Debug.LogError("in UpdateBufItem, desText error !!!");
			return;
		}
		image.sprite = AssetUtility.GetSprite(p2.Icon);
		if (!string.IsNullOrEmpty(p2.IconBg))
		{
			image2.sprite = AssetUtility.GetSprite(p2.IconBg);
		}
	}

	private void UpdateBufIcon(GameObject p1, ConfigDataActorBufInfo p2)
	{
		Image image = UIUtility.FindChildComponent<Image>(p1, "ImageIcon");
		Image image2 = UIUtility.FindChildComponent<Image>(p1, "ImageBG");
		if (image == null || image2 == null)
		{
			Debug.LogError("in UpdateBufItem, desText error !!!");
		}
		else
		{
			image.sprite = AssetUtility.GetSprite(p2.Icon);
		}
	}

	private void OnBufClick()
	{
		if (EventOnBuffClick != null)
		{
			EventOnBuffClick(m_item);
		}
	}
}
