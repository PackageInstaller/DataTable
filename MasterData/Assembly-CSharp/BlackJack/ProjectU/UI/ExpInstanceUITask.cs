using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ExpInstanceUITask : UnchartedDailyUITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ExpInstanceUILayer",
			m_layerResPath = ConstDefine.m_unchartedExpResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ExpInstanceUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ExpInstanceUIController"),
			m_ctrlName = "ExpInstanceUIController"
		}
	};

	private ExpInstanceUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override UnchartedDailyUIController dailyUICtrl => m_mainCtrl;

	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_ExpInstance;

	public static ExpInstanceUITask StartTask(UIIntent _1, ItemGetApproachData _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ExpInstanceUITask).Name);
		UnchartedDailyUITask.SetApproachData(uIIntentReturnable, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is ExpInstanceUITask result))
		{
			Debug.LogError("start ExpInstanceUITask error! ");
			return null;
		}
		return result;
	}

	public ExpInstanceUITask(string _1)
		: base(_1)
	{
	}

	protected override void OnBindCtrl()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ExpInstanceUIController;
	}

	protected override void OnClearCtrl()
	{
		m_mainCtrl = null;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim();
		}
		m_mainCtrl.UpdateView();
	}

	protected override UnchartedGroupInfo GetCurGroupInfo()
	{
		return Singleton<UnchartedManager>.Instance.GetGroupInfo(GameFunctionType.GameFunctionType_ExpInstance);
	}
}
