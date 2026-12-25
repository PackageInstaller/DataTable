using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantUITask : UnchartedDailyUITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArrestWarrantUILayer",
			m_layerResPath = ConstDefine.m_unchartedMoneyResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArrestWarrantUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArrestWarrantUIController"),
			m_ctrlName = "ArrestWarrantUIController"
		}
	};

	private ArrestWarrantUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override UnchartedDailyUIController dailyUICtrl => m_mainCtrl;

	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_ArrestWarrant;

	public static ArrestWarrantUITask StartTask(UIIntent p1, ItemGetApproachData p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(ArrestWarrantUITask).Name);
		UnchartedDailyUITask.SetApproachData(p3, p2);
		if (!(UIManager.Instance.StartUITask(p3, p2: true) is ArrestWarrantUITask result))
		{
			Debug.LogError("start ArrestWarrantUITask error! ");
			return null;
		}
		return result;
	}

	public ArrestWarrantUITask(string p1)
		: base(p1)
	{
	}

	protected override void OnBindCtrl()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ArrestWarrantUIController;
	}

	protected override void OnClearCtrl()
	{
		m_mainCtrl = null;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataArrestWarrantLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo())
		{
			CollectSprite(list, item.Value.Icon);
		}
		return list;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim();
		}
		m_mainCtrl.UpdateView(GetCurGroupInfo());
	}

	protected override void OnSweepBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		ArrestWarrantSweepUITask.StartTask(p1 as ArrestWarrantInfo);
	}

	protected override UnchartedGroupInfo GetCurGroupInfo()
	{
		return Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_ArrestWarrant);
	}
}
