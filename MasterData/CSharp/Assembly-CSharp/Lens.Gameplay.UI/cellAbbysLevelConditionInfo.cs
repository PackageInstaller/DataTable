using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellAbbysLevelConditionInfo : UIModule
{
	private const string TXT_TITLENAME = "txt_titleName";

	private const string LIST_STAR = "list_star";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleName;

	private LListBinderModuleWrap<CellEntrustDungeonCondition> m_listStar;

	private Color32 conditionFinishColor = new Color32(246, 216, 101, byte.MaxValue);

	private Color32 conditionUnFinishColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 178);

	private TDAbbysLevel m_levelConfig;

	private AbbysLevelItemData m_protoData;

	private int m_starNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitleName = new LTextMeshProUGUIBinderWrap<string>("txt_titleName", bind);
		m_listStar = new LListBinderModuleWrap<CellEntrustDungeonCondition>("list_star", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_listStar.SetOnAddAction(RefreshCell);
	}

	private void RefreshCell(GameObject obj, int index, bool flag, CellEntrustDungeonCondition cell)
	{
		bool flag2 = m_protoData != null && IsStarCompleted(m_starNum, index);
		cell.Refresh2(m_levelConfig.challengeDes.get_Item(index).value, flag2, 0, flag2 ? conditionFinishColor : conditionUnFinishColor);
	}

	private bool IsStarCompleted(int starNum, int index)
	{
		return (starNum & (1 << index)) != 0;
	}

	public void OnRefreshUI(TDAbbysLevel levelConfig, AbbysLevelItemData protoData)
	{
		if (protoData != null && protoData.taskTagsLists != null)
		{
			int num = 0;
			for (int i = 0; i < protoData.taskTagsLists.Count; i++)
			{
				ChallengeTaskNode challengeTaskNode = protoData.taskTagsLists.get_Item(i);
				num |= ((challengeTaskNode.status == ChallengeTaskStatus.ChallengeTaskStatusCompleted) ? (1 << i) : 0);
			}
			m_starNum = num;
		}
		m_levelConfig = levelConfig;
		m_protoData = protoData;
		m_listStar.Count = levelConfig.challengeDes.Count;
	}
}
