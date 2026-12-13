using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeDifficultUITask(string _1) : UITask(_1)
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

	public static void StartUITask(int _1, List<int> _1, Action<int> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FaBaoChallengeDifficultUITask).Name);
		uIIntentCustom.SetParam("lv", _1);
		uIIntentCustom.SetParam("list", _1);
		uIIntentCustom.SetParam("confirm", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
		if (m_confirmCallBack != null)
		{
			int index = Mathf.Clamp(m_mainCtrl.selectIdx, 0, m_difficultyList.Count - 1);
			m_confirmCallBack(m_difficultyList.get_Item(index));
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_difficultyLevel = uIIntentCustom.GetStructParam<int>("lv");
			m_difficultyList = uIIntentCustom.GetClassParam<List<int>>("list");
			m_confirmCallBack = uIIntentCustom.GetClassParam<Action<int>>("confirm");
		}
	}
}
