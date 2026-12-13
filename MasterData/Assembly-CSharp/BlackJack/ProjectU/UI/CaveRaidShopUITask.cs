using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidShopUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidShopUILayer",
			m_layerResPath = ConstDefine.m_caveRaidShopResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidShopUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidShopUIController"),
			m_ctrlName = "CaveRaidShopUIController"
		}
	};

	private CaveRaidShopUIController m_mainCtrl;

	private MountainEventInfo m_info;

	private Action m_actionOnSuccess;

	private Action m_actionOnFail;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidShopUITask StartTask(MountainEventInfo _1, Action _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidShopUITask).Name);
		uIIntentCustom.SetParam("info", _1);
		uIIntentCustom.SetParam("actionOnSuccess", _1);
		uIIntentCustom.SetParam("actionOnFail", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CaveRaidShopUITask result))
		{
			Debug.LogError("start CaveRaidShopUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidShopUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_info = _1.GetClassParam<MountainEventInfo>("info");
		m_actionOnSuccess = _1.GetClassParam<Action>("actionOnSuccess");
		m_actionOnFail = _1.GetClassParam<Action>("actionOnFail");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidShopUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnLeaveBtnClicked = OnLeaveBtnClicked;
			m_mainCtrl.actionOnItemClicked = OnItemClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnLeaveBtnClicked = null;
			m_mainCtrl.actionOnItemClicked = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		MountainCurrentNodeState mountainCurrentNodeState = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Kyd();
		m_mainCtrl.UpdateView(m_info, mountainCurrentNodeState.ShopBoughtIndexes);
	}

	private void OnLeaveBtnClicked()
	{
		new MountainEventNodeFinishNetTask().Start(() =>
		{
			m_mainCtrl.PlayClose(() =>
			{
				Pause();
				if (m_actionOnSuccess != null)
				{
					m_actionOnSuccess();
				}
			});
		});
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(() =>
		{
			Pause();
			if (m_actionOnFail != null)
			{
				m_actionOnFail();
			}
		});
	}

	private void OnItemClicked(ItemInfoWithWeight _1, int _1)
	{
		if (!GameStaticVar.gamePlayer._0024Kyd().ShopBoughtIndexes.Contains(_1))
		{
			CaveRaidBuyUITask.StartTask(_1, _1, OnBuySuccess);
		}
	}

	private void OnBuySuccess()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.CaveRaid_RefreshItemList);
		StartUpdatePipeLine();
	}
}
