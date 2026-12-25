using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalCiTiaoLibraryUITask : UITask
{
	private const string s_keyUIType = "UIType";

	private const string s_keyCrystalId = "CrystalId";

	private const string s_keyEvolveSuccessAction = "EvolveAction";

	private HuanShouCiTiaoLibraryUIType m_uiType;

	private long m_crystalInsId;

	private Action m_evolveSuccessCallback;

	private HuanShouCrystalCiTiaoLibraryUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouCrystalCiTiaoLibraryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouSmeltingPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalCiTiaoLibraryUI",
			m_attachPath = "./",
			m_ctrlName = "HuanShouCrystalCiTiaoLibraryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalCiTiaoLibraryUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouCrystalCiTiaoLibraryUITask StartTask(HuanShouCiTiaoLibraryUIType p1 = HuanShouCiTiaoLibraryUIType.OnlyView, long p2 = 0L, Action p3 = null, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(HuanShouCrystalCiTiaoLibraryUITask).Name);
		uIIntentReturnable.SetParam("UIType", p1);
		uIIntentReturnable.SetParam("CrystalId", p2);
		uIIntentReturnable.SetParam("EvolveAction", p3);
		HuanShouCrystalCiTiaoLibraryUITask huanShouCrystalCiTiaoLibraryUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as HuanShouCrystalCiTiaoLibraryUITask;
		if (huanShouCrystalCiTiaoLibraryUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouCrystalCiTiaoLibraryUITask).Name);
		}
		return huanShouCrystalCiTiaoLibraryUITask;
	}

	public HuanShouCrystalCiTiaoLibraryUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_uiType = uIIntentCustom.GetStructParam<HuanShouCiTiaoLibraryUIType>("UIType");
			m_crystalInsId = uIIntentCustom.GetStructParam<long>("CrystalId");
			m_evolveSuccessCallback = uIIntentCustom.GetClassParam<Action>("EvolveAction");
		}
		else
		{
			m_uiType = HuanShouCiTiaoLibraryUIType.OnlyView;
			m_crystalInsId = 0L;
			m_evolveSuccessCallback = null;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HuanShouCrystalCiTiaoLibraryUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			HuanShouCrystalCiTiaoLibraryUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnEvolve = (Action)Delegate.Combine(mainCtrl.EventOnEvolve, new Action(OnEvolveBtnClick));
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			HuanShouCrystalCiTiaoLibraryUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnEvolve = (Action)Delegate.Remove(mainCtrl.EventOnEvolve, new Action(OnEvolveBtnClick));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
			m_mainCtrl.RefreshView(m_uiType, SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic, m_crystalInsId);
		}
		else
		{
			m_mainCtrl.RefreshView(m_uiType, m_mainCtrl.currGroup, m_crystalInsId);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayAndClose();
	}

	private void PlayAndClose(Action p1 = null)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnEvolveBtnClick()
	{
		int[] array = new int[m_mainCtrl.removeList.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = m_mainCtrl.removeList.get_Item(i).ID;
		}
		if (m_mainCtrl.removeList.Count == 0)
		{
			ConfirmEvolve();
		}
		else
		{
			HuanShouCrystalEvolveDialogUITask.Show(array, ConfirmEvolve, null);
		}
	}

	private void ConfirmEvolve()
	{
		List<int> list = new List<int>(m_mainCtrl.removeList.Count);
		for (int i = 0; i < m_mainCtrl.removeList.Count; i++)
		{
			list.Add(m_mainCtrl.removeList.get_Item(i).ID);
		}
		new SBSectHuanShouCrystalEvolveReqNetTask(m_crystalInsId, list).Send((SBSectHuanShouCrystalEvolveReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				PlayAndClose();
				if (m_evolveSuccessCallback != null)
				{
					Action evolveSuccessCallback = m_evolveSuccessCallback;
					m_evolveSuccessCallback = null;
					evolveSuccessCallback();
				}
			}
		});
	}

	private void UpdateData()
	{
	}
}
