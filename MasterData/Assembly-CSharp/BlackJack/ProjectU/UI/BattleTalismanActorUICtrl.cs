using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleTalismanActorUICtrl : UIControllerBase
{
	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_content;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	private readonly List<BattleTalismanActorItemUICtrl> m_actorItemCtrls = new List<BattleTalismanActorItemUICtrl>();

	private int m_selectedActorId;

	private int m_formationActorCount = -1;

	private LingMaiDamageRateInfo m_selectRateInfo;

	public event Action<RectTransform> EventOnActorClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemTemplate.SetActiveSafely(_1: false);
		RegisterEvents();
		gameObject.SetActiveSafely(_1: false);
		Refresh();
	}

	public override void Clear()
	{
		UnregisterEvents();
		foreach (BattleTalismanActorItemUICtrl actorItemCtrl in m_actorItemCtrls)
		{
			actorItemCtrl.EventOnClick -= OnActorItemClick;
			actorItemCtrl.Clear();
		}
		base.Clear();
	}

	public void RefreshAfterWithdraw()
	{
		RefreshActiveState();
	}

	public void RefreshAfterReplay()
	{
		RefreshActiveState();
	}

	private void RefreshActiveState()
	{
		m_selectedActorId = 0;
		bool flag = BattleStaticVar.mainBattle != null && BattleStaticVar.hostTeam != null && BattleStaticVar.IsHostTeamActiveInClient;
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			Refresh();
		}
	}

	private void RegisterEvents()
	{
		Singleton<EventManager>.Instance._0024RNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, OnTeamActive);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
		Singleton<EventManager>.Instance._0024QNb<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	private void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024uNb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, OnTeamActive);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
		Singleton<EventManager>.Instance._0024tNb<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	private void OnTeamActive(BattleTeamBase _1, bool _1, Action _1)
	{
		bool flag = TeamUtility.IsHostTeam(_1);
		gameObject.SetActiveSafely(flag);
		m_selectedActorId = 0;
		if (flag)
		{
			m_formationActorCount = -1;
			Refresh();
		}
		_1?.Invoke();
	}

	private void OnActorActionEnd(int _1)
	{
		Refresh();
	}

	private void OnActorFocus(BattleActorInfo _1)
	{
		BattleActorChar battleActorChar = _1?.BattleActor;
		m_selectedActorId = ((battleActorChar != null && battleActorChar._0024GFC() == BattleStaticVar.hostTeam) ? battleActorChar._0024AFC() : 0);
		Refresh();
	}

	private void Refresh()
	{
		BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (hostTeam == null || mainBattle == null)
		{
			return;
		}
		List<LingMaiDamageRateInfo> list = mainBattle._0024nYC();
		BattleActorChar battleActorChar = BattleActorInfoManager.Instance.GetActor(m_selectedActorId)?.BattleActor;
		BattleActorChar displayActor = GetDisplayActor(battleActorChar);
		int num = -1;
		if (battleActorChar != null && !battleActorChar._0024HFC())
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (list.get_Item(num2).m_charId == displayActor._0024MIC())
				{
					num = num2;
					break;
				}
			}
		}
		else if (battleActorChar != null && battleActorChar._0024MjC() && list.Count > 0 && list.get_Item(list.Count - 1).m_charId == displayActor._0024MIC())
		{
			num = list.Count - 1;
		}
		int num3 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			LingMaiDamageRateInfo lingMaiDamageRateInfo = list.get_Item(i);
			GetActorItem(num3).UpdateView(lingMaiDamageRateInfo.m_charId, num3 + 1, i == num, lingMaiDamageRateInfo);
			num3++;
		}
		if (battleActorChar != null && battleActorChar._0024HFC() && num < 0)
		{
			UpdateSelectRateInfo(battleActorChar, mainBattle);
			GetActorItem(num3).UpdateView(displayActor._0024MIC(), num3 + 1, _1: true, m_selectRateInfo);
			num3++;
		}
		int num4 = Math.Max(num3, GetFormationActorCount(hostTeam));
		for (int j = num3; j < num4; j++)
		{
			GetActorItem(j).UpdateEmpty(j + 1, battleActorChar == null && j == num3);
		}
		for (int k = num4; k < m_actorItemCtrls.Count; k++)
		{
			m_actorItemCtrls.get_Item(k).gameObject.SetActiveSafely(_1: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.content);
		Canvas.ForceUpdateCanvases();
		ScrollToLastDataItem(num3);
	}

	private void ScrollToLastDataItem(int _1)
	{
		m_scrollRect.StopMovement();
		if (_1 <= 0 || _1 > m_actorItemCtrls.Count)
		{
			m_scrollRect.horizontalNormalizedPosition = 0f;
			return;
		}
		RectTransform content = m_scrollRect.content;
		RectTransform viewport = m_scrollRect.viewport;
		float num = content.rect.width - viewport.rect.width;
		if (num <= 0f)
		{
			m_scrollRect.horizontalNormalizedPosition = 0f;
			return;
		}
		RectTransform rectTransform = m_actorItemCtrls.get_Item(_1 - 1).transform as RectTransform;
		float num2 = content.InverseTransformPoint(rectTransform.TransformPoint(new Vector3(rectTransform.rect.xMax, rectTransform.rect.center.y, 0f))).x - content.rect.xMin - viewport.rect.width;
		m_scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(num2 / num);
	}

	private int GetFormationActorCount(BattleTeamBase _1)
	{
		if (m_formationActorCount >= 0)
		{
			return m_formationActorCount;
		}
		m_formationActorCount = 0;
		foreach (BattleActorBase item in _1._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024aFC() == BattleActorType.Player && battleActorChar._0024ZfC() == BattleActorSourceType.Formation && !battleActorChar._0024MFC())
			{
				m_formationActorCount++;
			}
		}
		return m_formationActorCount;
	}

	private BattleActorChar GetActor(BattleTeamBase _1, int _1)
	{
		foreach (BattleActorBase item in _1._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024aFC() == BattleActorType.Player && battleActorChar._0024ZfC() == BattleActorSourceType.Formation && battleActorChar._0024MIC() == _1)
			{
				return battleActorChar;
			}
		}
		return null;
	}

	private BattleTalismanActorItemUICtrl GetActorItem(int _1)
	{
		while (m_actorItemCtrls.Count <= _1)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemTemplate, m_content);
			gameObject.SetActiveSafely(_1: true);
			m_actorItemCtrls.Add(GameObjectUtility.AddControllerToGameObject<BattleTalismanActorItemUICtrl>(gameObject));
			m_actorItemCtrls.get_Item(m_actorItemCtrls.Count - 1).EventOnClick += OnActorItemClick;
		}
		return m_actorItemCtrls.get_Item(_1);
	}

	private void UpdateSelectRateInfo(BattleActorChar _1, BattleBase _1)
	{
		if (m_selectRateInfo == null)
		{
			m_selectRateInfo = new LingMaiDamageRateInfo(0, 0, 0);
		}
		m_selectRateInfo.m_charId = GetDisplayActor(_1)._0024MIC();
		m_selectRateInfo.m_baseRate = _1._0024KYC(_1);
		m_selectRateInfo.m_finalRate = _1._0024lYC(_1);
	}

	private BattleActorChar GetDisplayActor(BattleActorChar _1)
	{
		if (_1 == null || _1.Master == null)
		{
			return _1;
		}
		return _1.Master;
	}

	private void OnActorItemClick(RectTransform _1)
	{
		if (EventOnActorClick != null)
		{
			EventOnActorClick(_1);
		}
	}
}
