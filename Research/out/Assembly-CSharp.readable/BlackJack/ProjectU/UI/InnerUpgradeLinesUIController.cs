using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeLinesUIController : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IPointerDownHandler
{
	public InnerUpgradeLineUIController m_branch1;

	public InnerUpgradeLineUIController m_main;

	public InnerUpgradeLineUIController m_branch2;

	public InnerUpgradeLineGradeUIController m_lineGradeCtrl;

	public ScrollRect m_scroll;

	public Transform m_innerMan;

	private Vector3 m_innerManViewLocalPos;

	private Vector3 m_scrollContentInitAnchoredPosition;

	private ConfigDataInnerPowerUnitInfo m_selectInnerInfo;

	private InnerPowerSkillInfo m_selectDskillInfo;

	private IInnerUpgradeItemUIController m_selectItemCtrl;

	private GameObject m_reinforceLine;

	public event Action EventOnBeginDrag;

	public event Action EventOnEndDrag;

	public event Action EventOnClickScrollBackground;

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	private void Awake()
	{
		m_branch1 = transform.Find("Viewport/Content/ItemGorup1").gameObject.AddComponent<InnerUpgradeLineUIController>();
		m_main = transform.Find("Viewport/Content/ItemGorup2").gameObject.AddComponent<InnerUpgradeLineUIController>();
		m_branch2 = transform.Find("Viewport/Content/ItemGorup3").gameObject.AddComponent<InnerUpgradeLineUIController>();
		m_lineGradeCtrl = transform.Find("Viewport/Content/LeftGroup").gameObject.AddComponent<InnerUpgradeLineGradeUIController>();
		m_scroll = transform.GetComponent<ScrollRect>();
		m_innerMan = transform.Find("InnerMan");
		m_reinforceLine = transform.Find("Viewport/Content/ItemGorup2Line/Group13").gameObject;
		m_branch1.EventOnItemClick += OnItemClickCb;
		m_main.EventOnItemClick += OnItemClickCb;
		m_branch2.EventOnItemClick += OnItemClickCb;
		CalculateInnermanPos();
		m_scrollContentInitAnchoredPosition = m_scroll.content.anchoredPosition;
	}

	public void SetLineItemPrefabs(GameObject p1, GameObject p2, GameObject p3)
	{
		m_branch1.SetLineItemPrefabs(p1, p2, p3);
		m_main.SetLineItemPrefabs(p1, p2, p3);
		m_branch2.SetLineItemPrefabs(p1, p2, p3);
	}

	public void CloseUnitInfo()
	{
		m_scroll.movementType = ScrollRect.MovementType.Elastic;
		if (m_selectItemCtrl != null)
		{
			m_selectItemCtrl.CloseUnitInfo();
		}
		m_lineGradeCtrl.CloseUnitInfo();
		m_selectItemCtrl = null;
	}

	public void OpenUnitInfo(int p1, ConfigDataInnerPowerUnitInfo p2, int p3 = 0)
	{
		CloseUnitInfo();
		m_selectInnerInfo = p2;
		m_lineGradeCtrl.OpenUnitInfo(p1, p2);
		IInnerUpgradeItemUIController itemCtrl = GetItemCtrl(p2, p1);
		if (itemCtrl != null)
		{
			m_selectItemCtrl = itemCtrl;
			itemCtrl.OpenUnitInfo(p3);
		}
	}

	public void OpenUnitInfo(int p1, InnerPowerSkillInfo p2)
	{
		CloseUnitInfo();
		m_selectDskillInfo = p2;
		List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(p1, p2);
		m_lineGradeCtrl.OpenUnitInfo(p1, (innerDSkillInfos != null && innerDSkillInfos.Count > 0) ? innerDSkillInfos.get_Item(0).InnerInfo : null);
		InnerUpgradeDItemUIController itemCtrl = GetItemCtrl(p2, p1);
		if (!(null == itemCtrl))
		{
			m_selectItemCtrl = itemCtrl;
			itemCtrl.OpenUnitInfo();
		}
	}

	public void OpenReinforceUnitInfo()
	{
		CloseUnitInfo();
		m_selectItemCtrl = m_main.ItemReinforceCtrl;
		m_selectItemCtrl.OpenUnitInfo();
	}

	public void UpdateView(int p1, InnerPowerBranch p2, bool p3)
	{
		if (p3)
		{
			CalculateInnermanPos();
			m_scroll.content.anchoredPosition = m_scrollContentInitAnchoredPosition;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo != null)
		{
			m_branch1.UpdateView(InnerPowerBranch.InnerPowerBranch_Support1, configDataInnerPowerInfo.Support1, p1, p2);
			m_main.UpdateView(InnerPowerBranch.InnerPowerBranch_Main, configDataInnerPowerInfo.Main, p1, p2);
			m_branch2.UpdateView(InnerPowerBranch.InnerPowerBranch_Support2, configDataInnerPowerInfo.Support2, p1, p2);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			m_reinforceLine.SetActiveSafely(configDataCharacterInfo != null && configDataCharacterInfo.ReInforceIds.Count > 0);
		}
	}

	public void MoveToInnerItem(ConfigDataInnerPowerUnitInfo p1, int p2, InnerMoveType p3, ScrollRect.MovementType p4)
	{
		IInnerUpgradeItemUIController itemCtrl = GetItemCtrl(p1, p2);
		if (itemCtrl != null)
		{
			Vector3 position = (itemCtrl as MonoBehaviour).GetComponent<RectTransform>().position;
			MoveToWorldPos(position, p3, p4);
		}
	}

	public void MoveToInnerItem(InnerPowerSkillInfo p1, int p2, InnerMoveType p3, ScrollRect.MovementType p4)
	{
		InnerUpgradeDItemUIController itemCtrl = GetItemCtrl(p1, p2);
		if (!(null == itemCtrl))
		{
			Vector3 position = itemCtrl.GetComponent<RectTransform>().position;
			MoveToWorldPos(position, p3, p4);
		}
	}

	private IInnerUpgradeItemUIController GetItemCtrl(ConfigDataInnerPowerUnitInfo p1, int p2)
	{
		if (p1 == null)
		{
			return m_main.ItemReinforceCtrl;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p2);
		if (configDataInnerPowerInfo == null)
		{
			return null;
		}
		if (configDataInnerPowerInfo.AwakenUnit == p1)
		{
			return m_main.ItemAwakenCtrl;
		}
		return (CharacterInnerUIUtil.GetInnerPowerBranch(p2, p1) switch
		{
			InnerPowerBranch.InnerPowerBranch_Support1 => m_branch1.ItemCtrls, 
			InnerPowerBranch.InnerPowerBranch_Main => m_main.ItemCtrls, 
			_ => m_branch2.ItemCtrls, 
		}).Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == p1);
	}

	private InnerUpgradeDItemUIController GetItemCtrl(InnerPowerSkillInfo p1, int p2)
	{
		InnerUpgradeDItemUIController result = null;
		if (m_branch1.ItemCenterCtrl != null && m_branch1.ItemCenterCtrl.InnerSkillInfo == p1)
		{
			result = m_branch1.ItemCenterCtrl;
		}
		if (m_branch2.ItemCenterCtrl != null && m_branch2.ItemCenterCtrl.InnerSkillInfo == p1)
		{
			result = m_branch2.ItemCenterCtrl;
		}
		return result;
	}

	private void MoveToWorldPos(Vector3 p1, InnerMoveType p2, ScrollRect.MovementType p3)
	{
		RectTransform viewport = m_scroll.viewport;
		RectTransform content = m_scroll.content;
		m_scroll.movementType = p3;
		Vector3 vector = viewport.worldToLocalMatrix.MultiplyPoint(p1);
		float num = m_innerManViewLocalPos.x - vector.x;
		float num2 = content.anchoredPosition.x + num;
		if (Math.Abs(num) > 1f)
		{
			switch (p2)
			{
			case InnerMoveType.Init:
				content.anchoredPosition = new Vector2(num2, content.anchoredPosition.y);
				break;
			case InnerMoveType.Move:
				content.DOAnchorPosX(num2, 0.5f);
				break;
			}
		}
	}

	private void CalculateInnermanPos()
	{
		if (!(null == m_innerMan) && !(null == m_scroll))
		{
			Vector3 position = m_innerMan.GetComponent<RectTransform>().position;
			m_innerManViewLocalPos = m_scroll.viewport.worldToLocalMatrix.MultiplyPoint(position);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (EventOnBeginDrag != null)
		{
			EventOnBeginDrag();
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (EventOnEndDrag != null)
		{
			EventOnEndDrag();
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		if (EventOnClickScrollBackground != null)
		{
			EventOnClickScrollBackground();
		}
	}

	private void OnItemClickCb(ENInnerPipeLineMaskType p1, object p2)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1, p2);
		}
	}
}
