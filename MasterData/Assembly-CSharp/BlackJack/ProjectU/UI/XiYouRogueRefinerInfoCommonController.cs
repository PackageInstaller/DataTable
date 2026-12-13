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

	public void InitRefinerTransforms(Transform _1, UnderscoreLinkText _1, Image _1, Transform _1, Transform _1, LoopScrollRect _1, bool _1 = false)
	{
		m_isFillEmpty = _1;
		if (null == m_refinerCtrl)
		{
			m_refinerCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupRefinerSkillController>(gameObject);
		}
		m_refinerCtrl.Init(_1, _1, _1);
		if (null != _1)
		{
			if (null == m_refinerPreviewCtrl)
			{
				m_refinerPreviewCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupCostPreviewController>(gameObject);
			}
			m_refinerPreviewCtrl.Init(_1, _1);
		}
		m_cardScroll = _1;
		if (null != _1)
		{
			m_cardPool = _1.GetComponent<EasyObjectPool>();
			m_cardPool.CreatePools();
			m_cardPool.EventOnPoolObjectCreated += OnCardItemCreate;
		}
	}

	public void UpdatePanelInfo(bool _1, SouShenCardGroupInfo _1)
	{
		m_groupCardIds.Clear();
		m_groupInfo = _1;
		if (_1 != null)
		{
			if (null != m_refinerCtrl)
			{
				m_refinerCtrl.UpdateView(_1._0024nLb());
			}
			if (null != m_refinerPreviewCtrl)
			{
				m_refinerPreviewCtrl.UpdateView(_1);
			}
			foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
			{
				m_groupCardIds.Add(characterCard.Key);
			}
			foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
			{
				m_groupCardIds.Add(monsterCardId.Key);
			}
			foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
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
			int value = ((!_1) ? m_cardScroll.StartItemIndex : 0);
			value = Mathf.Clamp(value, 0, Mathf.Max(0, m_groupCardIds.Count - 1));
			m_cardScroll.totalCount = totalCount;
			m_cardScroll.RefillCells(value, _1);
			if (!_1)
			{
				m_cardScroll.normalizedPosition = normalizedPosition;
			}
		}
	}

	public void UpdateCardSelectId(int _1)
	{
		m_selectCardId = _1;
		for (int i = 0; i < m_cardScroll.content.childCount; i++)
		{
			XiYouRogueCommonCardItemController component = m_cardScroll.content.GetChild(i).GetComponent<XiYouRogueCommonCardItemController>();
			if (null != component)
			{
				component.UpdateSelect(_1);
			}
		}
	}

	private int CompareFun(int _1, int _1)
	{
		if (m_groupInfo == null)
		{
			return 0;
		}
		bool flag = m_groupInfo.CharacterCards.ContainsKey(_1);
		bool flag2 = m_groupInfo.CharacterCards.ContainsKey(_1);
		int souShenCardCost = SouShenCardGroupEditUtil.GetSouShenCardCost(_1, flag ? m_groupInfo.CharacterCards.get_Item(_1).ActiveSkillIds : null, flag ? m_groupInfo.CharacterCards.get_Item(_1).PassiveSkillIds : null);
		int souShenCardCost2 = SouShenCardGroupEditUtil.GetSouShenCardCost(_1, flag2 ? m_groupInfo.CharacterCards.get_Item(_1).ActiveSkillIds : null, flag2 ? m_groupInfo.CharacterCards.get_Item(_1).PassiveSkillIds : null);
		if (souShenCardCost != souShenCardCost2)
		{
			return souShenCardCost - souShenCardCost2;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		SouShenCardType souShenCardType = configDataSouShenCardInfo?.CardType ?? SouShenCardType.SouShenCardType_None;
		SouShenCardType souShenCardType2 = configDataSouShenCardInfo2?.CardType ?? SouShenCardType.SouShenCardType_None;
		if (souShenCardType != souShenCardType2)
		{
			return souShenCardType - souShenCardType2;
		}
		return _1 - _1;
	}

	private void OnCardItemCreate(string _1, GameObject _1)
	{
		XiYouRogueCommonCardItemController xiYouRogueCommonCardItemController = GameObjectUtility.AddControllerToGameObject<XiYouRogueCommonCardItemController>(_1);
		xiYouRogueCommonCardItemController.Init(xiYouRogueCommonCardItemController);
		xiYouRogueCommonCardItemController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(xiYouRogueCommonCardItemController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnCardItemFill));
		xiYouRogueCommonCardItemController.EventOnButtonClick = OnCardItemClick;
		xiYouRogueCommonCardItemController.EventOnDetailButtonClick = OnCardDetailButtonClick;
	}

	private void OnCardItemFill(UIControllerBase _1)
	{
		XiYouRogueCommonCardItemController xiYouRogueCommonCardItemController = _1 as XiYouRogueCommonCardItemController;
		int num = ((xiYouRogueCommonCardItemController.ItemIndex < m_groupCardIds.Count) ? m_groupCardIds.get_Item(xiYouRogueCommonCardItemController.ItemIndex) : 0);
		List<int> list = (m_groupInfo.CharacterCards.ContainsKey(num) ? m_groupInfo.CharacterCards.get_Item(num).ActiveSkillIds : null);
		List<int> list2 = (m_groupInfo.CharacterCards.ContainsKey(num) ? m_groupInfo.CharacterCards.get_Item(num).PassiveSkillIds : null);
		int num2 = 1;
		if (m_groupInfo.MonsterCardIds.ContainsKey(num))
		{
			num2 = m_groupInfo.MonsterCardIds.get_Item(num);
		}
		else if (m_groupInfo.SpellCardIds.ContainsKey(num))
		{
			num2 = m_groupInfo.SpellCardIds.get_Item(num);
		}
		xiYouRogueCommonCardItemController.UpdateView(num, num2, list, list2);
		xiYouRogueCommonCardItemController.UpdateSelect(m_selectCardId);
	}

	private void OnCardItemClick(int _1)
	{
		UpdateCardSelectId(_1);
		if (EventOnCardClick != null)
		{
			EventOnCardClick(_1);
		}
	}

	public void OnCardDetailButtonClick(int _1)
	{
		if (_1 > 0)
		{
			List<int> list = (m_groupInfo.CharacterCards.ContainsKey(_1) ? m_groupInfo.CharacterCards.get_Item(_1).ActiveSkillIds : null);
			List<int> list2 = (m_groupInfo.CharacterCards.ContainsKey(_1) ? m_groupInfo.CharacterCards.get_Item(_1).PassiveSkillIds : null);
			SouShenCardDetailUITask.StartUITask(null, _1, list, list2);
		}
	}
}
