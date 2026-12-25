using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuChallengePanelItemUIController : UIControllerBase
{
	private GameObjectPool<OPATJianghuChallengePanelRewardItemUIController> m_itemPool = new GameObjectPool<OPATJianghuChallengePanelRewardItemUIController>();

	private List<Text> m_titleTextList = new List<Text>();

	private ConfigDataCliqueChallengeSMatchChallengeInfo m_sMatchInfo;

	private ILBOperationalActivityBase m_activityInfo;

	private DateTime m_startTime = DateTime.MinValue;

	private DateTime m_endTime = DateTime.MinValue;

	private float m_timeTicker;

	private int m_storyId;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleRoot;

	[AutoBind("./Title/BGImage/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./ProgressBarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardInfoGroup;

	[AutoBind("./ProgressBarGroup/Text/Text03", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_compAchieveCountText;

	[AutoBind("./ProgressBarGroup/Text/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./ProgressBarGroup/Group01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./ProgressBarGroup/Group01/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./ProgressBarGroup/BarRoot/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardProcessImage;

	[AutoBind("./ProgressBarGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoButton;

	[AutoBind("./ChallengeEndMask", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./ChallengeEndMask/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTipText;

	public event Action EventOnGotoButtonClick;

	public event Action EventOnRefreshRedPoint;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<OPATJianghuChallengePanelRewardItemUIController>(m_rewardItemObj);
		m_itemPool.Setup(m_rewardItemObj, m_rewardRoot);
		m_rewardItemObj.SetActiveSafely(p2: false);
		SetButtonClickListener("m_gotoButton", OnGotoButtonClick);
		m_titleTextList.Clear();
		foreach (GameObject child in m_titleRoot.GetChildren())
		{
			Text component = child.GetComponent<Text>();
			if (component != null)
			{
				m_titleTextList.Add(component);
			}
		}
	}

	public void UpdateItem(int p1, ConfigDataCliqueChallengeSMatchChallengeInfo p2, ILBOperationalActivityBase p3)
	{
		m_sMatchInfo = p2;
		m_storyId = p1;
		m_activityInfo = p3;
		if (p2 == null)
		{
			m_stateController.SetToUIStateExtra("Close");
			return;
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
		m_titleText.SetTextSafely(configDataCliqueChallengeCliqueInfo.Name);
		for (int i = 0; i < m_titleTextList.Count; i++)
		{
			if (i < configDataCliqueChallengeCliqueInfo.Name.Length)
			{
				m_titleTextList.get_Item(i).SetTextSafely(configDataCliqueChallengeCliqueInfo.Name.get_Chars(i).ToString());
				m_titleTextList.get_Item(i).SetActiveSafely(p2: true);
			}
			else
			{
				m_titleTextList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		m_bgImage.sprite = AssetUtility.GetSprite(m_sMatchInfo.BgImage);
		int num = 0;
		foreach (int challengeAchievementId in p2.ChallengeAchievementIds)
		{
			if (GameStaticVar.gamePlayer._0024yKd(challengeAchievementId))
			{
				num++;
			}
		}
		m_compAchieveCountText.SetTextSafely(num);
		UpdateReward();
		InitTimeInfo();
		UpdateTime();
	}

	private void InitTimeInfo()
	{
		m_startTime = DateTime.MinValue;
		m_endTime = DateTime.MinValue;
		if (m_activityInfo != null)
		{
			if (m_sMatchInfo.StartHours > 0)
			{
				m_startTime = m_activityInfo._0024Gke().AddHours(m_sMatchInfo.StartHours);
			}
			else
			{
				m_startTime = m_activityInfo._0024Gke();
			}
			if (m_sMatchInfo.EndHours > 0)
			{
				m_endTime = m_activityInfo._0024Gke().AddHours(m_sMatchInfo.EndHours);
			}
			else
			{
				m_endTime = m_activityInfo._0024Gke();
			}
		}
	}

	private void UpdateReward()
	{
		m_itemPool.Deactive();
		int num = 0;
		int num2 = 0;
		foreach (ChallengeRewardItem challengeReward in m_sMatchInfo.ChallengeRewards)
		{
			bool p = false;
			OPATJianghuChallengePanelRewardItemUIController oPATJianghuChallengePanelRewardItemUIController = m_itemPool.Allocate(out p);
			if (p)
			{
				oPATJianghuChallengePanelRewardItemUIController.Init();
				oPATJianghuChallengePanelRewardItemUIController.EventOnButtonClick += OnRewardItemClick;
			}
			oPATJianghuChallengePanelRewardItemUIController.UpdateItem(m_sMatchInfo.ID, num, challengeReward.AchievementNum, challengeReward.DropId);
			oPATJianghuChallengePanelRewardItemUIController.UpdatePos((float)(num + 1) * 1f / (float)Mathf.Max(1, m_sMatchInfo.ChallengeRewards.Count));
			if (oPATJianghuChallengePanelRewardItemUIController.CanGetOrGot)
			{
				num2++;
			}
			num++;
		}
		m_rewardProcessImage.fillAmount = (float)num2 * 1f / (float)m_sMatchInfo.ChallengeRewards.Count;
	}

	private void UpdateTime()
	{
		if (m_activityInfo == null)
		{
			m_stateController.SetToUIStateExtra("Close");
			m_rewardInfoGroup.SetActiveSafely(p2: false);
			return;
		}
		m_timeTicker = 1f;
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (m_startTime != DateTime.MinValue && m_startTime > currServerTime)
		{
			m_stateController.SetToUIStateExtra("Open");
			m_rewardInfoGroup.SetActiveSafely(p2: false);
			m_unlockTipText.SetTextSafely(m_startTime.ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_DateFormat_MMMonthDDDay_HH_mm)));
			return;
		}
		if (m_endTime != DateTime.MinValue && currServerTime > m_endTime)
		{
			m_stateController.SetToUIStateExtra("Close");
			m_rewardInfoGroup.SetActiveSafely(p2: false);
			return;
		}
		m_stateController.SetToUIStateExtra("Normal");
		m_rewardInfoGroup.SetActiveSafely(p2: true);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024thb(StringTableId.StringTableId_RewardGetRemainTip));
		stringBuilder.Append(UIUtility.TimeSpanToString(m_endTime - currServerTime));
		m_timeText.SetTextSafely(stringBuilder.ToString());
	}

	private void Update()
	{
		if (m_sMatchInfo != null && m_activityInfo != null && gameObject.activeSelf)
		{
			m_timeTicker -= Time.deltaTime;
			if (m_timeTicker < 0f)
			{
				UpdateTime();
			}
		}
	}

	private void OnRewardItemClick(UIControllerBase p1)
	{
		OPATJianghuChallengePanelRewardItemUIController oPATJianghuChallengePanelRewardItemUIController = p1 as OPATJianghuChallengePanelRewardItemUIController;
		if (oPATJianghuChallengePanelRewardItemUIController == null)
		{
			return;
		}
		JianghuSMatchGetRewardTask jianghuSMatchGetRewardTask = new JianghuSMatchGetRewardTask(p1: true, m_sMatchInfo.ID, oPATJianghuChallengePanelRewardItemUIController.Index);
		jianghuSMatchGetRewardTask.EventOnStop += (Task task) =>
		{
			if (!(task is JianghuSMatchGetRewardTask jianghuSMatchGetRewardTask2))
			{
				Debug.LogError($"JianghuSMatchGetRewardTask networkError {task.GetType().Name}");
			}
			else if (jianghuSMatchGetRewardTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(jianghuSMatchGetRewardTask2.RewardList);
				UpdateReward();
				if (EventOnRefreshRedPoint != null)
				{
					EventOnRefreshRedPoint();
				}
			}
		};
		jianghuSMatchGetRewardTask.Start();
	}

	private void OnGotoButtonClick(UIControllerBase p1)
	{
		if (EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick();
		}
	}
}
