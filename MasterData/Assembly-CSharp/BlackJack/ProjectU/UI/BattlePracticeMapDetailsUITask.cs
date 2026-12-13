using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeMapDetailsUITask : UITask
{
	private const string s_keyBattleType = "BattleType";

	private const string s_keyBattleSceneId = "BattleSceneID";

	private const string s_keyOkCallback = "OKCallback";

	private const string s_keyCancelCallback = "CancelCallback";

	private BattleType m_battleType;

	private int m_battleSceneId;

	private Action m_okCallback;

	private Action m_cancelCallback;

	private BattlePracticeMapDetailsUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePracticeMapDetailsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/FriendsFightPanel.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePracticeMapDetailsUILayer",
			m_attachPath = "./",
			m_ctrlName = "BattlePracticeMapDetailsUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePracticeMapDetailsUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattlePracticeMapDetailsUITask StartTask(BattleType _1, int _1, Action _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(BattlePracticeMapDetailsUITask).Name);
		uIIntentReturnable.SetParam("BattleType", _1);
		uIIntentReturnable.SetParam("BattleSceneID", _1);
		uIIntentReturnable.SetParam("OKCallback", _1);
		uIIntentReturnable.SetParam("CancelCallback", _1);
		BattlePracticeMapDetailsUITask battlePracticeMapDetailsUITask = UIManager.Instance.StartUITask(uIIntentReturnable, true) as BattlePracticeMapDetailsUITask;
		if (battlePracticeMapDetailsUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(BattlePracticeMapDetailsUITask).Name);
		}
		return battlePracticeMapDetailsUITask;
	}

	public static void PauseTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(BattlePracticeMapDetailsUITask).Name, _1: false)?.Pause();
	}

	public static void StopTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(BattlePracticeMapDetailsUITask).Name, _1: false)?.Stop();
	}

	public BattlePracticeMapDetailsUITask(string _1)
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
			m_battleType = uIIntentCustom.GetStructParam<BattleType>("BattleType");
			m_battleSceneId = uIIntentCustom.GetStructParam<int>("BattleSceneID");
			m_okCallback = uIIntentCustom.GetClassParam<Action>("OKCallback");
			m_cancelCallback = uIIntentCustom.GetClassParam<Action>("CancelCallback");
		}
		else
		{
			m_battleType = BattleType.BattleType_ArenaBattle;
			m_okCallback = null;
			m_cancelCallback = null;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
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
		m_okCallback = null;
		m_cancelCallback = null;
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
		m_mainCtrl = m_uiCtrlArray[0] as BattlePracticeMapDetailsUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCancelBtnClick);
			m_mainCtrl.SetButtonClickListener("m_okBtn", OnOkBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.RefreshView(m_battleType, m_battleSceneId);
	}

	private void OnCancelBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (m_okCallback != null)
			{
				m_okCallback();
			}
		});
	}
}
