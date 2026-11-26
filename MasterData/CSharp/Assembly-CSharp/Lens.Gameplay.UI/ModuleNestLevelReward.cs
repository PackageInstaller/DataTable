using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleNestLevelReward : UIModule
{
	private TableComponent<CellRewardView> m_MainRewardTable;

	private List<RewardData> rewardDatas = new List<RewardData>();

	private int curLevelId;

	private LList m_RewardList;

	private LButton m_BtnRewardDetail;

	private List<GameObject> m_SignList = new List<GameObject>();

	public override void Created()
	{
		InitStaticUI();
		m_MainRewardTable = AddComponent<TableComponent<CellRewardView>>();
		SetBtnBossDetailListener(OnClickShowRewardInfo);
	}

	public override void Destroy()
	{
		ClearStaticUI();
	}

	public void Init(int levelId)
	{
		curLevelId = levelId;
		rewardDatas = DataUtil.ParseSimpleRewardConfig(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(levelId).mainReward);
		m_RewardList.onAddHandler = OnRewardAddCell;
		m_RewardList.totalCount = rewardDatas.Count;
		m_RewardList.ReloadData();
	}

	private void OnRewardAddCell(GameObject go, int index, bool isAnim)
	{
		CellRewardView cellRewardView = m_MainRewardTable.Spawn(go, index);
		int itemType = rewardDatas.get_Item(index).itemType;
		int itemId = rewardDatas.get_Item(index).itemId;
		cellRewardView.Refresh(itemType, itemId);
	}

	private void OnClickShowRewardInfo()
	{
		PageNestCoopRewardPreviewUIOptions pageNestCoopRewardPreviewUIOptions = new PageNestCoopRewardPreviewUIOptions();
		pageNestCoopRewardPreviewUIOptions.nestCoopLevelId = curLevelId;
		UIManager.Open("pageNestCoopRewardPreview", pageNestCoopRewardPreviewUIOptions);
	}

	private void InitStaticUI()
	{
		m_RewardList = bind.GetComponent<LList>("list_rewards");
		m_BtnRewardDetail = bind.GetComponent<LButton>("btn_icon");
		if (m_RewardList == null)
		{
			LogError("m_RewardList");
		}
		if (m_BtnRewardDetail == null)
		{
			LogError("m_BtnRewardDetail");
		}
	}

	private void ClearStaticUI()
	{
		m_RewardList = null;
		m_BtnRewardDetail = null;
	}

	private void SetBtnBossDetailListener(UnityAction action)
	{
		m_BtnRewardDetail?.onClick.AddListener(action);
	}

	private void LogError(string message)
	{
		MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", message, gameObject.name);
	}
}
