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
		m_itemTemplate.SetActiveSafely(p2: false);
		RegisterEvents();
		gameObject.SetActiveSafely(p2: false);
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
		Singleton<EventManager>.Instance._0024Xob<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, OnTeamActive);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
		Singleton<EventManager>.Instance._0024Wob<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	private void UnregisterEvents()
	{
		Singleton<EventManager>.Instance._0024aOb<BattleTeamBase, bool, Action>(EventID.BattleEvent_BattleTeamActiving, OnTeamActive);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.CombatFlow_OnActorActionEnd, OnActorActionEnd);
		Singleton<EventManager>.Instance._0024zob<BattleActorInfo>(EventID.BattleFocusActor, OnActorFocus);
	}

	private void OnTeamActive(BattleTeamBase p1, bool p2, Action p3)
	{
		bool flag = TeamUtility.IsHostTeam(p1);
		gameObject.SetActiveSafely(flag);
		m_selectedActorId = 0;
		if (flag)
		{
			m_formationActorCount = -1;
			Refresh();
		}
		p3?.Invoke();
	}

	private void OnActorActionEnd(int p1)
	{
		Refresh();
	}

	private void OnActorFocus(BattleActorInfo p1)
	{
		BattleActorChar battleActorChar = p1?.BattleActor;
		m_selectedActorId = ((battleActorChar != null && battleActorChar._0024cGC() == BattleStaticVar.hostTeam) ? battleActorChar._0024wgC() : 0);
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
		List<LingMaiDamageRateInfo> list = mainBattle._0024oZC();
		BattleActorChar battleActorChar = BattleActorInfoManager.Instance.GetActor(m_selectedActorId)?.BattleActor;
		BattleActorChar displayActor = GetDisplayActor(battleActorChar);
		int num = -1;
		if (battleActorChar != null && !battleActorChar._0024dGC())
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				if (list.get_Item(num2).m_charId == displayActor._0024IJC())
				{
					num = num2;
					break;
				}
			}
		}
		else if (battleActorChar != null && battleActorChar._0024IkC() && list.Count > 0 && list.get_Item(list.Count - 1).m_charId == displayActor._0024IJC())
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
		if (battleActorChar != null && battleActorChar._0024dGC() && num < 0)
		{
			UpdateSelectRateInfo(battleActorChar, mainBattle);
			GetActorItem(num3).UpdateView(displayActor._0024IJC(), num3 + 1, p3: true, m_selectRateInfo);
			num3++;
		}
		int num4 = Math.Max(num3, GetFormationActorCount(hostTeam));
		for (int j = num3; j < num4; j++)
		{
			GetActorItem(j).UpdateEmpty(j + 1, battleActorChar == null && j == num3);
		}
		for (int k = num4; k < m_actorItemCtrls.Count; k++)
		{
			m_actorItemCtrls.get_Item(k).gameObject.SetActiveSafely(p2: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.content);
		Canvas.ForceUpdateCanvases();
		ScrollToLastDataItem(num3);
	}

	private void ScrollToLastDataItem(int p1)
	{
		m_scrollRect.StopMovement();
		if (p1 <= 0 || p1 > m_actorItemCtrls.Count)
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
		RectTransform rectTransform = m_actorItemCtrls.get_Item(p1 - 1).transform as RectTransform;
		float num2 = content.InverseTransformPoint(rectTransform.TransformPoint(new Vector3(rectTransform.rect.xMax, rectTransform.rect.center.y, 0f))).x - content.rect.xMin - viewport.rect.width;
		m_scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(num2 / num);
	}

	private int GetFormationActorCount(BattleTeamBase p1)
	{
		if (m_formationActorCount >= 0)
		{
			return m_formationActorCount;
		}
		m_formationActorCount = 0;
		foreach (BattleActorBase item in p1._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024VgC() == BattleActorType.Player && battleActorChar._0024vgC() == BattleActorSourceType.Formation && !battleActorChar._0024iGC())
			{
				m_formationActorCount++;
			}
		}
		return m_formationActorCount;
	}

	private BattleActorChar GetActor(BattleTeamBase p1, int p2)
	{
		foreach (BattleActorBase item in p1._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && battleActorChar._0024VgC() == BattleActorType.Player && battleActorChar._0024vgC() == BattleActorSourceType.Formation && battleActorChar._0024IJC() == p2)
			{
				return battleActorChar;
			}
		}
		return null;
	}

	private BattleTalismanActorItemUICtrl GetActorItem(int p1)
	{
		while (m_actorItemCtrls.Count <= p1)
		{
			GameObject p2 = GameObjectInstanteUtil.Instantiate(m_itemTemplate, m_content);
			p2.SetActiveSafely(p2: true);
			m_actorItemCtrls.Add(GameObjectUtility.AddControllerToGameObject<BattleTalismanActorItemUICtrl>(p2));
			m_actorItemCtrls.get_Item(m_actorItemCtrls.Count - 1).EventOnClick += OnActorItemClick;
		}
		return m_actorItemCtrls.get_Item(p1);
	}

	private void UpdateSelectRateInfo(BattleActorChar p1, BattleBase p2)
	{
		if (m_selectRateInfo == null)
		{
			m_selectRateInfo = new LingMaiDamageRateInfo(0, 0, 0);
		}
		m_selectRateInfo.m_charId = GetDisplayActor(p1)._0024IJC();
		m_selectRateInfo.m_baseRate = p2._0024LZC(p1);
		m_selectRateInfo.m_finalRate = p2._0024mZC(p1);
	}

	private BattleActorChar GetDisplayActor(BattleActorChar p1)
	{
		if (p1 == null || p1.Master == null)
		{
			return p1;
		}
		return p1.Master;
	}

	private void OnActorItemClick(RectTransform p1)
	{
		if (EventOnActorClick != null)
		{
			EventOnActorClick(p1);
		}
	}
}
