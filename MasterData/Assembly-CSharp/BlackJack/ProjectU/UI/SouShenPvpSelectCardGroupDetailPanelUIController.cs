using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpSelectCardGroupDetailPanelUIController : UIControllerBase
{
	private SouShenPVPCardGroupSelectType m_groupType;

	private int m_param;

	private string m_groupName;

	private int m_monsterRefinerId;

	private int m_cardCount;

	private int m_charCardCount;

	private Dictionary<int, int> m_cardDic = new Dictionary<int, int>();

	private Dictionary<int, int> m_cardCostDic = new Dictionary<int, int>();

	private GameObjectPoolIns m_leftEmptyPool = new GameObjectPoolIns();

	private GameObjectPool<SouShenPvPCardGroupEditLeftItemUIController> m_cardPool = new GameObjectPool<SouShenPvPCardGroupEditLeftItemUIController>();

	private SouShenCardGroupCostPreviewController m_previewPanelCtrl;

	public Action<int> EventOnCardItemClick;

	public Action<int> EventOnDetailButtonClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./UnderGroup/CardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_selectCardScroll;

	[AutoBind("./UponGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./UponGroup/RightGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./UponGroup/RightGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDescText;

	[AutoBind("./UponGroup/TipsButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_descButton;

	[AutoBind("./UponGroup/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editButton;

	[AutoBind("./UponGroup/OverviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_overviewButton;

	[AutoBind("./UnderGroup/LeftImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNumText;

	[AutoBind("./UnderGroup/RightImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_refinerNumText;

	[AutoBind("./UnderGroup/Prefab/EmptyPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyItemObj;

	[AutoBind("./UnderGroup/Prefab/ShortCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemObj;

	[AutoBind("./UnderGroup/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./PreviewPopup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_previewPanelRoot;

	[AutoBind("./PreviewPopup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_previewPanelStateCtrl;

	[AutoBind("./PreviewPopup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewPanelCloseButton;

	[AutoBind("./UponGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_preCardGroupTip;

	[AutoBind("./PreviewPopup/Detail/Symbol/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardBarParent;

	[AutoBind("./PreviewPopup/Detail/Power/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costBarParent;

	[AutoBind("./BackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<SouShenPvPCardGroupEditLeftItemUIController>(m_cardItemObj);
		m_cardPool.Setup(m_cardItemObj, m_selectCardScroll.content.gameObject);
		m_leftEmptyPool.Setup(m_emptyItemObj, m_selectCardScroll.content.gameObject);
		m_emptyItemObj.SetActiveSafely(_1: true);
		m_cardItemObj.SetActiveSafely(_1: true);
		m_prefabRoot.SetActiveSafely(_1: false);
		SetButtonClickListener("m_previewPanelCloseButton", OnPreviewPanelCloseButtonClick);
		m_previewPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupCostPreviewController>(m_previewPanelRoot);
		m_previewPanelCtrl.Init(m_cardBarParent.transform, m_costBarParent.transform);
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1, false);
	}

	public void UpdatePanel(SouShenPVPCardGroupSelectType _1, int _1, bool _1)
	{
		m_groupType = _1;
		m_param = _1;
		UpdateGroupData(_1, _1);
		UpdateGroupInfo();
		m_previewPanelCtrl.UpdateView(m_cardDic, m_cardCostDic);
		ShowOrHidePreviewPanel(false, true);
		m_editButton.SetActiveSafely(_1 == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup && !_1);
		m_preCardGroupTip.SetActiveSafely(_1 != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup);
	}

	public void ShowOrHidePreviewPanel(bool _1, bool _1)
	{
		m_previewPanelStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Out", _1);
	}

	private void UpdateGroupData(SouShenPVPCardGroupSelectType _1, int _1)
	{
		switch (_1)
		{
		case SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup:
		{
			SouShenCardGroupInfo souShenCardGroupInfo = GameStaticVar.gamePlayer._0024czD(_1);
			m_groupName = SouShenCardGroupEditUtil.GetGroupName(souShenCardGroupInfo);
			m_monsterRefinerId = souShenCardGroupInfo.MonsterRefinerId;
			m_cardCount = SouShenCardGroupEditUtil.GetGroupCardCount(souShenCardGroupInfo);
			m_charCardCount = 0;
			m_cardDic.Clear();
			m_cardCostDic.Clear();
			foreach (SouShenCardGroupCharacterInfo value in souShenCardGroupInfo.CharacterCards.Values)
			{
				m_cardDic.Add(value.Id, 1);
				m_charCardCount++;
				SouShenCharacterCard souShenCharacterCard = GameStaticVar.gamePlayer._0024bWd(m_param, value.Id);
				if (souShenCharacterCard != null)
				{
					m_cardCostDic.Add(value.Id, souShenCharacterCard._0024GXd() / 100);
					continue;
				}
				ConfigDataSouShenCardInfo configDataSouShenCardInfo3 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(value.Id);
				m_cardCostDic.Add(value.Id, configDataSouShenCardInfo3.InitCost / 100);
			}
			foreach (KeyValuePair<int, int> monsterCardId in souShenCardGroupInfo.MonsterCardIds)
			{
				m_cardDic.Add(monsterCardId.Key, monsterCardId.Value);
				ConfigDataSouShenCardInfo configDataSouShenCardInfo4 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(monsterCardId.Key);
				m_cardCostDic.Add(monsterCardId.Key, configDataSouShenCardInfo4.InitCost / 100);
			}
			{
				foreach (KeyValuePair<int, int> spellCardId in souShenCardGroupInfo.SpellCardIds)
				{
					m_cardDic.Add(spellCardId.Key, spellCardId.Value);
					ConfigDataSouShenCardInfo configDataSouShenCardInfo5 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(spellCardId.Key);
					m_cardCostDic.Add(spellCardId.Key, configDataSouShenCardInfo5.InitCost / 100);
				}
				break;
			}
		}
		case SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ServerSelectPreCardGroup:
		case SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPreCardGroup:
		{
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(_1);
			m_groupName = configDataSouShenMonsterRefinerNPCInfo.Name;
			m_monsterRefinerId = configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner;
			m_cardCount = 0;
			m_charCardCount = 0;
			m_cardDic.Clear();
			m_cardCostDic.Clear();
			ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
			foreach (int item in configDataSouShenNPCCardGroupInfo.CharCardsInfo)
			{
				ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(item);
				m_cardDic.Add(configDataSouShenNPCCardGroupCharInfo.CardId, 1);
				m_cardCount++;
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(configDataSouShenNPCCardGroupCharInfo.CardId);
				int num = 0;
				num = configDataSouShenCardInfo.InitCost;
				num += GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId1);
				num += GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId2);
				num += GetSkillCost(configDataSouShenNPCCardGroupCharInfo.SkillId3);
				m_cardCostDic.Add(configDataSouShenNPCCardGroupCharInfo.CardId, num / 100);
				m_charCardCount++;
			}
			{
				foreach (NPCOriginalCardInfo item2 in configDataSouShenNPCCardGroupInfo.OriginalCardsInfo)
				{
					if (!m_cardDic.ContainsKey(item2.CardId))
					{
						m_cardDic.Add(item2.CardId, item2.CardNum);
						m_cardCount += item2.CardNum;
						ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item2.CardId);
						m_cardCostDic.Add(item2.CardId, configDataSouShenCardInfo2.InitCost / 100);
					}
				}
				break;
			}
		}
		}
	}

	private void UpdateGroupInfo()
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(m_monsterRefinerId);
		m_nameText.text = m_groupName;
		string text = "<color=#FF1818FF>{0}/{1}</color>";
		string text2 = "<color=#6B4129FF>{0}/{1}</color>";
		string format = ((m_cardCount >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum) ? text2 : text);
		m_cardNumText.text = string.Format(format, m_cardCount, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		m_refinerNumText.text = $"<color=#6B4129FF>{m_charCardCount}</color>";
		m_skillDescText.SetContentText((configDataSouShenMonsterRefinerInfo != null) ? configDataSouShenMonsterRefinerInfo.SpellEffectDesc : string.Empty);
		if (configDataSouShenMonsterRefinerInfo != null)
		{
			m_image.sprite = UIUtility.GetHeadIconWithSkin((configDataSouShenMonsterRefinerInfo.CharacterId != 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId, _1: false);
		}
		m_image.SetActiveSafely(configDataSouShenMonsterRefinerInfo != null);
		m_leftEmptyPool.Deactive();
		m_cardPool.Deactive();
		bool  = false;
		List<int> list = new List<int>(m_cardDic.Keys);
		SortLeftPanelCardIds(list);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			SouShenPvPCardGroupEditLeftItemUIController souShenPvPCardGroupEditLeftItemUIController = m_cardPool.Allocate(out );
			if ( && null != souShenPvPCardGroupEditLeftItemUIController)
			{
				souShenPvPCardGroupEditLeftItemUIController.Init();
				souShenPvPCardGroupEditLeftItemUIController.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(souShenPvPCardGroupEditLeftItemUIController.EventOnDetailButtonClick, new Action<int>(OnDetailButtonClick));
				souShenPvPCardGroupEditLeftItemUIController.EventOnButtonClick = (Action<int>)Delegate.Combine(souShenPvPCardGroupEditLeftItemUIController.EventOnButtonClick, new Action<int>(OnCardItemClick));
			}
			souShenPvPCardGroupEditLeftItemUIController.UpdateView(num, GetCardCost(num), m_cardDic.get_Item(num), HaveCard(num), IsShowCharacterCardSkin());
		}
		int num2 = ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum - m_cardCount;
		for (int j = 0; j < num2; j++)
		{
			m_leftEmptyPool.Allocate(out ).transform.SetAsLastSibling();
		}
	}

	private void SortLeftPanelCardIds(List<int> _1)
	{
		if (_1 == null || _1.Count < 2)
		{
			return;
		}
		_1.Sort((int num, int num2) =>
		{
			int cardCost = GetCardCost(num);
			int cardCost2 = GetCardCost(num2);
			if (cardCost != cardCost2)
			{
				return cardCost - cardCost2;
			}
			Rarity cardRarity = SouShenCardGroupEditUtil.GetCardRarity(num, ENSouShenCardGroupCardType.Character);
			Rarity cardRarity2 = SouShenCardGroupEditUtil.GetCardRarity(num, ENSouShenCardGroupCardType.Character);
			if (cardRarity != cardRarity2)
			{
				return cardRarity2 - cardRarity;
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num2);
			return (configDataSouShenCardInfo.CardType != configDataSouShenCardInfo2.CardType) ? (configDataSouShenCardInfo.CardType - configDataSouShenCardInfo2.CardType) : (num - num2);
		});
	}

	private int GetCardCost(int _1)
	{
		if (m_cardCostDic.ContainsKey(_1))
		{
			return m_cardCostDic.get_Item(_1);
		}
		return 0;
	}

	private bool HaveCard(int _1)
	{
		bool result = true;
		if (m_groupType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
			ENSouShenCardGroupCardType eNSouShenCardGroupCardType = ((configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character) ? ENSouShenCardGroupCardType.Character : ((configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster) ? ENSouShenCardGroupCardType.Monster : ((configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell) ? ENSouShenCardGroupCardType.Spell : ENSouShenCardGroupCardType.Refiner)));
			result = SouShenCardGroupEditUtil.HaveCard(_1, eNSouShenCardGroupCardType);
		}
		return result;
	}

	private bool IsShowCharacterCardSkin()
	{
		return true;
	}

	private int GetSkillCost(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			return configDataSkillInfo.SkillPointsCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
		}
		if (configDataPassiveSkillInfo != null)
		{
			return configDataPassiveSkillInfo.SkillPointsCost * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
		}
		return 0;
	}

	private void OnDetailButtonClick(int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1);
		}
	}

	private void OnCardItemClick(int _1)
	{
		if (EventOnCardItemClick != null)
		{
			EventOnCardItemClick(_1);
		}
	}

	private void OnPreviewPanelCloseButtonClick(UIControllerBase _1)
	{
		ShowOrHidePreviewPanel(false, false);
	}
}
