using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameRecruitActorSuccessUIController : UIControllerBase
{
	private int m_actorId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Click", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/SecondPart/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_actorNameText;

	[AutoBind("./Root/SecondPart/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_spineWrap;

	[AutoBind("./Root/SecondPart/NameGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_actorPropertyGroup;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
	}

	public void UpdateActorInfo(int p1)
	{
		ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(p1);
		if (configDataSimulationGameActorInfo == null)
		{
			return;
		}
		m_actorId = p1;
		if (m_actorNameText != null)
		{
			m_actorNameText.text = configDataSimulationGameActorInfo.Name;
		}
		if (m_spineWrap != null)
		{
			m_spineWrap.gameObject.SetActive(value: true);
			m_spineWrap.SetActor(configDataSimulationGameActorInfo.CharId, EFlatActorRootType.ActorDetail);
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_actorPropertyGroup.gameObject, configDataSimulationGameActorInfo.Tags.Count);
		for (int i = 0; i < m_actorPropertyGroup.childCount && i < configDataSimulationGameActorInfo.Tags.Count; i++)
		{
			Transform child = m_actorPropertyGroup.GetChild(i);
			CommonUIStateController commonUIStateController = ((null != child) ? child.GetComponent<CommonUIStateController>() : null);
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra(((int)configDataSimulationGameActorInfo.Tags.get_Item(i)).ToString());
			}
		}
	}

	public void PlaySound()
	{
		ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(m_actorId);
		if (configDataSimulationGameActorInfo != null)
		{
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataSimulationGameActorInfo.Charvoice);
			AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
			string voice = configDataCharacterPerformanceInfo.Voice;
			if (voice != string.Empty)
			{
				AudioPlayUtility.PlaySpeechSound(voice);
			}
		}
	}

	public void ClearDisplay()
	{
		m_actorId = 0;
		if (m_actorNameText != null)
		{
			m_actorNameText.text = string.Empty;
		}
		if (m_spineWrap != null)
		{
			m_spineWrap.gameObject.SetActive(value: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
