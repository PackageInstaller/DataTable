using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillColorPaintUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public List<FillColorPaintColorBtnUI> m_colorBtnUIList = new List<FillColorPaintColorBtnUI>();

	public List<FillColorPaintMuralRegionBtnUI> m_muralRegionBtns = new List<FillColorPaintMuralRegionBtnUI>();

	public List<ConfigDataDunHuangMuralRegionInfo> m_regionInfos;

	public int MoveEffectiveLength;

	public bool UseDebug;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_checkButton;

	[AutoBind("./Root/BottomButtonGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Root/BottomButtonGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Root/BottomButtonGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveButton;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area1;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area2;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area3;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area4;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area5;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area6", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area6;

	[AutoBind("./Root/LeftButtonGroup/Scroll View/Viewport/Content/Area7", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area7;

	[AutoBind("./Root/RightButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_colorGroupRoot;

	[AutoBind("./Root/RightButtonGroup/ColorButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_colorBtnTemplate;

	public event Action<FillColorPaintColorBtnUI> EventOnColorBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		InitColorBtn();
		InitMuralRegionBtn();
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshColorUI(int p1)
	{
		Debug.Log($"RefreshColorUI areaId:{p1}");
		foreach (FillColorPaintColorBtnUI colorBtnUI in m_colorBtnUIList)
		{
			colorBtnUI.m_colorConfigId = 0;
			colorBtnUI.SetActiveSafely(p2: false);
		}
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		for (int i = 0; i < configDataDunHuangMuralPaintInfo.NeedColorInfos.Count; i++)
		{
			m_colorBtnUIList.get_Item(i).SetColor(configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(i));
		}
	}

	public void ShowColorUI(bool p1)
	{
		foreach (FillColorPaintColorBtnUI colorBtnUI in m_colorBtnUIList)
		{
			if (colorBtnUI.m_colorConfigId != 0)
			{
				colorBtnUI.SetActiveSafely(p1);
			}
		}
	}

	public void RefreshMuralRegionBtnUI(int p1)
	{
		foreach (FillColorPaintMuralRegionBtnUI muralRegionBtn in m_muralRegionBtns)
		{
			muralRegionBtn.SetActiveSafely(p2: false);
		}
		if (!DunHuangHelper.GetMuralRegionInfoDic().TryGetValue(p1, out m_regionInfos))
		{
			Debug.LogError($"regionInfoList不存在 areaId:{p1}");
			return;
		}
		for (int i = 0; i < m_regionInfos.Count; i++)
		{
			m_muralRegionBtns.get_Item(i).SetData(p1, m_regionInfos.get_Item(i).ID);
			m_muralRegionBtns.get_Item(i).SetSelect(p1: false);
			m_muralRegionBtns.get_Item(i).SetActiveSafely(p2: true);
		}
	}

	public void SelectColorBtn(int p1)
	{
		foreach (FillColorPaintColorBtnUI colorBtnUI in m_colorBtnUIList)
		{
			colorBtnUI.SetSelect(p1 == colorBtnUI.m_colorConfigId);
		}
	}

	public void SetSelectMuralRegionBtn(int p1)
	{
		for (int i = 0; i < m_regionInfos.Count; i++)
		{
			m_muralRegionBtns.get_Item(i).SetSelect(m_muralRegionBtns.get_Item(i).m_muralRegionId == p1);
		}
	}

	public void SetSelectCheckBtn(bool p1)
	{
		m_checkButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "SelectedImage" : "Unselected");
	}

	public void SetReSetBtnState(bool p1)
	{
		m_resetButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Normal" : "Dark", p2: true, p3: false);
		m_resetButton.enabled = p1;
	}

	public void SetCancelBtnState(bool p1)
	{
		m_cancelButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Normal" : "Dark", p2: true, p3: false);
		m_cancelButton.enabled = p1;
	}

	public void SetSaveBtnState(bool p1)
	{
		m_saveButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "Normal" : "Dark", p2: true, p3: false);
		m_saveButton.enabled = p1;
	}

	private void InitColorBtn()
	{
		m_colorBtnTemplate.SetActiveSafely(p2: false);
		int num = DunHuangHelper.MaxColorCountInFillColorGame();
		for (int i = 0; i < num; i++)
		{
			FillColorPaintColorBtnUI colorBtnUI = GameObjectUtility.AddControllerToGameObject<FillColorPaintColorBtnUI>(UnityEngine.Object.Instantiate(m_colorBtnTemplate.gameObject, m_colorGroupRoot));
			colorBtnUI.m_colorBtn.OnClick.AddListener(() =>
			{
				if (EventOnColorBtnClick != null)
				{
					EventOnColorBtnClick(colorBtnUI);
				}
			});
			m_colorBtnUIList.Add(colorBtnUI);
		}
	}

	private void InitMuralRegionBtn()
	{
		foreach (ButtonEx item in new List<ButtonEx> { m_area1, m_area2, m_area3, m_area4, m_area5, m_area6, m_area7 })
		{
			m_muralRegionBtns.Add(GameObjectUtility.AddControllerToGameObject<FillColorPaintMuralRegionBtnUI>(item.gameObject));
		}
	}
}
