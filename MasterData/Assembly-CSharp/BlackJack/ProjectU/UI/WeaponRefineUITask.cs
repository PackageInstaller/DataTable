using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public sealed class WeaponRefineUITask(string p1) : UITask(typeof(WeaponRefineUITask).Name)
{
	private WeaponInfo m_weaponInfo;

	private WeaponRefineUIController m_weaponDetailsCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WeaponRefineUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/GodWeaponLianHuaUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WeaponRefineUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WeaponRefineUIController"),
			m_ctrlName = "WeaponRefineUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WeaponRefineUITask StartTask(WeaponInfo p1, UIIntent p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(WeaponRefineUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as WeaponRefineUITask;
	}

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			m_weaponInfo = uIIntentReturnable.GetClassParam<WeaponInfo>("WeaponInfo");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1);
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
		InitDataFromIntent(p1);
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

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		base.UnregisterPlayerContextEvents();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_weaponDetailsCtrl = m_uiCtrlArray[0] as WeaponRefineUIController;
		if (m_weaponDetailsCtrl != null)
		{
			m_weaponDetailsCtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_weaponDetailsCtrl.ActionOnRefineBtnClick = OnWeaponRefine;
			m_weaponDetailsCtrl.ActionOnItemApproach = OnPathCb;
		}
	}

	protected override void UpdateView()
	{
		m_weaponDetailsCtrl.ShowUI(m_weaponInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			m_weaponDetailsCtrl.ShowUI(m_weaponInfo, p2: false);
		}
	}

	private void OnBackBtnClick()
	{
		m_weaponDetailsCtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnWeaponRefine(WeaponInfo p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose) || !GameStaticVar.gamePlayer._0024TJD(GameFunctionType.GameFunctionType_DivineWeaponRefine))
		{
			Debug.LogError("GMT or GameFunction not open!");
			return;
		}
		int charId = p1.CharacterId;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(charId);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId) == null)
		{
			Debug.LogError("In WeaponManualUITask.DoWeaponGradeUp, ConfigDataCharacterInfo is null!");
			return;
		}
		m_playerContext.GamePlayer._0024kOD(charId, out var p2);
		if (p2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		m_weaponDetailsCtrl.ShowRefineAnim(() =>
		{
			CharacterWeaponGradeUpNetTask characterWeaponGradeUpNetTask = new CharacterWeaponGradeUpNetTask(charId);
			characterWeaponGradeUpNetTask.EventOnStop += (Task task) =>
			{
				if (task is CharacterWeaponGradeUpNetTask { IsNetworkError: false } characterWeaponGradeUpNetTask2)
				{
					if (characterWeaponGradeUpNetTask2.Result == 0)
					{
						m_weaponDetailsCtrl.ShowWeaponSuccess(charId);
						m_weaponDetailsCtrl.ShowUI(staticActor._0024JNd(), p2: false);
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(characterWeaponGradeUpNetTask2.Result);
					}
				}
				else
				{
					Debug.LogError("In WeaponManualUITask.DoWeaponGradeUp, CharacterWeaponGradeUpNetTask return null or isNetworkError !");
				}
			};
			characterWeaponGradeUpNetTask.Start();
		});
	}

	private void OnPathCb(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}
}
