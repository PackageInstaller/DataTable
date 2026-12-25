using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AccumulateSelectCardPhaseUIController : UIControllerBase
{
	public Action<ActivityParam> ActionOnItemClick;

	private ulong m_activityInstanceId;

	private ActivityParam m_param = new ActivityParam();

	private GameObjectPool<AccumulateSelectCardMilestoneUIController> m_milestonePool = new GameObjectPool<AccumulateSelectCardMilestoneUIController>();

	private Dictionary<int, Transform> m_bannerPrefabDict = new Dictionary<int, Transform>();

	[AutoBind("./BGDummyRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bGDummyRoot;

	[AutoBind("./TitleGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./TitleGroup/StageGroup/Stage01/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./TitleGroup/StageGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_notOpenImage;

	[AutoBind("./TitleGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_phaseRewardStateCtrl;

	[AutoBind("./TitleGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_phaseRewardButton;

	[AutoBind("./TitleGroup/HeadImage/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_phaseRewardIcon;

	[AutoBind("./TitleGroup/HeadImage/Text (3)", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_phaseRewardCountText;

	[AutoBind("./ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_milestoneRoot;

	[AutoBind("./ProgressBar/BarGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_milestoneProto;

	[AutoBind("./TipText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bottomTipRoot;

	[AutoBind("./TipText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_bottomTipText;

	public ILBAccumulateSelectCardOperationalActivityBase ActivityInfo => ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024xZD(m_activityInstanceId) : null) as ILBAccumulateSelectCardOperationalActivityBase;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_milestonePool.Setup(m_milestoneProto, m_milestoneRoot);
		m_milestoneProto.SetActiveSafely(p2: false);
		m_phaseRewardButton.OnClick.AddListener(OnPhaseRewardClick);
	}

	public void UpdatePanel(ulong p1, int p2)
	{
		m_activityInstanceId = p1;
		m_param.P1 = 1;
		m_param.P2 = p2;
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = ActivityInfo._0024sJe(p2);
		if (accumulateSelectCardPhaseInfo == null)
		{
			return;
		}
		foreach (Transform value2 in m_bannerPrefabDict.Values)
		{
			value2.SetActiveSafely(p2: false);
		}
		if (m_bannerPrefabDict.ContainsKey(p2))
		{
			m_bannerPrefabDict.get_Item(p2).SetActiveSafely(p2: true);
		}
		else if (!string.IsNullOrEmpty(accumulateSelectCardPhaseInfo.ConfigData.BGImageResPath))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(accumulateSelectCardPhaseInfo.ConfigData.BGImageResPath);
			if (null != asset)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_bGDummyRoot.transform);
				m_bannerPrefabDict.set_Item(p2, gameObject.transform);
			}
		}
		string[] value = (from c in ConfigDataUtils._0024Shb(accumulateSelectCardPhaseInfo.ConfigData.DescStrKey)
			select c.ToString()).ToArray();
		m_titleText.text = string.Join(" ", value);
		List<AccumulateSelectCardPhaseInfo> list = ActivityInfo._0024RJe();
		int num = list.IndexOf(accumulateSelectCardPhaseInfo);
		bool flag;
		if (num <= 0)
		{
			flag = true;
		}
		else
		{
			AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo2 = list.get_Item(num - 1);
			flag = accumulateSelectCardPhaseInfo2.PhaseSelectCardCount >= accumulateSelectCardPhaseInfo2.ConfigData.PhaseMaxSelectCardCountGet();
		}
		if (flag)
		{
			m_notOpenImage.SetActiveSafely(p2: false);
			if (accumulateSelectCardPhaseInfo.PhaseSelectCardCount >= accumulateSelectCardPhaseInfo.ConfigData.PhaseMaxSelectCardCountGet())
			{
				m_bottomTipRoot.SetActiveSafely(p2: false);
			}
			else
			{
				m_bottomTipRoot.SetActiveSafely(p2: true);
				m_bottomTipText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip2);
			}
		}
		else
		{
			m_notOpenImage.SetActiveSafely(p2: true);
			m_bottomTipRoot.SetActiveSafely(p2: true);
			m_bottomTipText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip1);
		}
		DateTime dateTime = DateTime.MaxValue;
		if (list.Count > 0)
		{
			dateTime = ActivityInfo._0024TJe(list.get_Item(list.Count - 1).PhaseId);
		}
		if (GameStaticVar.playerContext.GetCurrServerTime() < dateTime)
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_AccumulateSelectCardPhaseTip3);
			m_timeText.text = string.Format(format, PhaseEndTimeStrGet());
		}
		else
		{
			m_timeText.text = string.Empty;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(accumulateSelectCardPhaseInfo.ConfigData.PhaseReward, out var p3);
		if (p3.Count > 0)
		{
			UIUtility.SetItemIcon(m_phaseRewardIcon, p3.get_Item(0).m_itemId, p3.get_Item(0).m_type);
			m_phaseRewardCountText.text = p3.get_Item(0).m_count.ToString();
		}
		if (ActivityInfo._0024rJe(m_param.P2, (AccumulateSelectCardReceiveRewardType)m_param.P1, out var p4))
		{
			m_phaseRewardStateCtrl.SetToUIStateExtra("Receive");
		}
		else
		{
			m_phaseRewardStateCtrl.SetToUIStateExtra((p4 == 15034) ? "Gray" : "Lock");
		}
		m_milestonePool.Deactive();
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in accumulateSelectCardPhaseInfo.MilestoneInfos)
		{
			AccumulateSelectCardMilestoneUIController accumulateSelectCardMilestoneUIController = m_milestonePool.Allocate();
			accumulateSelectCardMilestoneUIController.UpdateMilestone(m_activityInstanceId, p2, milestoneInfo.MilestoneId);
			accumulateSelectCardMilestoneUIController.ActionOnReceiveReward = (ActivityParam obj) =>
			{
				if (ActionOnItemClick != null)
				{
					ActionOnItemClick(obj);
				}
			};
		}
	}

	public void OnPhaseRewardClick()
	{
		if (ActivityInfo == null)
		{
			return;
		}
		if (ActivityInfo._0024rJe(m_param.P2, (AccumulateSelectCardReceiveRewardType)m_param.P1, out var _))
		{
			if (ActionOnItemClick != null)
			{
				ActionOnItemClick(m_param);
			}
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(ActivityInfo._0024sJe(m_param.P2).ConfigData.PhaseReward, out var p2);
		if (p2.Count > 0)
		{
			CommonUITask.Instance.ShowItemDescView(p2.get_Item(0).m_type, p2.get_Item(0).m_itemId, m_phaseRewardButton.gameObject);
		}
	}

	private string PhaseEndTimeStrGet()
	{
		DateTime dateTime = ActivityInfo._0024TJe(m_param.P2);
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day) + " {2:D2}:{3:D2}:{4:D2}", dateTime.Month, dateTime.Day, dateTime.TimeOfDay.Hours, dateTime.TimeOfDay.Minutes, dateTime.TimeOfDay.Seconds);
	}
}
