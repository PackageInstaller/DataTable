using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FillColorMainUITask(string _1) : UITask(typeof(FillColorMainUITask).Name)
{
	[Flags]
	private enum StateMask
	{
		None = 0,
		Init = 2
	}

	private FillColorMainUIController m_mainCtrl;

	private DunHuangColorTipUIController m_colorTipCtrl;

	private FillColorBGUIController m_bguiController;

	private FillColorShareUIController m_shareUIController;

	private FillColorShareRecordShowUI m_shareRecordShowUI;

	private StateMask m_stateMask;

	private static string InitStrKey = "InitStrKey";

	private int m_selectedAreaIndex = 1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[5]
	{
		new LayerDesc
		{
			m_layerName = "FillColorMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangRepairUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		},
		new LayerDesc
		{
			m_layerName = "FillColorBGUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 1
		},
		new LayerDesc
		{
			m_layerName = "FillColorTipsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangTipUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 2
		},
		new LayerDesc
		{
			m_layerName = "FillColorShareUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangSharePrefab.prefab",
			m_isUILayer = true,
			m_index = 3
		},
		new LayerDesc
		{
			m_layerName = "FillColorShareRecordUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/RecordShowPanel.prefab",
			m_isUILayer = true,
			m_index = 4
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorMainUIController"),
			m_ctrlName = "FillColorMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorTipsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DunHuangColorTipUIController"),
			m_ctrlName = "DunHuangColorTipUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorBGUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorBGUIController"),
			m_ctrlName = "FillColorBGUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorShareUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorShareUIController"),
			m_ctrlName = "FillColorShareUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorShareRecordUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorShareRecordShowUI"),
			m_ctrlName = "FillColorShareRecordShowUI"
		}
	};

	private ConfigDataDunHuangMuralPaintInfo m_selectedAreaConfig => DunHuangHelper.GetPaintInfoByAreaIndex(DunHuangHelper.GetDunHuangActivityId(), m_selectedAreaIndex);

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FillColorMainUITask StartUITask(UIIntent _1, Action<bool> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FillColorMainUITask).Name);
		uIIntentReturnable.SetParam(InitStrKey, true);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is FillColorMainUITask result))
		{
			Debug.LogError("start FillColorMainUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_stateMask |= StateMask.Init;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
		}
		if (m_layerArray[3].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[3]);
		}
		if (m_layerArray[4].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[4]);
		}
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FillColorMainUIController;
			m_colorTipCtrl = m_uiCtrlArray[1] as DunHuangColorTipUIController;
			m_bguiController = m_uiCtrlArray[2] as FillColorBGUIController;
			m_shareUIController = m_uiCtrlArray[3] as FillColorShareUIController;
			m_shareRecordShowUI = m_uiCtrlArray[4] as FillColorShareRecordShowUI;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
			m_mainCtrl.SetButtonClickListener("m_shareBtn", OnShareBtnClick);
			m_mainCtrl.SetButtonClickListener("m_repairBtn", OnRepairBtnClick);
			m_mainCtrl.EventOnColorBtnClick += OnColorBtnClick;
			for (int i = 1; i <= 5; i++)
			{
				int index = i;
				m_mainCtrl.SetButtonClickListener($"m_area{i.ToString()}Btn", delegate
				{
					OnFillColorAreaBtnClick(index);
				});
			}
		}
		if (m_colorTipCtrl != null)
		{
			m_colorTipCtrl.SetActiveSafely(_1: false);
			m_colorTipCtrl.SetButtonClickListener("m_returnButton", OnColorTipsUIReturnBtnClick);
			m_colorTipCtrl.SetButtonClickListener("m_leftBtn", OnColorTipsUILeftBtnClick);
			m_colorTipCtrl.SetButtonClickListener("m_rightBtn", OnColorTipsUIRightBtnClick);
		}
		if (m_shareUIController != null)
		{
			m_shareUIController.SetActiveSafely(_1: false);
			m_shareUIController.SetButtonClickListener("m_backButton", OnShareUIReturnBtnClick);
			for (int num = 0; num < m_shareUIController.m_sharePictureUis.Count; num++)
			{
				int index2 = num;
				m_shareUIController.m_sharePictureUis.get_Item(num).m_btn.OnClick.AddListener(() =>
				{
					OnSharePictureItemClick(index2 + 1);
				});
			}
		}
		if (m_shareRecordShowUI != null)
		{
			m_shareRecordShowUI.SetActiveSafely(_1: false);
			m_shareRecordShowUI.SetButtonClickListener("m_backButton", OnShareRecordShowUIReturnBtnClick);
			m_shareRecordShowUI.SetButtonClickListener("m_previousButton", OnShareRecordLeftBtnClick);
			m_shareRecordShowUI.SetButtonClickListener("m_nextButton", OnShareRecordRightBtnClick);
			m_shareRecordShowUI.SetButtonClickListener("m_shareButton", OnShareRecordShareBtnClick);
		}
		if (m_bguiController != null)
		{
			m_bguiController.Init(FillColorWallPaintingUIController.MuralMode.FillColorPreview);
		}
	}

	protected override void UpdateView()
	{
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		if (uIIntentReturnable.GetStructParam<bool>(InitStrKey))
		{
			m_stateMask |= StateMask.Init;
			uIIntentReturnable.SetParam(InitStrKey, false);
		}
		if ((m_stateMask & StateMask.Init) != 0)
		{
			m_selectedAreaIndex = 1;
			m_mainCtrl.m_selectedAreaId = m_selectedAreaConfig.ID;
			PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
			PlayUIProcess(m_mainCtrl.SelectAreaUI(1, _1: true));
		}
		m_stateMask = StateMask.None;
		m_mainCtrl.RefreshColorUI(m_selectedAreaConfig.ID);
		m_mainCtrl.RefreshShareBtnUI();
		m_bguiController.ShowMuralArea(m_selectedAreaConfig.ID, _1: true);
	}

	private void OnReturnBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnReturnBtnClick");
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnShareBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareBtnClick");
		m_shareUIController.RefreshUI();
		PlayUIProcess(m_shareUIController.ShowMainUI(_1: true));
	}

	private void OnRepairBtnClick(UIControllerBase _1)
	{
		Debug.Log($"OnRepairBtnClick areaIndex:{m_selectedAreaIndex}");
		if (!DunHuangHelper.CanPaintMuralArea(m_selectedAreaConfig.ID))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DunHuangcolorLockTip);
			return;
		}
		FillColorPaintUITask.StartUITask(m_currIntent, m_selectedAreaConfig.ID, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnColorBtnClick(FillColorMainColorBtnUI _1)
	{
		Debug.Log($"OnColorBtnClick colorConfigId: {_1.m_colorConfigId}");
		m_colorTipCtrl.RefreshUI(_1.m_colorConfigId, m_selectedAreaConfig.ID);
		PlayUIProcess(m_colorTipCtrl.ShowMainUI(_1: true));
	}

	private void OnFillColorAreaBtnClick(int _1)
	{
		Debug.Log($"OnFillColorAreaBtnClick areaIndex: {_1.ToString()} ");
		int iD = DunHuangHelper.GetPaintInfoByAreaIndex(DunHuangHelper.GetDunHuangActivityId(), _1).ID;
		try
		{
			if (!GameStaticVar.gamePlayer._0024vlD(iD, _1: false, out var _))
			{
				ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(iD);
				ConfigDataDunHuangUIComplement configDataDunHuangUIComplement = ConfigDataLoader.Instance.GetConfigDataDunHuangUIComplement(configDataDunHuangMuralPaintInfo.PaintUnlock.get_Item(0).CondType);
				Debug.Log($"areaId: {configDataDunHuangMuralPaintInfo.PaintUnlock.get_Item(0).CondType}");
				ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataDunHuangUIComplement.ID);
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ((configDataUnrealSeaInfo != null) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId) : null);
				if (configDataUnrealSeaBattleSectionInfo == null)
				{
					Debug.LogError("ShowMuralArea battleSectionConfig==null ");
					return;
				}
				string text = ConfigDataUtils._0024kGb(configDataUnrealSeaBattleSectionInfo.NameStrKey);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DunHuangMuralLockTip, TipWindowUITask.TipType.Normal, text);
			}
			else
			{
				DunHuangHelper.OnDunHuangMuralAreaBtnClick(iD);
				m_selectedAreaIndex = _1;
				m_mainCtrl.m_selectedAreaId = iD;
				PlayUIProcess(m_mainCtrl.SelectAreaUI(_1));
				m_bguiController.ShowMuralArea(m_selectedAreaConfig.ID);
				StartUpdatePipeLine();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnShareUIReturnBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareUIReturnBtnClick");
		PlayUIProcess(m_shareUIController.ShowMainUI(_1: false), _1: true, delegate
		{
			StartUpdatePipeLine();
		});
	}

	private void OnSharePictureItemClick(int _1)
	{
		Debug.Log($"OnSharePictureItemClick bigMuralIndex: {_1.ToString()} ");
		FillColorShareItemUI fillColorShareItemUI = m_shareUIController.m_sharePictureUis.Find((FillColorShareItemUI fillColorShareItemUI2) => fillColorShareItemUI2.m_bigMuralIndex == _1);
		if (fillColorShareItemUI == null)
		{
			Debug.LogError($"bigMuralIndex 不存在 {_1}");
		}
		else if (fillColorShareItemUI.m_shareState == FillColorShareItemUI.ShareState.CanShare)
		{
			m_shareRecordShowUI.RefreshUI(fillColorShareItemUI.m_bigMuralId);
			PlayUIProcess(m_shareRecordShowUI.ShowMainUI(_1: true));
		}
	}

	private void OnShareRecordShowUIReturnBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareRecordShowUIReturnBtnClick");
		PlayUIProcess(m_shareRecordShowUI.ShowMainUI(_1: false), _1: true, delegate
		{
			StartUpdatePipeLine();
		});
	}

	private void OnColorTipsUIReturnBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnColorTipsUIReturnBtnClick");
		PlayUIProcess(m_colorTipCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			m_colorTipCtrl.SetActiveSafely(_1: false);
		});
	}

	private void OnColorTipsUILeftBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnColorTipsUILeftBtnClick");
		m_colorTipCtrl.ShowLeftColor();
	}

	private void OnColorTipsUIRightBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnColorTipsUIRightBtnClick");
		m_colorTipCtrl.ShowRightColor();
	}

	private void OnShareRecordLeftBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareRecordLeftBtnClick");
		m_shareRecordShowUI.SwitchBigMural(_1: true);
	}

	private void OnShareRecordRightBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareRecordRightBtnClick");
		m_shareRecordShowUI.SwitchBigMural(_1: false);
	}

	private void OnShareRecordShareBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnShareRecordShareBtnClick");
		ShareUITask.StartTask(null, null, OnEnterShare, OnBeforeShare, OnEndShare);
	}

	private void OnEnterShare()
	{
		m_shareRecordShowUI.HideUIForShare(_1: true);
	}

	private void OnBeforeShare()
	{
		Debug.Log("OnBeforeShare");
		DunHuangShareMuralNetTask dunHuangShareMuralNetTask = new DunHuangShareMuralNetTask(m_shareRecordShowUI.m_bigMuralId);
		dunHuangShareMuralNetTask.EventOnStop += (Task task) =>
		{
			DunHuangShareMuralNetTask dunHuangShareMuralNetTask2 = task as DunHuangShareMuralNetTask;
			if (dunHuangShareMuralNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(dunHuangShareMuralNetTask2.Result);
			}
		};
		dunHuangShareMuralNetTask.Start();
	}

	private void OnEndShare(int _1)
	{
		m_shareRecordShowUI.HideUIForShare(_1: false);
		m_shareRecordShowUI.RefreshLeftRightBtnUI();
	}
}
