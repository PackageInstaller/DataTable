using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ReinforceFormationUICtrl : UIControllerBase
{
	private bool m_isDraging;

	private ReinforceFormationItemUICtrl[] m_itemPool;

	private CommonReinforceSkillDescUIController m_skillDescUICtrl;

	public Action<int, PlayerTeamBattleFormationInfo.ReInforceItem, PlayerTeamBattleFormationInfo.ReInforceItem> ActionOnReinforceFormation;

	public Action<bool> ActionOnClose;

	private PlayerTeamBattleFormationInfo.ReInforceItem m_curSelectReinforceItem;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private ReinforceDragUICtrl m_dragItem;

	private bool m_isShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_transform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Left/MainRoot/BG/Button", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_tipButton;

	[AutoBind("./Left/MainRoot/Scroll View/Viewport/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_prefab;

	[AutoBind("./Left/MainRoot/Scroll View/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_content;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_skillDetailParent;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBtn;

	[AutoBind("./DragRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_dragRoot;

	[AutoBind("./DragRoot/DragPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_dragGo;

	public bool IsDraging
	{
		get
		{
			return m_isDraging;
		}
		set
		{
			m_isDraging = value;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool = new ReinforceFormationItemUICtrl[ConstDefine.ReinforceHeroNum];
		for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
		{
			ReinforceFormationItemUICtrl reinforceFormationItemUICtrl = GameObjectUtility.CloneGameObject(m_prefab, m_content).AddPrefabController<ReinforceFormationItemUICtrl>();
			reinforceFormationItemUICtrl.InitDragEvent(OnDragBegin, OnDraging, OnDragEnd, OnItemClick);
			m_itemPool[i] = reinforceFormationItemUICtrl;
		}
		m_tipButton.OnClick.AddListener(OnTipClick);
		GameObject p = GameObjectInstanteUtil.Instantiate(GetComponent<PrefabResourceContainer>().GetAsset<GameObject>("YuanxipanelPrefab"), m_skillDetailParent);
		m_skillDescUICtrl = p.AddPrefabController<CommonReinforceSkillDescUIController>();
		m_skillDescUICtrl.ShowOrHidePanel(p1: false, null, p3: true);
		m_skillDescUICtrl.DisablePointClose(p1: true);
		m_skillDescUICtrl.EventOnEquipOrRemoveSkill += EquipOrRemoveSkill;
		m_dragItem = m_dragGo.gameObject.AddPrefabController<ReinforceDragUICtrl>();
		m_dragItem.SetActiveSafely(p2: false);
		m_blackBtn.OnClick.AddListener(OnCloseClick);
	}

	public void ShowOrHide(bool p1)
	{
		m_isShow = p1;
		m_mainState.SetToUIStateExtra(p1 ? "show" : "close");
		if (!p1)
		{
			m_skillDescUICtrl.ShowOrHidePanel(p1: false);
		}
	}

	public void UpdateView(List<PlayerTeamBattleFormationInfo.ReInforceItem> p1)
	{
		if (m_isShow)
		{
			for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
			{
				PlayerTeamBattleFormationInfo.ReInforceItem p2 = ((p1.Count <= i) ? null : p1.get_Item(i));
				m_itemPool[i].UpdateInfo(p2);
			}
		}
	}

	public void ShowSkillDetailInfo(int p1, int p2, int p3, int p4, bool p5 = true)
	{
		ReinforceFormationItemUICtrl[] itemPool = m_itemPool;
		for (int i = 0; i < itemPool.Length; i++)
		{
			itemPool[i].UpdateSelectInfo(p1);
		}
		if (m_curSelectReinforceItem == null)
		{
			m_curSelectReinforceItem = new PlayerTeamBattleFormationInfo.ReInforceItem();
		}
		m_curSelectReinforceItem.m_charId = p1;
		m_curSelectReinforceItem.m_skillId = p2;
		m_curSelectReinforceItem.m_skinId = p3;
		m_curSelectReinforceItem.m_star = p4;
		m_skillDescUICtrl.ShowOrHidePanel(p1 != 0);
		if (p1 != 0)
		{
			m_skillDescUICtrl.ShowSkillDesc(p2, p1, p3, p4, null);
			m_skillDescUICtrl.ShowNotLearnedGroup(p5);
			if (p5)
			{
				bool p6 = ReinforceHelper._0024UVb(p1);
				m_skillDescUICtrl.ShowEquipBtnGroup(p6);
			}
		}
	}

	public void UpdateDragItemInfo(int p1, int p2, int p3, int p4)
	{
		if (!(m_dragItem == null))
		{
			m_dragItem.ReinforceItem.m_charId = p1;
			m_dragItem.ReinforceItem.m_skillId = p2;
			m_dragItem.ReinforceItem.m_skinId = p3;
			m_dragItem.ReinforceItem.m_star = p4;
		}
	}

	public void FormationChanged(EBattleEventID p1)
	{
		if (!m_isShow)
		{
			return;
		}
		switch (p1)
		{
		case EBattleEventID.ReInforceActorFormationRemove:
			m_skillDescUICtrl.ShowOrHidePanel(p1: false);
			if (m_curSelectReinforceItem != null)
			{
				m_curSelectReinforceItem.m_charId = (m_curSelectReinforceItem.m_skillId = 0);
			}
			break;
		case EBattleEventID.ReInforceActorFormationSetup:
		case EBattleEventID.ReInforceActorFormationMove:
			if (m_skillDescUICtrl.gameObject.activeSelf)
			{
				ShowSkillDetailInfo(m_curSelectReinforceItem.m_charId, m_curSelectReinforceItem.m_skillId, m_curSelectReinforceItem.m_skinId, m_curSelectReinforceItem.m_star);
			}
			break;
		}
	}

	private void OnDragBegin(PlayerTeamBattleFormationInfo.ReInforceItem p1)
	{
		if (p1 != null)
		{
			IsDraging = true;
			m_dragItem.UpdateInfo(p1);
			m_dragItem.SetActiveSafely(p2: true);
		}
	}

	private void OnDraging(Vector2 p1)
	{
		if (IsDraging)
		{
			if (m_parentTransform == null)
			{
				m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			if (m_canvasCamera == null)
			{
				m_canvasCamera = m_transform.GetComponentInParent<Camera>();
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, p1, m_canvasCamera, out var localPoint))
			{
				m_dragGo.anchoredPosition = localPoint;
			}
		}
	}

	public void OnDragEnd(Vector2 p1)
	{
		bool activeSelf = m_dragItem.gameObject.activeSelf;
		IsDraging = false;
		m_dragItem.SetActiveSafely(p2: false);
		if (ActionOnReinforceFormation == null)
		{
			return;
		}
		PlayerTeamBattleFormationInfo.ReInforceItem p2 = null;
		bool flag = false;
		int p3 = (activeSelf ? m_dragItem.ReinforceItem.m_charId : 0);
		ReinforceFormationItemUICtrl[] itemPool = m_itemPool;
		for (int i = 0; i < itemPool.Length; i++)
		{
			if (itemPool[i].IsDragInRect(p1, p3, out p2))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (!activeSelf)
			{
				if (p2 != null)
				{
					ActionOnReinforceFormation(3, m_dragItem.ReinforceItem, p2);
				}
				else
				{
					ActionOnReinforceFormation(0, m_dragItem.ReinforceItem, null);
				}
			}
			else if (p2 != null)
			{
				ActionOnReinforceFormation(1, m_dragItem.ReinforceItem, p2);
			}
		}
		else if (activeSelf)
		{
			ActionOnReinforceFormation(2, m_dragItem.ReinforceItem, null);
		}
	}

	private void OnCloseClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose(obj: false);
		}
	}

	private void OnItemClick(PlayerTeamBattleFormationInfo.ReInforceItem p1)
	{
		if (p1 == null)
		{
			ShowSkillDetailInfo(0, 0, 0, 0);
		}
		else
		{
			ShowSkillDetailInfo(p1.m_charId, p1.m_skillId, p1.m_skinId, p1.m_star);
		}
	}

	private void EquipOrRemoveSkill(bool p1)
	{
		if (ActionOnReinforceFormation != null && m_curSelectReinforceItem != null && m_curSelectReinforceItem.m_charId != 0)
		{
			if (p1)
			{
				ActionOnReinforceFormation(0, m_curSelectReinforceItem, null);
			}
			else
			{
				ActionOnReinforceFormation(2, m_curSelectReinforceItem, null);
			}
		}
	}

	private void OnTipClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ReInforceSystem);
	}
}
