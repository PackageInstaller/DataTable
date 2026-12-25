using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BagFullTipUITask(string p1) : UITask(typeof(BagFullTipUITask).Name)
{
	private BagType m_bagCheckType;

	private int m_maxCapacity;

	private int m_itemCount;

	private bool m_alreadyFull;

	private BagFullTipUIController m_mainCtrl;

	public static string s_paramKey_BagType = "BagType";

	public static string s_paramKey_AlreadyFull = "AlreadyFull";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BagFullTipUILayer",
			m_layerResPath = ConstDefine.m_bagFullTipResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagFullTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagFullTipUIController"),
			m_ctrlName = "BagFullTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action EventOnCancelButtonClick;

	private event Action EventOnConfirmButtonClick;

	public static BagFullTipUITask StartBagFullTipUITask(BagType p1, UIIntent p2, Action p3 = null, bool p4 = true)
	{
		if (p1 != BagType.BagType_EnchantmentScroll && p1 != BagType.BagType_Soul)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(BagFullTipUITask).Name);
		uIIntentReturnable.SetParam(s_paramKey_BagType, p1);
		uIIntentReturnable.SetParam(s_paramKey_AlreadyFull, p4);
		BagFullTipUITask bagFullTipUITask = UIManager.Instance.StartUITask(uIIntentReturnable) as BagFullTipUITask;
		if (bagFullTipUITask != null)
		{
			bagFullTipUITask.EventOnConfirmButtonClick += p3;
		}
		return bagFullTipUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
			m_mainCtrl.SetButtonClickListener("m_duanHunButton", null);
		}
		EventOnConfirmButtonClick = null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BagFullTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_coveredButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_duanHunButton", OnDuanHunButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_maxCapacity = BagUtilty.MaxBagCapacityByBagType(m_bagCheckType);
		m_itemCount = BagUtilty.GetBagItemCountByBagType(m_bagCheckType);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_bagCheckType, m_maxCapacity, m_itemCount, m_alreadyFull);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		switch (m_bagCheckType)
		{
		case BagType.BagType_EnchantmentScroll:
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				if (EventOnConfirmButtonClick != null)
				{
					EventOnConfirmButtonClick();
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				ComposeUITask.StartTask(((UIIntentReturnable)m_currIntent).PrevTaskIntent, null, ComposeUIMode.DeCompose, ComposeDisplayType.EnchantmentScroll);
			});
			break;
		case BagType.BagType_Soul:
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				if (EventOnConfirmButtonClick != null)
				{
					EventOnConfirmButtonClick();
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				UIIntent uIIntent = ((m_currIntent is UIIntentReturnable) ? ((UIIntentReturnable)m_currIntent).PrevTaskIntent : null);
				if (uIIntent != null)
				{
					UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(uIIntent.TargetTaskName);
					if (uITaskBase != null && uITaskBase.State == TaskState.Running)
					{
						uITaskBase.Pause();
					}
				}
				if (m_mainCtrl.GoToType == 1)
				{
					SoulArrangeUITask.StartTask(((UIIntentReturnable)m_currIntent).PrevTaskIntent, p2: true);
				}
				else if (m_mainCtrl.GoToType == 2)
				{
					SoulArrangeUITask.StartTask(((UIIntentReturnable)m_currIntent).PrevTaskIntent);
				}
			});
			break;
		default:
			Debug.LogError("BagFullTipUITask.OnConfirmButtonClick : BagType is not taken into account.");
			break;
		}
	}

	private void OnDuanHunButtonClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Stop();
			UIIntent uIIntent = ((m_currIntent is UIIntentReturnable) ? ((UIIntentReturnable)m_currIntent).PrevTaskIntent : null);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(SoulMergeUITask).Name);
			if (uITaskBase != null && uITaskBase.State == TaskState.Running && uITaskBase.CurrentIntent is UIIntentReturnable)
			{
				uIIntent = ((UIIntentReturnable)uITaskBase.CurrentIntent).PrevTaskIntent;
			}
			int p2 = -1;
			if (uIIntent != null && UIManager.Instance.FindUITaskWithName(uIIntent.TargetTaskName) is UITask uITask && uITask.GetMainLayer() != null && uITask.GetMainLayer().GetDesc() != null)
			{
				p2 = uITask.GetMainLayer().GetDesc().Priority;
			}
			SoulMergeUITask.StartTask(uIIntent, SoulMergeUITask.SoulMergeUIType.Su, null, p2);
		});
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				if (EventOnCancelButtonClick != null)
				{
					EventOnCancelButtonClick();
				}
				Stop();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_bagCheckType = uIIntentCustom.GetStructParam<BagType>(s_paramKey_BagType);
			m_alreadyFull = uIIntentCustom.GetStructParam<bool>(s_paramKey_AlreadyFull);
		}
	}
}
