using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SignUITask(string p1) : UITask(typeof(SignUITask).Name)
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

	public static SignUITask StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SignUITask).Name);
		uIIntentReturnable.SetParam("actionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is SignUITask result))
		{
			Debug.LogError("start SignUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeParams(p1 as UIIntentCustom);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeParams(UIIntentCustom p1)
	{
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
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
		OnTodaySign(p1: false);
	}

	private void OnTodaySignBoxClick(ItemType p1, int p2, int p3)
	{
		OnTodaySign(p1: true, p1, p2, p3);
	}

	private void OnTodaySign(bool p1, ItemType p2 = ItemType.ItemType_Item, int p3 = 0, int p4 = 0)
	{
		if (m_playerContext.GamePlayer._0024utD())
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
							m_mainCtrl.EnableCloseButton(p1: true);
						});
					}
				}
				else
				{
					m_mainCtrl.EnableCloseButton(p1: true);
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
