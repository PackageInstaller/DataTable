#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleResultPVEDataItem : AUIItemView
{
	private static int BDCount = 8;

	private MonoBattleResultPVEDataItem monoData;

	private UIButton btn_self;

	private ComUserNameItem userNameItem;

	private ModelBattleSettle modelBattleSettle;

	private BattleTeamData m_teamData;

	public BattleUserData m_userData;

	private int m_baseRoleId;

	private int m_index;

	private bool m_isTeamate;

	private eUserBtnType cur_btnType;

	private List<ComResultBDItemView> m_bdDataItem;

	private List<ComResultBDItemView> m_bdDataItem_small;

	public Action<int> ClickCallback;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultPVEDataItem>();
			btn_self = GetComponent<UIButton>();
			userNameItem = monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		btn_self.onClick.AddListener(OnClickItem);
		monoData.btnInteract.customOnClick = OnBtnInteractClick;
		monoData.btnRoleBD.onClick.AddListener(OnClickItem);
		Signals.Get<BattleSettleLikesNotifySignal>().AddListener(OnLikesChange);
		Signals.Get<ReportSuccessSignal>().AddListener(OnReportSuccess);
	}

	protected override void OnHide()
	{
		base.OnHide();
		btn_self.onClick.RemoveListener(OnClickItem);
		monoData.btnInteract.customOnClick = null;
		monoData.btnRoleBD.onClick.RemoveListener(OnClickItem);
		Signals.Get<BattleSettleLikesNotifySignal>().RemoveListener(OnLikesChange);
		Signals.Get<ReportSuccessSignal>().RemoveListener(OnReportSuccess);
	}

	public void SetData(BattleTeamData teamData, BattleUserData userData, int index)
	{
		m_teamData = teamData;
		m_userData = userData;
		m_index = index;
		if (modelBattleSettle == null)
		{
			modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		}
		InitCommonView();
	}

	public void SwichPage(eDisplaySettleDataStat stat)
	{
		switch (stat)
		{
		case eDisplaySettleDataStat.BdData:
			UIUtils.SetActive(monoData.txtGrade.gameObject, flag: false);
			UIUtils.SetActive(monoData.goPlayerData, flag: false);
			UIUtils.SetActive(monoData.goBDData, flag: true);
			UIUtils.SetActive(monoData.goAdvanceData, flag: false);
			InitBDData();
			break;
		case eDisplaySettleDataStat.Advanced:
			UIUtils.SetActive(monoData.txtGrade.gameObject, flag: false);
			UIUtils.SetActive(monoData.goPlayerData, flag: false);
			UIUtils.SetActive(monoData.goBDData, flag: false);
			UIUtils.SetActive(monoData.goAdvanceData, flag: true);
			InitAdvanceData();
			break;
		default:
			UIUtils.SetActive(monoData.txtGrade.gameObject, flag: true);
			UIUtils.SetActive(monoData.goPlayerData, flag: true);
			UIUtils.SetActive(monoData.goBDData, flag: false);
			UIUtils.SetActive(monoData.goAdvanceData, flag: false);
			InitOverview();
			break;
		}
	}

	public void SwichBtnType(eUserBtnType stat)
	{
		cur_btnType = stat;
		if (cur_btnType == eUserBtnType.End)
		{
			UIUtils.SetActive(monoData.btnInteract.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.txtThumsUp.gameObject, stat == eUserBtnType.ThumbsUp);
		UIUtils.SetActive(monoData.goThumsUp, stat == eUserBtnType.ThumbsUp);
		UIUtils.SetActive(monoData.goAddFriend, stat == eUserBtnType.AddFriend);
		UIUtils.SetActive(monoData.goReport, stat == eUserBtnType.Report);
		bool flag = true;
		bool flag2 = false;
		switch (stat)
		{
		case eUserBtnType.ThumbsUp:
			flag2 = m_userData.isOwner || m_userData.isLike || modelBattleSettle.Source == eBattleSettleSource.History;
			UIUtils.SetActive(monoData.txtThumsUp.gameObject, flag2);
			UIUtils.SetActive(monoData.goThumsUp, !flag2);
			if (flag2)
			{
				monoData.txtThumsUp.SetText(IntToStringCache.ToStringCached(m_userData.likes));
			}
			break;
		case eUserBtnType.AddFriend:
			if (m_userData.isOwner)
			{
				flag = false;
			}
			else if (ModelFacade4All.GetModel<ModelFriend>().CheckFriendType(m_userData.userData.UserId) == EFriendType.Friend)
			{
				flag = false;
			}
			else
			{
				flag2 = m_userData.isApply;
			}
			break;
		case eUserBtnType.Report:
			if (m_userData.isOwner)
			{
				flag = false;
			}
			else
			{
				flag2 = m_userData.isReport;
			}
			break;
		default:
			flag = false;
			break;
		}
		UIUtils.SetActive(monoData.btnInteract.gameObject, flag);
		if (flag)
		{
			monoData.btnInteract.isGrey = flag2;
		}
	}

	private void InitCommonView()
	{
		_ = m_userData.userData;
		monoData.imgBg.color = modelBattleSettle.GetColorByCamp(m_userData.isOwner, isTeamate: true);
		userNameItem.RefreshData(m_userData.userData);
		TowerRewardRes towerRewardRes = PbConfigManager.GetTables().TbTowerRewardRes.Get(m_userData.grade);
		if (towerRewardRes != null)
		{
			monoData.txtGrade.SetText((ulong)towerRewardRes.GName);
		}
		m_baseRoleId = 0;
		TroopMemberInfo troopMemberInfo = null;
		for (int i = 0; i < m_userData.roles.Length; i++)
		{
			if (m_userData.roles[i].id == m_userData.mainRoleId)
			{
				troopMemberInfo = m_userData.roles[i];
			}
		}
		if (troopMemberInfo == null)
		{
			Log.Error("[BattleSettle] roleData == null, " + m_userData.userData.UserName + " ！");
			return;
		}
		m_baseRoleId = troopMemberInfo.id;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(troopMemberInfo.id);
		if (roleBaseConfig == null)
		{
			Log.Error($"[BattleSettle] tbRoleBase is null, {troopMemberInfo.id} ！");
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			Log.Error($"[BattleSettle] tbRoleAvatar is null, {troopMemberInfo.id} ！");
		}
		UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgRole);
	}

	private void InitOverview()
	{
		monoData.txtKNum.SetText(IntToStringCache.ToStringCached(m_userData.killNum));
		monoData.txtDNum.SetText(IntToStringCache.ToStringCached(m_userData.deaths));
		monoData.txtANum.SetText(IntToStringCache.ToStringCached(m_userData.assists));
		SwichBtnType(cur_btnType);
	}

	private void InitBDData()
	{
		monoData.listNormalBD.IdleAll();
		if (m_bdDataItem == null)
		{
			m_bdDataItem = CollectionPool<List<ComResultBDItemView>, ComResultBDItemView>.Get();
			m_bdDataItem_small = CollectionPool<List<ComResultBDItemView>, ComResultBDItemView>.Get();
		}
		else
		{
			m_bdDataItem.Clear();
			m_bdDataItem_small.Clear();
		}
		if (m_userData.bdIds.Length != 0)
		{
			int num = m_userData.bdIds[0];
			if (num == 0)
			{
				UIUtils.SetActive(monoData.goRoleBD, flag: false);
			}
			else
			{
				UIUtils.SetActive(monoData.goRoleBD, flag: true);
				PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(num);
				if (passiveSkillGroup == null)
				{
					return;
				}
				if (passiveSkillGroup.SkillGroupIconID > 0)
				{
					UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgRoleBdIcon);
				}
				monoData.imgQuality.color = UIUtils.GetQualityColor(passiveSkillGroup.GradeLevel);
			}
			for (int i = 1; i < m_userData.bdIds.Length; i++)
			{
				ComResultBDItemView component = monoData.listNormalBD.AddListItem().GetComponent<ComResultBDItemView>();
				component.Refresh(m_userData.mainRoleId, m_userData.bdIds[i], showTips: false);
				component.ClickCallback = OnClickBDItem;
			}
		}
		int num2 = ((m_userData.bdIds != null) ? (m_userData.bdIds.Length - 1) : 0);
		if (num2 < BDCount)
		{
			for (int j = num2; j < BDCount; j++)
			{
				ComResultBDItemView component2 = monoData.listNormalBD.AddListItem().GetComponent<ComResultBDItemView>();
				component2.Refresh(0, 0, showTips: false);
				component2.ClickCallback = OnClickBDItem;
			}
		}
	}

	private void InitAdvanceData()
	{
		long dicValue = GetDicValue(m_userData.battleStatistic, 4);
		long dicValue2 = GetDicValue(m_teamData.totalUserStatistic, 4);
		float num = ((dicValue2 == 0L) ? 0f : ((float)dicValue / (float)dicValue2));
		long dicValue3 = GetDicValue(m_userData.battleStatistic, 6);
		long dicValue4 = GetDicValue(m_teamData.totalUserStatistic, 6);
		float num2 = ((dicValue4 == 0L) ? 0f : ((float)dicValue3 / (float)dicValue4));
		long dicValue5 = GetDicValue(m_userData.battleStatistic, 30);
		long dicValue6 = GetDicValue(m_teamData.totalUserStatistic, 30);
		float num3 = ((dicValue6 == 0L) ? 0f : ((float)dicValue5 / (float)dicValue6));
		monoData.txtAttack.text = UIUtils.Num2Wan(dicValue);
		monoData.sliderAttack.value = num;
		monoData.txtAttackPer.text = (num * 100f).ToString("F1") + "%";
		monoData.txtBearDamage.text = UIUtils.Num2Wan(dicValue3);
		monoData.sliderBearDamage.value = num2;
		monoData.txtBearDamagePer.text = (num2 * 100f).ToString("F1") + "%";
		monoData.txtRescue.text = UIUtils.Num2Wan(dicValue5);
		monoData.sliderRescue.value = num3;
		monoData.txtRescuePer.text = (num3 * 100f).ToString("F1") + "%";
	}

	private void RefreshRoleData(int roleId, GameObject root, Image img)
	{
		if (roleId == 0)
		{
			UIUtils.SetActive(root, flag: false);
			return;
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			Debug.LogError($"[BattleSettle] 配置异常 TbRoleBase：{roleId}");
			UIUtils.SetActive(root, flag: false);
			return;
		}
		RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
		if (roleAvatarConfig == null)
		{
			Debug.LogError($"[BattleSettle] 配置异常 TbRoleAvatar：{roleId}");
			UIUtils.SetActive(root, flag: false);
		}
		else
		{
			UIUtils.SetActive(root, flag: true);
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, img);
		}
	}

	public long GetDicValue(IDictionary<int, long> dic, int key)
	{
		if (dic == null)
		{
			return 0L;
		}
		if (dic.ContainsKey(key))
		{
			return dic.get_Item(key);
		}
		return 0L;
	}

	private void OnClickItem()
	{
		ClickCallback?.Invoke(m_index);
	}

	private void OnBtnInteractClick(bool isGrey)
	{
		if (isGrey)
		{
			return;
		}
		switch (cur_btnType)
		{
		case eUserBtnType.ThumbsUp:
			if (!m_userData.isLike)
			{
				ModelFacade4All.GetModel<ModelBattleSettle>().Req_SettlementLike(m_userData.userData.UserId, m_userData.isAi);
			}
			break;
		case eUserBtnType.AddFriend:
			if (!m_userData.isApply)
			{
				ModelFacade4All.GetModel<ModelFriend>().Req_ApplyFriend(m_userData.userData.UserId, m_userData.isAi);
				m_userData.isApply = true;
			}
			break;
		case eUserBtnType.Report:
			if (!m_userData.isReport)
			{
				ReportPanelParam param = new ReportPanelParam
				{
					userId = m_userData.userData.UserId,
					userName = UIUtils.ClientDisplayUserName(m_userData.userData.UserName),
					camp = m_userData.camp,
					isAi = m_userData.isAi,
					sourceId = eReportSource.BattleSettle,
					battleId = modelBattleSettle.CurBattleData.battleId,
					modeId = (uint)modelBattleSettle.CurBattleData.modeLobbyId,
					mapId = (uint)modelBattleSettle.CurBattleData.mapId
				};
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ReportPanelController", param);
			}
			break;
		}
		SwichBtnType(cur_btnType);
	}

	private void OnReportSuccess(ulong userId)
	{
		if (m_userData.userData.UserId == userId)
		{
			m_userData.isReport = true;
			SwichBtnType(cur_btnType);
		}
	}

	private void OnClickRoleBD()
	{
		if (m_userData.bdIds != null && m_userData.bdIds[0] > 0)
		{
			ClickCallback?.Invoke(m_index);
		}
	}

	private void OnClickBDItem(int bdId)
	{
		ClickCallback?.Invoke(m_index);
	}

	public void OnSelectChange(bool isSelect)
	{
		if (isSelect)
		{
			Color color = monoData.imgBg.color;
			color.a = 0.6f;
			monoData.imgBg.color = color;
		}
		else
		{
			Color color2 = monoData.imgBg.color;
			color2.a = 0.2f;
			monoData.imgBg.color = color2;
		}
	}

	private void OnLikesChange(ulong targetUserId, string userName, int count)
	{
		if (m_userData != null && m_userData.userData.UserId == targetUserId)
		{
			SwichBtnType(cur_btnType);
			if (m_userData.isOwner && userName != null)
			{
				LocalizationManager.Instance.TryGetLanguage(151uL, out var value);
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(value, userName));
			}
		}
	}
}
