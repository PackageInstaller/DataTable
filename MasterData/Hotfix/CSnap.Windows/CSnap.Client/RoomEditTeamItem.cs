using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoomEditTeamItem : AUIItemView
{
	[SerializeField]
	private MonoRoomEditTeamItem monoData;

	private ModelRoom _modelRoom;

	private ModelTroop _modelTroop;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoomEditTeamItem>();
		}
		if (_modelRoom == null)
		{
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		}
		if (_modelTroop == null)
		{
			_modelTroop = ModelFacade4All.GetModel<ModelTroop>();
		}
		monoData.btnSwitch.onClick.AddListener(OnButtonTroopClick);
		monoData.btnWarning.onClick.AddListener(OnButtonWarningClick);
	}

	protected override void OnClear()
	{
		base.OnClear();
		monoData.btnSwitch.onClick.RemoveListener(OnButtonTroopClick);
		monoData.btnWarning.onClick.RemoveListener(OnButtonWarningClick);
	}

	protected override void OnOpen()
	{
		Signals.Get<UpdateMatchTeamUserStateSignal>().AddListener(SetBtnTroopShow);
		Signals.Get<RefreshRoomWindowSignal>().AddListener(SetBtnTroopShow);
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(Refresh);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateMatchTeamUserStateSignal>().RemoveListener(SetBtnTroopShow);
		Signals.Get<RefreshRoomWindowSignal>().RemoveListener(SetBtnTroopShow);
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(Refresh);
	}

	public void Refresh()
	{
		TroopUserData curTroop = _modelTroop.GetCurTroop();
		bool flag = false;
		monoData.listTroop.Clear();
		for (int i = 0; i < 1; i++)
		{
			MonoRoleHeadCircleItem component = monoData.listTroop.AddListItem().GetComponent<MonoRoleHeadCircleItem>();
			if (!(component == null) && i < curTroop.aryTroopInfo.Length)
			{
				TroopMemberInfo troopMemberInfo = curTroop.aryTroopInfo[i];
				bool flag2 = troopMemberInfo.id == 0;
				UIUtils.SetActive(component.goEmpty, flag2);
				UIUtils.SetActive(component.goRole, !flag2);
				if (flag2)
				{
					flag = true;
				}
				else
				{
					RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(troopMemberInfo.id);
					UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, component.imgRoleIcon);
				}
				component.txtUserlv.SetText(IntToStringCache.ToStringCached(troopMemberInfo.level));
			}
		}
		bool flag3 = _modelTroop.CanEditTeam(showTips: false);
		monoData.btnWarning.gameObject.SetActive((flag3 & flag) && MonoSingleton<GuideManager>.Instance.IsGuideFinished(2) && MonoSingleton<GuideManager>.Instance.IsGuideFinished(3));
		SetBtnTroopShow();
	}

	public void SetBtnTroopShow(uint userid = 0u, int state = 0)
	{
		bool active = _modelTroop.CanEditTeam(showTips: false);
		monoData.btnSwitch.gameObject.SetActive(active);
	}

	public void SetBtnTroopShow(RoomWindowData roomData)
	{
		bool active = _modelTroop.CanEditTeam(showTips: false);
		monoData.btnSwitch.gameObject.SetActive(active);
	}

	private void RefreshWarningBtn()
	{
		bool flag = _modelTroop.CanEditTeam(showTips: false);
		TroopUserData curTroop = _modelTroop.GetCurTroop();
		bool flag2 = false;
		int i = 0;
		for (int num = curTroop.aryTroopInfo.Length; i < num; i++)
		{
			if (curTroop.aryTroopInfo[i].id == 0)
			{
				flag2 = true;
			}
		}
		monoData.btnWarning.gameObject.SetActive((flag & flag2) && MonoSingleton<GuideManager>.Instance.IsGuideFinished(2) && MonoSingleton<GuideManager>.Instance.IsGuideFinished(3));
	}

	private void OnButtonTroopClick()
	{
		_modelTroop.ShowEditTeamWindow(null, showTips: true);
	}

	private void OnButtonWarningClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(420uL, 104uL, 0, () =>
		{
			_modelTroop.ShowEditTeamWindow();
		}, null, null, null, 0uL, 434);
	}
}
