using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeDifficultUITask(string p1) : UITask(p1)
{
	private FaBaoChallengeDifficultUIController m_mainCtrl;

	private int m_difficultyLevel;

	private List<int> m_difficultyList;

	private Action<int> m_confirmCallBack;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoChallengeDifficultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaoJianZhengFengPrefab_ABS/BaoJianDifficultySelectionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoChallengeDifficultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoChallengeDifficultUIController"),
			m_ctrlName = "FaBaoChallengeDifficultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1, List<int> p2, Action<int> p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FaBaoChallengeDifficultUITask).Name);
		uIIntentCustom.SetParam("lv", p1);
		uIIntentCustom.SetParam("list", p2);
		uIIntentCustom.SetParam("confirm", p3);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoChallengeDifficultUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_difficultyList.IndexOf(m_difficultyLevel), m_difficultyList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
		if (m_confirmCallBack != null)
		{
			int index = Mathf.Clamp(m_mainCtrl.selectIdx, 0, m_difficultyList.Count - 1);
			m_confirmCallBack(m_difficultyList.get_Item(index));
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_difficultyLevel = uIIntentCustom.GetStructParam<int>("lv");
			m_difficultyList = uIIntentCustom.GetClassParam<List<int>>("list");
			m_confirmCallBack = uIIntentCustom.GetClassParam<Action<int>>("confirm");
		}
	}
}
