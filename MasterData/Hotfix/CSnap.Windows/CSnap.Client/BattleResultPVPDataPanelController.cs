using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleResultPVPDataPanelController : BattleResultBaseDataPanelController
{
	private const string AniName_ShowBDDetail_In = "Ani_BattleResultPVPDataPanelController_Switch_In";

	private const string AniName_ShowBDDetail_Out = "Ani_BattleResultPVPDataPanelController_Switch_Out";

	private MonoBattleResultPVPDataPanelController monoData;

	private bool isPveMode;

	private List<CommonTabData> m_dataList;

	private List<BattleResultPVPLDataItem> m_friendCamp;

	private List<BattleResultPVPRDataItem> m_enemyCamp;

	private ModelBattleSettle _modelBattleSettle;

	private BattleSettleData m_settleData;

	private eDisplaySettleDataStat cur_type;

	private eUserBtnType cur_btnType;

	private bool m_isEnemy;

	private int m_showIndex = -1;

	private bool showBDDetailContent;

	private uint timerToken;

	private bool m_showBD;

	private bool m_showCoin;

	private bool m_showTurret;

	private bool m_showPayload;

	private bool m_showRoundScore;

	private Animation ani_root;

	protected override void OnInit()
	{
		base.OnInit();
		InitView();
	}

	protected override void OnOpen()
	{
		ani_root.get_Item("Ani_BattleResultPVPDataPanelController_Switch_Out").time = 1f;
		ani_root.get_Item("Ani_BattleResultPVPDataPanelController_Switch_Out").enabled = true;
		ani_root.Sample();
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		GameModeConst gameModeConst = PbConfigManager.GetTables().TbGameModeConst.Get((int)_modelBattleSettle.CurGameMode);
		if (gameModeConst == null)
		{
			gameModeConst = PbConfigManager.GetTables().TbGameModeConst.Get(0);
		}
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get((int)_modelBattleSettle.CurGameMode);
		if (modeSceneConfig == null)
		{
			modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(0);
		}
		m_showCoin = gameModeConst.ModeEconomicSwitch;
		m_showRoundScore = modeSceneConfig.NumVictoryRounds > 1;
		switch (_modelBattleSettle.CurGameMode)
		{
		case EGameMode.GM_ARAM:
		case EGameMode.GM_ARAM_GUIDE1:
		case EGameMode.GM_ARAM_Rank:
			m_showBD = true;
			m_showTurret = true;
			m_showPayload = false;
			break;
		case EGameMode.GM_Payload:
			m_showBD = true;
			m_showTurret = false;
			m_showPayload = true;
			break;
		default:
			m_showBD = true;
			m_showTurret = false;
			m_showPayload = false;
			break;
		}
		UIUtils.SetActive(monoData.goTowerOwner, m_showTurret);
		UIUtils.SetActive(monoData.goTowerEnemy, m_showTurret);
		UIUtils.SetActive(monoData.goDargonL, m_showTurret);
		UIUtils.SetActive(monoData.goDargonR, m_showTurret);
		m_dataList.Clear();
		CommonTabData commonTabData = new CommonTabData(0, 12103uL);
		commonTabData.clickCbFunc = OnBtnPageSwitchClick;
		m_dataList.Add(commonTabData);
		if (m_showBD)
		{
			commonTabData = new CommonTabData(1, 12104uL);
			commonTabData.clickCbFunc = OnBtnPageSwitchClick;
			m_dataList.Add(commonTabData);
		}
		commonTabData = new CommonTabData(2, 12105uL);
		commonTabData.clickCbFunc = OnBtnPageSwitchClick;
		m_dataList.Add(commonTabData);
		monoData.scrollMenuTab.UpdateScrollView(m_dataList);
		OnBtnPageSwitchClick(0, isSelect: true);
		RefreshView(_modelBattleSettle.CurBattleData);
		switch (_modelBattleSettle.Source)
		{
		case eBattleSettleSource.GameOver:
			UIUtils.SetActive(monoData.btnThumbsUp.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnAddFriend.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnReport.gameObject, flag: true);
			UIUtils.SetActive(monoData.scrollMenuTab.gameObject, flag: true);
			break;
		case eBattleSettleSource.History:
			if (_modelBattleSettle.CurBattleData.isLocalSettleData)
			{
				UIUtils.SetActive(monoData.btnThumbsUp.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnAddFriend.gameObject, flag: true);
				UIUtils.SetActive(monoData.btnReport.gameObject, flag: true);
			}
			else
			{
				UIUtils.SetActive(monoData.btnThumbsUp.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnAddFriend.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnReport.gameObject, flag: false);
			}
			UIUtils.SetActive(monoData.scrollMenuTab.gameObject, flag: true);
			break;
		case eBattleSettleSource.OB:
			UIUtils.SetActive(monoData.btnThumbsUp.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnAddFriend.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnReport.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollMenuTab.gameObject, flag: false);
			break;
		}
		monoData.scrollMenuTab.SetSelect(0);
	}

	protected override void OnClose()
	{
		CancelBDContent(immediatly: true);
	}

	protected override void OnShow()
	{
		switch (_modelBattleSettle.Source)
		{
		case eBattleSettleSource.GameOver:
			BtnStatSwitchClick(eUserBtnType.ThumbsUp, force: true);
			break;
		case eBattleSettleSource.History:
			if (_modelBattleSettle.CurBattleData.isLocalSettleData)
			{
				BtnStatSwitchClick(eUserBtnType.AddFriend, force: true);
			}
			else
			{
				BtnStatSwitchClick(eUserBtnType.End, force: true);
			}
			break;
		default:
			BtnStatSwitchClick(eUserBtnType.End, force: true);
			break;
		}
	}

	protected override void OnHide()
	{
	}

	private void InitView()
	{
		if (m_dataList == null)
		{
			m_dataList = new List<CommonTabData>();
		}
		OnContentOutFinish();
	}

	private void RefreshView(BattleSettleData settleData)
	{
		m_settleData = settleData;
		if (isPveMode)
		{
			if (m_settleData.battleResult == eBattleResult.Victory)
			{
				monoData.txtBattleRes.SetText(635uL);
				monoData.txtBattleResShadow.SetText(12128uL);
			}
			else
			{
				monoData.txtBattleRes.SetText(636uL);
				monoData.txtBattleResShadow.SetText(12129uL);
			}
		}
		else
		{
			switch (m_settleData.battleResult)
			{
			case eBattleResult.Victory:
				monoData.txtBattleRes.SetText(146uL);
				monoData.txtBattleResShadow.SetText(12125uL);
				break;
			case eBattleResult.Defeat:
				monoData.txtBattleRes.SetText(147uL);
				monoData.txtBattleResShadow.SetText(12126uL);
				break;
			case eBattleResult.Draw:
				monoData.txtBattleRes.SetText(148uL);
				monoData.txtBattleResShadow.SetText(12127uL);
				break;
			}
		}
		RefreshFriendCampData(settleData.teamDatas, settleData.userDatas, settleData.ownerCamp);
		RefreshEnemyCampData(settleData.teamDatas, settleData.userDatas_enemy, settleData.ownerCamp);
	}

	private void RefreshFriendCampData(Dictionary<int, BattleTeamData> teamDatas, List<BattleUserData> userDatas, int ownerCamp)
	{
		m_friendCamp = new List<BattleResultPVPLDataItem>();
		monoData.listPlayer.IdleAll();
		teamDatas.TryGetValue(ownerCamp, out var value);
		if (userDatas == null && userDatas.Count == 0)
		{
			monoData.txtKillTurretOwner.SetText(IntToStringCache.ToStringCached(0));
			monoData.txtTotalKillOwner.SetText(IntToStringCache.ToStringCached(0));
			return;
		}
		int num = 0;
		long num2 = 0L;
		for (int i = 0; i < userDatas.Count; i++)
		{
			userDatas.get_Item(i).userStatistic.TryGetValue(9, out var value2);
			num += userDatas.get_Item(i).killNum;
			num2 += value2;
			if (monoData.listPlayer.AddListItem().TryGetComponent<BattleResultPVPLDataItem>(out var component))
			{
				component.SetSwitch(showBDDetailContent, m_showCoin, m_showPayload);
				component.SetData(value, userDatas.get_Item(i), i, isTeamate: true);
				component.ClickCallback = (int index) =>
				{
					OnClickPlayerCell(index, isEnemy: false);
				};
				component.SwichPage(cur_type);
				component.SwichBtnType(cur_btnType);
				m_friendCamp.Add(component);
			}
		}
		monoData.txtTotalKillOwner.SetText(IntToStringCache.ToStringCached(num));
		monoData.txtCoinMine.SetText(UIUtils.Num2Wan(num2));
		if (m_showTurret)
		{
			value.teamStatistic.TryGetValue(5, out var value3);
			value.teamStatistic.TryGetValue(10, out var value4);
			value.teamStatistic.TryGetValue(9, out var value5);
			monoData.txtKillTurretOwner.SetText(IntToStringCache.ToStringCached((int)value3));
			monoData.txtDargonBigL.SetText(IntToStringCache.ToStringCached((int)value4));
			monoData.txtDargonLittleL.SetText(IntToStringCache.ToStringCached((int)value5));
		}
		if (m_showPayload)
		{
			value.teamStatistic.TryGetValue(6, out var value6);
			float num3 = (float)value6 / 1000f;
			monoData.txtLeftMoveDis.SetText(num3.ToString("0.00"));
		}
		if (m_showRoundScore)
		{
			value.teamStatistic.TryGetValue(8, out var value7);
			string text = IntToStringCache.ToStringCached((int)value7);
			monoData.txtRoundScoreLeft.SetText(text);
		}
	}

	private void RefreshEnemyCampData(Dictionary<int, BattleTeamData> teamDatas, List<BattleUserData> userDatas, int ownerCamp)
	{
		m_enemyCamp = new List<BattleResultPVPRDataItem>();
		monoData.listPlayer2.IdleAll();
		if (teamDatas == null || userDatas == null)
		{
			return;
		}
		int num = 0;
		foreach (int key in teamDatas.Keys)
		{
			if (key != ownerCamp)
			{
				num = key;
			}
		}
		if (num == 0)
		{
			return;
		}
		teamDatas.TryGetValue(num, out var value);
		if (userDatas == null && userDatas.Count == 0)
		{
			monoData.txtKillTurretEnemy.SetText(IntToStringCache.ToStringCached(0));
			monoData.txtTotalKillEnemy.SetText(IntToStringCache.ToStringCached(0));
			return;
		}
		int num2 = 0;
		long num3 = 0L;
		for (int i = 0; i < userDatas.Count; i++)
		{
			userDatas.get_Item(i).userStatistic.TryGetValue(9, out var value2);
			num2 += userDatas.get_Item(i).killNum;
			num3 += value2;
			if (monoData.listPlayer2.AddListItem().TryGetComponent<BattleResultPVPRDataItem>(out var component))
			{
				component.SetSwitch(showBDDetailContent, m_showCoin, m_showPayload);
				component.SetData(value, userDatas.get_Item(i), i, isTeamate: false);
				component.ClickCallback = (int index) =>
				{
					OnClickPlayerCell(index, isEnemy: true);
				};
				component.SwichPage(cur_type);
				component.SwichBtnType(cur_btnType);
				m_enemyCamp.Add(component);
			}
		}
		monoData.txtTotalKillEnemy.SetText(IntToStringCache.ToStringCached(num2));
		monoData.txtCoinEnemy.SetText(UIUtils.Num2Wan(num3));
		if (m_showTurret)
		{
			value.teamStatistic.TryGetValue(5, out var value3);
			value.teamStatistic.TryGetValue(10, out var value4);
			value.teamStatistic.TryGetValue(9, out var value5);
			monoData.txtKillTurretEnemy.SetText(IntToStringCache.ToStringCached((int)value3));
			monoData.txtDargonBigR.SetText(IntToStringCache.ToStringCached((int)value4));
			monoData.txtDargonLittleR.SetText(IntToStringCache.ToStringCached((int)value5));
		}
		if (m_showPayload)
		{
			value.teamStatistic.TryGetValue(6, out var value6);
			float num4 = (float)value6 / 1000f;
			monoData.txtRightMoveDis.SetText(num4.ToString("0.00"));
		}
		if (m_showRoundScore)
		{
			value.teamStatistic.TryGetValue(8, out var value7);
			string text = IntToStringCache.ToStringCached((int)value7);
			monoData.txtRoundScoreRight.SetText(text);
		}
	}

	private void ShowBDDetailContent(int[] bdIds, int roleId)
	{
		if (!showBDDetailContent && ani_root != null)
		{
			ani_root.Play("Ani_BattleResultPVPDataPanelController_Switch_In");
		}
		showBDDetailContent = true;
		UIUtils.SetActive(monoData.contentBdDetail.gameObject, flag: true);
		foreach (BattleResultPVPLDataItem item in m_friendCamp)
		{
			item.SetBDSmall(showBDDetailContent);
		}
		foreach (BattleResultPVPRDataItem item2 in m_enemyCamp)
		{
			item2.SetBDSmall(showBDDetailContent);
		}
		monoData.listBdDetail.IdleAll();
		int num = bdIds[0];
		if (num == 0 && bdIds.Length == 1)
		{
			UIUtils.SetActive(monoData.grpDetailNone.gameObject, flag: true);
			return;
		}
		UIUtils.SetActive(monoData.grpDetailNone.gameObject, flag: false);
		if (num > 0)
		{
			GetBDDetailCell().SetData(num, roleId);
		}
		if (bdIds.Length <= 1)
		{
			return;
		}
		for (int i = 1; i < bdIds.Length; i++)
		{
			if (bdIds[i] > 0)
			{
				GetBDDetailCell().SetData(bdIds[i], roleId);
			}
		}
	}

	private BattleResultBDDetailCell GetBDDetailCell()
	{
		return monoData.listBdDetail.AddListItem().GetComponent<BattleResultBDDetailCell>();
	}

	private void OnBtnPageSwitchClick(int newIndex, bool isSelect)
	{
		if (!isSelect)
		{
			return;
		}
		eDisplaySettleDataStat eDisplaySettleDataStat2 = (cur_type = (eDisplaySettleDataStat)newIndex);
		bool flag = eDisplaySettleDataStat2 == eDisplaySettleDataStat.Overview;
		if (flag)
		{
			UIUtils.SetActive(monoData.goTitleCoinLeft, m_showCoin);
			UIUtils.SetActive(monoData.goTitleCoinRight, m_showCoin);
			UIUtils.SetActive(monoData.goTitleTimeLeft, m_showPayload);
			UIUtils.SetActive(monoData.goTitleTimeRight, m_showPayload);
			UIUtils.SetActive(monoData.goRoundScoreLeft, m_showRoundScore);
			UIUtils.SetActive(monoData.goRoundScoreRight, m_showRoundScore);
		}
		UIUtils.SetActive(monoData.goNormalTitle, flag);
		UIUtils.SetActive(monoData.goBtnTab, flag);
		UIUtils.SetActive(monoData.goBdTitle, eDisplaySettleDataStat2 == eDisplaySettleDataStat.BdData);
		UIUtils.SetActive(monoData.goAdvanceTitle, eDisplaySettleDataStat2 == eDisplaySettleDataStat.Advanced);
		if (m_friendCamp == null || m_enemyCamp == null)
		{
			return;
		}
		OnBtnCancelBDContentClick();
		foreach (BattleResultPVPLDataItem item in m_friendCamp)
		{
			item.SwichPage(eDisplaySettleDataStat2);
		}
		foreach (BattleResultPVPRDataItem item2 in m_enemyCamp)
		{
			item2.SwichPage(eDisplaySettleDataStat2);
		}
	}

	private void OnBtnThumsUpClick()
	{
		BtnStatSwitchClick(eUserBtnType.ThumbsUp);
	}

	private void OnBtnAddFriendClick()
	{
		BtnStatSwitchClick(eUserBtnType.AddFriend);
	}

	private void OnBtnReportClick()
	{
		BtnStatSwitchClick(eUserBtnType.Report);
	}

	private void BtnStatSwitchClick(eUserBtnType stat, bool force = false)
	{
		if (!force && cur_btnType == stat)
		{
			return;
		}
		cur_btnType = stat;
		monoData.btnThumbsUp.isGrey = cur_btnType == eUserBtnType.ThumbsUp;
		monoData.btnAddFriend.isGrey = cur_btnType == eUserBtnType.AddFriend;
		monoData.btnReport.isGrey = cur_btnType == eUserBtnType.Report;
		foreach (BattleResultPVPLDataItem item in m_friendCamp)
		{
			item.SwichBtnType(cur_btnType);
		}
		foreach (BattleResultPVPRDataItem item2 in m_enemyCamp)
		{
			item2.SwichBtnType(cur_btnType);
		}
	}

	private void OnClickPlayerCell(int index, bool isEnemy)
	{
		if (cur_type != eDisplaySettleDataStat.BdData || (m_showIndex == index && m_isEnemy == isEnemy))
		{
			return;
		}
		if (m_showIndex >= 0)
		{
			if (!m_isEnemy)
			{
				m_friendCamp.get_Item(m_showIndex).OnSelectChange(isSelect: false);
			}
			else
			{
				m_enemyCamp.get_Item(m_showIndex).OnSelectChange(isSelect: false);
			}
		}
		m_showIndex = index;
		m_isEnemy = isEnemy;
		if (!isEnemy)
		{
			m_friendCamp.get_Item(m_showIndex).OnSelectChange(isSelect: true);
		}
		else
		{
			m_enemyCamp.get_Item(m_showIndex).OnSelectChange(isSelect: true);
		}
		BattleUserData battleUserData = (isEnemy ? m_settleData.userDatas_enemy.get_Item(index) : m_settleData.userDatas.get_Item(index));
		int[] bdIds = battleUserData.bdIds;
		int mainRoleId = battleUserData.mainRoleId;
		ShowBDDetailContent(bdIds, mainRoleId);
	}

	private void OnBtnCancelBDContentClick()
	{
		CancelBDContent();
	}

	private void CancelBDContent(bool immediatly = false)
	{
		if (!showBDDetailContent)
		{
			return;
		}
		if (m_showIndex != -1)
		{
			if (!m_isEnemy)
			{
				m_friendCamp.get_Item(m_showIndex).OnSelectChange(isSelect: false);
			}
			else
			{
				m_enemyCamp.get_Item(m_showIndex).OnSelectChange(isSelect: false);
			}
			m_showIndex = -1;
		}
		showBDDetailContent = false;
		if (timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
		}
		if (immediatly)
		{
			ani_root.get_Item("Ani_BattleResultPVPDataPanelController_Switch_Out").time = 1f;
			ani_root.get_Item("Ani_BattleResultPVPDataPanelController_Switch_Out").enabled = true;
			ani_root.Sample();
			OnContentOutFinish();
		}
		else if (ani_root != null)
		{
			timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(OnContentOutFinish, ani_root, "Ani_BattleResultPVPDataPanelController_Switch_Out");
			ani_root.Play("Ani_BattleResultPVPDataPanelController_Switch_Out");
		}
	}

	private void OnContentOutFinish()
	{
		if (m_friendCamp != null)
		{
			foreach (BattleResultPVPLDataItem item in m_friendCamp)
			{
				item.SetBDSmall(showBDDetailContent);
			}
		}
		if (m_enemyCamp != null)
		{
			foreach (BattleResultPVPRDataItem item2 in m_enemyCamp)
			{
				item2.SetBDSmall(showBDDetailContent);
			}
		}
		UIUtils.SetActive(monoData.contentBdDetail.gameObject, flag: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultPVPDataPanelController>();
			ani_root = monoData.Root.GetComponent<Animation>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnThumbsUp.onClick.AddListener(OnBtnThumsUpClick);
		monoData.btnAddFriend.onClick.AddListener(OnBtnAddFriendClick);
		monoData.btnReport.onClick.AddListener(OnBtnReportClick);
		monoData.btnCancelBDContent.onClick.AddListener(OnBtnCancelBDContentClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnThumbsUp.onClick.RemoveListener(OnBtnThumsUpClick);
		monoData.btnAddFriend.onClick.RemoveListener(OnBtnAddFriendClick);
		monoData.btnReport.onClick.RemoveListener(OnBtnReportClick);
		monoData.btnCancelBDContent.onClick.RemoveListener(OnBtnCancelBDContentClick);
	}
}
