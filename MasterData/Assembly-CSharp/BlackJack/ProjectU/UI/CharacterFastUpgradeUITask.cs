using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterFastUpgradeUITask(string p1) : UITask(typeof(CharacterFastUpgradeUITask).Name)
{
	private CharacterFastUpgradeUIController m_mainCtrl;

	private int m_charId;

	private int m_initLevelGroup = -1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterFastUpgradeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/KuaiJieYangChengPrefab_ABS/KuaiJieYangChengUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterFastUpgradeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterFastUpgradeUIController"),
			m_ctrlName = "CharacterFastUpgradeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterFastUpgradeUITask StartUITask(UIIntent p1, int p2)
	{
		if (!CharacterFastUpgradeUtil.CanOpenFastUpgrade(p2, p2: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "CharacterFastUpgradeUITask");
		uIIntentReturnable.SetParam("CharId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterFastUpgradeUITask result))
		{
			Debug.LogError("start CharacterFastUpgradeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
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
		return base.OnResume(p1, p2);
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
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

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterFastUpgradeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmCb);
			m_mainCtrl.OnItemPath += Character_OnPathCb;
			m_mainCtrl.OnLevelGroupChange += (int p1) =>
			{
				m_initLevelGroup = p1;
			};
			if ((bool)m_mainCtrl.m_oneKeyCompletionView)
			{
				m_mainCtrl.m_oneKeyCompletionView.SetBelongTask(this);
			}
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running && !(null == m_mainCtrl))
		{
			m_mainCtrl.ShowMats();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnItemPath -= Character_OnPathCb;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.UpdateView(m_charId, m_initLevelGroup);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackCb(UIControllerBase p1)
	{
		m_initLevelGroup = -1;
		ReturnPrevUITask();
		Stop();
	}

	private void OnConfirmCb(UIControllerBase p1)
	{
		FastUpgradeOneClick();
	}

	private void FastUpgradeOneClick()
	{
		if (m_mainCtrl.m_fastUpgradeInfo == null)
		{
			Debug.LogError("fast upgrade info is null!");
			return;
		}
		if (!GameStaticVar.gamePlayer._0024UiD(m_mainCtrl.m_lackItems))
		{
			CharacterUIUtility.ShowLackItem(m_mainCtrl.m_lackItems, m_currIntent);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024foD(m_charId, m_mainCtrl.TargetLevelGroup, out var p, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		Singleton<FunctionAchTipManager>.Instance.ChangeExcludeTipFunList(Name, p2: true);
		if (p.TargetLevel != m_mainCtrl.m_fastUpgradeInfo.TargetLevel)
		{
			Debug.LogError($"fast upgrade target level error! expect: {m_mainCtrl.m_fastUpgradeInfo.TargetLevel}, real: {p.TargetLevel}");
		}
		CharacterFastUpgradeNetTask characterFastUpgradeNetTask = new CharacterFastUpgradeNetTask(m_charId, p.LevelGroup);
		characterFastUpgradeNetTask.EventOnStop += (Task task) =>
		{
			Singleton<FunctionAchTipManager>.Instance.ChangeExcludeTipFunList(Name, p2: false);
			CharacterFastUpgradeNetTask characterFastUpgradeNetTask2 = task as CharacterFastUpgradeNetTask;
			if (characterFastUpgradeNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(characterFastUpgradeNetTask2.Result);
			}
			else
			{
				m_initLevelGroup = -1;
				PlayUIProcess(m_mainCtrl.CreateResultState(), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					if (CharacterFastUpgradeUtil.IsFastUpgradeMax(m_charId))
					{
						ReturnPrevUITask();
						Stop();
					}
					else
					{
						m_mainCtrl.m_resultCtrl.SetActiveSafely(p2: false);
					}
				});
			}
			StartUpdatePipeLine();
		};
		characterFastUpgradeNetTask.Start();
	}

	private void OnEventOneKeyCompletionDone(OneKeyCompletionView p1, int p2)
	{
	}

	private void InitIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
			Debug.Log($"[CharacterFastUpgradeUITask] InitIntent: {m_charId}");
		}
	}

	private void Character_OnPathCb(ItemType p1, int p2, int p3)
	{
		SaveIntent();
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}

	private void SaveIntent()
	{
	}
}
