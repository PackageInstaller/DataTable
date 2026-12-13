using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRiftChallengeUIController : OPATPanelBaseUIController
{
	private GameObjectPool<OPATRiftChallengeMissionItemUIController> m_missionItemPool = new GameObjectPool<OPATRiftChallengeMissionItemUIController>();

	public Text m_timeText;

	public Text m_timeTextReward;

	public GameObject m_missionItemPrefab;

	public GameObject m_missionItemsParent;

	public Image m_progress;

	public Text m_progressText;

	protected override void OnInit()
	{
		base.OnInit();
		m_timeText = transform.Find("TextGroup/TimeText").GetComponent<Text>();
		m_timeTextReward = transform.Find("TextGroup/TimeTextReward").GetComponent<Text>();
		transform.Find("GotoButton").GetComponent<Button>().onClick.AddListener(OnGoToBtnClick);
		m_missionItemPrefab = transform.Find("BottomGorup/ItemGroup/Item1").gameObject;
		m_missionItemsParent = transform.Find("BottomGorup/ItemGroup").gameObject;
		m_missionItemPrefab.SetActive(value: false);
		m_missionItemPool.Setup(m_missionItemPrefab, m_missionItemsParent);
		m_progress = transform.Find("BottomGorup/ItemGroup/ProgressBroup/ProgressBar").GetComponent<Image>();
		m_progressText = transform.Find("BottomGorup/GotGroup/CountText").GetComponent<Text>();
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (!(_1 is LBMissionOperationalActivityBase lBMissionOperationalActivityBase))
		{
			Debug.LogError("UpdateInfo: info is not ILBMissionOperationalActivityBase, info=" + _1.GetType().Name);
			return;
		}
		if (null != m_timeText)
		{
			m_timeText.text = OperateActivityUIUtil.GetTimeStr(_1);
		}
		if (null != m_timeTextReward)
		{
			m_timeTextReward.text = OperateActivityUIUtil.GetRewardTimeStr(_1);
		}
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		List<EmbedMissionInfoForClient> list = lBMissionOperationalActivityBase._0024NIe();
		if (operationalActivityParms.Count != list.Count)
		{
			Debug.LogError("UpdateInfo: missions count not match missionInfos count, missions count=" + operationalActivityParms.Count + ", missionInfos count=" + list.Count);
			return;
		}
		int a = 0;
		float num = 0f;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			ActivityParam activityParam = operationalActivityParms.get_Item(i);
			EmbedMissionInfoForClient embedMissionInfoForClient = list.get_Item(i);
			a = Mathf.Max(a, embedMissionInfoForClient.Progress);
			if (embedMissionInfoForClient.Progress >= embedMissionInfoForClient.MaxProgress)
			{
				num++;
			}
			OPATRiftChallengeMissionItemUIController oPATRiftChallengeMissionItemUIController = m_missionItemPool.Refresh(i, out var _);
			if (null != oPATRiftChallengeMissionItemUIController)
			{
				oPATRiftChallengeMissionItemUIController.UpdateInfo(_1, embedMissionInfoForClient, activityParam);
				oPATRiftChallengeMissionItemUIController.OnItemClickCb = OnMissionItemClick;
			}
		}
		m_missionItemPool.DeactiveFrom(operationalActivityParms.Count);
		m_progress.fillAmount = Mathf.Clamp01(num / (float)operationalActivityParms.Count);
		m_progressText.text = a.ToString();
	}

	private void OnGoToBtnClick()
	{
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase activityInfo = ActivityInfo;
			if (activityInfo != null && activityInfo._0024tIe(GameStaticVar.gamePlayer._0024NTd()))
			{
				m_onPanelItemClickCb(activityInfo, null);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
		}
	}

	private void OnMissionItemClick(ActivityParam _1)
	{
		if (m_onPanelItemClickCb != null)
		{
			ILBOperationalActivityBase activityInfo = ActivityInfo;
			if (activityInfo != null && activityInfo._0024tIe(GameStaticVar.gamePlayer._0024NTd()))
			{
				m_onPanelItemClickCb(activityInfo, _1);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
		}
	}
}
