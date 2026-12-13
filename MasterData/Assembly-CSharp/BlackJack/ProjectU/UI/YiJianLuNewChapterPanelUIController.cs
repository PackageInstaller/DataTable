using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuNewChapterPanelUIController : UIControllerBase
{
	private GameObjectPool<YiJianLuNewChapterRewardItemUIController> m_rewardItemPool = new GameObjectPool<YiJianLuNewChapterRewardItemUIController>();

	[AutoBind("./GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goToButton;

	[AutoBind("./TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./TextGroup/TimeTextReward", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeText;

	[AutoBind("./BottomGorup/GotGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achCompText;

	[AutoBind("./BottomGorup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardItemRoot;

	[AutoBind("./BottomGorup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./BottomGorup/ItemGroup/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processImage;

	public event Action EventOnGoToButtonClick;

	public event Action<ActivityParam> EventOnMissionItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<YiJianLuNewChapterRewardItemUIController>(m_rewardItemObj);
		m_rewardItemObj.SetActiveSafely(_1: false);
		m_rewardItemPool.Setup(m_rewardItemObj, m_rewardItemRoot.gameObject);
		SetButtonClickListener("m_goToButton", OnGoToButtonClick);
	}

	public void UpdatePanel(ILBOperationalActivityBase _1)
	{
		if (!(_1 is LBMissionOperationalActivityBase lBMissionOperationalActivityBase))
		{
			return;
		}
		m_activityTimeText.SetTextSafely(OperateActivityUIUtil.GetTimeStr(_1));
		m_rewardTimeText.SetTextSafely(OperateActivityUIUtil.GetRewardTimeStr(_1));
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
		List<EmbedMissionInfoForClient> list = lBMissionOperationalActivityBase._0024BCe();
		int num = 0;
		float num2 = 0f;
		m_rewardItemPool.Deactive();
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			ActivityParam activityParam = operationalActivityParms.get_Item(i);
			EmbedMissionInfoForClient embedMissionInfoForClient = list.get_Item(i);
			num = Mathf.Max(num, embedMissionInfoForClient.Progress);
			if (embedMissionInfoForClient.Progress >= embedMissionInfoForClient.MaxProgress)
			{
				num2++;
			}
			bool _2 = false;
			YiJianLuNewChapterRewardItemUIController yiJianLuNewChapterRewardItemUIController = m_rewardItemPool.Refresh(i, out _2);
			if (_2)
			{
				yiJianLuNewChapterRewardItemUIController.Init();
				yiJianLuNewChapterRewardItemUIController.EventOnItemClick += OnMissionItemClick;
			}
			yiJianLuNewChapterRewardItemUIController.UpdateItem(_1, embedMissionInfoForClient, activityParam);
			yiJianLuNewChapterRewardItemUIController.UpdatePos(m_rewardItemRoot.rect.width / (float)operationalActivityParms.Count * (float)(i + 1));
		}
		m_processImage.fillAmount = Mathf.Clamp01(num2 / (float)operationalActivityParms.Count);
		m_achCompText.SetTextSafely(num);
	}

	private void OnGoToButtonClick(UIControllerBase _1)
	{
		if (EventOnGoToButtonClick != null)
		{
			EventOnGoToButtonClick();
		}
	}

	private void OnMissionItemClick(ActivityParam _1)
	{
		if (EventOnMissionItemClick != null)
		{
			EventOnMissionItemClick(_1);
		}
	}
}
