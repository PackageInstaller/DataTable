using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AccumulateSelectCardMilestoneItemUIController : UIControllerBase
{
	public Action<ActivityParam> ActionOnReceiveReward;

	private ulong m_activityInstanceId;

	private ActivityParam m_param = new ActivityParam();

	private int m_itemIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_rewardButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_summonCountText;

	[AutoBind("./Item/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_ItemIcon;

	[AutoBind("./Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_ItemCountText;

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024xZD(m_activityInstanceId) : null) as ILBAccumulateSelectCardOperationalActivityBase;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardButton.AddClickListener(OnNodeRewardItemClick);
	}

	public void UpdateItem(ulong p1, int p2, int p3, int p4)
	{
		m_activityInstanceId = p1;
		m_param.P1 = 3;
		m_param.P2 = p2;
		m_param.P3 = p3;
		m_itemIndex = p4;
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = ActivityInfo._0024SJe(p3);
		CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(p4).DropId, out var p5);
		if (p5.Count > 0)
		{
			UIUtility.SetItemIcon(m_ItemIcon, p5.get_Item(0).m_itemId, p5.get_Item(0).m_type);
			m_ItemCountText.SetTextSafely(p5.get_Item(0).m_count.ToString());
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024sJe(p2);
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex >= p4)
		{
			m_stateCtrl.SetToUIStateExtra("Reached");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra((accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(p4).SelectCount > accumulateSelectCardPhaseInfo.PhaseSelectCardCount) ? "Normal" : "Receive");
		}
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip5);
		m_summonCountText.text = string.Format(format, accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(p4).SelectCount);
	}

	public void OnNodeRewardItemClick()
	{
		if (ActivityInfo == null)
		{
			return;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024sJe(m_param.P2);
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = ActivityInfo._0024SJe(m_param.P3);
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex >= m_itemIndex || accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(m_itemIndex).SelectCount > accumulateSelectCardPhaseInfo.PhaseSelectCardCount)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(m_itemIndex).DropId, out var p);
			if (p.Count > 0)
			{
				CommonUITask.Instance.ShowItemDescView(p.get_Item(0).m_type, p.get_Item(0).m_itemId, gameObject);
			}
		}
		else if (ActionOnReceiveReward != null)
		{
			ActionOnReceiveReward(m_param);
		}
	}
}
