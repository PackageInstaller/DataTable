using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class LobbyRoleLabelItemViewUI : AUIItemView
{
	[SerializeField]
	private Button button_add_role;

	[SerializeField]
	private Transform remain_role;

	[SerializeField]
	private Image image_attributes;

	[SerializeField]
	private Image image_team_leader;

	[SerializeField]
	private UITextMeshPro text_role_name;

	[SerializeField]
	private RoleGradeItemView roleGradeItemView;

	[SerializeField]
	private Button button_label;

	[SerializeField]
	private Button button_switch_over;

	[SerializeField]
	private Transform img_information;

	[SerializeField]
	private UITextMeshPro text_empty_num;

	[SerializeField]
	private UITextMeshPro text_lobby_rank;

	[SerializeField]
	private Image img_empty_frame;

	[SerializeField]
	private Image img_empty_content;

	[SerializeField]
	private Image img_team_bg;

	[SerializeField]
	private UITextMeshPro text_team_index;

	[SerializeField]
	private Transform trans_tagNum;

	[SerializeField]
	private GameObject go_RoleInfo;

	private float m_btnSwitchDuration;

	private bool m_bUpdateBtnDuration;

	private string colorYellow = "fffbb2";

	private string colorBlue = "e0fcff";

	public int roleId { get; private set; }

	public int memberIndex { get; private set; }

	protected override void OnOpen()
	{
		button_add_role.onClick.AddListener(OnButtonRoleAddClick);
		button_switch_over.onClick.AddListener(OnButtonSwitchOverClick);
		button_label.onClick.AddListener(OnButtonRoleLabelClick);
		Signals.Get<RoleLabelBtnAddClickSignal>().AddListener(BtnAddClickSignal);
		Signals.Get<RoleLabelBtnLabelClickSignal>().AddListener(BtnLabelClickSignal);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().AddListener(BtnSwitchClickSignal);
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		button_add_role.onClick.RemoveListener(OnButtonRoleAddClick);
		button_switch_over.onClick.RemoveListener(OnButtonSwitchOverClick);
		button_label.onClick.RemoveListener(OnButtonRoleLabelClick);
		Signals.Get<RoleLabelBtnAddClickSignal>().RemoveListener(BtnAddClickSignal);
		Signals.Get<RoleLabelBtnLabelClickSignal>().RemoveListener(BtnLabelClickSignal);
		Signals.Get<RoleLabelBtnSwitchClickSignal>().RemoveListener(BtnSwitchClickSignal);
	}

	public virtual void Refresh(int roleId, int index, int troopIndex, FormationCamera tbCamera)
	{
		this.roleId = roleId;
		if (this.roleId == 0)
		{
			button_add_role.gameObject.SetActive(value: true);
			remain_role.gameObject.SetActive(value: false);
			memberIndex = index;
			text_empty_num.SetText($"0{index + 1}");
			UIUtils.SetImageColor(img_empty_frame, (index == 0) ? colorYellow : colorBlue);
			UIUtils.SetImageColor(img_empty_content, (index == 0) ? colorYellow : colorBlue);
		}
		else
		{
			button_add_role.gameObject.SetActive(value: false);
			remain_role.gameObject.SetActive(value: true);
			TroopUserData troop = ModelFacade4All.GetModel<ModelTroop>().GetTroop(troopIndex);
			ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var _);
			memberIndex = troop.IndexOf(this.roleId);
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(this.roleId);
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			text_role_name.SetText((ulong)roleBaseConfig.Name.Value);
			roleGradeItemView.Refresh(troop.aryTroopInfo[memberIndex].level);
			text_lobby_rank.SetText($"LV.{troop.aryTroopInfo[memberIndex].level}");
			UIUtils.SetImageAsync(roleType.TypeIcon, image_attributes);
			bool flag = memberIndex == 0;
			UIUtils.SetImageAsync(flag ? 514 : 515, img_team_bg);
			text_team_index.SetText(IntToStringCache.ToStringCached(memberIndex + 1));
			int num = (flag ? 40 : 0);
			trans_tagNum.localPosition = new Vector3(trans_tagNum.localPosition.x, 480f - tbCamera.Position[1] + (float)num, trans_tagNum.localPosition.z);
		}
		button_switch_over.gameObject.SetActive(value: false);
		transform.localPosition = new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]);
	}

	public virtual void Refresh(int roleId, int memberIndex, FormationCamera tbCamera)
	{
		this.roleId = roleId;
		if (this.roleId == 0)
		{
			button_add_role.gameObject.SetActive(value: true);
			remain_role.gameObject.SetActive(value: false);
			text_empty_num.SetText($"0{memberIndex + 1}");
			UIUtils.SetImageColor(img_empty_frame, (memberIndex == 0) ? colorYellow : colorBlue);
			UIUtils.SetImageColor(img_empty_content, (memberIndex == 0) ? colorYellow : colorBlue);
		}
		else
		{
			button_add_role.gameObject.SetActive(value: false);
			remain_role.gameObject.SetActive(value: true);
			if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role))
			{
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(this.roleId);
				RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
				text_role_name.SetText((ulong)roleBaseConfig.Name.Value);
				roleGradeItemView.Refresh(role.grade);
				text_lobby_rank.SetText($"LV.{role.grade}");
				UIUtils.SetImageAsync(roleType.TypeIcon, image_attributes);
				bool flag = memberIndex == 0;
				UIUtils.SetImageAsync(flag ? 514 : 515, img_team_bg);
				text_team_index.SetText(IntToStringCache.ToStringCached(memberIndex + 1));
				int num = (flag ? 40 : 0);
				trans_tagNum.localPosition = new Vector3(trans_tagNum.localPosition.x, 460f - tbCamera.Position[1] + (float)num, trans_tagNum.localPosition.z);
			}
		}
		button_switch_over.gameObject.SetActive(value: false);
		transform.localPosition = new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]);
	}

	public void ShowTag(bool isShow)
	{
		trans_tagNum.gameObject.SetActive(isShow);
	}

	public void ShowNameBillboard(bool isShow)
	{
		img_information.gameObject.SetActive((roleId != 0) & isShow);
	}

	public void ShowRoleInfo(bool isShow)
	{
		go_RoleInfo.SetActive((roleId != 0) & isShow);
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
	}

	private void BtnSwitchClickSignal(int roleId)
	{
		button_add_role.gameObject.SetActive(value: false);
		remain_role.gameObject.SetActive(value: false);
	}

	protected virtual void OnButtonRoleAddClick()
	{
		if (ModelFacade4Lobby.GetModel<ModelRoom>().GetBattleTeam().teamState == E_Battle_Team_State.MatchedBattleWaitingStart)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(621uL);
			return;
		}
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

	protected override void OnUpdate()
	{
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
