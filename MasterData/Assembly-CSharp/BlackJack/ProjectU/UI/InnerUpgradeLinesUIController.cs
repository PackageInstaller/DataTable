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

	public void SetLineItemPrefabs(GameObject _1, GameObject _1, GameObject _1)
	{
		m_branch1.SetLineItemPrefabs(_1, _1, _1);
		m_main.SetLineItemPrefabs(_1, _1, _1);
		m_branch2.SetLineItemPrefabs(_1, _1, _1);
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

	public void OpenUnitInfo(int _1, ConfigDataInnerPowerUnitInfo _1, int _1 = 0)
	{
		CloseUnitInfo();
		m_selectInnerInfo = _1;
		m_lineGradeCtrl.OpenUnitInfo(_1, _1);
		IInnerUpgradeItemUIController itemCtrl = GetItemCtrl(_1, _1);
		if (itemCtrl != null)
		{
			m_selectItemCtrl = itemCtrl;
			itemCtrl.OpenUnitInfo(_1);
		}
	}

	public void OpenUnitInfo(int _1, InnerPowerSkillInfo _1)
	{
		CloseUnitInfo();
		m_selectDskillInfo = _1;
		List<InnerDSkillInfo> innerDSkillInfos = CharacterInnerUIUtil.GetInnerDSkillInfos(_1, _1);
		m_lineGradeCtrl.OpenUnitInfo(_1, (innerDSkillInfos != null && innerDSkillInfos.Count > 0) ? innerDSkillInfos.get_Item(0).InnerInfo : null);
		InnerUpgradeDItemUIController itemCtrl = GetItemCtrl(_1, _1);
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

	public void UpdateView(int _1, InnerPowerBranch _1, bool _1)
	{
		if (_1)
		{
			CalculateInnermanPos();
			m_scroll.content.anchoredPosition = m_scrollContentInitAnchoredPosition;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo != null)
		{
			m_branch1.UpdateView(InnerPowerBranch.InnerPowerBranch_Support1, configDataInnerPowerInfo.Support1, _1, _1);
			m_main.UpdateView(InnerPowerBranch.InnerPowerBranch_Main, configDataInnerPowerInfo.Main, _1, _1);
			m_branch2.UpdateView(InnerPowerBranch.InnerPowerBranch_Support2, configDataInnerPowerInfo.Support2, _1, _1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			m_reinforceLine.SetActiveSafely(configDataCharacterInfo != null && configDataCharacterInfo.ReInforceIds.Count > 0);
		}
	}

	public void MoveToInnerItem(ConfigDataInnerPowerUnitInfo _1, int _1, InnerMoveType _1, ScrollRect.MovementType _1)
	{
		IInnerUpgradeItemUIController itemCtrl = GetItemCtrl(_1, _1);
		if (itemCtrl != null)
		{
			Vector3 position = (itemCtrl as MonoBehaviour).GetComponent<RectTransform>().position;
			MoveToWorldPos(position, _1, _1);
		}
	}

	public void MoveToInnerItem(InnerPowerSkillInfo _1, int _1, InnerMoveType _1, ScrollRect.MovementType _1)
	{
		InnerUpgradeDItemUIController itemCtrl = GetItemCtrl(_1, _1);
		if (!(null == itemCtrl))
		{
			Vector3 position = itemCtrl.GetComponent<RectTransform>().position;
			MoveToWorldPos(position, _1, _1);
		}
	}

	private IInnerUpgradeItemUIController GetItemCtrl(ConfigDataInnerPowerUnitInfo _1, int _1)
	{
		if (_1 == null)
		{
			return m_main.ItemReinforceCtrl;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null)
		{
			return null;
		}
		if (configDataInnerPowerInfo.AwakenUnit == _1)
		{
			return m_main.ItemAwakenCtrl;
		}
		return (CharacterInnerUIUtil.GetInnerPowerBranch(_1, _1) switch
		{
			InnerPowerBranch.InnerPowerBranch_Support1 => m_branch1.ItemCtrls, 
			InnerPowerBranch.InnerPowerBranch_Main => m_main.ItemCtrls, 
			_ => m_branch2.ItemCtrls, 
		}).Find((InnerUpgradeItemUIController innerUpgradeItemUIController) => innerUpgradeItemUIController.InnerInfo == _1);
	}

	private InnerUpgradeDItemUIController GetItemCtrl(InnerPowerSkillInfo _1, int _1)
	{
		InnerUpgradeDItemUIController result = null;
		if (m_branch1.ItemCenterCtrl != null && m_branch1.ItemCenterCtrl.InnerSkillInfo == _1)
		{
			result = m_branch1.ItemCenterCtrl;
		}
		if (m_branch2.ItemCenterCtrl != null && m_branch2.ItemCenterCtrl.InnerSkillInfo == _1)
		{
			result = m_branch2.ItemCenterCtrl;
		}
		return result;
	}

	private void MoveToWorldPos(Vector3 _1, InnerMoveType _1, ScrollRect.MovementType _1)
	{
		RectTransform viewport = m_scroll.viewport;
		RectTransform content = m_scroll.content;
		m_scroll.movementType = _1;
		Vector3 vector = viewport.worldToLocalMatrix.MultiplyPoint(_1);
		float num = m_innerManViewLocalPos.x - vector.x;
		float num2 = content.anchoredPosition.x + num;
		if (Math.Abs(num) > 1f)
		{
			switch (_1)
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

	public void OnBeginDrag(PointerEventData _1)
	{
		if (EventOnBeginDrag != null)
		{
			EventOnBeginDrag();
		}
	}

	public void OnEndDrag(PointerEventData _1)
	{
		if (EventOnEndDrag != null)
		{
			EventOnEndDrag();
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (EventOnClickScrollBackground != null)
		{
			EventOnClickScrollBackground();
		}
	}

	private void OnItemClickCb(ENInnerPipeLineMaskType _1, object _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1, _1);
		}
	}
}
