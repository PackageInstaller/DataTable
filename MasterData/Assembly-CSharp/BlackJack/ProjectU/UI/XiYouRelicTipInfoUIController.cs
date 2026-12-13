using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicTipInfoUIController : UIControllerBase
{
	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	public BattleCardCharInfoUI m_battleCardCharInfoUI;

	public BattleCardYokaiInfoUI m_battleCardYokaiInfoUI;

	public BattleCardSpellInfoUI m_battleCardSpellInfoUI;

	public SkillDescUIController m_skillDescUIController;

	public bool m_isCardDetailOpened;

	[AutoBind("./Detail/ScrollView/TopText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Detail/TopGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/TopGroup/NumberImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRoot;

	[AutoBind("./Detail/TopGroup/NumberImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Detail/HaveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ownRoot;

	[AutoBind("./Detail/HaveGroup/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ownText;

	[AutoBind("./Detail/TopGroup/FontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage1;

	[AutoBind("./Detail/TopGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage2;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_linkTipsDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		(gameObject.transform as RectTransform).pivot = new Vector2(0.5f, 0f);
		if (m_descText != null)
		{
			m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		InitUIInBattle();
	}

	public void UpdateInstance(XiyouRelicInfo _1, List<XiyouRelicInfo> _1)
	{
		UpdateConfig(_1.m_id, _1);
		int relicLeftTime = XiYouRogueUIUtil.GetRelicLeftTime(_1);
		m_timeText.text = relicLeftTime.ToString();
	}

	public void UpdateConfig(int _1, List<XiyouRelicInfo> _1)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		m_nameText.text = configDataItemInfo.ItemName;
		m_descText.SetContentText(configDataItemInfo.ItemDesc);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		XiYouRogueUIUtil.SetRelicRarityImage(configDataItemInfo.Rarity, m_rarityImage1, m_rarityImage2);
		m_scrollView.ScrollToTop();
		int relicTimeLimit = XiYouRogueUIUtil.GetRelicTimeLimit(_1);
		m_timeText.text = relicTimeLimit.ToString();
		m_timeRoot.SetActiveSafely(relicTimeLimit > 0);
		m_ownRoot.SetActiveSafely(_1: false);
		int num = 0;
		if (_1 != null)
		{
			foreach (XiyouRelicInfo item in _1)
			{
				if (item.m_id == _1)
				{
					num++;
				}
			}
		}
		if (relicTimeLimit == 0 && num > 1)
		{
			m_ownRoot.SetActiveSafely(_1: true);
			m_ownText.text = num.ToString();
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		bool flag = BattleStaticVar.mainBattle != null;
		if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			if (flag)
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(num, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else
			{
				CommonSkillDescUITask.StartUITask(num, skillTypeEnum);
			}
		}
		else if (_1.Equals("buff"))
		{
			int num2 = int.Parse(_1);
			if (flag)
			{
				m_buffDetailUIController.UpdateAndShow(num2);
			}
			else
			{
				CommonSkillDescUITask.StartUITaskForSingleBuff(num2);
			}
		}
		else if (_1.Equals("soushenCard"))
		{
			int num3 = int.Parse(_1);
			if (flag)
			{
				ShowCardDetailUI(num3);
			}
			else
			{
				SouShenCardDetailUITask.StartUITask(null, 0, num3, false, false, true);
			}
		}
	}

	private void InitUIInBattle()
	{
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_linkTipsDummy);
		m_skillDetailUIController.SetActiveSafely(_1: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_linkTipsDummy);
		m_buffDetailUIController.SetActiveSafely(_1: false);
		m_battleCardCharInfoUI = BattleCardCharInfoUI.Create(m_linkTipsDummy);
		m_battleCardCharInfoUI.SetActiveSafely(_1: false);
		m_battleCardCharInfoUI.EventOnCardDetailUIClose += delegate
		{
			m_battleCardCharInfoUI.ShowMainUI(_1: false).Start(delegate
			{
				m_isCardDetailOpened = false;
			});
		};
		m_battleCardYokaiInfoUI = BattleCardYokaiInfoUI.Create(m_linkTipsDummy);
		m_battleCardYokaiInfoUI.SetActiveSafely(_1: false);
		m_battleCardYokaiInfoUI.EventOnCardDetailUIClose += delegate
		{
			m_battleCardYokaiInfoUI.ShowMainUI(_1: false).Start(delegate
			{
				m_isCardDetailOpened = false;
			});
		};
		m_battleCardSpellInfoUI = BattleCardSpellInfoUI.Create(m_linkTipsDummy);
		m_battleCardSpellInfoUI.SetActiveSafely(_1: false);
		m_battleCardSpellInfoUI.EventOnCardDetailUIClose += delegate
		{
			m_battleCardSpellInfoUI.ShowMainUI(_1: false).Start(delegate
			{
				m_isCardDetailOpened = false;
			});
		};
		m_skillDescUIController = SkillDescUIController.Create(m_linkTipsDummy);
		m_skillDescUIController.SetActiveSafely(_1: false);
		m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardCharInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
		m_battleCardYokaiInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
	}

	private void ShowCardDetailUI(int _1)
	{
		BattleCardInstanceInfo battleCardInstanceInfo = new BattleCardInstanceInfo(0, _1, Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
		BattleCardDetailInfoUIBase battleCardDetailInfoUIBase = null;
		switch (battleCardInstanceInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			battleCardDetailInfoUIBase = m_battleCardCharInfoUI;
			break;
		case SouShenCardType.SouShenCardType_Monster:
			battleCardDetailInfoUIBase = m_battleCardYokaiInfoUI;
			break;
		case SouShenCardType.SouShenCardType_Spell:
			battleCardDetailInfoUIBase = m_battleCardSpellInfoUI;
			break;
		}
		if (!(battleCardDetailInfoUIBase == null))
		{
			battleCardDetailInfoUIBase.RefreshUI(battleCardInstanceInfo, _1: true);
			m_isCardDetailOpened = true;
			battleCardDetailInfoUIBase.ShowMainUI(_1: true).Start();
		}
	}

	private void OnSkillDescBtnClick(BattleCardInstanceInfo _1, bool _1)
	{
		m_skillDescUIController.ShowSouShenCardSkillDesc(_1, _1);
	}
}
