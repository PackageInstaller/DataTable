using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AccumulateSelectCardMilestoneUIController : UIControllerBase
{
	public Action<ActivityParam> ActionOnReceiveReward;

	private ulong m_activityInstanceId;

	private ActivityParam m_param = new ActivityParam();

	private GameObjectPool<AccumulateSelectCardMilestoneItemUIController> m_nodeItemPool = new GameObjectPool<AccumulateSelectCardMilestoneItemUIController>();

	private float[] m_progressBarNodeArray = new float[3] { 0.28f, 0.64f, 1f };

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_milestoneNodeRoot;

	[AutoBind("./Item/IconGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_milestoneNodeProto;

	[AutoBind("./Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Bar1/Slider", AutoBindAttribute.InitState.NotInit, false)]
	private Slider m_progressSlider;

	[AutoBind("./LockIcon", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_milestoneRewardStateCtrl;

	[AutoBind("./LockIcon", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_milestoneRewardButton;

	[AutoBind("./LockIcon/Item/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_milestoneRewardIcon;

	[AutoBind("./LockIcon/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_milestoneRewardCountText;

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024DTD(m_activityInstanceId) : null) as ILBAccumulateSelectCardOperationalActivityBase;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nodeItemPool.Setup(m_milestoneNodeProto, m_milestoneNodeRoot);
		m_milestoneNodeProto.SetActiveSafely(_1: false);
		m_milestoneRewardButton.OnClick.AddListener(OnMilestoneRewardClick);
	}

	public void UpdateMilestone(ulong _1, int _1, int _1)
	{
		m_activityInstanceId = _1;
		m_param.P1 = 2;
		m_param.P2 = _1;
		m_param.P3 = _1;
		AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = ActivityInfo._0024Rce(_1);
		m_titleText.text = ConfigDataUtils._0024kGb(accumulateSelectCardMilestoneInfo.ConfigData.DescStrKey);
		m_nodeItemPool.Deactive();
		for (int i = 0; i < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count; i++)
		{
			AccumulateSelectCardMilestoneItemUIController accumulateSelectCardMilestoneItemUIController = m_nodeItemPool.Allocate();
			accumulateSelectCardMilestoneItemUIController.UpdateItem(m_activityInstanceId, _1, accumulateSelectCardMilestoneInfo.MilestoneId, i);
			accumulateSelectCardMilestoneItemUIController.ActionOnReceiveReward = (ActivityParam obj) =>
			{
				if (ActionOnReceiveReward != null)
				{
					ActionOnReceiveReward(obj);
				}
			};
		}
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024rce(_1);
		int num = accumulateSelectCardPhaseInfo.MilestoneInfos.FindIndex((AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo3) => accumulateSelectCardMilestoneInfo3.MilestoneId == _1);
		int num2 = 0;
		if (num > 0)
		{
			AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo2 = accumulateSelectCardPhaseInfo.MilestoneInfos.get_Item(num - 1);
			num2 = accumulateSelectCardMilestoneInfo2.ConfigData.SelectCardRewards.get_Item(accumulateSelectCardMilestoneInfo2.ConfigData.SelectCardRewards.Count - 1).SelectCount;
		}
		RepeatedField<AccumulateSelectCardReward> selectCardRewards = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards;
		float num3 = 0f;
		for (int num4 = 0; num4 < selectCardRewards.Count; num4++)
		{
			float num5 = ProgressIntervalGetByIndex(num4);
			if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount >= selectCardRewards.get_Item(num4).SelectCount)
			{
				num3 += num5;
				continue;
			}
			if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount > num2)
			{
				num3 = ((num4 != 0) ? (num3 + (float)(accumulateSelectCardPhaseInfo.PhaseSelectCardCount - selectCardRewards.get_Item(num4 - 1).SelectCount) / (float)(selectCardRewards.get_Item(num4).SelectCount - selectCardRewards.get_Item(num4 - 1).SelectCount) * num5) : (num3 + (float)(accumulateSelectCardPhaseInfo.PhaseSelectCardCount - num2) / (float)(selectCardRewards.get_Item(num4).SelectCount - num2) * num5));
			}
			break;
		}
		m_progressSlider.value = Math.Min(num3, 1f);
		CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardMilestoneInfo.ConfigData.MilestoneReward, out var _2);
		if (_2.Count > 0)
		{
			UIUtility.SetItemIcon(m_milestoneRewardIcon, _2.get_Item(0).m_itemId, _2.get_Item(0).m_type);
			m_milestoneRewardCountText.SetTextSafely(_2.get_Item(0).m_count.ToString());
		}
		if (ActivityInfo._0024qce(m_param.P3, (AccumulateSelectCardReceiveRewardType)m_param.P1, out var _3))
		{
			m_milestoneRewardStateCtrl.SetToUIStateExtra("Receive");
		}
		else
		{
			m_milestoneRewardStateCtrl.SetToUIStateExtra((_3 == 15034) ? "Gray" : "Lock");
		}
	}

	public void OnMilestoneRewardClick()
	{
		if (ActivityInfo == null)
		{
			return;
		}
		if (ActivityInfo._0024qce(m_param.P3, (AccumulateSelectCardReceiveRewardType)m_param.P1, out var _))
		{
			if (ActionOnReceiveReward != null)
			{
				ActionOnReceiveReward(m_param);
			}
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(ActivityInfo._0024Rce(m_param.P3).ConfigData.MilestoneReward, out var _2);
		if (_2.Count > 0)
		{
			CommonUITask.Instance.ShowItemDescView(_2.get_Item(0).m_type, _2.get_Item(0).m_itemId, m_milestoneRewardButton.gameObject);
		}
	}

	private float ProgressIntervalGetByIndex(int _1)
	{
		if (_1 < 0 || _1 > m_progressBarNodeArray.Length - 1)
		{
			return 0f;
		}
		if (_1 == 0)
		{
			return m_progressBarNodeArray[0];
		}
		return m_progressBarNodeArray[_1] - m_progressBarNodeArray[_1 - 1];
	}
}
