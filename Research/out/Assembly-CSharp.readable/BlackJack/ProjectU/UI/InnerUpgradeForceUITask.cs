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

	public static void StartTask(int p1, bool p2 = false, UIIntent p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, "InnerUpgradeForceUITask");
		uIIntentReturnable.SetParam("charId", p1);
		uIIntentReturnable.SetParam("showOpenResult", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public InnerUpgradeForceUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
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

	private void InitPipeline(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.Close();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_InnerForce);
	}

	private void OnInnerForceRefinedUnitLight(int p1)
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (staticActor == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int p2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024IoD(m_charId, p1, out p2);
		Debug.Log("InnerUpgrade OnInnerForceRefinedUnitLight errCode=" + p2 + " canLight=" + flag + " slotId=" + p1 + " charId=" + m_charId);
		if (flag)
		{
			CharacterInnerForceRefinedUnitLightNetTask characterInnerForceRefinedUnitLightNetTask = new CharacterInnerForceRefinedUnitLightNetTask(m_charId, p1);
			characterInnerForceRefinedUnitLightNetTask.EventOnStop += (Task task) =>
			{
				CharacterInnerForceRefinedUnitLightNetTask characterInnerForceRefinedUnitLightNetTask2 = task as CharacterInnerForceRefinedUnitLightNetTask;
				if (characterInnerForceRefinedUnitLightNetTask2.Result == 0)
				{
					AudioPlayUtility.PlaySoundIndependently("Play_ui_system01_yingling_wunei_click_03huayun");
					m_mainCtrl.UpdateProperties(p1);
					EnableUIInput(p1: false, p2: false);
					m_mainCtrl.ShowActiveState(p1, () =>
					{
						if (State == TaskState.Running)
						{
							EnableUIInput(p1: true, p2: true);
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
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void CheckOpenRefinedCompleteUITask()
	{
		InnerForceRefinedInfo innerForceRefinedInfo = InnerFakeStaticActorHelper.GetStaticActor(m_charId)?._0024dnd();
		if (innerForceRefinedInfo == null || !innerForceRefinedInfo._0024kJb())
		{
			return;
		}
		int innerForceTopLayerSlotId = ConfigDataLoader.Instance.GetInnerForceTopLayerSlotId();
		if (innerForceRefinedInfo.UnitInfos.get_Item(innerForceTopLayerSlotId).IsLight || innerForceRefinedInfo.CurrCount > 0)
		{
			InnerUpgradeForceCompleteUITask.StartTask(m_charId, m_currIntent);
			return;
		}
		UIProcess p = m_mainCtrl.CreateLeftOutProcess();
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.m_leftoutState.gameObject.SetActiveSafely(p2: false);
			InnerUpgradeForceCompleteUITask.StartTask(m_charId, m_currIntent);
		});
	}
}
