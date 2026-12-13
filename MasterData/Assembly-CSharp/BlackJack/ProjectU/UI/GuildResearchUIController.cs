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

	public UIPlayingEffectInfo[] UIControllerEffectInfos(bool _1)
	{
		return new UIPlayingEffectInfo[1]
		{
			new UIPlayingEffectInfo(m_showCommonUIController, _1 ? "Show" : "Close")
		};
	}

	public UIProcess UIControllerShowOrHide(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, UIControllerEffectInfos(_1));
	}

	public GuildResearchSkillTreeItemUIController GetItemCtrlByNodeLocation(int _1)
	{
		if (m_researchItemCtrlDic.ContainsKey(_1))
		{
			return m_researchItemCtrlDic.get_Item(_1);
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
		m_afterDonationItemController = UIUtility.AttachCommonItemIconCtrl(m_afterDonationItemGameObject, true, true);
		m_todaySupplyItemController = UIUtility.AttachCommonItemIconCtrl(m_todaySupplyItemGameObject, true, true);
		m_textPoolIns.Setup(m_explaniationGameObject, m_explaniationListRootGameObject);
		m_explaniationGameObject.SetActive(value: false);
		m_explainContentRectOriginAnchoredPos = m_introductionScorllRect.content.anchoredPosition;
		m_currencyUIController = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_moneyGameObject);
		m_currencyUIController.InitCurrencyInfo(ShowCurrencyType.Gold, ShowCurrencyType.Crystal);
	}

	public void UpdateCurrencyTag(ShowCurrencyType _1, ShowCurrencyType _1, GuildResearchUITask _1)
	{
		m_currencyUIController.m_belongTask = _1;
	}

	public void UpdateResearchNodes(List<GuildResearchNodeInfo> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			int nodeLocation = _1.get_Item(i).m_configDataInfo.NodeLocation;
			if (m_researchItemCtrlDic.ContainsKey(nodeLocation))
			{
				m_researchItemCtrlDic.get_Item(nodeLocation).UpdateItem(_1.get_Item(i));
				m_researchItemCtrlDic.get_Item(nodeLocation).SetButtonClickListener("m_ItemButtonEx", OnItemClick);
			}
			else
			{
				Debug.LogError("GuildResearchUIController UpdateResearchNodes : Cant find the talent Location in prefab");
			}
		}
	}

	public void UpdateGiftPanel(GuildResearchNodeInfo _1, GuildTitle _1)
	{
		UpdateRecommendLabelCheckBox(_1, _1);
		playerContext.GamePlayer._0024mxd();
		if (_1 != null)
		{
			int currentLevel = _1.CurrentLevel;
			int maxLevel = _1.MaxLevel;
			int currentExp = _1.CurrentExp;
			int currentLevelMaxExp = _1.CurrentLevelMaxExp;
			m_giftNameText.text = _1.m_configDataInfo.Name;
			m_giftIconImage.sprite = AssetUtility.GetSprite(_1.m_configDataInfo.IconPath);
			UpdateExplain(_1);
			m_explaniationLevelNumText.text = currentLevel + "/" + maxLevel;
			m_progessBar.fillAmount = (float)currentExp / (float)currentLevelMaxExp;
			m_progressText.text = currentExp + "/" + currentLevelMaxExp;
		}
		switch (_1.m_statusType)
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

	public void UpdateNodeRightInfoGroup(CurrencyType _1, int _1, int _1, long _1, int _1, int _1, ConfigDataItemInfo _1, int _1, int _1, int _1, int _1, int _1)
	{
		m_currencyUIController.UpdatePlayerResource();
		m_afterDonationItemNumText.SetActiveSafely(_1: true);
		m_afterDonationItemNumText.text = _1.ToString();
		m_todaySupplyItemController.SetItemInfo(_1.ItemType, _1.ID, _1.ToString());
		m_topWeekLeftNumText.text = $"<size=40><color=#B84B10FF>{_1 - _1}</color></size>/{_1}";
		m_topExchangeNumText.text = _1.ToString();
		if (_1 < _1)
		{
			m_pinkButtonUIStateController.SetToUIStateExtra("Grey");
		}
		else
		{
			m_pinkButtonUIStateController.SetToUIStateExtra("Normal");
		}
		UIUtility.SetCurrencyImg(m_topExchangeImage, _1);
		m_bottomWeekLeftNumText.text = $"<size=40><color=#B84B10FF>{_1 - _1}</color></size>/{_1}";
		m_bottomExchangeNumText.text = ((_1 > _1) ? $"{_1}/<Color=#D56263FF><size=12>{_1}</size></color>" : $"{_1}/<size=12>{_1}</size>");
		m_bottomExchangeImage.sprite = AssetUtility.GetSprite(_1.ItemIcon);
		if (_1 < _1)
		{
			m_blueButtonUIStateController.SetToUIStateExtra("Grey");
		}
		else
		{
			m_blueButtonUIStateController.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateUnlockedPanel(ConfigDataGuildTalentTree _1)
	{
		m_labelGroup.SetActive(value: false);
		string text = "";
		string text2 = "";
		foreach (Prerequest prerequest in _1.Prerequests)
		{
			text = text + " " + ConfigDataLoader.Instance.GetConfigDataGuildTalentTree(prerequest.TalentID).Name;
			text2 = text2 + " " + prerequest.Level;
		}
		m_lockPrevNodeIdText.text = text;
		m_lockReqLevelText.text = text2;
	}

	public void UpdateRecommendLabelCheckBox(GuildResearchNodeInfo _1, GuildTitle _1)
	{
		if ((_1.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open || _1.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.CanOpen) && (_1 == GuildTitle.Chairman || _1 == GuildTitle.ViceChairman))
		{
			m_labelGroup.SetActive(value: true);
			m_checkBoxGroupCommonUIStateController.SetToUIStateExtra(_1.m_isRecommend ? "Check" : "Empty");
		}
		else
		{
			m_labelGroup.SetActive(value: false);
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		GuildResearchSkillTreeItemUIController guildResearchSkillTreeItemUIController = _1 as GuildResearchSkillTreeItemUIController;
		if (m_selectedItemCtrl == guildResearchSkillTreeItemUIController)
		{
			return;
		}
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetToSelect(_1: false);
		}
		if (guildResearchSkillTreeItemUIController == null)
		{
			Debug.LogError("GuildResearchUIController click item is wrong ref");
			return;
		}
		m_selectedItemCtrl = guildResearchSkillTreeItemUIController;
		m_selectedItemCtrl.SetToSelect(_1: true);
		if (EventSkillNodeClick != null)
		{
			EventSkillNodeClick(m_selectedItemCtrl);
		}
	}

	private void UpdateExplain(GuildResearchNodeInfo _1)
	{
		m_textPoolIns.Deactive();
		int num = 0;
		float num2 = 0f;
		List<GameObject> list = new List<GameObject>();
		string[] array = _1.m_configDataInfo.Info.Split('/');
		foreach (string text in array)
		{
			bool _2 = true;
			GameObject gameObject = m_textPoolIns.Allocate(out _2);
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
			if (num < _1.CurrentLevel && num < _1.MaxLevel - 1)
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
