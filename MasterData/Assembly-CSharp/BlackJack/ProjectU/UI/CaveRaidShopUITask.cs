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

	public static CaveRaidShopUITask StartTask(MountainEventInfo p1, Action p2, Action p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidShopUITask).Name);
		uIIntentCustom.SetParam("info", p1);
		uIIntentCustom.SetParam("actionOnSuccess", p2);
		uIIntentCustom.SetParam("actionOnFail", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CaveRaidShopUITask result))
		{
			Debug.LogError("start CaveRaidShopUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidShopUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_info = p1.GetClassParam<MountainEventInfo>("info");
		m_actionOnSuccess = p1.GetClassParam<Action>("actionOnSuccess");
		m_actionOnFail = p1.GetClassParam<Action>("actionOnFail");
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
		MountainCurrentNodeState mountainCurrentNodeState = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Mzd();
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

	private void OnItemClicked(ItemInfoWithWeight p1, int p2)
	{
		if (!GameStaticVar.gamePlayer._0024Mzd().ShopBoughtIndexes.Contains(p2))
		{
			CaveRaidBuyUITask.StartTask(p1, p2, OnBuySuccess);
		}
	}

	private void OnBuySuccess()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.CaveRaid_RefreshItemList);
		StartUpdatePipeLine();
	}
}
