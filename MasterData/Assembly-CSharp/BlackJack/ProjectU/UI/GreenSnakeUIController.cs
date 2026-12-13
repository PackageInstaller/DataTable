using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeUIController : UIControllerBase
{
	public bool m_isPlayPageAni;

	private ILBOperationalActivityBase m_activityBase;

	private ConfigDataUnrealSeaSetting m_confSeaSetting;

	private GreenSnakeSpineContentController m_spineContentCtrl;

	private GameObjectPool<GreenSnakeLevelItemUIController> m_levelPool = new GameObjectPool<GreenSnakeLevelItemUIController>();

	public GreenSnakeLevelItemUIController m_curItemCtrl;

	public UnrealSeaNodeChapterType m_curChapterType = UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie;

	private List<ConfigDataUnrealSeaInfo> m_shangConfList = new List<ConfigDataUnrealSeaInfo>();

	private List<ConfigDataUnrealSeaInfo> m_xiaConfList = new List<ConfigDataUnrealSeaInfo>();

	private List<GreenSnakeLevelItemUIController> m_shangItemList = new List<GreenSnakeLevelItemUIController>();

	private List<GreenSnakeLevelItemUIController> m_xiaItemList = new List<GreenSnakeLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./TransmigrationButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_transmigrationButton;

	[AutoBind("./TransmigrationButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Detail/ButtonGroup/OneceAgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_onceAgainButton;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title;

	[AutoBind("./Title/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Title/Magnify", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_magnify;

	[AutoBind("./Title/Magnify/MagnifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_magnifyButton;

	[AutoBind("./Title/Magnify/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_inButton;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupCtrl;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_buttonGroup;

	[AutoBind("./Detail/ButtonGroup/ButtonGroup/GreenButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_greenButton;

	[AutoBind("./Detail/ButtonGroup/ButtonGroup/WhiteGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_whiteGroup;

	[AutoBind("./TransmigrationButton/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_energy;

	[AutoBind("./TransmigrationButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueTxt;

	[AutoBind("./Detail/ButtonGroup/OneceAgainButton/ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showState;

	private List<GreenSnakeLevelItemUIController> CurItemList
	{
		get
		{
			if (m_curChapterType == UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie)
			{
				return m_shangItemList;
			}
			return m_xiaItemList;
		}
	}

	private List<ConfigDataUnrealSeaInfo> CurConfList
	{
		get
		{
			if (m_curChapterType == UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie)
			{
				return m_shangConfList;
			}
			return m_xiaConfList;
		}
	}

	public event Action<ConfigDataUnrealSeaInfo> EventOnClick;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateView(ILBOperationalActivityBase _1, int _1 = 0)
	{
		m_activityBase = _1;
		InitData(_1);
		InitList();
		ShowList(_1);
		PlayCurItemSelectState();
		UpdateContent();
		UpdateOnceAgainBtn();
	}

	public void UpdatePageChg()
	{
		m_shangItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
		{
			greenSnakeLevelItemUIController.SetActiveSafely(_1: true);
		});
		m_xiaItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
		{
			greenSnakeLevelItemUIController.SetActiveSafely(_1: true);
		});
		LockUITask.ShowLockUI(LockUIType.GameLock);
		bool isShang = m_curChapterType == UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie;
		m_curItemCtrl.SetSelect(_1: false);
		m_curItemCtrl = null;
		m_curChapterType = ((!isShang) ? UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie : UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_DownTie);
		string text = (isShang ? "Show" : "ShowBack");
		m_buttonGroup.enabled = true;
		m_buttonGroupCtrl.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			m_isPlayPageAni = false;
			if (m_curItemCtrl != null)
			{
				m_curItemCtrl.SetSelect(_1: true);
			}
			m_shangItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
			{
				greenSnakeLevelItemUIController.SetActiveSafely(!isShang);
			});
			m_xiaItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
			{
				greenSnakeLevelItemUIController.SetActiveSafely(isShang);
			});
			LockUITask.HideLockUI();
		});
		ShowList();
		if (m_curItemCtrl != null)
		{
			PlayChapterAni(0, m_curItemCtrl.ConfSeaInfo.ID);
		}
		UpdateContent();
		UpdateOnceAgainBtn();
	}

	public void OnceAgainShowEff()
	{
		m_showState.SetToUIStateExtra("Show");
	}

	public void PlayCharActor()
	{
		m_spineContentCtrl.CreateActorSpine(m_curItemCtrl.ConfSeaInfo.ID);
	}

	public void ClearCharActor()
	{
		m_spineContentCtrl.ClearCharActor();
	}

	public void PlayChapterAni(int _1, int _1, bool _1 = true)
	{
		if (_1)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
		}
		if (_1 != 0)
		{
			m_spineContentCtrl.PlayChapterOutAnimation(_1, () =>
			{
				if (_1 != 0)
				{
					PlayChapterAni(0, _1);
				}
			});
			return;
		}
		m_spineContentCtrl.PlayChapterAnimation(_1);
		if (_1)
		{
			Singleton<TimerManager>.Instance.Start(1f, () =>
			{
				LockUITask.HideLockUI();
			});
		}
	}

	public void PlayPassAnimation(Action _1 = null)
	{
		m_spineContentCtrl.PlayPassAnimation(_1);
	}

	public void SetPassSpineActive(bool _1)
	{
		m_spineContentCtrl.SetPassSpineActive(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_greenButton.transform.childCount; i++)
		{
			GreenSnakeLevelItemUIController greenSnakeLevelItemUIController = GameObjectUtility.AddControllerToGameObject<GreenSnakeLevelItemUIController>(m_greenButton.transform.GetChild(i).gameObject);
			greenSnakeLevelItemUIController.EventOnClickCb += OnEventOnClickCb;
			m_shangItemList.Add(greenSnakeLevelItemUIController);
		}
		for (int j = 0; j < m_whiteGroup.transform.childCount; j++)
		{
			GreenSnakeLevelItemUIController greenSnakeLevelItemUIController2 = GameObjectUtility.AddControllerToGameObject<GreenSnakeLevelItemUIController>(m_whiteGroup.transform.GetChild(j).gameObject);
			greenSnakeLevelItemUIController2.EventOnClickCb += OnEventOnClickCb;
			m_xiaItemList.Add(greenSnakeLevelItemUIController2);
		}
		m_spineContentCtrl = GameObjectUtility.AddControllerToGameObject<GreenSnakeSpineContentController>(m_spineDummy);
	}

	private void InitData(int _1)
	{
		m_shangConfList.Clear();
		m_xiaConfList.Clear();
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		GreenSnakeUtils.GetConfList(ref m_confSeaSetting, list);
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (item.ChapterType == UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie)
			{
				m_shangConfList.Add(item);
			}
			else
			{
				m_xiaConfList.Add(item);
			}
		}
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo != null)
		{
			m_curChapterType = configDataUnrealSeaInfo.ChapterType;
		}
	}

	private void InitList()
	{
		m_buttonGroup.enabled = false;
		m_shangItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
		{
			greenSnakeLevelItemUIController.SetActiveSafely(_1: false);
			greenSnakeLevelItemUIController.GetComponent<CanvasGroup>().alpha = 1f;
		});
		m_xiaItemList.ForEach((GreenSnakeLevelItemUIController greenSnakeLevelItemUIController) =>
		{
			greenSnakeLevelItemUIController.SetActiveSafely(_1: false);
			greenSnakeLevelItemUIController.GetComponent<CanvasGroup>().alpha = 1f;
		});
	}

	private void ShowList(int _1 = 0)
	{
		List<GreenSnakeLevelItemUIController> curItemList = CurItemList;
		List<ConfigDataUnrealSeaInfo> curConfList = CurConfList;
		for (int i = 0; i < curItemList.Count; i++)
		{
			GreenSnakeLevelItemUIController greenSnakeLevelItemUIController = curItemList.get_Item(i);
			if (i < curConfList.Count)
			{
				greenSnakeLevelItemUIController.SetActiveSafely(_1: true);
				greenSnakeLevelItemUIController.ShowItem(curConfList.get_Item(i), i);
				if (_1 != 0 && _1 == curConfList.get_Item(i).ID)
				{
					m_curItemCtrl = greenSnakeLevelItemUIController;
				}
			}
			else
			{
				greenSnakeLevelItemUIController.SetActiveSafely(_1: false);
			}
			if (m_curItemCtrl == null)
			{
				m_curItemCtrl = greenSnakeLevelItemUIController;
			}
		}
	}

	private void PlayCurItemSelectState()
	{
		if (m_curItemCtrl != null)
		{
			m_curItemCtrl.SetSelect(_1: true);
			PlayChapterAni(0, m_curItemCtrl.ConfSeaInfo.ID);
		}
	}

	public void UpdateOnceAgainBtn()
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_xiaConfList.get_Item(0);
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024PzD(m_activityBase._0024pIe(), configDataUnrealSeaInfo.ID, out );
		m_onceAgainButton.SetActiveSafely(flag);
		CanvasGroup component = m_onceAgainButton.GetComponent<CanvasGroup>();
		if ((bool)component)
		{
			component.alpha = 1f;
		}
		m_showState.SetToUIStateExtra("Normal");
	}

	private void OnEventOnClickCb(GreenSnakeLevelItemUIController _1)
	{
		if (m_isPlayPageAni || m_curItemCtrl == _1)
		{
			return;
		}
		if (!_1.IsUnLock)
		{
			if (_1.m_error == 7310 && !GreenSnakeUtils.GetLeftOpenTime(_1.ConfSeaInfo).Equals(TimeSpan.Zero))
			{
				string arg = UIUtility.TimeSpanToString(GreenSnakeUtils.GetLeftOpenTime(_1.ConfSeaInfo));
				arg = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmBossUnlock2), arg);
				TipWindowUITask.ShowTipWindow(arg);
			}
			else if (_1.m_error == 7303)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OldRegionTip1);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc05);
			}
			return;
		}
		int num = 0;
		if (m_curItemCtrl != null)
		{
			m_curItemCtrl.SetSelect(_1: false);
			num = m_curItemCtrl.ConfSeaInfo.ID;
		}
		m_curItemCtrl = _1;
		m_curItemCtrl.SetSelect(_1: true);
		PlayChapterAni(num, m_curItemCtrl.ConfSeaInfo.ID);
		UpdateContent();
		AudioPlayUtility.PlaySoundIndependently("UI_BaiShe_Transition");
		AudioPlayUtility.PlaySoundIndependently("UI_BaiShe_XuanZe");
	}

	private void UpdateContent()
	{
		if (m_curItemCtrl == null)
		{
			return;
		}
		ConfigDataUnrealSeaInfo confSeaInfo = m_curItemCtrl.ConfSeaInfo;
		m_titleText.text = confSeaInfo.Name;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(confSeaInfo.BattleSectionId);
		m_energy.SetActiveSafely(_1: false);
		if (configDataUnrealSeaBattleSectionInfo != null)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null && !GameStaticVar.gamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
			{
				m_energy.SetActiveSafely(_1: true);
				m_energyValueTxt.text = configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString();
			}
		}
	}
}
