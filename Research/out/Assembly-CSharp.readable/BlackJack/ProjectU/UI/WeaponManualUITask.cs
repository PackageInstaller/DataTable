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

public sealed class WeaponManualUITask(string p1) : UITask(typeof(WeaponManualUITask).Name)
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

	public static WeaponManualUITask StartTask(WeaponInfo p1, UIIntent p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(WeaponManualUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is WeaponManualUITask result))
		{
			Debug.LogError("start RiftUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1);
		return base.OnStart(p1, p2);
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
			Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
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
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, (UIProcess p1, bool p2) =>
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

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			m_weaponInfo = uIIntentReturnable.GetClassParam<WeaponInfo>("WeaponInfo");
		}
	}

	private void OnQuitCb(UIControllerBase p1)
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

	private void MainCtrlOnEventOnArtifactShow(WeaponInfo p1)
	{
		ArtifactQuestUITask.StartUITask(m_currIntent, p1.CharacterId);
	}

	private void MainCtrlOnEventOnRefine(WeaponInfo p1, BagItem p2)
	{
		ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(p2.m_itemId);
		DoWeaponGradeUp(weaponGradeInfoByItemId);
	}

	private void OnPathCb(ItemType p1, int p2, int p3)
	{
		SaveIntent(m_mainCtrl.m_curOpenManualItemCtrl);
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}

	private void SaveIntent(WeaponManualItemUIController p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("WeaponManualItemUIController", p1);
		}
	}

	private void DoWeaponGradeUp(ConfigDataWeaponGradeInfo p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SmeltCompose))
		{
			return;
		}
		int charId = p1.CharId;
		IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(charId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		if (configDataCharacterInfo == null)
		{
			Debug.LogError("In WeaponManualUITask.DoWeaponGradeUp, ConfigDataCharacterInfo is null!");
			return;
		}
		string arg = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		if (staticActor == null)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip7), arg));
			return;
		}
		WeaponInfo weaponInfo = staticActor._0024JNd();
		int grade = weaponInfo.Grade;
		if (p1.Grade != grade)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeTip8), ConfigDataUtils._0024Shb(p1.NameStrKey)));
			return;
		}
		m_playerContext.GamePlayer._0024kOD(charId, out var p2);
		if (p2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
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
