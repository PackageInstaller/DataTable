using System;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using XInputTouch;
using cfg.common;

namespace CSnap.Client;

public class LobbyRoleLabelItemView : AUIItemView
{
	[SerializeField]
	private Transform button_add_role;

	[SerializeField]
	private Transform remain_role;

	[SerializeField]
	private SpriteRenderer image_attributes;

	[SerializeField]
	private SpriteRenderer image_team_leader;

	[SerializeField]
	private SceneTextMeshPro text_role_name;

	[SerializeField]
	private RoleGradeItemView roleGradeItemView;

	[SerializeField]
	private Transform button_label;

	[SerializeField]
	private Transform button_switch_over;

	private float m_btnSwitchDuration;

	private bool m_bUpdateBtnDuration;

	private int m_waitForNextFrame;

	private bool m_IsOverGui;

	public int roleId { get; private set; }

	public int memberIndex { get; private set; }

	private bool bInterActivate => m_waitForNextFrame > 1;

	protected override void OnOpen()
	{
		XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
		XInputTouchManager.OnTouchDown = (Action<XTouchInfo>)Delegate.Combine(XInputTouchManager.OnTouchDown, new Action<XTouchInfo>(OnScreenDown));
		Signals.Get<RoleLabelBtnAddClickSignal>().AddListener(BtnAddClickSignal);
		Signals.Get<RoleLabelBtnLabelClickSignal>().AddListener(BtnLabelClickSignal);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().AddListener(BtnSwitchClickSignal);
		m_waitForNextFrame = 0;
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		XInputTouchManager.OnTouchTap = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchTap, new Action<XTouchInfo>(OnScreenTap));
		XInputTouchManager.OnTouchDown = (Action<XTouchInfo>)Delegate.Remove(XInputTouchManager.OnTouchDown, new Action<XTouchInfo>(OnScreenDown));
		Signals.Get<RoleLabelBtnAddClickSignal>().RemoveListener(BtnAddClickSignal);
		Signals.Get<RoleLabelBtnLabelClickSignal>().RemoveListener(BtnLabelClickSignal);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().RemoveListener(BtnSwitchClickSignal);
		m_waitForNextFrame = 0;
	}

	public virtual void Refresh(int roleId, int index, int troopIndex, FormationCamera tbCamera)
	{
		this.roleId = roleId;
		if (this.roleId == 0)
		{
			button_add_role.gameObject.SetActive(value: true);
			remain_role.gameObject.SetActive(value: false);
			memberIndex = index;
		}
		else
		{
			button_add_role.gameObject.SetActive(value: false);
			remain_role.gameObject.SetActive(value: true);
			TroopUserData troop = ModelFacade4All.GetModel<ModelTroop>().GetTroop(troopIndex);
			memberIndex = troop.IndexOf(this.roleId);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(this.roleId);
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			image_team_leader.gameObject.SetActive(memberIndex == 0);
			text_role_name.SetText((ulong)roleBaseConfig.Name.Value);
			roleGradeItemView.Refresh(troop.aryTroopInfo[memberIndex].level);
			UIUtils.SetImageAsync(roleType.TypeIcon, image_attributes);
		}
		button_switch_over.gameObject.SetActive(value: false);
		transform.position = new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]);
		transform.localEulerAngles = new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]);
		transform.localScale = new Vector3(tbCamera.Scale[0], tbCamera.Scale[1], tbCamera.Scale[2]);
	}

	private void RefreshBtnSwitchDuration()
	{
		m_bUpdateBtnDuration = true;
		m_btnSwitchDuration = 0f;
	}

	private void BtnAddClickSignal(int troopIndex)
	{
		button_add_role.gameObject.SetActive(value: false);
		remain_role.gameObject.SetActive(value: false);
	}

	private void BtnLabelClickSignal(int roleId)
	{
		if (roleId == this.roleId && !button_switch_over.gameObject.activeSelf)
		{
			RefreshBtnSwitchDuration();
			button_switch_over.gameObject.SetActive(value: true);
		}
		else
		{
			button_switch_over.gameObject.SetActive(value: false);
		}
	}

	private void BtnSwitchClickSignal(int roleId)
	{
		button_add_role.gameObject.SetActive(value: false);
		remain_role.gameObject.SetActive(value: false);
	}

	protected virtual void OnButtonRoleAddClick()
	{
		button_add_role.gameObject.SetActive(value: false);
		remain_role.gameObject.SetActive(value: false);
		Signals.Get<RoleLabelBtnAddClickSignal>().Dispatch(memberIndex);
	}

	protected virtual void OnButtonRoleLabelClick()
	{
		Signals.Get<RoleLabelBtnLabelClickSignal>().Dispatch(roleId);
	}

	protected virtual void OnButtonSwitchOverClick()
	{
		button_add_role.gameObject.SetActive(value: false);
		remain_role.gameObject.SetActive(value: false);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().Dispatch(memberIndex);
	}

	private void OnScreenTap(XTouchInfo touch)
	{
		if (!m_IsOverGui && bInterActivate && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo, 1000f, 1 << UIUtils.s_LayerDefault))
		{
			if (hitInfo.collider.gameObject == button_add_role.gameObject)
			{
				OnButtonRoleAddClick();
			}
			else if (hitInfo.collider.gameObject == button_switch_over.gameObject)
			{
				OnButtonSwitchOverClick();
			}
			else if (hitInfo.collider.gameObject == button_label.gameObject)
			{
				OnButtonRoleLabelClick();
			}
		}
	}

	private void OnScreenDown(XTouchInfo touch)
	{
		m_IsOverGui = touch.IsOverGui;
		if (!m_IsOverGui)
		{
			m_waitForNextFrame = 0;
		}
	}

	protected override void OnUpdate()
	{
		if (!bInterActivate)
		{
			m_waitForNextFrame++;
		}
		if (m_bUpdateBtnDuration)
		{
			float deltaTime = Time.deltaTime;
			m_btnSwitchDuration += deltaTime;
			if (m_btnSwitchDuration >= 2f)
			{
				button_switch_over.gameObject.SetActive(value: false);
				m_bUpdateBtnDuration = false;
			}
		}
	}
}
