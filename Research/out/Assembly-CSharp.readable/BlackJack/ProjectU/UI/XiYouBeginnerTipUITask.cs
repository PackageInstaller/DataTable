using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouBeginnerTipUITask(string p1) : UITask(typeof(XiYouBeginnerTipUITask).Name)
{
	private static string ParamKey_ActionOnJump = "ActionOnJump";

	private XiYouBeginnerTipUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouBeginnerTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/BootTipsUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouBeginnerTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouBeginnerTipUIController"),
			m_ctrlName = "XiYouBeginnerTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnJump;

	public static XiYouBeginnerTipUITask StartUITask(UIIntent p1, Action p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouBeginnerTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActionOnJump, p2);
		XiYouBeginnerTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as XiYouBeginnerTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouBeginnerTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_jumpButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouBeginnerTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_jumpButton", OnGoToSouShenButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_Xiyou, 100, 1);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRoguXiYouBeginnerTipUITaskeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			XiYouRogueEnterUITask.StartRogue((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, (bool flag2) =>
			{
				Pause();
				if (flag2 && EventOnJump != null)
				{
					EventOnJump();
				}
			});
		});
	}

	private void OnGoToSouShenButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRoguXiYouBeginnerTipUITaskeUITask.OnGoToSouShenButtonClick");
		if (!SouShenUIUtility.IsSouShenOpen(p1: true))
		{
			Pause();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SouShenUIUtility.EnterSouShenMap((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, EventOnJump);
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			EventOnJump = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnJump);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
