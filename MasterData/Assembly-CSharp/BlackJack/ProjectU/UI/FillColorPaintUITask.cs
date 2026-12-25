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

public class FillColorPaintUITask(string p1) : UITask(typeof(FillColorPaintUITask).Name)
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

	public static FillColorPaintUITask StartUITask(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FillColorPaintUITask).Name);
		uIIntentReturnable.SetParam(PaintAreaIdStrKey, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) is FillColorPaintUITask result))
		{
			Debug.LogError("start FillColorPaintUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		EnableTick(p1: false);
		base.OnStop();
	}

	protected override void OnPause()
	{
		EnableTick(p1: false);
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
			PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
		}
	}

	private void OnReturnButtonClick(UIControllerBase p1)
	{
		Debug.Log("OnReturnButtonClick");
		EnableTick(p1: false);
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnCheckButtonClick(UIControllerBase p1)
	{
		Debug.Log("OnCheckButtonClick");
		SetSelectMuralRegion(0);
		SetSelectCheckBtn(p1: true);
		FillColorMuralAreaUI currentMuralAreaUI = m_bgUIController.GetCurrentMuralAreaUI();
		if (currentMuralAreaUI == null)
		{
			Debug.LogError("OnCheckButtonClick areaUI is null! ");
		}
		else
		{
			currentMuralAreaUI.AllRegionComplete(p1: true);
		}
	}

	private void OnResetButtonClick(UIControllerBase p1)
	{
		Debug.Log("OnResetButtonClick");
		m_bgUIController.GetCurrentMuralAreaUI().ReSetAllRegionToNoColor();
		m_hasPainted = true;
		RefreshBottomBtnUI();
	}

	private void OnCancelButtonClick(UIControllerBase p1)
	{
		Debug.Log("OnCancelButtonClick");
		m_bgUIController.GetCurrentMuralAreaUI().RefreshToHistoryOrNoColor();
		m_hasPainted = false;
		RefreshBottomBtnUI();
	}

	private void OnSaveButtonClick(UIControllerBase p1)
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

	private void OnMuralRegionButtonClick(FillColorPaintMuralRegionBtnUI p1)
	{
		Debug.Log($"OnMuralRegionButtonClick muralRegionId: {p1.m_muralRegionId.ToString()} ");
		SetSelectCheckBtn(p1: false);
		SetSelectMuralRegion(p1.m_muralRegionId);
		int structParam = (CurrentIntent as UIIntentReturnable).GetStructParam<int>(PaintAreaIdStrKey);
		SetSelectColor(DunHuangHelper.GetFirstColorId(structParam));
	}

	private void OnColorBtnClick(FillColorPaintColorBtnUI p1)
	{
		Debug.Log($"OnColorBtnClick colorConfigId:{p1.m_colorConfigId} isUnlock:{p1.m_isUnlock}");
		if (!p1.m_isUnlock)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_DunHuangDrawColorLockTip);
		}
		else
		{
			SetSelectColor(p1.m_colorConfigId);
		}
	}

	private void SetSelectColor(int p1)
	{
		m_paintState = ((p1 != 0) ? PaintState.WaitToPaint : PaintState.NotSelectColor);
		m_selectedColorId = p1;
		m_mainCtrl.SelectColorBtn(m_selectedColorId);
	}

	private void SetSelectMuralRegion(int p1)
	{
		m_selectedMuralRegionId = p1;
		m_mainCtrl.SetSelectMuralRegionBtn(p1);
		if (p1 != 0)
		{
			m_bgUIController.GetCurrentMuralAreaUI().SetSelectRegion(p1);
			m_currentMuralRegionUI = m_bgUIController.GetCurrentMuralAreaUI().GetMuralRegionUI(p1);
		}
		else
		{
			m_currentMuralRegionUI = null;
		}
		SetSelectColor(0);
	}

	private void SetSelectCheckBtn(bool p1)
	{
		m_isSelectCheckBtn = p1;
		m_mainCtrl.SetSelectCheckBtn(p1);
		m_mainCtrl.ShowColorUI(!p1);
	}

	public void EnableTick(bool p1)
	{
		if (!(m_enableTick & p1) && (m_enableTick || p1))
		{
			m_enableTick = p1;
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

	private void Tick(float p1)
	{
		switch (m_paintState)
		{
		case PaintState.WaitToPaint:
		{
			if (DunHuangHelper.IsButtonDown() && DunHuangHelper.IsClickTargetRegion(out var p2, m_currentMuralRegionUI.gameObject.name))
			{
				Debug.LogError("IsButtonDown");
				m_paintState = PaintState.WaitFingerMove;
				m_startPaintPos = p2;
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
				m_currentMuralRegionUI.ShowNoneUI(p1: true);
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
				Painting(p1);
			}
			break;
		case PaintState.NotSelectColor:
			break;
		}
	}

	private void Painting(float p1)
	{
		if (!m_currentMuralRegionUI.IsFillToFinalColor())
		{
			m_currentMuralRegionUI.Painting(p1);
			if (m_currentMuralRegionUI.IsFillToFinalColor())
			{
				m_currentMuralRegionUI.ShowCompleteUI(p1: false);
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

	private void ReSet(int p1)
	{
		m_selectedColorId = 0;
		m_bgUIController.ShowMuralArea(p1, p2: true);
		m_mainCtrl.RefreshColorUI(p1);
		m_mainCtrl.RefreshMuralRegionBtnUI(p1);
		OnCheckButtonClick(null);
		EnableTick(p1: true);
		m_hasPainted = false;
		RefreshBottomBtnUI();
	}
}
