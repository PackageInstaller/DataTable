using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OperationalNoticeUITask(string p1) : UITask(typeof(OperationalNoticeUITask).Name)
{
	public Action<bool> m_closeCb;

	public OperationalNoticeDummyUIController m_mainCtrl;

	private List<LBShareOperationalActivityBase> m_showList = new List<LBShareOperationalActivityBase>();

	private static readonly string m_snoticeList = "snoticeList";

	private ulong m_noticeId;

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OperationalNoticeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyNoticePrefab_ABS/ActivityNoticeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OperationalNoticeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OperationalNoticeDummyUIController"),
			m_ctrlName = "OperationalNoticeDummyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static OperationalNoticeUITask StartTask(List<LBShareOperationalActivityBase> p1, Action<bool> p2 = null, UIIntent p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentReturnable(p3, typeof(OperationalNoticeUITask).Name);
		uIIntentCustom.SetParam(m_snoticeList, p1);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, null, p2) as OperationalNoticeUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetPipeLineCtx();
		InitFromPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		TryCallBack(p1: false);
	}

	protected override void OnPause()
	{
		base.OnPause();
		TryCallBack(p1: false);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as OperationalNoticeDummyUIController;
		m_mainCtrl.EventOnShareBtnClick += OnEventShareBtnClick;
		m_mainCtrl.EventOnCloseBtnClick += OnEventCloseBtnClick;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateNotice(m_showList, m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine);
	}

	private void InitFromPipeline(UIIntent p1)
	{
		UIIntentCustom obj = p1 as UIIntentCustom;
		m_showList.Clear();
		List<LBShareOperationalActivityBase> classParam = obj.GetClassParam<List<LBShareOperationalActivityBase>>(m_snoticeList);
		m_showList.AddRange(classParam);
	}

	private void OnEventShareBtnClick(ulong p1)
	{
		LBShareOperationalActivityBase lBShareOperationalActivityBase = m_showList.Find((LBShareOperationalActivityBase lBShareOperationalActivityBase2) => lBShareOperationalActivityBase2._0024Eke() == p1);
		ConfigDataShareActivityInfo noticeConfig = OperationalNoticeUtil.GetNoticeConfig(p1);
		if (lBShareOperationalActivityBase == null || noticeConfig == null)
		{
			return;
		}
		m_noticeId = p1;
		if (noticeConfig.JumpType == ShareActivityJumpType.ShareActivityJumpType_OperationalActivity)
		{
			JumpToNoticeActivity(noticeConfig.JumpParam);
			return;
		}
		int num = ((noticeConfig.JumpType == ShareActivityJumpType.ShareActivityJumpType_Legacy) ? noticeConfig.CardPoolInfoId : noticeConfig.JumpParam);
		if (noticeConfig.JumpType != ShareActivityJumpType.ShareActivityJumpType_Legacy && noticeConfig.JumpType != ShareActivityJumpType.ShareActivityJumpType_CardPool)
		{
			Debug.LogErrorFormat("OperationalNotice unknown jump type: {0}", noticeConfig.JumpType);
			return;
		}
		if (num <= 0)
		{
			if (noticeConfig.JumpType == ShareActivityJumpType.ShareActivityJumpType_Legacy)
			{
				SendRewardMsg();
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(num) == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return;
		}
		SendRewardMsg();
		UIIntent selectCardReturnIntent = GetSelectCardReturnIntent();
		PauseResidualUITasksBeforeSelectCard();
		SelectCardUITask.StartTask(selectCardReturnIntent, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
		}, num);
	}

	private void JumpToNoticeActivity(int p1)
	{
		UIIntent prevTaskIntent = (m_currIntent as UIIntentReturnable).PrevTaskIntent;
		OperateActivityUIUtil.OpenPaidActivity(p1, prevTaskIntent ?? GetSelectCardReturnIntent(), PrepareNoticeActivityJump, null, 0uL);
	}

	private void PrepareNoticeActivityJump(bool p1)
	{
		SendRewardMsg();
		Pause();
		if (!p1)
		{
			UIIntent uIIntent = (m_currIntent as UIIntentReturnable).PrevTaskIntent ?? GetSelectCardReturnIntent();
			if (uIIntent != null)
			{
				PauseUITaskIfRunning(uIIntent.TargetTaskName);
			}
		}
	}

	private UIIntent GetSelectCardReturnIntent()
	{
		if (ActivityCampMapTask.IsActive && ActivityCampMapTask.Instance != null && ActivityCampMapTask.Instance.m_mapUITask != null)
		{
			return ActivityCampMapTask.Instance.m_mapUITask.CurrentIntent;
		}
		if (CampMapTask.IsActive && CampMapTask.Instance != null && CampMapTask.Instance.m_mapUITask != null)
		{
			return CampMapTask.Instance.m_mapUITask.CurrentIntent;
		}
		return WorldMapUITask.Instance?.CurrentIntent;
	}

	private void PauseResidualUITasksBeforeSelectCard()
	{
		UIManager.Instance.PauseUITaskByGroup(4);
		PauseUITaskIfRunning(typeof(PlayerSettingUITask).Name);
		PauseUITaskIfRunning(typeof(PlayerPushSettingUITask).Name);
		PauseCampUITaskIfActive();
	}

	private void PauseCampUITaskIfActive()
	{
		if (ActivityCampMapTask.IsActive && ActivityCampMapTask.Instance != null && ActivityCampMapTask.Instance.m_mapUITask != null)
		{
			ActivityCampMapTask.Instance.m_mapUITask.Pause();
		}
		if (CampMapTask.IsActive && CampMapTask.Instance != null && CampMapTask.Instance.m_mapUITask != null)
		{
			CampMapTask.Instance.m_mapUITask.Pause();
		}
		PauseUITaskIfRunning(typeof(WorldMapUITask).Name);
	}

	private void PauseUITaskIfRunning(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			UIManager.Instance.FindUITaskWithName(p1, p2: false)?.Pause();
		}
	}

	private void OnEventCloseBtnClick()
	{
		TryCallBack(p1: true);
		Stop();
	}

	private void TryCallBack(bool p1)
	{
		Action<bool> closeCb = m_closeCb;
		m_closeCb = null;
		closeCb?.Invoke(p1);
	}

	private void SendRewardMsg()
	{
		LBShareOperationalActivityBase notice = OperationalNoticeUtil.GetNotice(m_noticeId);
		if (notice != null && !notice._0024Oke())
		{
			new SharingActivityReward(m_noticeId).Start();
		}
	}

	private void OnCloseShare(int p1)
	{
		if (!OperationalNoticeUtil.HaveNotice())
		{
			CommonUtility.ShowErrorCodeStringInfo(6908);
			OnEventCloseBtnClick();
		}
		else
		{
			StartUpdatePipeLine();
		}
	}
}
