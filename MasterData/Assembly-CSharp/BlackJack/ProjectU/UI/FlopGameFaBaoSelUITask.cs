using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoSelUITask(string _1) : UITask(typeof(FlopGameFaBaoSelUITask).Name)
{
	private FlopGameFaBaoSelUIController m_mainCtrl;

	public static List<ConfigDataTearlessGateFaBaoFacultyInfo> m_confs = new List<ConfigDataTearlessGateFaBaoFacultyInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameFaBaoSelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTear2Prefab_ABS/DoorWithoutTears2ChooseUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameFaBaoSelUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameFaBaoSelUIController"),
			m_ctrlName = "FlopGameFaBaoSelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameFaBaoSelUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameFaBaoSelUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as FlopGameFaBaoSelUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameFaBaoSelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_chooseButton", OnChooseCb);
			m_mainCtrl.SetButtonClickListener("m_removeButton", OnChooseCb);
			m_mainCtrl.SetButtonClickListener("m_clickArea", OnSelectCb);
		}
	}

	private void OnChooseCb(UIControllerBase _1)
	{
		m_mainCtrl.OnChooseCb();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.UpdatePanel();
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		m_confs.Clear();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BenXing");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnSelectCb(UIControllerBase _1)
	{
		Dictionary<int, ConfigDataTearlessGateFaBaoFacultyInfo> allConfigDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyInfo> item in allConfigDataTearlessGateFaBaoFacultyInfo)
		{
			if (GameStaticVar.gamePlayer._0024GnD(item.Value.ID) is FaBaoActor faBaoActor && faBaoActor._0024wjC())
			{
				num++;
			}
		}
		if ((m_confs.Count != 2 && num >= 2) || m_confs.Count == 0)
		{
			MessageBox.Show(StringTableId.StringTableId_StartDoorWithoutFaBao, SelectFabao, null);
		}
		else
		{
			SelectFabao();
		}
	}

	protected void SelectFabao()
	{
		FlopGameEntryUITask flopGameEntryUITask = UIUtility.FindUITaskWithType<FlopGameEntryUITask>();
		UIIntent intent = ((flopGameEntryUITask != null) ? flopGameEntryUITask.CurrentIntent : m_currIntent);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FlopGameUITask.CheckStartUITask(2, GetConfIds(), intent);
			Stop();
			UIUtility.StopUITask(typeof(FlopGameEntryUITask).Name);
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ShiLunGong");
	}

	public static List<int> GetConfIds()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateFaBaoFacultyInfo conf in m_confs)
		{
			list.Add(conf.ID);
		}
		return list;
	}
}
