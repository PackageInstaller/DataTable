using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRankReward : UIModule
{
	protected const string IMG_RANK_NUM_ICON = "img_rankNumIcon";

	protected const string TEXT_RANK = "text_rank";

	protected const string LIST_REWARDS = "list_rewards";

	protected const string GO_CUR_RANK = "go_curRank";

	protected const string IMG_RANK_ICON = "img_rankIcon";

	protected const string ACTIVE_GO_NUMBER = "active_goNumber";

	protected const string ACTIVE_LINE = "active_line";

	protected const string ACTIVE_GO_UN_SELECT_TEXT = "active_goUnSelectText";

	protected const string ACTIVE_GO_SELECT_TEXT = "active_goSelectText";

	protected const string ACTIVE_BG_UN_SELECT = "active_bgUnSelect";

	protected const string ACTIVE_BG_SELECT = "active_bgSelect";

	protected const string POS_CONTENT = "pos_content";

	protected const string ACTIVE_HEAD = "active_head";

	protected const string ACTIVE_HEADLOCK = "active_headlock";

	protected const string IMG_HEADLOCK = "img_headlock";

	protected const string TEXT_STAGE = "text_stage";

	protected LImageBinderWrap<string> m_imgRankNumIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textRank;

	protected LListBinderModuleWrap<CellRankRewardIconBag> m_listRewards;

	protected GameObjectBinderWrapBool m_goCurRank;

	protected LImageBinderWrap<string> m_imgRankIcon;

	protected GameObjectBinderWrapBool m_activeGoNumber;

	protected GameObjectBinderWrapBool m_activeLine;

	protected GameObjectBinderWrapBool m_activeGoUnSelectText;

	protected GameObjectBinderWrapBool m_activeGoSelectText;

	protected GameObjectBinderWrapBool m_activeBgUnSelect;

	protected GameObjectBinderWrapBool m_activeBgSelect;

	protected RectTransformBinderWrapVector3 m_posContent;

	protected GameObjectBinderWrapBool m_activeHead;

	protected GameObjectBinderWrapBool m_activeHeadlock;

	protected LImageBinderWrap<string> m_imgHeadlock;

	protected LTextMeshProUGUIBinderWrap<string> m_textStage;

	protected const string ANIM_CELL_RANK_REWARD = "anim_cellRankReward";

	protected Animator m_animCellRankReward;

	private List<RewardData> m_rewardList = new List<RewardData>();

	private bool m_hasRewardGet;

	private bool m_hasUnlock;

	private Action m_callBack;

	private bool m_hasInit;

	public bool hasRewardGet => m_hasRewardGet;

	public bool hasUnlock => m_hasUnlock;

	public bool canClaim
	{
		get
		{
			if (m_hasUnlock)
			{
				return !m_hasRewardGet;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animCellRankReward = bind.GetComponent<Animator>("anim_cellRankReward");
		m_imgRankNumIcon = new LImageBinderWrap<string>("img_rankNumIcon", bind);
		m_textRank = new LTextMeshProUGUIBinderWrap<string>("text_rank", bind);
		m_listRewards = new LListBinderModuleWrap<CellRankRewardIconBag>("list_rewards", bind, this);
		m_goCurRank = new GameObjectBinderWrapBool("go_curRank", bind);
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
		m_activeGoNumber = new GameObjectBinderWrapBool("active_goNumber", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_activeGoUnSelectText = new GameObjectBinderWrapBool("active_goUnSelectText", bind);
		m_activeGoSelectText = new GameObjectBinderWrapBool("active_goSelectText", bind);
		m_activeBgUnSelect = new GameObjectBinderWrapBool("active_bgUnSelect", bind);
		m_activeBgSelect = new GameObjectBinderWrapBool("active_bgSelect", bind);
		m_posContent = new RectTransformBinderWrapVector3("pos_content", bind);
		m_activeHead = new GameObjectBinderWrapBool("active_head", bind);
		m_activeHeadlock = new GameObjectBinderWrapBool("active_headlock", bind);
		m_imgHeadlock = new LImageBinderWrap<string>("img_headlock", bind);
		m_textStage = new LTextMeshProUGUIBinderWrap<string>("text_stage", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRewards.Dispose();
	}

	public GameObject GetRewardListObject()
	{
		LScrollView componentInChildren = gameObject.GetComponentInChildren<LScrollView>(includeInactive: true);
		if (!(componentInChildren != null))
		{
			return null;
		}
		return componentInChildren.gameObject;
	}

	public LButton GetFirstRewardSelectable()
	{
		LList lList = m_listRewards.bindData.obj as LList;
		if (lList == null || !lList.isLoaded || lList.IsFrameLoading())
		{
			return null;
		}
		TableComponent<CellRankRewardIconBag> moduleTable = m_listRewards.ModuleTable;
		if (moduleTable == null || !moduleTable.TryGetCell(0, out var cell) || cell.cellIconBag == null)
		{
			return null;
		}
		return cell.cellIconBag.bind.GetComponent<LButton>("btn_img_qualityBg");
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(int rank, int curRank, int historyMaxRank, bool hasRewardGet, Action callBack)
	{
		m_hasRewardGet = hasRewardGet;
		m_callBack = callBack;
		string[] array = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(rank).condition.Split("|");
		List<int> list = new List<int>(array.Length);
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		m_hasUnlock = historyMaxRank >= list.get_Item(1);
		int rewardRank = TDKiboDuelCompetitionRankTable.GetRewardRank(curRank);
		bool flag = rank == rewardRank;
		bool flag2 = rank == rewardRank - 1;
		bool flag3 = rank == TDKiboDuelCompetitionRewardTable.GetCount();
		m_activeLine.Value = !flag && !flag2 && !flag3;
		if (!flag)
		{
			m_textStage.Value = $"STAGE {rank}";
		}
		m_animCellRankReward.SetBool("current", flag);
		if (!m_hasInit)
		{
			if (rank > rewardRank)
			{
				m_posContent.Value = new Vector3(m_posContent.Value.x + 24f, m_posContent.Value.y, m_posContent.Value.z);
			}
			else if (rank < rewardRank)
			{
				m_posContent.Value = new Vector3(m_posContent.Value.x - 24f, m_posContent.Value.y, m_posContent.Value.z);
			}
			m_hasInit = true;
		}
		TDKiboDuelCompetitionReward data = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(rank);
		m_textRank.Value = data.name.value;
		TDKiboDuelCompetitionRank data2 = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(list.get_Item(1));
		m_imgRankIcon.Value = data2.icon[0];
		m_imgHeadlock.Value = data2.icon[0];
		m_activeHead.Value = m_hasUnlock;
		m_activeHeadlock.Value = !m_hasUnlock;
		m_imgRankNumIcon.Value = data2.numIcon[0];
		m_listRewards.SetOnAddAction(OnRefreshRankShowList);
		m_rewardList = DataUtil.ParseRewardConfig(data.reward);
		m_listRewards.Count = m_rewardList.Count;
		m_animCellRankReward.SetBool("show", value: true);
	}

	private void OnRefreshRankShowList(GameObject go, int index, bool isAnim, CellRankRewardIconBag cell)
	{
		if (m_rewardList == null)
		{
			return;
		}
		CellIconBag cellIconBag = cell.cellIconBag;
		int itemType = m_rewardList.get_Item(index).itemType;
		int itemId = m_rewardList.get_Item(index).itemId;
		string value = m_rewardList.get_Item(index).itemNum.ToString();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNumTxt", value);
		luaTable.Set("notShowAccess", value: true);
		if (!m_hasRewardGet)
		{
			if (m_hasUnlock)
			{
				cellIconBag.SetSelect(isSelect: true);
				luaTable.Set("callback", m_callBack);
			}
			cell.RefreshLockState(!m_hasUnlock);
		}
		else
		{
			cell.RefreshLockState(isLock: false);
			cellIconBag.SetSelect(isSelect: false);
			cellIconBag.SetReceiveActive(active: true);
		}
		cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
		luaTable.Dispose();
	}
}
