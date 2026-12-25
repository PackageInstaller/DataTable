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

	public void UpdateInstance(XiyouRelicInfo p1, List<XiyouRelicInfo> p2)
	{
		UpdateConfig(p1.m_id, p2);
		int relicLeftTime = XiYouRogueUIUtil.GetRelicLeftTime(p1);
		m_timeText.text = relicLeftTime.ToString();
	}

	public void UpdateConfig(int p1, List<XiyouRelicInfo> p2)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		m_nameText.text = configDataItemInfo.ItemName;
		m_descText.SetContentText(configDataItemInfo.ItemDesc);
		m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		XiYouRogueUIUtil.SetRelicRarityImage(configDataItemInfo.Rarity, m_rarityImage1, m_rarityImage2);
		m_scrollView.ScrollToTop();
		int relicTimeLimit = XiYouRogueUIUtil.GetRelicTimeLimit(p1);
		m_timeText.text = relicTimeLimit.ToString();
		m_timeRoot.SetActiveSafely(relicTimeLimit > 0);
		m_ownRoot.SetActiveSafely(p2: false);
		int num = 0;
		if (p2 != null)
		{
			foreach (XiyouRelicInfo item in p2)
			{
				if (item.m_id == p1)
				{
					num++;
				}
			}
		}
		if (relicTimeLimit == 0 && num > 1)
		{
			m_ownRoot.SetActiveSafely(p2: true);
			m_ownText.text = num.ToString();
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		bool flag = BattleStaticVar.mainBattle != null;
		if (p1.Equals("skill"))
		{
			int p3 = int.Parse(p2);
			SkillTypeEnum p4 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			if (flag)
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(p3, SkillTypeEnum.PositiveSkill, p3: false);
			}
			else
			{
				CommonSkillDescUITask.StartUITask(p3, p4);
			}
		}
		else if (p1.Equals("buff"))
		{
			int p5 = int.Parse(p2);
			if (flag)
			{
				m_buffDetailUIController.UpdateAndShow(p5);
			}
			else
			{
				CommonSkillDescUITask.StartUITaskForSingleBuff(p5);
			}
		}
		else if (p1.Equals("soushenCard"))
		{
			int num = int.Parse(p2);
			if (flag)
			{
				ShowCardDetailUI(num);
			}
			else
			{
				SouShenCardDetailUITask.StartUITask(null, 0, num, p4: false, p5: false, p6: true);
			}
		}
	}

	private void InitUIInBattle()
	{
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_linkTipsDummy);
		m_skillDetailUIController.SetActiveSafely(p2: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_linkTipsDummy);
		m_buffDetailUIController.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI = BattleCardCharInfoUI.Create(m_linkTipsDummy);
		m_battleCardCharInfoUI.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			m_battleCardCharInfoUI.ShowMainUI(p1: false).Start((UIProcess uIProcess, bool flag) =>
			{
				m_isCardDetailOpened = false;
			});
		};
		m_battleCardYokaiInfoUI = BattleCardYokaiInfoUI.Create(m_linkTipsDummy);
		m_battleCardYokaiInfoUI.SetActiveSafely(p2: false);
		m_battleCardYokaiInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			m_battleCardYokaiInfoUI.ShowMainUI(p1: false).Start((UIProcess uIProcess, bool flag) =>
			{
				m_isCardDetailOpened = false;
			});
		};
		m_battleCardSpellInfoUI = BattleCardSpellInfoUI.Create(m_linkTipsDummy);
		m_battleCardSpellInfoUI.SetActiveSafely(p2: false);
		m_battleCardSpellInfoUI.EventOnCardDetailUIClose += (BattleCardDetailInfoUIBase p1) =>
		{
			m_battleCardSpellInfoUI.ShowMainUI(p1: false).Start((UIProcess uIProcess, bool flag) =>
			{
				m_isCardDetailOpened = false;
			});
		};
		m_skillDescUIController = SkillDescUIController.Create(m_linkTipsDummy);
		m_skillDescUIController.SetActiveSafely(p2: false);
		m_battleCardCharInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardYokaiInfoUI.m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDescUIController.m_quit.gameObject);
		m_battleCardCharInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
		m_battleCardYokaiInfoUI.EventOnShowSkillDes += OnSkillDescBtnClick;
	}

	private void ShowCardDetailUI(int p1)
	{
		BattleCardInstanceInfo battleCardInstanceInfo = new BattleCardInstanceInfo(0, p1, Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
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
			battleCardDetailInfoUIBase.RefreshUI(battleCardInstanceInfo, p2: true);
			m_isCardDetailOpened = true;
			battleCardDetailInfoUIBase.ShowMainUI(p1: true).Start();
		}
	}

	private void OnSkillDescBtnClick(BattleCardInstanceInfo p1, bool p2)
	{
		m_skillDescUIController.ShowSouShenCardSkillDesc(p1, p2);
	}
}
