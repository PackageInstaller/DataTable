using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillColorMainUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	public ButtonEx[] m_fillColorAreaBtns;

	public List<FillColorMainColorBtnUI> m_colorBtnUIList = new List<FillColorMainColorBtnUI>();

	public int m_selectedAreaId;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./Root/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./Root/RepairButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_repairBtn;

	[AutoBind("./Root/AreaGroup/Area1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area1Btn;

	[AutoBind("./Root/AreaGroup/Area2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area2Btn;

	[AutoBind("./Root/AreaGroup/Area3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area3Btn;

	[AutoBind("./Root/AreaGroup/Area4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area4Btn;

	[AutoBind("./Root/AreaGroup/Area5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_area5Btn;

	[AutoBind("./Root/RightTopButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_colorGroupRoot;

	[AutoBind("./Root/RightTopButtonGroup/ColorButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_colorBtnTemplate;

	public event Action<FillColorMainColorBtnUI> EventOnColorBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_fillColorAreaBtns = new ButtonEx[5] { m_area1Btn, m_area2Btn, m_area3Btn, m_area4Btn, m_area5Btn };
		InitColorUI();
	}

	private void ClearRedPoint()
	{
		LocalUserConfig.Instance.Data.DunHuangEnteredMuralAreaIds = null;
		LocalUserConfig.Instance.Save();
		DunHuangHelper.UpdateDunHuangPaintMuralRedPoint();
	}

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess SelectAreaUI(int _1, bool _1 = false)
	{
		m_selectedAreaId = DunHuangHelper.GetPaintInfoByAreaIndex(DunHuangHelper.GetDunHuangActivityId(), _1).ID;
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[m_fillColorAreaBtns.Length];
		for (int i = 0; i < m_fillColorAreaBtns.Length; i++)
		{
			int num = i + 1;
			ConfigDataDunHuangMuralPaintInfo paintInfoByAreaIndex = DunHuangHelper.GetPaintInfoByAreaIndex(DunHuangHelper.GetDunHuangActivityId(), num);
			string text = null;
			if (_1 != num)
			{
				text = (GameStaticVar.gamePlayer._0024vlD(paintInfoByAreaIndex.ID, _1: false, out var _) ? "Normal" : "Grey");
			}
			else
			{
				text = "Selected";
			}
			array[i] = new UIPlayingEffectInfo(m_fillColorAreaBtns[i].GetComponent<CommonUIStateController>(), text, _1);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public void RefreshColorUI(int _1)
	{
		Debug.Log($"RefreshColorUI areaId:{_1}");
		foreach (FillColorMainColorBtnUI colorBtnUI in m_colorBtnUIList)
		{
			colorBtnUI.SetActiveSafely(_1: false);
		}
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		for (int i = 0; i < configDataDunHuangMuralPaintInfo.NeedColorInfos.Count; i++)
		{
			m_colorBtnUIList.get_Item(i).RefreshUI(configDataDunHuangMuralPaintInfo.NeedColorInfos.get_Item(i));
			m_colorBtnUIList.get_Item(i).SetActiveSafely(_1: true);
		}
	}

	public void RefreshShareBtnUI()
	{
		m_shareBtn.SetActiveSafely(DunHuangHelper.CanShowShareMuralBtn());
	}

	private void InitColorUI()
	{
		m_colorBtnTemplate.SetActiveSafely(_1: false);
		int num = DunHuangHelper.MaxColorCountInFillColorGame();
		for (int i = 0; i < num; i++)
		{
			FillColorMainColorBtnUI colorBtnUI = GameObjectUtility.AddControllerToGameObject<FillColorMainColorBtnUI>(UnityEngine.Object.Instantiate(m_colorBtnTemplate.gameObject, m_colorGroupRoot));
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
}
