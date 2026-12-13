using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BagFullTipUITask(string _1) : UITask(typeof(BagFullTipUITask).Name)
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

	public static BagFullTipUITask StartBagFullTipUITask(BagType _1, UIIntent _1, Action _1 = null, bool _1 = true)
	{
		if (_1 != BagType.BagType_EnchantmentScroll && _1 != BagType.BagType_Soul)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BagFullTipUITask).Name);
		uIIntentReturnable.SetParam(s_paramKey_BagType, _1);
		uIIntentReturnable.SetParam(s_paramKey_AlreadyFull, _1);
		BagFullTipUITask bagFullTipUITask = UIManager.Instance.StartUITask(uIIntentReturnable) as BagFullTipUITask;
		if (bagFullTipUITask != null)
		{
			bagFullTipUITask.EventOnConfirmButtonClick += _1;
		}
		return bagFullTipUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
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
					SoulArrangeUITask.StartTask(((UIIntentReturnable)m_currIntent).PrevTaskIntent, true);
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

	private void OnDuanHunButtonClick(UIControllerBase _1)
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
			int num = -1;
			if (uIIntent != null && UIManager.Instance.FindUITaskWithName(uIIntent.TargetTaskName) is UITask uITask && uITask.GetMainLayer() != null && uITask.GetMainLayer().GetDesc() != null)
			{
				num = uITask.GetMainLayer().GetDesc().Priority;
			}
			SoulMergeUITask.StartTask(uIIntent, SoulMergeUITask.SoulMergeUIType.Su, null, num);
		});
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_bagCheckType = uIIntentCustom.GetStructParam<BagType>(s_paramKey_BagType);
			m_alreadyFull = uIIntentCustom.GetStructParam<bool>(s_paramKey_AlreadyFull);
		}
	}
}
