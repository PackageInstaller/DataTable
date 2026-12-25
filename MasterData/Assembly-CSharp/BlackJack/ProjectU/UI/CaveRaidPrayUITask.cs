using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidPrayUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidPrayUILayer",
			m_layerResPath = ConstDefine.m_caveRaidPrayResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidPrayUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidPrayUIController"),
			m_ctrlName = "CaveRaidPrayUIController"
		}
	};

	private CaveRaidPrayUIController m_mainCtrl;

	private MountainEventInfo m_info;

	private Action m_actionOnSuccess;

	private Action m_actionOnFail;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidPrayUITask StartTask(MountainEventInfo p1, Action p2, Action p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidPrayUITask).Name);
		uIIntentCustom.SetParam("info", p1);
		uIIntentCustom.SetParam("actionOnSuccess", p2);
		uIIntentCustom.SetParam("actionOnFail", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CaveRaidPrayUITask result))
		{
			Debug.LogError("start CaveRaidPrayUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidPrayUITask(string p1)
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
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidPrayUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnPrayBtnClicked = OnPrayBtnClicked;
			m_mainCtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnPrayBtnClicked = null;
			m_mainCtrl.actionOnExplainBtnClicked = null;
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
		m_mainCtrl.UpdateView(m_info);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SelectFirst();
		}
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(() =>
		{
			Pause();
		});
		if (m_actionOnFail != null)
		{
			m_actionOnFail();
		}
	}

	private void OnPrayBtnClicked(int p1)
	{
		if (GameStaticVar.gamePlayer._0024nzd().TryGetValue(p1, out var value))
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(value);
			if (configDataActorBufInfo != null)
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveraidOverridePray), ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey)), () =>
				{
					HandlePray(p1);
				}, null);
			}
		}
		else
		{
			HandlePray(p1);
		}
	}

	private void OnExplainBtnClicked()
	{
	}

	private void HandlePray(int p1)
	{
		new MountainPrayNetTask(p1).Start(() =>
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CaveRaidEnhanceSuccess), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
			m_mainCtrl.PlayClose(() =>
			{
				Pause();
			});
			if (m_actionOnSuccess != null)
			{
				m_actionOnSuccess();
			}
		});
	}
}
