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

	public static CaveRaidPrayUITask StartTask(MountainEventInfo _1, Action _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidPrayUITask).Name);
		uIIntentCustom.SetParam("info", _1);
		uIIntentCustom.SetParam("actionOnSuccess", _1);
		uIIntentCustom.SetParam("actionOnFail", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CaveRaidPrayUITask result))
		{
			Debug.LogError("start CaveRaidPrayUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidPrayUITask(string _1)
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

	private void OnPrayBtnClicked(int _1)
	{
		if (GameStaticVar.gamePlayer._0024lyd().TryGetValue(_1, out var value))
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(value);
			if (configDataActorBufInfo != null)
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CaveraidOverridePray), ConfigDataUtils._0024MGb(configDataActorBufInfo.BuffDescStrKey)), () =>
				{
					HandlePray(_1);
				}, null);
			}
		}
		else
		{
			HandlePray(_1);
		}
	}

	private void OnExplainBtnClicked()
	{
	}

	private void HandlePray(int _1)
	{
		new MountainPrayNetTask(_1).Start(() =>
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CaveRaidEnhanceSuccess), ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey)));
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
