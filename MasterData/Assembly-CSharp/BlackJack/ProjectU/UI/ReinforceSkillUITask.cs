using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceSkillUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ReinforceSkillUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiHouYuanPanelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ReinforceSkillUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ReinforceSkillUICtrl"),
			m_ctrlName = "ReinforceSkillUICtrl"
		}
	};

	private ReinforceSkillUICtrl m_mainCtrl;

	private const string m_reinforceIdParam = "0";

	private const string m_charIdParam = "1";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ReinforceSkillUITask StartTask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("ReinforceSkillUITask");
		uIIntentCustom.SetParam("1", _1);
		uIIntentCustom.SetParam("0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as ReinforceSkillUITask;
	}

	public ReinforceSkillUITask(string _1)
		: base("ReinforceSkillUITask")
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ReinforceSkillUICtrl;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseClick);
	}

	protected override void UpdateView()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		int structParam = obj.GetStructParam<int>("1");
		int structParam2 = obj.GetStructParam<int>("0");
		m_mainCtrl.UpdateView(structParam2, structParam);
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
