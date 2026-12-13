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

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024vYD(m_activityInstanceId) : null) as ILBAccumulateSelectCardOperationalActivityBase;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardButton.AddClickListener(OnNodeRewardItemClick);
	}

	public void UpdateItem(ulong _1, int _1, int _1, int _1)
	{
		m_activityInstanceId = _1;
		m_param.P1 = 3;
		m_param.P2 = _1;
		m_param.P3 = _1;
		m_itemIndex = _1;
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = ActivityInfo._0024DIe(_1);
		CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(_1).DropId, out var _2);
		if (_2.Count > 0)
		{
			UIUtility.SetItemIcon(m_ItemIcon, _2.get_Item(0).m_itemId, _2.get_Item(0).m_type);
			m_ItemCountText.SetTextSafely(_2.get_Item(0).m_count.ToString());
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024dIe(_1);
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex >= _1)
		{
			m_stateCtrl.SetToUIStateExtra("Reached");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra((accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(_1).SelectCount > accumulateSelectCardPhaseInfo.PhaseSelectCardCount) ? "Normal" : "Receive");
		}
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip5);
		m_summonCountText.text = string.Format(format, accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(_1).SelectCount);
	}

	public void OnNodeRewardItemClick()
	{
		if (ActivityInfo == null)
		{
			return;
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024dIe(m_param.P2);
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = ActivityInfo._0024DIe(m_param.P3);
		if (accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex >= m_itemIndex || accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(m_itemIndex).SelectCount > accumulateSelectCardPhaseInfo.PhaseSelectCardCount)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(m_itemIndex).DropId, out var );
			if (.Count > 0)
			{
				CommonUITask.Instance.ShowItemDescView(.get_Item(0).m_type, .get_Item(0).m_itemId, gameObject);
			}
		}
		else if (ActionOnReceiveReward != null)
		{
			ActionOnReceiveReward(m_param);
		}
	}
}
