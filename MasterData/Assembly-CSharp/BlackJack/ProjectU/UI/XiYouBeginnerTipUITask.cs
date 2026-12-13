using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouBeginnerTipUITask(string _1) : UITask(typeof(XiYouBeginnerTipUITask).Name)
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

	public static XiYouBeginnerTipUITask StartUITask(UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouBeginnerTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActionOnJump, _1);
		XiYouBeginnerTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as XiYouBeginnerTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouBeginnerTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_Xiyou, 100, 1);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRoguXiYouBeginnerTipUITaskeUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnGoToSouShenButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRoguXiYouBeginnerTipUITaskeUITask.OnGoToSouShenButtonClick");
		if (!SouShenUIUtility.IsSouShenOpen(_1: true))
		{
			Pause();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			SouShenUIUtility.EnterSouShenMap((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, EventOnJump);
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
