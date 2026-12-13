using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceUITask : UITask
{
	private int m_charId;

	private InnerUpgradeForceUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "InnerUpgradeForceUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/InsidePowerPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllerArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "InnerUpgradeForceUILayer",
			m_attachPath = "./",
			m_ctrlName = "InnerUpgradeForceUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InnerUpgradeForceUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllerArray;

	public static void StartTask(int _1, bool _1 = false, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "InnerUpgradeForceUITask");
		uIIntentReturnable.SetParam("charId", _1);
		uIIntentReturnable.SetParam("showOpenResult", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public InnerUpgradeForceUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_charId, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (uIIntentCustom.GetStructParam<bool>("showOpenResult"))
		{
			uIIntentCustom.SetParam("showOpenResult", false);
			InnerUpgradeForceOpenResultUITask.StartTask(m_charId, m_currIntent);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as InnerUpgradeForceUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.EventLightUnitBtnClick += OnInnerForceRefinedUnitLight;
	}

	private void InitPipeline(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			m_mainCtrl.Close();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_InnerForce);
	}

	private void OnInnerForceRefinedUnitLight(int _1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int _2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024QHD(m_charId, _1, out _2);
		Debug.Log("InnerUpgrade OnInnerForceRefinedUnitLight errCode=" + _2 + " canLight=" + flag + " slotId=" + _1 + " charId=" + m_charId);
		if (flag)
		{
			CharacterInnerForceRefinedUnitLightNetTask characterInnerForceRefinedUnitLightNetTask = new CharacterInnerForceRefinedUnitLightNetTask(m_charId, _1);
			characterInnerForceRefinedUnitLightNetTask.EventOnStop += (Task task) =>
			{
				CharacterInnerForceRefinedUnitLightNetTask characterInnerForceRefinedUnitLightNetTask2 = task as CharacterInnerForceRefinedUnitLightNetTask;
				if (characterInnerForceRefinedUnitLightNetTask2.Result == 0)
				{
					AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
					m_mainCtrl.UpdateProperties(_1);
					EnableUIInput(false, false);
					m_mainCtrl.ShowActiveState(_1, () =>
					{
						if (State == TaskState.Running)
						{
							EnableUIInput(true, true);
							m_mainCtrl.UpdateSlots();
							CheckOpenRefinedCompleteUITask();
						}
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(characterInnerForceRefinedUnitLightNetTask2.Result);
				}
			};
			characterInnerForceRefinedUnitLightNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void CheckOpenRefinedCompleteUITask()
	{
		InnerForceRefinedInfo innerForceRefinedInfo = InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024Yhd();
		if (innerForceRefinedInfo == null || !innerForceRefinedInfo._0024Bjb())
		{
			return;
		}
		int innerForceTopLayerSlotId = ConfigDataLoader.Instance.GetInnerForceTopLayerSlotId();
		if (innerForceRefinedInfo.UnitInfos.get_Item(innerForceTopLayerSlotId).IsLight || innerForceRefinedInfo.CurrCount > 0)
		{
			InnerUpgradeForceCompleteUITask.StartTask(m_charId, m_currIntent);
			return;
		}
		UIProcess uIProcess = m_mainCtrl.CreateLeftOutProcess();
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			m_mainCtrl.m_leftoutState.gameObject.SetActiveSafely(_1: false);
			InnerUpgradeForceCompleteUITask.StartTask(m_charId, m_currIntent);
		});
	}
}
