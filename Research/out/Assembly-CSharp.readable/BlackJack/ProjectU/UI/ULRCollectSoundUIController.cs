using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectSoundUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/DiscGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modeStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/DiscGroup/CDGroup/CDImage", AutoBindAttribute.InitState.NotInit, false)]
	public TweenRot m_cdTweenRoot;

	[AutoBind("./Root/DiscGroup/CDGroup/CDImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cdImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetModeSwitchUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_modeStateCtrl, p1 ? "SelectDisc" : "CDLibrary", p3: false, p4: true));
	}

	public void OnPlayVoice(int p1)
	{
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1);
		m_cdImage.sprite = AssetUtility.GetSprite(configDataULRBoxInfo.DiscResPath);
	}

	public void ResetCdRot()
	{
		m_cdTweenRoot.value = Quaternion.Euler(Vector3.zero);
		m_cdTweenRoot.Play();
	}

	public void OnTick(bool p1)
	{
		if (m_cdTweenRoot.enabled != p1)
		{
			m_cdTweenRoot.enabled = p1;
		}
	}
}
