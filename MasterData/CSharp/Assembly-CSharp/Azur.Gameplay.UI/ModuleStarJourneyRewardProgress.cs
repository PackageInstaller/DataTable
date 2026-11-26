using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleStarJourneyRewardProgress : UIModule, IModuleEventSystem<EStarJourenyTask>, IUISystem
{
	private struct CellProgressNode
	{
		public int pointRewardId;

		public int curProgress;

		public int curMax;

		public int markMax;

		public JourneyStarState state;

		public bool isinCurProgress;
	}

	protected const string LIST_REWARD = "list_reward";

	protected const string TXT_CURRENT = "txt_current";

	protected const string TXT_MAX = "txt_max";

	protected const string TXT_TITLE = "txt_Title";

	protected const string POS_IMG_ICON = "pos_imgIcon";

	protected LListBinderModuleWrap<CellStarProgressNode> m_listReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMax;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected RectTransform m_rectImgIcon;

	private const int ITEMID = 911000;

	private readonly Dictionary<int, CellStarProgressNode> cellStarNodeCells = new Dictionary<int, CellStarProgressNode>();

	private List<CellProgressNode> rewardNodes = new List<CellProgressNode>();

	private int totalMaxPoint;

	private bool hasOpenSoul;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listReward = new LListBinderModuleWrap<CellStarProgressNode>("list_reward", bind, this);
		m_txtCurrent = new LTextMeshProUGUIBinderWrap<string>("txt_current", bind);
		m_txtMax = new LTextMeshProUGUIBinderWrap<string>("txt_max", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_rectImgIcon = bind.GetComponent<RectTransform>("pos_imgIcon");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_listReward.SetOnAddAction(OnGenerateReward);
	}

	public void InitData()
	{
		m_txtTitle.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(911000).name.value;
		int curPointReward = StoreManager.GetStore<JourneyStore>().GetCurPointReward();
		TDJourneyPointRewardTable instance = TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance();
		rewardNodes.Clear();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, TDJourneyPointReward> item2 in instance)
		{
			CellProgressNode item = default;
			num = item2.Value.point - num2;
			num3 = ((curPointReward > item2.Value.point) ? num : (curPointReward - num2));
			num2 = item2.Value.point;
			item.pointRewardId = item2.Key;
			item.curProgress = ((num3 > 0) ? num3 : 0);
			item.curMax = num;
			item.markMax = item2.Value.point;
			item.isinCurProgress = num3 > 0 && num3 < num;
			if (num3 == num)
			{
				bool flag = StoreManager.GetStore<JourneyStore>().GetAllPointRewarded().Contains(item2.Key);
				item.state = ((!flag) ? JourneyStarState.Reward : JourneyStarState.Complete);
			}
			else
			{
				item.state = JourneyStarState.Normal;
			}
			rewardNodes.Add(item);
		}
		totalMaxPoint = num2;
		m_listReward.Count = rewardNodes.Count;
	}

	public void SetProgressValue(float value)
	{
		int num = Mathf.FloorToInt(value);
		if (num < 0)
		{
			num = 0;
		}
		if (totalMaxPoint > 0 && num > totalMaxPoint)
		{
			num = totalMaxPoint;
		}
		m_txtCurrent.Value = ((totalMaxPoint > 0) ? Mathf.Min(num, totalMaxPoint).ToString() : num.ToString());
		m_txtMax.Value = "/" + totalMaxPoint;
	}

	public void SetHasOpenSoul(bool _hasOpenSoul)
	{
		hasOpenSoul = _hasOpenSoul;
		int count = m_listReward.Count;
		foreach (KeyValuePair<int, CellStarProgressNode> cellStarNodeCell in cellStarNodeCells)
		{
			if (cellStarNodeCell.Key >= 0 && cellStarNodeCell.Key < count && cellStarNodeCell.Value != null)
			{
				cellStarNodeCell.Value.SetHasOpenSoul(_hasOpenSoul);
			}
		}
	}

	private void OnGenerateReward(GameObject go, int index, bool isReload, CellStarProgressNode cell)
	{
		if (cell != null && index >= 0 && index < rewardNodes.Count)
		{
			TDJourneyPointReward data = TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetData(rewardNodes.get_Item(index).pointRewardId);
			RewardData rewardData = DataUtil.ParseRewardConfig(data.reward).get_Item(0);
			cell.InitData(rewardNodes.get_Item(index).curProgress, rewardNodes.get_Item(index).curMax, rewardNodes.get_Item(index).markMax, rewardNodes.get_Item(index).state, rewardData, rewardNodes.get_Item(index).isinCurProgress, data.isBigReward == 1);
			cell.SetHasOpenSoul(hasOpenSoul);
			cellStarNodeCells.set_Item(index, cell);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_listReward.Dispose();
	}

	public void OnModuleEvent(UIEntity sender, EStarJourenyTask eve, BaseModuleEventArgs args = null)
	{
		Emit(eve, args);
	}

	public Vector3 GetFinalPos()
	{
		return m_rectImgIcon.position;
	}
}
