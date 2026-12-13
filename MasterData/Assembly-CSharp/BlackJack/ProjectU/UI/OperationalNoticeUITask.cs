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

public class OperationalNoticeUITask(string _1) : UITask(typeof(OperationalNoticeUITask).Name)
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

	public static OperationalNoticeUITask StartTask(List<LBShareOperationalActivityBase> _1, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(OperationalNoticeUITask).Name);
		uIIntentCustom.SetParam(m_snoticeList, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, null, _1) as OperationalNoticeUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetPipeLineCtx();
		InitFromPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		TryCallBack(_1: false);
	}

	protected override void OnPause()
	{
		base.OnPause();
		TryCallBack(_1: false);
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

	private void InitFromPipeline(UIIntent _1)
	{
		UIIntentCustom obj = _1 as UIIntentCustom;
		m_showList.Clear();
		List<LBShareOperationalActivityBase> classParam = obj.GetClassParam<List<LBShareOperationalActivityBase>>(m_snoticeList);
		m_showList.AddRange(classParam);
	}

	private void OnEventShareBtnClick(ulong _1)
	{
		m_noticeId = _1;
		SendRewardMsg();
		foreach (LBShareOperationalActivityBase show in m_showList)
		{
			if (show._0024DCe() != _1)
			{
				continue;
			}
			ConfigDataShareActivityInfo noticeConfig = OperationalNoticeUtil.GetNoticeConfig(_1);
			if (noticeConfig != null && noticeConfig.CardPoolInfoId > 0)
			{
				UIIntent selectCardReturnIntent = GetSelectCardReturnIntent();
				PauseResidualUITasksBeforeSelectCard();
				SelectCardUITask.StartTask(selectCardReturnIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SelectCardUITask));
				}, noticeConfig.CardPoolInfoId);
			}
			break;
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

	private void PauseUITaskIfRunning(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			UIManager.Instance.FindUITaskWithName(_1, _1: false)?.Pause();
		}
	}

	private void OnEventCloseBtnClick()
	{
		TryCallBack(_1: true);
		Stop();
	}

	private void TryCallBack(bool _1)
	{
		Action<bool> closeCb = m_closeCb;
		m_closeCb = null;
		closeCb?.Invoke(_1);
	}

	private void SendRewardMsg()
	{
		new SharingActivityReward(m_noticeId).Start();
	}

	private void OnCloseShare(int _1)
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
