using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueRefinerInfoCommonController : UIControllerBase
{
	private int m_selectCardId;

	private bool m_isFillEmpty;

	public Action<int> EventOnCardClick;

	private SouShenCardGroupInfo m_groupInfo;

	private List<int> m_groupCardIds = new List<int>();

	private SouShenCardGroupRefinerSkillController m_refinerCtrl;

	private SouShenCardGroupCostPreviewController m_refinerPreviewCtrl;

	private EasyObjectPool m_cardPool;

	private LoopScrollRect m_cardScroll;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void InitRefinerTransforms(Transform p1, UnderscoreLinkText p2, Image p3, Transform p4, Transform p5, LoopScrollRect p6, bool p7 = false)
	{
		m_isFillEmpty = p7;
		if (null == m_refinerCtrl)
		{
			m_refinerCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupRefinerSkillController>(gameObject);
		}
		m_refinerCtrl.Init(p1, p2, p3);
		if (null != p4)
		{
			if (null == m_refinerPreviewCtrl)
			{
				m_refinerPreviewCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupCostPreviewController>(gameObject);
			}
			m_refinerPreviewCtrl.Init(p4, p5);
		}
		m_cardScroll = p6;
		if (null != p6)
		{
			m_cardPool = p6.GetComponent<EasyObjectPool>();
			m_cardPool.CreatePools();
			m_cardPool.EventOnPoolObjectCreated += OnCardItemCreate;
		}
	}

	public void UpdatePanelInfo(bool p1, SouShenCardGroupInfo p2)
	{
		m_groupCardIds.Clear();
		m_groupInfo = p2;
		if (p2 != null)
		{
			if (null != m_refinerCtrl)
			{
				m_refinerCtrl.UpdateView(p2._0024Wmb());
			}
			if (null != m_refinerPreviewCtrl)
			{
				m_refinerPreviewCtrl.UpdateView(p2);
			}
			foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in p2.CharacterCards)
			{
				m_groupCardIds.Add(characterCard.Key);
			}
			foreach (KeyValuePair<int, int> monsterCardId in p2.MonsterCardIds)
			{
				m_groupCardIds.Add(monsterCardId.Key);
			}
			foreach (KeyValuePair<int, int> spellCardId in p2.SpellCardIds)
			{
				m_groupCardIds.Add(spellCardId.Key);
			}
			m_groupCardIds.Sort(CompareFun);
		}
		if (null != m_cardScroll)
		{
			GridLayoutGroup component = m_cardScroll.content.GetComponent<GridLayoutGroup>();
			int a = ((!(null != component)) ? 1 : component.constraintCount);
			a = Mathf.Max(a, 1);
			int totalCount = ((!m_isFillEmpty) ? m_groupCardIds.Count : (Mathf.CeilToInt((float)m_groupCardIds.Count / ((float)a * 1f)) * a));
			Vector2 normalizedPosition = m_cardScroll.normalizedPosition;
			int value = ((!p1) ? m_cardScroll.StartItemIndex : 0);
			value = Mathf.Clamp(value, 0, Mathf.Max(0, m_groupCardIds.Count - 1));
			m_cardScroll.totalCount = totalCount;
			m_cardScroll.RefillCells(value, p1);
			if (!p1)
			{
				m_cardScroll.normalizedPosition = normalizedPosition;
			}
		}
	}

	public void UpdateCardSelectId(int p1)
	{
		m_selectCardId = p1;
		for (int i = 0; i < m_cardScroll.content.childCount; i++)
		{
			XiYouRogueCommonCardItemController component = m_cardScroll.content.GetChild(i).GetComponent<XiYouRogueCommonCardItemController>();
			if (null != component)
			{
				component.UpdateSelect(p1);
			}
		}
	}

	private int CompareFun(int p1, int p2)
	{
		if (m_groupInfo == null)
		{
			return 0;
		}
		bool flag = m_groupInfo.CharacterCards.ContainsKey(p1);
		bool flag2 = m_groupInfo.CharacterCards.ContainsKey(p2);
		int souShenCardCost = SouShenCardGroupEditUtil.GetSouShenCardCost(p1, flag ? m_groupInfo.CharacterCards.get_Item(p1).ActiveSkillIds : null, flag ? m_groupInfo.CharacterCards.get_Item(p1).PassiveSkillIds : null);
		int souShenCardCost2 = SouShenCardGroupEditUtil.GetSouShenCardCost(p2, flag2 ? m_groupInfo.CharacterCards.get_Item(p2).ActiveSkillIds : null, flag2 ? m_groupInfo.CharacterCards.get_Item(p2).PassiveSkillIds : null);
		if (souShenCardCost != souShenCardCost2)
		{
			return souShenCardCost - souShenCardCost2;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
		SouShenCardType souShenCardType = configDataSouShenCardInfo?.CardType ?? SouShenCardType.SouShenCardType_None;
		SouShenCardType souShenCardType2 = configDataSouShenCardInfo2?.CardType ?? SouShenCardType.SouShenCardType_None;
		if (souShenCardType != souShenCardType2)
		{
			return souShenCardType - souShenCardType2;
		}
		return p2 - p1;
	}

	private void OnCardItemCreate(string p1, GameObject p2)
	{
		XiYouRogueCommonCardItemController xiYouRogueCommonCardItemController = GameObjectUtility.AddControllerToGameObject<XiYouRogueCommonCardItemController>(p2);
		xiYouRogueCommonCardItemController.Init(xiYouRogueCommonCardItemController);
		xiYouRogueCommonCardItemController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(xiYouRogueCommonCardItemController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnCardItemFill));
		xiYouRogueCommonCardItemController.EventOnButtonClick = OnCardItemClick;
		xiYouRogueCommonCardItemController.EventOnDetailButtonClick = OnCardDetailButtonClick;
	}

	private void OnCardItemFill(UIControllerBase p1)
	{
		XiYouRogueCommonCardItemController xiYouRogueCommonCardItemController = p1 as XiYouRogueCommonCardItemController;
		int num = ((xiYouRogueCommonCardItemController.ItemIndex < m_groupCardIds.Count) ? m_groupCardIds.get_Item(xiYouRogueCommonCardItemController.ItemIndex) : 0);
		List<int> p2 = (m_groupInfo.CharacterCards.ContainsKey(num) ? m_groupInfo.CharacterCards.get_Item(num).ActiveSkillIds : null);
		List<int> p3 = (m_groupInfo.CharacterCards.ContainsKey(num) ? m_groupInfo.CharacterCards.get_Item(num).PassiveSkillIds : null);
		int p4 = 1;
		if (m_groupInfo.MonsterCardIds.ContainsKey(num))
		{
			p4 = m_groupInfo.MonsterCardIds.get_Item(num);
		}
		else if (m_groupInfo.SpellCardIds.ContainsKey(num))
		{
			p4 = m_groupInfo.SpellCardIds.get_Item(num);
		}
		xiYouRogueCommonCardItemController.UpdateView(num, p4, p2, p3);
		xiYouRogueCommonCardItemController.UpdateSelect(m_selectCardId);
	}

	private void OnCardItemClick(int p1)
	{
		UpdateCardSelectId(p1);
		if (EventOnCardClick != null)
		{
			EventOnCardClick(p1);
		}
	}

	public void OnCardDetailButtonClick(int p1)
	{
		if (p1 > 0)
		{
			List<int> p2 = (m_groupInfo.CharacterCards.ContainsKey(p1) ? m_groupInfo.CharacterCards.get_Item(p1).ActiveSkillIds : null);
			List<int> p3 = (m_groupInfo.CharacterCards.ContainsKey(p1) ? m_groupInfo.CharacterCards.get_Item(p1).PassiveSkillIds : null);
			SouShenCardDetailUITask.StartUITask(null, p1, p2, p3);
		}
	}
}
