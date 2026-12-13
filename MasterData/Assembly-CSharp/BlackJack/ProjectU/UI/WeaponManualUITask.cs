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

public sealed class WeaponManualUITask(string _1) : UITask(typeof(WeaponManualUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WeaponManualUILayer",
			m_layerResPath = ConstDefine.m_weaponManualResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WeaponManualUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WeaponManualUIController"),
			m_ctrlName = "WeaponManualUIController"
		}
	};

	private WeaponManualUIController m_mainCtrl;

	private WeaponInfo m_weaponInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WeaponManualUITask StartTask(WeaponInfo _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WeaponManualUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is WeaponManualUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromIntent(_1);
		return base.OnStart(_1, _1);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (ConfigDataWeaponGradeInfo gradeInfo in m_weaponInfo.Config.GradeInfos)
		{
			CollectSprite(m_assets, gradeInfo.Icon);
			CollectSprite(m_assets, gradeInfo.Image);
		}
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as WeaponManualUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnQuitCb);
			m_mainCtrl.EventOnRefine += MainCtrlOnEventOnRefine;
			m_mainCtrl.EventOnArtifactShow += MainCtrlOnEventOnArtifactShow;
			m_mainCtrl.EventItemApproach += OnPathCb;
			Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnRefine -= MainCtrlOnEventOnRefine;
			m_mainCtrl.EventOnArtifactShow -= MainCtrlOnEventOnArtifactShow;
			m_mainCtrl.EventItemApproach -= OnPathCb;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.UpdateDetailMat();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, delegate
			{
				DetailOpen();
			});
		}
		m_mainCtrl.ShowView(m_weaponInfo);
	}

	private void DetailOpen()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom && (bool)uIIntentCustom.GetClassParam<WeaponManualItemUIController>("WeaponManualItemUIController"))
		{
			uIIntentCustom.GetClassParam<WeaponManualItemUIController>("WeaponManualItemUIController").DetailCb();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void InitDataFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_weaponInfo = uIIntentReturnable.GetClassParam<WeaponInfo>("WeaponInfo");
		}
	}

	private void OnQuitCb(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			m_mainCtrl.HideDetailList();
			ReturnPrevUITask();
			Pause();
			SaveIntent(null);
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void MainCtrlOnEventOnArtifactShow(WeaponInfo _1)
	{
		ArtifactQuestUITask.StartUITask(m_currIntent, _1.CharacterId);
	}

	private void MainCtrlOnEventOnRefine(WeaponInfo _1, BagItem _1)
	{
		ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(_1.m_itemId);
		DoWeaponGradeUp(weaponGradeInfoByItemId);
	}

	private void OnPathCb(ItemType _1, int _1, int _1)
	{
		SaveIntent(m_mainCtrl.m_curOpenManualItemCtrl);
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void SaveIntent(WeaponManualItemUIController _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("WeaponManualItemUIController", _1);
		}
	}

	private void DoWeaponGradeUp(ConfigDataWeaponGradeInfo _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose))
		{
			return;
		}
		int charId = _1.CharId;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(charId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("In WeaponManualUITask.DoWeaponGradeUp, ConfigDataCharacterInfo is null!");
			return;
		}
		string arg = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
		if (staticActor == null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ComposeTip7), arg));
			return;
		}
		WeaponInfo weaponInfo = staticActor._0024fid();
		int grade = weaponInfo.Grade;
		if (_1.Grade != grade)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ComposeTip8), ConfigDataUtils._0024kGb(_1.NameStrKey)));
			return;
		}
		m_playerContext.GamePlayer._0024siD(charId, out var _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		CharacterWeaponGradeUpNetTask characterWeaponGradeUpNetTask = new CharacterWeaponGradeUpNetTask(charId);
		characterWeaponGradeUpNetTask.EventOnStop += (Task task) =>
		{
			if (task is CharacterWeaponGradeUpNetTask { IsNetworkError: false } characterWeaponGradeUpNetTask2)
			{
				if (characterWeaponGradeUpNetTask2.Result == 0)
				{
					m_mainCtrl.ShowWeaponSuccess(charId);
					m_mainCtrl.RefreshPanel(grade);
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
	}
}
