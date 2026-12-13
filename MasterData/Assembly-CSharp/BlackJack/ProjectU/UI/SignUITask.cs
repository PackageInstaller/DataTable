using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SignUITask(string _1) : UITask(typeof(SignUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SignUILayer",
			m_layerResPath = ConstDefine.m_signResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SignUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SignUIController"),
			m_ctrlName = "SignUIController"
		}
	};

	private SignUIController m_mainCtrl;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SignUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SignUITask).Name);
		uIIntentReturnable.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is SignUITask result))
		{
			Debug.LogError("start SignUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeParams(_1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeParams(UIIntentCustom _1)
	{
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (ItemInfo signRewardMonth in SignUtils.GetSignRewardMonthList(m_playerContext.GetCurrServerTime().Month))
		{
			CollectSprite(list, UIUtility.GetItemIcon(signRewardMonth.ItemId, signRewardMonth.ItemType));
		}
		return list;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnSignCloseButtonClick -= OnSignCloseButtonClick;
			m_mainCtrl.EventOnSignTodayListClick -= OnTodaySignItemClick;
			m_mainCtrl.EventOnSignTodayBoxListClick -= OnTodaySignBoxClick;
		}
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SignUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSignCloseButtonClick += OnSignCloseButtonClick;
			m_mainCtrl.EventOnSignTodayListClick += OnTodaySignItemClick;
			m_mainCtrl.EventOnSignTodayBoxListClick += OnTodaySignBoxClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom)
		{
			if ((m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine) && m_isOpeningUI)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess());
			}
			m_mainCtrl.UpdateView();
			m_mainCtrl.AutoSign();
			m_isOpeningUI = false;
		}
	}

	private void OnSignCloseButtonClick()
	{
		Stop();
		ReturnPrevUITask();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	private void OnTodaySignItemClick()
	{
		OnTodaySign(false);
	}

	private void OnTodaySignBoxClick(ItemType _1, int _1, int _1)
	{
		OnTodaySign(_1: true, _1, _1, _1);
	}

	private void OnTodaySign(bool _1, ItemType _1 = ItemType.ItemType_Item, int _1 = 0, int _1 = 0)
	{
		if (m_playerContext.GamePlayer._0024cnD())
		{
			EverydaySignNetTask everydaySignNetTask = new EverydaySignNetTask();
			everydaySignNetTask.EventOnStop += (Task task) =>
			{
				EverydaySignNetTask returnTask = task as EverydaySignNetTask;
				if (returnTask.Result == 0)
				{
					if (returnTask.Rewards != null)
					{
						m_mainCtrl.PlaySignAnimation(() =>
						{
							ShowRewardUITask.StartUITask(new List<BagItem> { returnTask.Rewards });
							UpdateView();
							m_mainCtrl.EnableCloseButton(_1: true);
						});
					}
				}
				else
				{
					m_mainCtrl.EnableCloseButton(_1: true);
					CommonUtility.ShowErrorCodeStringInfo(returnTask.Result);
				}
			};
			everydaySignNetTask.Start();
		}
		else
		{
			Debug.LogError("Today sign error !");
		}
	}
}
