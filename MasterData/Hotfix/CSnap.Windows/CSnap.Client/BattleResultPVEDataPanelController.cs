using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class BattleResultPVEDataPanelController : BattleResultBaseDataPanelController
{
	private const string AniName_ShowBDDetail_In = "Ani_BattleResultPVEDataPanelController_Switch_In";

	private const string AniName_ShowBDDetail_Out = "Ani_BattleResultPVEDataPanelController_Switch_Out";

	private MonoBattleResultPVEDataPanelController monoData;

	private bool isPveMode = true;

	private List<CommonTabData> m_dataList;

	private List<BattleResultPVEDataItem> m_userItems;

	private ModelBattleSettle _modelBattleSettle;

	private BattleSettleData m_settleData;

	private eDisplaySettleDataStat cur_type;

	private eUserBtnType cur_btnType;

	private int m_showIndex = -1;

	private bool showBDDetailContent;

	private uint timerToken;

	private Animation ani_root;

	protected override void OnInit()
	{
		base.OnInit();
		InitView();
	}

	protected override void OnOpen()
	{
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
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
			UIUtils.SetActive(monoData.btnThumbsUp.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnAddFriend.gameObject, flag: true);
			UIUtils.SetActive(monoData.btnReport.gameObject, flag: true);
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
		OnBtnCancelBDContentClick();
	}

	protected override void OnShow()
	{
		switch (_modelBattleSettle.Source)
		{
		case eBattleSettleSource.GameOver:
			BtnStatSwitchClick(eUserBtnType.ThumbsUp, force: true);
			break;
		case eBattleSettleSource.History:
			BtnStatSwitchClick(eUserBtnType.AddFriend, force: true);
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
			CommonTabData item = new CommonTabData(0, 12103uL);
			m_dataList.Add(item);
			item = new CommonTabData(1, 12104uL);
			m_dataList.Add(item);
			item = new CommonTabData(2, 12105uL);
			m_dataList.Add(item);
			monoData.scrollMenuTab.SetSelectChangeCallback(OnBtnPageSwitchClick);
			monoData.scrollMenuTab.UpdateScrollView(m_dataList);
			OnBtnPageSwitchClick(-1, 0);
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
			}
			else
			{
				monoData.txtBattleRes.SetText(636uL);
			}
			RefreshContent_Stage();
		}
		else
		{
			switch (m_settleData.battleResult)
			{
			case eBattleResult.Victory:
				monoData.txtBattleRes.SetText(146uL);
				break;
			case eBattleResult.Defeat:
				monoData.txtBattleRes.SetText(147uL);
				break;
			case eBattleResult.Draw:
				monoData.txtBattleRes.SetText(148uL);
				break;
			}
		}
		RefreshCampData(settleData.teamDatas, settleData.userDatas, settleData.ownerCamp);
	}

	private void RefreshContent_Stage()
	{
		monoData.listStage.IdleAll();
		if (m_settleData.stageInfoList == null)
		{
			return;
		}
		int num = 0;
		foreach (BattleStageData stageInfo in m_settleData.stageInfoList)
		{
			monoData.listStage.AddListItem().GetComponent<BattleResultStageInfoItem>().SetData(stageInfo);
			if (stageInfo.isPass)
			{
				num += stageInfo.passTime;
			}
		}
		BattleResultStageInfoItem component = monoData.listStage.AddListItem().GetComponent<BattleResultStageInfoItem>();
		if (m_settleData.battleResult == eBattleResult.Victory)
		{
			component.SetTotalData(num);
		}
		else
		{
			component.SetTotalData(-1);
		}
	}

	private void RefreshCampData(Dictionary<int, BattleTeamData> teamDatas, List<BattleUserData> userDatas, int ownerCamp)
	{
		m_userItems = new List<BattleResultPVEDataItem>();
		monoData.listPlayer.IdleAll();
		teamDatas.TryGetValue(ownerCamp, out var value);
		for (int i = 0; i < userDatas.Count; i++)
		{
			if (monoData.listPlayer.AddListItem().TryGetComponent<BattleResultPVEDataItem>(out var component))
			{
				component.SetData(value, userDatas.get_Item(i), 0);
				component.ClickCallback = OnClickPlayerCell;
				component.SwichPage(cur_type);
				component.SwichBtnType(cur_btnType);
				m_userItems.Add(component);
			}
		}
	}

	private void ShowBDDetailContent(int[] bdIds, int roleId)
	{
		if (!showBDDetailContent && ani_root != null)
		{
			ani_root.Play("Ani_BattleResultPVEDataPanelController_Switch_In");
		}
		showBDDetailContent = true;
		UIUtils.SetActive(monoData.contentBdDetail.gameObject, flag: true);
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

	private void OnBtnPageSwitchClick(int old, int newIndex)
	{
		eDisplaySettleDataStat eDisplaySettleDataStat2 = (cur_type = (eDisplaySettleDataStat)newIndex);
		UIUtils.SetActive(monoData.goNormalTitle, eDisplaySettleDataStat2 == eDisplaySettleDataStat.Overview);
		UIUtils.SetActive(monoData.goBtnTab, eDisplaySettleDataStat2 == eDisplaySettleDataStat.Overview);
		UIUtils.SetActive(monoData.goBdTitle, eDisplaySettleDataStat2 == eDisplaySettleDataStat.BdData);
		UIUtils.SetActive(monoData.goAdvanceTitle, eDisplaySettleDataStat2 == eDisplaySettleDataStat.Advanced);
		if (m_userItems == null)
		{
			return;
		}
		OnBtnCancelBDContentClick();
		foreach (BattleResultPVEDataItem userItem in m_userItems)
		{
			userItem.SwichPage(eDisplaySettleDataStat2);
		}
	}

	private void OnBtnThumbsUpClick()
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
		foreach (BattleResultPVEDataItem userItem in m_userItems)
		{
			userItem.SwichBtnType(cur_btnType);
		}
	}

	private void OnClickPlayerCell(int index)
	{
		if (cur_type == eDisplaySettleDataStat.BdData && m_showIndex != index)
		{
			if (m_showIndex >= 0)
			{
				m_userItems.get_Item(m_showIndex).OnSelectChange(isSelect: false);
			}
			m_showIndex = index;
			m_userItems.get_Item(m_showIndex).OnSelectChange(isSelect: true);
			BattleUserData battleUserData = m_settleData.userDatas.get_Item(index);
			int[] bdIds = m_settleData.userDatas.get_Item(index).bdIds;
			int mainRoleId = battleUserData.mainRoleId;
			ShowBDDetailContent(bdIds, mainRoleId);
		}
	}

	private void OnBtnCancelBDContentClick()
	{
		if (showBDDetailContent)
		{
			if (m_showIndex != -1)
			{
				m_userItems.get_Item(m_showIndex).OnSelectChange(isSelect: false);
				m_showIndex = -1;
			}
			showBDDetailContent = false;
			if (timerToken != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			}
			if (ani_root != null)
			{
				timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(OnContentOutFinish, ani_root, "Ani_BattleResultPVEDataPanelController_Switch_Out");
				ani_root.Play("Ani_BattleResultPVEDataPanelController_Switch_Out");
			}
		}
	}

	private void OnContentOutFinish()
	{
		UIUtils.SetActive(monoData.contentBdDetail.gameObject, flag: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultPVEDataPanelController>();
			ani_root = monoData.Root.GetComponent<Animation>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnThumbsUp.onClick.AddListener(OnBtnThumbsUpClick);
		monoData.btnAddFriend.onClick.AddListener(OnBtnAddFriendClick);
		monoData.btnReport.onClick.AddListener(OnBtnReportClick);
		monoData.btnCancelBDContent.onClick.AddListener(OnBtnCancelBDContentClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnThumbsUp.onClick.RemoveListener(OnBtnThumbsUpClick);
		monoData.btnAddFriend.onClick.RemoveListener(OnBtnAddFriendClick);
		monoData.btnReport.onClick.RemoveListener(OnBtnReportClick);
		monoData.btnCancelBDContent.onClick.RemoveListener(OnBtnCancelBDContentClick);
	}
}
