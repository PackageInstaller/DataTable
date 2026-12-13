using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorPaintUITask(string _1) : UITask(typeof(FillColorPaintUITask).Name)
{
	public enum PaintState
	{
		NotSelectColor,
		WaitToPaint,
		WaitFingerMove,
		Painting
	}

	private Vector2 m_startPaintPos = Vector2.zero;

	private bool m_hasPainted;

	private FillColorMuralRegionUI m_currentMuralRegionUI;

	private bool m_enableTick;

	private PaintState m_paintState;

	private int m_selectedMuralRegionId;

	private int m_selectedColorId;

	private bool m_isSelectCheckBtn;

	private FillColorPaintUIController m_mainCtrl;

	private FillColorBGUIController m_bgUIController;

	private static string PaintAreaIdStrKey = "PaintAreaIdStrKey";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FillColorPaintMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangCheckPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		},
		new LayerDesc
		{
			m_layerName = "FillColorPaintBGUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 1
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorPaintMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorPaintUIController"),
			m_ctrlName = "FillColorPaintUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FillColorPaintBGUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorBGUIController"),
			m_ctrlName = "FillColorBGUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FillColorPaintUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FillColorPaintUITask).Name);
		uIIntentReturnable.SetParam(PaintAreaIdStrKey, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is FillColorPaintUITask result))
		{
			Debug.LogError("start FillColorPaintUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		EnableTick(_1: false);
		base.OnStop();
	}

	protected override void OnPause()
	{
		EnableTick(_1: false);
		base.OnPause();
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
			m_mainCtrl = m_uiCtrlArray[0] as FillColorPaintUIController;
			m_bgUIController = m_uiCtrlArray[1] as FillColorBGUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnReturnButtonClick);
			m_mainCtrl.SetButtonClickListener("m_checkButton", OnCheckButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCancelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_saveButton", OnSaveButtonClick);
			m_mainCtrl.EventOnColorBtnClick += OnColorBtnClick;
			for (int i = 0; i < m_mainCtrl.m_muralRegionBtns.Count; i++)
			{
				int index = i;
				m_mainCtrl.m_muralRegionBtns.get_Item(i).m_btn.OnClick.AddListener(() =>
				{
					OnMuralRegionButtonClick(m_mainCtrl.m_muralRegionBtns.get_Item(index));
				});
			}
		}
		if (m_bgUIController != null)
		{
			m_bgUIController.Init(FillColorWallPaintingUIController.MuralMode.InPaint);
		}
	}

	protected override void UpdateView()
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		int structParam = (CurrentIntent as UIIntentReturnable).GetStructParam<int>(PaintAreaIdStrKey);
		if (pipeLineCtx.m_isTaskResume || pipeLineCtx.m_isInitPipeLine)
		{
			ReSet(structParam);
			PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
		}
	}

	private void OnReturnButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnReturnButtonClick");
		EnableTick(_1: false);
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnCheckButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnCheckButtonClick");
		SetSelectMuralRegion(0);
		SetSelectCheckBtn(_1: true);
		FillColorMuralAreaUI currentMuralAreaUI = m_bgUIController.GetCurrentMuralAreaUI();
		if (currentMuralAreaUI == null)
		{
			Debug.LogError("OnCheckButtonClick areaUI is null! ");
		}
		else
		{
			currentMuralAreaUI.AllRegionComplete(_1: true);
		}
	}

	private void OnResetButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnResetButtonClick");
		m_bgUIController.GetCurrentMuralAreaUI().ReSetAllRegionToNoColor();
		m_hasPainted = true;
		RefreshBottomBtnUI();
	}

	private void OnCancelButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnCancelButtonClick");
		m_bgUIController.GetCurrentMuralAreaUI().RefreshToHistoryOrNoColor();
		m_hasPainted = false;
		RefreshBottomBtnUI();
	}

	private void OnSaveButtonClick(UIControllerBase _1)
	{
		Debug.Log("OnSaveButtonClick");
		int muralAreaId = m_bgUIController.GetCurrentMuralAreaUI().m_muralAreaId;
		List<DunHuangMuralRegionInfo> muralRegionInfoList = m_bgUIController.GetCurrentMuralAreaUI().GetMuralRegionInfoList();
		DunHuangMuralRepairPaintNetTask dunHuangMuralRepairPaintNetTask = new DunHuangMuralRepairPaintNetTask(muralAreaId, muralRegionInfoList);
		dunHuangMuralRepairPaintNetTask.EventOnStop += (Task task) =>
		{
			DunHuangMuralRepairPaintNetTask dunHuangMuralRepairPaintNetTask2 = task as DunHuangMuralRepairPaintNetTask;
			if (dunHuangMuralRepairPaintNetTask2.Result == 0)
			{
				m_hasPainted = false;
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(dunHuangMuralRepairPaintNetTask2.Result);
			}
			RefreshBottomBtnUI();
		};
		dunHuangMuralRepairPaintNetTask.Start();
	}

	private void OnMuralRegionButtonClick(FillColorPaintMuralRegionBtnUI _1)
	{
		Debug.Log($"OnMuralRegionButtonClick muralRegionId: {_1.m_muralRegionId.ToString()} ");
		SetSelectCheckBtn(_1: false);
		SetSelectMuralRegion(_1.m_muralRegionId);
		int structParam = (CurrentIntent as UIIntentReturnable).GetStructParam<int>(PaintAreaIdStrKey);
		SetSelectColor(DunHuangHelper.GetFirstColorId(structParam));
	}

	private void OnColorBtnClick(FillColorPaintColorBtnUI _1)
	{
		Debug.Log($"OnColorBtnClick colorConfigId:{_1.m_colorConfigId} isUnlock:{_1.m_isUnlock}");
		if (!_1.m_isUnlock)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DunHuangDrawColorLockTip);
		}
		else
		{
			SetSelectColor(_1.m_colorConfigId);
		}
	}

	private void SetSelectColor(int _1)
	{
		m_paintState = ((_1 != 0) ? PaintState.WaitToPaint : PaintState.NotSelectColor);
		m_selectedColorId = _1;
		m_mainCtrl.SelectColorBtn(m_selectedColorId);
	}

	private void SetSelectMuralRegion(int _1)
	{
		m_selectedMuralRegionId = _1;
		m_mainCtrl.SetSelectMuralRegionBtn(_1);
		if (_1 != 0)
		{
			m_bgUIController.GetCurrentMuralAreaUI().SetSelectRegion(_1);
			m_currentMuralRegionUI = m_bgUIController.GetCurrentMuralAreaUI().GetMuralRegionUI(_1);
		}
		else
		{
			m_currentMuralRegionUI = null;
		}
		SetSelectColor(0);
	}

	private void SetSelectCheckBtn(bool _1)
	{
		m_isSelectCheckBtn = _1;
		m_mainCtrl.SetSelectCheckBtn(_1);
		m_mainCtrl.ShowColorUI(!_1);
	}

	public void EnableTick(bool _1)
	{
		if (!(m_enableTick & _1) && (m_enableTick || _1))
		{
			m_enableTick = _1;
			if (m_enableTick)
			{
				Singleton<TickManager>.Instance.RegisterGlobalTick(Tick);
			}
			else
			{
				Singleton<TickManager>.Instance.UnregisterGlobalTick(Tick);
			}
		}
	}

	private void Tick(float _1)
	{
		switch (m_paintState)
		{
		case PaintState.WaitToPaint:
		{
			if (DunHuangHelper.IsButtonDown() && DunHuangHelper.IsClickTargetRegion(out var _2, m_currentMuralRegionUI.gameObject.name))
			{
				Debug.LogError("IsButtonDown");
				m_paintState = PaintState.WaitFingerMove;
				m_startPaintPos = _2;
			}
			break;
		}
		case PaintState.WaitFingerMove:
		{
			if (DunHuangHelper.IsButtonUp())
			{
				Debug.LogError("IsButtonUp");
				m_paintState = PaintState.WaitToPaint;
				break;
			}
			int num = ((!m_mainCtrl.UseDebug) ? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DunHuangDrawMoveEffectiveLength) : m_mainCtrl.MoveEffectiveLength);
			if (Vector2.Distance(DunHuangHelper.GetPaintingPos(), m_startPaintPos) > (float)num)
			{
				m_paintState = PaintState.Painting;
				m_currentMuralRegionUI.ShowNoneUI(_1: true);
				m_currentMuralRegionUI.PaintingStart(m_selectedColorId);
			}
			break;
		}
		case PaintState.Painting:
			if (DunHuangHelper.IsButtonUp())
			{
				Debug.LogError("IsButtonUp");
				m_paintState = PaintState.WaitToPaint;
				m_currentMuralRegionUI.PaintingEnd();
				OnPaintingEnd();
			}
			else
			{
				Painting(_1);
			}
			break;
		case PaintState.NotSelectColor:
			break;
		}
	}

	private void Painting(float _1)
	{
		if (!m_currentMuralRegionUI.IsFillToFinalColor())
		{
			m_currentMuralRegionUI.Painting(_1);
			if (m_currentMuralRegionUI.IsFillToFinalColor())
			{
				m_currentMuralRegionUI.ShowCompleteUI(_1: false);
			}
		}
	}

	private void OnPaintingEnd()
	{
		m_hasPainted = true;
		RefreshBottomBtnUI();
	}

	private void RefreshBottomBtnUI()
	{
		Debug.Log("RefreshBottomBtnUI");
		bool reSetBtnState = m_bgUIController.GetCurrentMuralAreaUI().AnyRegionHasColor();
		m_mainCtrl.SetReSetBtnState(reSetBtnState);
		m_mainCtrl.SetCancelBtnState(m_hasPainted);
		bool saveBtnState = m_bgUIController.GetCurrentMuralAreaUI().HasDiffColorCompareHistory();
		m_mainCtrl.SetSaveBtnState(saveBtnState);
	}

	private void ReSet(int _1)
	{
		m_selectedColorId = 0;
		m_bgUIController.ShowMuralArea(_1, _1: true);
		m_mainCtrl.RefreshColorUI(_1);
		m_mainCtrl.RefreshMuralRegionBtnUI(_1);
		OnCheckButtonClick(null);
		EnableTick(_1: true);
		m_hasPainted = false;
		RefreshBottomBtnUI();
	}
}
