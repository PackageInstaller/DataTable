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

	public static SixXuanXuTalismanEquipUITask StartUITask(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuTalismanEquipUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as SixXuanXuTalismanEquipUITask;
	}

	public SixXuanXuTalismanEquipUITask(string p1)
		: base(p1)
	{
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
	}

	private int CompareTalismanIds(int p1, int p2)
	{
		bool flag = SixXuanXuUtil.IsTalismanEquipped(m_entryId, p1);
		bool flag2 = SixXuanXuUtil.IsTalismanEquipped(m_entryId, p2);
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag & flag2)
		{
			return 1;
		}
		bool flag3 = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, p1);
		bool flag4 = SixXuanXuUtil.IsTalismanUnlocked(m_entryId, p2);
		if (flag3 && !flag4)
		{
			return -1;
		}
		if (!flag3 & flag4)
		{
			return 1;
		}
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p1);
		ConfigDataSixXuanXuTalismanInfo configDataSixXuanXuTalismanInfo2 = ConfigDataLoader.Instance.GetConfigDataSixXuanXuTalismanInfo(p2);
		if (configDataSixXuanXuTalismanInfo == null && configDataSixXuanXuTalismanInfo2 == null)
		{
			return p2.CompareTo(p1);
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

	private void OnEquipChanged(List<int> p1)
	{
		int p2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024vfe(m_entryId, p1, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			StartUpdatePipeLine();
			return;
		}
		SixXuanXuEquipTalismansNetTask sixXuanXuEquipTalismansNetTask = new SixXuanXuEquipTalismansNetTask(m_entryId, p1);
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl == null)
		{
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnLeftPageButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowPrevPage();
		}
	}

	private void OnRightPageButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowNextPage();
		}
	}

	private void OnFilterButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ToggleFilterPanel();
		}
	}
}
