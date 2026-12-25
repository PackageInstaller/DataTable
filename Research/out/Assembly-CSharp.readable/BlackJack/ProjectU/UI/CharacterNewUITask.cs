using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterNewUITask(string p1) : UITask(typeof(CharacterNewUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterNewUICtrlLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/CharacterNewGetShow.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterNewUICtrlLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterNewUICtrl"),
			m_ctrlName = "CharacterNewUICtrl"
		}
	};

	public CharacterNewUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterNewUITask StartTask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(CharacterNewUITask).Name);
		uIIntentReturnable.SetParam("CharID", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterNewUITask result))
		{
			Debug.LogError("start CharacterNewUITask error! ");
			return null;
		}
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CharacterNewUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEffectEnd += OnClose;
		}
	}

	private void OnClose()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (CommonUITask.Instance != null)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
			Stop();
			ReturnPrevUITask();
		});
	}

	protected override void UpdateView()
	{
		if ((m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume) && m_currIntent is UIIntentReturnable uIIntentReturnable)
		{
			int structParam = uIIntentReturnable.GetStructParam<int>("CharID");
			if (structParam != 0)
			{
				m_mainCtrl.ShowChr(structParam);
			}
		}
	}
}
