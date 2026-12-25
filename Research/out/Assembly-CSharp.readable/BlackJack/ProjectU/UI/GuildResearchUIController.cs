using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchUIController : UIControllerBase
{
	public Action<GuildResearchSkillTreeItemUIController> EventSkillNodeClick;

	private Dictionary<int, GuildResearchSkillTreeItemUIController> m_researchItemCtrlDic = new Dictionary<int, GuildResearchSkillTreeItemUIController>();

	private GuildResearchSkillTreeItemUIController m_selectedItemCtrl;

	private CommonItemIconUIController m_afterDonationItemController;

	private CommonItemIconUIController m_todaySupplyItemController;

	private GameObjectPoolIns m_textPoolIns = new GameObjectPoolIns();

	private Vector2 m_explainContentRectOriginAnchoredPos = Vector2.zero;

	private PlayerCurrencyUIController m_currencyUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showCommonUIController;

	[AutoBind("./Root/GiftPanel/LabelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_labelGroup;

	[AutoBind("./Root/GiftPanel/LabelGroup/CheckBoxGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_checkBoxGroupCommonUIStateController;

	[AutoBind("./Root/GiftPanel/LabelGroup/CheckBoxGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_checkBoxButtonEx;

	[AutoBind("./Root/GiftPanel/GiftNameGroup/GiftNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_giftNameText;

	[AutoBind("./Root/GiftPanel/GiftNameGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_giftIconImage;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/IntroductionScorllViewList", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_introductionScorllRect;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/IntroductionScorllViewList/ViewPort/Contect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_explaniationListRootGameObject;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/IntroductionScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_explaniationGameObject;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/LevelGroup/LevelNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_explaniationLevelNumText;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progessBar;

	[AutoBind("./Root/GiftPanel/ExplaniationGroup/ProgressGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progressText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_explaniationCurrentUIStateController;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LeftInfoGroup/TopdaySupplyGroup/ItemGroup/BGGroup/ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_todaySupplyItemGameObject;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LeftInfoGroup/TopdaySupplyGroup/ItemGroup/BGGroup/ItemDummyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_todaySupplyItemNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LeftInfoGroup/AfterDonationGroup/ItemGroup/BGGroup/ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_afterDonationItemGameObject;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LeftInfoGroup/AfterDonationGroup/ItemGroup/BGGroup/ItemDummyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterDonationItemNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/TopGroup/WeekLeftNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topWeekLeftNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/TopGroup/PinkButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pinkButtonEx;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/TopGroup/PinkButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pinkButtonUIStateController;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/TopGroup/PinkButton/ExchangeNumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topExchangeNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/TopGroup/PinkButton/ExchangeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topExchangeImage;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/BottomGroup/WeekLeftNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomWeekLeftNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/BottomGroup/BlueButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blueButtonEx;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/BottomGroup/BlueButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_blueButtonUIStateController;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/BottomGroup/BlueButton/ExchangeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bottomExchangeImage;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/RightInfoGroup/BottomGroup/BlueButton/ExchangeNumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bottomExchangeNumText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LockedGroup/TextGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockPrevNodeIdText;

	[AutoBind("./Root/GiftPanel/RightInfoGroup/ItemInfoGroup/LockedGroup/TextGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockReqLevelText;

	[AutoBind("./Root/BackButton/", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButtonEx;

	[AutoBind("./Root/SkillTreeScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_skillTreeScrollViewScrollRect;

	[AutoBind("./Root/SkillTreeScrollView/Viewport/Content/ItemGorup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGorup1;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nodeGroup1RectTransform;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_moneyGameObject;

	private ProjectUPlayerContext playerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public UIPlayingEffectInfo[] UIControllerEffectInfos(bool p1)
	{
		return new UIPlayingEffectInfo[1]
		{
			new UIPlayingEffectInfo(m_showCommonUIController, p1 ? "Show" : "Close")
		};
	}

	public UIProcess UIControllerShowOrHide(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, UIControllerEffectInfos(p1));
	}

	public GuildResearchSkillTreeItemUIController GetItemCtrlByNodeLocation(int p1)
	{
		if (m_researchItemCtrlDic.ContainsKey(p1))
		{
			return m_researchItemCtrlDic.get_Item(p1);
		}
		Debug.LogError("GuildResearchUIController GetItemCtrlByNodeLocation : cant find nodeLocation in prefab");
		return null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_backButtonEx", OnItemClick);
		for (int i = 0; i < 1; i++)
		{
		}
		BindItem();
		m_afterDonationItemController = UIUtility.AttachCommonItemIconCtrl(m_afterDonationItemGameObject, p2: true, p3: true);
		m_todaySupplyItemController = UIUtility.AttachCommonItemIconCtrl(m_todaySupplyItemGameObject, p2: true, p3: true);
		m_textPoolIns.Setup(m_explaniationGameObject, m_explaniationListRootGameObject);
		m_explaniationGameObject.SetActive(value: false);
		m_explainContentRectOriginAnchoredPos = m_introductionScorllRect.content.anchoredPosition;
		m_currencyUIController = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_moneyGameObject);
		m_currencyUIController.InitCurrencyInfo(ShowCurrencyType.Gold, ShowCurrencyType.Crystal);
	}

	public void UpdateCurrencyTag(ShowCurrencyType p1, ShowCurrencyType p2, GuildResearchUITask p3)
	{
		m_currencyUIController.m_belongTask = p3;
	}

	public void UpdateResearchNodes(List<GuildResearchNodeInfo> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			int nodeLocation = p1.get_Item(i).m_configDataInfo.NodeLocation;
			if (m_researchItemCtrlDic.ContainsKey(nodeLocation))
			{
				m_researchItemCtrlDic.get_Item(nodeLocation).UpdateItem(p1.get_Item(i));
				m_researchItemCtrlDic.get_Item(nodeLocation).SetButtonClickListener("m_ItemButtonEx", OnItemClick);
			}
			else
			{
				Debug.LogError("GuildResearchUIController UpdateResearchNodes : Cant find the talent Location in prefab");
			}
		}
	}

	public void UpdateGiftPanel(GuildResearchNodeInfo p1, GuildTitle p2)
	{
		UpdateRecommendLabelCheckBox(p1, p2);
		playerContext.GamePlayer._0024oyd();
		if (p1 != null)
		{
			int currentLevel = p1.CurrentLevel;
			int maxLevel = p1.MaxLevel;
			int currentExp = p1.CurrentExp;
			int currentLevelMaxExp = p1.CurrentLevelMaxExp;
			m_giftNameText.text = p1.m_configDataInfo.Name;
			m_giftIconImage.sprite = AssetUtility.GetSprite(p1.m_configDataInfo.IconPath);
			UpdateExplain(p1);
			m_explaniationLevelNumText.text = currentLevel + "/" + maxLevel;
			m_progessBar.fillAmount = (float)currentExp / (float)currentLevelMaxExp;
			m_progressText.text = currentExp + "/" + currentLevelMaxExp;
		}
		switch (p1.m_statusType)
		{
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.NotOpen:
			m_explaniationCurrentUIStateController.SetToUIStateExtra("Locked");
			break;
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.FullLevel:
			m_explaniationCurrentUIStateController.SetToUIStateExtra("FullLevel");
			break;
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open:
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.CanOpen:
			m_explaniationCurrentUIStateController.SetToUIStateExtra("Normal");
			break;
		}
	}

	public void UpdateNodeRightInfoGroup(CurrencyType p1, int p2, int p3, long p4, int p5, int p6, ConfigDataItemInfo p7, int p8, int p9, int p10, int p11, int p12)
	{
		m_currencyUIController.UpdatePlayerResource();
		m_afterDonationItemNumText.SetActiveSafely(p2: true);
		m_afterDonationItemNumText.text = p12.ToString();
		m_todaySupplyItemController.SetItemInfo(p7.ItemType, p7.ID, p10.ToString());
		m_topWeekLeftNumText.text = $"<size=40><color=#B84B10FF>{p3 - p2}</color></size>/{p3}";
		m_topExchangeNumText.text = p5.ToString();
		if (p4 < p5)
		{
			m_pinkButtonUIStateController.SetToUIStateExtra("Grey");
		}
		else
		{
			m_pinkButtonUIStateController.SetToUIStateExtra("Normal");
		}
		UIUtility.SetCurrencyImg(m_topExchangeImage, p1);
		m_bottomWeekLeftNumText.text = $"<size=40><color=#B84B10FF>{p9 - p8}</color></size>/{p9}";
		m_bottomExchangeNumText.text = ((p10 > p11) ? $"{p10}/<Color=#D56263FF><size=12>{p11}</size></color>" : $"{p10}/<size=12>{p11}</size>");
		m_bottomExchangeImage.sprite = AssetUtility.GetSprite(p7.ItemIcon);
		if (p11 < p10)
		{
			m_blueButtonUIStateController.SetToUIStateExtra("Grey");
		}
		else
		{
			m_blueButtonUIStateController.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateUnlockedPanel(ConfigDataGuildTalentTree p1)
	{
		m_labelGroup.SetActive(value: false);
		string text = "";
		string text2 = "";
		foreach (Prerequest prerequest in p1.Prerequests)
		{
			text = text + " " + ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(prerequest.TalentID).Name;
			text2 = text2 + " " + prerequest.Level;
		}
		m_lockPrevNodeIdText.text = text;
		m_lockReqLevelText.text = text2;
	}

	public void UpdateRecommendLabelCheckBox(GuildResearchNodeInfo p1, GuildTitle p2)
	{
		if ((p1.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open || p1.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.CanOpen) && (p2 == GuildTitle.Chairman || p2 == GuildTitle.ViceChairman))
		{
			m_labelGroup.SetActive(value: true);
			m_checkBoxGroupCommonUIStateController.SetToUIStateExtra(p1.m_isRecommend ? "Check" : "Empty");
		}
		else
		{
			m_labelGroup.SetActive(value: false);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		GuildResearchSkillTreeItemUIController guildResearchSkillTreeItemUIController = p1 as GuildResearchSkillTreeItemUIController;
		if (m_selectedItemCtrl == guildResearchSkillTreeItemUIController)
		{
			return;
		}
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetToSelect(p1: false);
		}
		if (guildResearchSkillTreeItemUIController == null)
		{
			Debug.LogError("GuildResearchUIController click item is wrong ref");
			return;
		}
		m_selectedItemCtrl = guildResearchSkillTreeItemUIController;
		m_selectedItemCtrl.SetToSelect(p1: true);
		if (EventSkillNodeClick != null)
		{
			EventSkillNodeClick(m_selectedItemCtrl);
		}
	}

	private void UpdateExplain(GuildResearchNodeInfo p1)
	{
		m_textPoolIns.Deactive();
		int num = 0;
		float num2 = 0f;
		List<GameObject> list = new List<GameObject>();
		string[] array = p1.m_configDataInfo.Info.Split('/');
		foreach (string text in array)
		{
			bool p2 = true;
			GameObject gameObject = m_textPoolIns.Allocate(out p2);
			Text component = gameObject.GetComponent<Text>();
			if ((bool)component)
			{
				component.text = text;
			}
			list.Add(gameObject);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_introductionScorllRect.content);
		foreach (GameObject item in list)
		{
			if (num < p1.CurrentLevel && num < p1.MaxLevel - 1)
			{
				num2 += item.GetComponent<RectTransform>().rect.height;
			}
			num++;
		}
		m_introductionScorllRect.movementType = ScrollRect.MovementType.Unrestricted;
		m_introductionScorllRect.content.anchoredPosition = new Vector2(m_explainContentRectOriginAnchoredPos.x, m_explainContentRectOriginAnchoredPos.y + num2);
	}

	private void BindItem()
	{
		foreach (GameObject child in m_itemGorup1.GetChildren())
		{
			if (child.name.Contains("Group"))
			{
				string text = child.name.Substring(5);
				int num = 0;
				string[] array = text.Split('.');
				if (array.Length > 1)
				{
					num = 100 * int.Parse(array[0]) + int.Parse(array[1]);
					m_researchItemCtrlDic.set_Item(num, GameObjectUtility.AddControllerToGameObject<GuildResearchSkillTreeItemUIController>(child));
				}
			}
		}
	}
}
