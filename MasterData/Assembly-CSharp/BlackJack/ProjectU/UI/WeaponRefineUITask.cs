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

public sealed class WeaponRefineUITask(string _1) : UITask(typeof(WeaponRefineUITask).Name)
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

	public static WeaponRefineUITask StartTask(WeaponInfo _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WeaponRefineUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as WeaponRefineUITask;
	}

	private void InitDataFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_weaponInfo = uIIntentReturnable.GetClassParam<WeaponInfo>("WeaponInfo");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1);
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
		InitDataFromIntent(_1);
		return base.OnResume(_1, _1);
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
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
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
			m_weaponDetailsCtrl.ShowUI(m_weaponInfo, _1: false);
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

	private void OnWeaponRefine(WeaponInfo _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose) || !GameStaticVar.gamePlayer._0024tDD(GameFunctionType.GameFunctionType_DivineWeaponRefine))
		{
			Debug.LogError("GMT or GameFunction not open!");
			return;
		}
		int charId = _1.CharacterId;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(charId);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId) == null)
		{
			Debug.LogError("In WeaponManualUITask.DoWeaponGradeUp, ConfigDataCharacterInfo is null!");
			return;
		}
		m_playerContext.GamePlayer._0024siD(charId, out var _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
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
						m_weaponDetailsCtrl.ShowUI(staticActor._0024fid(), _1: false);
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

	private void OnPathCb(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}
}
