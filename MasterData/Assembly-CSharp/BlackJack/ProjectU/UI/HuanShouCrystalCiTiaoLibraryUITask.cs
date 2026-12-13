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

	public static HuanShouCrystalCiTiaoLibraryUITask StartTask(HuanShouCiTiaoLibraryUIType _1 = HuanShouCiTiaoLibraryUIType.OnlyView, long _1 = 0L, Action _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(HuanShouCrystalCiTiaoLibraryUITask).Name);
		uIIntentReturnable.SetParam("UIType", _1);
		uIIntentReturnable.SetParam("CrystalId", _1);
		uIIntentReturnable.SetParam("EvolveAction", _1);
		HuanShouCrystalCiTiaoLibraryUITask huanShouCrystalCiTiaoLibraryUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as HuanShouCrystalCiTiaoLibraryUITask;
		if (huanShouCrystalCiTiaoLibraryUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouCrystalCiTiaoLibraryUITask).Name);
		}
		return huanShouCrystalCiTiaoLibraryUITask;
	}

	public HuanShouCrystalCiTiaoLibraryUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
			m_mainCtrl.RefreshView(m_uiType, SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic, m_crystalInsId);
		}
		else
		{
			m_mainCtrl.RefreshView(m_uiType, m_mainCtrl.currGroup, m_crystalInsId);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayAndClose();
	}

	private void PlayAndClose(Action _1 = null)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (_1 != null)
			{
				_1();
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
		new SBSectHuanShouCrystalEvolveReqNetTask(m_crystalInsId, list).Send((SBSectHuanShouCrystalEvolveReqNetTask sBSectHuanShouCrystalEvolveReqNetTask) =>
		{
			if (sBSectHuanShouCrystalEvolveReqNetTask.Result == 0)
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
