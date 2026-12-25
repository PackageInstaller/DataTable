using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SpiritLightUITask : UnchartedDailyUITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SpiritLightUILayer",
			m_layerResPath = ConstDefine.m_unchartedMaterialResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SpiritLightUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SpiritLightUIController"),
			m_ctrlName = "SpiritLightUIController"
		}
	};

	private SpiritLightUIController m_mainCtrl;

	private int m_groupId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override UnchartedDailyUIController dailyUICtrl => m_mainCtrl;

	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_SpiritLight;

	public static SpiritLightUITask StartTask(UIIntent p1, int p2 = 0, ItemGetApproachData p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SpiritLightUITask).Name);
		UnchartedDailyUITask.SetApproachData(uIIntentReturnable, p3);
		uIIntentReturnable.SetParam("groupId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is SpiritLightUITask result))
		{
			Debug.LogError("start SpiritLightUITask error! ");
			return null;
		}
		return result;
	}

	public SpiritLightUITask(string p1)
		: base(p1)
	{
	}

	protected override void AnalyseParam(UIIntentCustom p1)
	{
		base.AnalyseParam(p1);
		int structParam = p1.GetStructParam<int>("groupId");
		if (structParam > 0)
		{
			m_groupId = structParam;
		}
	}

	protected override void OnBindCtrl()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SpiritLightUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepClick);
		}
	}

	protected override void OnClearCtrl()
	{
		m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
		m_mainCtrl = null;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		GameStaticVar.playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		GameStaticVar.playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
	}

	private void OnDailyRefreshNtf()
	{
		UpdateRedMark();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim();
		}
		m_mainCtrl.UpdateView();
		m_mainCtrl.Select(m_groupId);
		UpdateRedMark();
	}

	protected override UnchartedGroupInfo GetCurGroupInfo()
	{
		if (m_mainCtrl != null)
		{
			return m_mainCtrl.selectedGroupInfo;
		}
		return null;
	}

	private void UpdateRedMark()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateRedMark();
		}
	}

	private void OnSweepClick(UIControllerBase p1)
	{
		if (GetCurGroupInfo() is SpiritLightGroupInfo spiritLightGroupInfo)
		{
			StoreSweepUITask.StartUITask(m_currIntent, 0, spiritLightGroupInfo.config.SweepId, StoreSweepUITask.SweepType.SpiritLight, OnSweepCB);
		}
	}

	private void OnSweepCB()
	{
		if (GetCurGroupInfo() is SpiritLightGroupInfo spiritLightGroupInfo)
		{
			if (GameStaticVar.gamePlayer._0024AJD() < spiritLightGroupInfo.config.SweepEnergy)
			{
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				UnchartedUIUtility.SpiritLightSweep(spiritLightGroupInfo.config.ID, null);
			}
		}
	}
}
