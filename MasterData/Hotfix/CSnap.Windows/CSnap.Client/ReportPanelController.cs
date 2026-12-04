#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using ProtoCsmsg;

namespace CSnap.Client;

public class ReportPanelController : APanelController
{
	private MonoReportPanelController monoData;

	private uint cur_userId;

	private string cur_userName = string.Empty;

	private int cur_teamId;

	private bool cur_isAi;

	private eReportSource cur_sourceId;

	private int cur_battleId;

	private uint cur_modeId;

	private uint cur_sceneId;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			InitView(Data as ReportPanelParam);
		}
	}

	protected override void OnClose()
	{
	}

	private void InitView(ReportPanelParam data)
	{
		cur_userId = data.userId;
		cur_userName = data.userName;
		cur_teamId = data.camp;
		cur_isAi = data.isAi;
		cur_sourceId = data.sourceId;
		cur_battleId = data.battleId;
		cur_modeId = data.modeId;
		cur_sceneId = data.mapId;
		LocalizationManager.Instance.TryGetLanguage(163uL, out var value);
		monoData.txtTitle.SetText(string.Format(value, data.userName));
		monoData.toggleUseAPlugIn.SetIsOn(isOn: false);
		monoData.toggleNicknameViolation.SetIsOn(isOn: false);
		monoData.toggleNegativePlay.SetIsOn(isOn: false);
		monoData.toggleChatViolation.SetIsOn(isOn: false);
		monoData.toggleOther.SetIsOn(isOn: false);
		monoData.inputContent.text = string.Empty;
		UIUtils.SetActive(monoData.toggleNegativePlay.gameObject, cur_sourceId == eReportSource.BattleSettle);
		UIUtils.SetActive(monoData.toggleChatViolation.gameObject, cur_sourceId != eReportSource.BattleSettle);
	}

	private void ClosePanel()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("ReportPanelController");
	}

	private void ReportUser()
	{
		eReportReason eReportReason2 = eReportReason.None;
		bool isOn = monoData.toggleUseAPlugIn.GetIsOn();
		bool isOn2 = monoData.toggleNicknameViolation.GetIsOn();
		bool isOn3 = monoData.toggleNegativePlay.GetIsOn();
		bool isOn4 = monoData.toggleOther.GetIsOn();
		bool isOn5 = monoData.toggleChatViolation.GetIsOn();
		if (isOn)
		{
			eReportReason2 |= eReportReason.UsePlugin;
		}
		if (isOn2)
		{
			eReportReason2 |= eReportReason.NickNameVio;
		}
		if (isOn3)
		{
			eReportReason2 |= eReportReason.NegativePlay;
		}
		if (isOn4)
		{
			eReportReason2 |= eReportReason.Other;
		}
		if (isOn5)
		{
			eReportReason2 |= eReportReason.ChatVio;
		}
		if (eReportReason2 == eReportReason.None)
		{
			return;
		}
		ClosePanel();
		ModelFacade4All.GetModel<ModelFriend>();
		ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
		if (model.CurBattleData.battleId != cur_battleId)
		{
			Log.Error($"[Report] 举报失败，battleId 与记录不符 : {cur_battleId}.");
			return;
		}
		ReportRoleInfo reportRoleInfo = null;
		reportRoleInfo = ((cur_teamId != model.CurBattleData.ownerCamp) ? GetRoleInfo(model.CurBattleData.userDatas_enemy, cur_userId) : GetRoleInfo(model.CurBattleData.userDatas, cur_userId));
		ReportRoleInfo roleInfo = null;
		if (model.CurBattleData.userDatas != null)
		{
			foreach (BattleUserData userData in model.CurBattleData.userDatas)
			{
				if (userData.isOwner)
				{
					roleInfo = GenRoleInfo(userData);
					break;
				}
			}
		}
		bool flag = GameModeUtils.IsPVEMode(model.CurGameMode);
		int targetTeamId = cur_battleId * 10 + cur_teamId;
		int teamId = cur_battleId * 10 + model.CurBattleData.ownerCamp;
		CS_ReportReq cS_ReportReq = GenericPool<CS_ReportReq>.Get();
		cS_ReportReq.BattleId = (uint)cur_battleId;
		cS_ReportReq.ModelId = cur_modeId;
		cS_ReportReq.SceneId = cur_sceneId;
		cS_ReportReq.IsPvp = !flag;
		cS_ReportReq.TargetUid = cur_userId;
		cS_ReportReq.TargetName = cur_userName;
		cS_ReportReq.TargetTeamId = (uint)targetTeamId;
		cS_ReportReq.TargetRoleInfo = reportRoleInfo;
		cS_ReportReq.TeamId = (uint)teamId;
		cS_ReportReq.RoleInfo = roleInfo;
		cS_ReportReq.ReportReason = (uint)eReportReason2;
		cS_ReportReq.ReportContent = monoData.inputContent.text;
		cS_ReportReq.IsAI = cur_isAi;
		NetManager.Instance.Send(cS_ReportReq);
		GenericPool<CS_ReportReq>.Release(cS_ReportReq, collectionCheck: false);
		Signals.Get<ReportSuccessSignal>().Dispatch(cur_userId);
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(160uL);
	}

	private ReportRoleInfo GetRoleInfo(List<BattleUserData> userDatas, uint uid)
	{
		if (userDatas == null || userDatas.Count == 0)
		{
			return null;
		}
		ReportRoleInfo result = null;
		foreach (BattleUserData userData in userDatas)
		{
			if (userData.userData.UserId == uid)
			{
				result = GenRoleInfo(userData);
				break;
			}
		}
		return result;
	}

	private ReportRoleInfo GenRoleInfo(BattleUserData userData)
	{
		ReportRoleInfo result = null;
		TroopMemberInfo troopMemberInfo = null;
		for (int i = 0; i < userData.roles.Length; i++)
		{
			if (userData.roles[i].id == userData.mainRoleId)
			{
				troopMemberInfo = userData.roles[i];
				result = GenericPool<ReportRoleInfo>.Get();
				result.RoleId = troopMemberInfo.id;
				result.Grade = troopMemberInfo.level;
				result.RoleSkinId = troopMemberInfo.skinId;
				result.WeaponSkinId = troopMemberInfo.weaponSkinId_1;
				return result;
			}
		}
		return result;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoReportPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(ClosePanel);
		monoData.btnReport.onClick.AddListener(ReportUser);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveAllListeners();
		monoData.btnReport.onClick.RemoveAllListeners();
	}
}
