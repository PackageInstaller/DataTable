using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTalismanEquipUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	private SixXuanXuTalismanEquipUIController m_mainCtrl;

	private List<int> m_equippedTalismanIds = new List<int>();

	private readonly List<int> m_talismanIds = new List<int>();

	private int m_entryId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuTalismanEquipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuChangeUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuTalismanEquipUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuTalismanEquipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuTalismanEquipUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuTalismanEquipUITask StartUITask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuTalismanEquipUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as SixXuanXuTalismanEquipUITask;
	}

	public SixXuanXuTalismanEquipUITask(string _1)
		: base(_1)
	{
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
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuTalismanEquipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEquipChanged += OnEquipChanged;
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpButton", OnHelpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leftPageButton", OnLeftPageButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rightPageButton", OnRightPageButtonClick);
			m_mainCtrl.SetButtonClickListener("m_filterButton", OnFilterButtonClick);
			m_mainCtrl.SetButtonClickListener("m_filterCloseButton", OnFilterButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEquipChanged -= OnEquipChanged;
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpButton", null);
			m_mainCtrl.SetButtonClickListener("m_leftPageButton", null);
			m_mainCtrl.SetButtonClickListener("m_rightPageButton", null);
			m_mainCtrl.SetButtonClickListener("m_filterButton", null);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_talismanIds.Clear();
			foreach (ConfigDataSixXuanXuTalismanInfo talismanConfig in SixXuanXuUtil.GetTalismanConfigs(m_entryId))
			{
				m_talismanIds.Add(talismanConfig.ID);
			}
		}
		m_talismanIds.Sort(CompareTalismanIds);
		m_equippedTalismanIds = SixXuanXuUtil.GetEquippedTalismanIds(m_entryId);
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				m_mainCtrl.ResetPageIndex();
			}
			m_mainCtrl.UpdateView(m_entryId, m_talismanIds, m_equippedTalismanIds);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private int CompareTalismanIds(int _1, int _1)
	{
		bool flag = SixXuanXuUtil.IsTalismanEquipped(m_entryId, _1);
		bool flag2 = SixXuanXuUtil.IsTalismanEquipped(m_entryId, _1);
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag & flag2)
		{
			return 1;
		}
		bool flag3 = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, _1);
		bool flag4 = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, _1);
		if (flag3 && !flag4)
		{
			return -1;
		}
		if (!flag3 & flag4)
		{
			return 1;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo2 = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(_1);
		if (configDataSixXuanXuTalismanInfo == null && configDataSixXuanXuTalismanInfo2 == null)
		{
			return _1.CompareTo(_1);
		}
		if (configDataSixXuanXuTalismanInfo == null)
		{
			return 1;
		}
		if (configDataSixXuanXuTalismanInfo2 == null)
		{
			return -1;
		}
		int num = (flag3 ? configDataSixXuanXuTalismanInfo2.Weight.CompareTo(configDataSixXuanXuTalismanInfo.Weight) : configDataSixXuanXuTalismanInfo.Weight.CompareTo(configDataSixXuanXuTalismanInfo2.Weight));
		if (num == 0)
		{
			return configDataSixXuanXuTalismanInfo2.ID.CompareTo(configDataSixXuanXuTalismanInfo.ID);
		}
		return num;
	}

	private void OnEquipChanged(List<int> _1)
	{
		int _2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024Mee(m_entryId, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			StartUpdatePipeLine();
			return;
		}
		SixXuanXuEquipTalismansNetTask sixXuanXuEquipTalismansNetTask = new SixXuanXuEquipTalismansNetTask(m_entryId, _1);
		sixXuanXuEquipTalismansNetTask.EventOnStop += (Task task) =>
		{
			if (task is SixXuanXuEquipTalismansNetTask sixXuanXuEquipTalismansNetTask2)
			{
				if (sixXuanXuEquipTalismansNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(sixXuanXuEquipTalismansNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				StartUpdatePipeLine();
			}
		};
		sixXuanXuEquipTalismansNetTask.Start();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl == null)
		{
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnLeftPageButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowPrevPage();
		}
	}

	private void OnRightPageButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowNextPage();
		}
	}

	private void OnFilterButtonClick(UIControllerBase _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ToggleFilterPanel();
		}
	}
}
