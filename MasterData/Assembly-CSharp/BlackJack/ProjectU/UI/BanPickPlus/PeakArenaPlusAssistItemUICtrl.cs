using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusAssistItemUICtrl : UIControllerBase
{
	public Action<int> ActionOnClick;

	private PeakArenaAssistInfo m_assistInfo;

	private bool m_canActive;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_boardState;

	public int AssistId
	{
		get
		{
			if (m_assistInfo == null)
			{
				return 0;
			}
			return m_assistInfo.m_configId;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnClick);
	}

	public void UpdateView(PeakArenaAssistInfo _1)
	{
		m_assistInfo = _1;
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(AssistId);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
		switch (_1.m_stateFlag)
		{
		case PeakArenaAssistInfo.StateFlag.Active:
			m_activeState.SetToUIStateExtra("Activate");
			m_boardState.SetToUIStateExtra("Onboard");
			break;
		case PeakArenaAssistInfo.StateFlag.NotActive:
			m_activeState.SetToUIStateExtra("Inactivate");
			m_boardState.SetToUIStateExtra("Onboard");
			break;
		case PeakArenaAssistInfo.StateFlag.CanActive:
			m_activeState.SetToUIStateExtra("Inactivate");
			m_boardState.SetToUIStateExtra("OffBoard");
			break;
		case PeakArenaAssistInfo.StateFlag.CantActive:
			m_activeState.SetToUIStateExtra("Inactivate");
			m_boardState.SetActiveSafely(_1: false);
			break;
		case PeakArenaAssistInfo.StateFlag.Banned:
			m_activeState.SetToUIStateExtra("Ban");
			m_boardState.SetActiveSafely(_1: false);
			break;
		}
		if (_1.m_stateFlag == PeakArenaAssistInfo.StateFlag.Banned)
		{
			m_activeState.SetToUIStateExtra("Ban");
		}
	}

	public void UpdateView4Empty()
	{
		m_activeState.SetToUIStateExtra("Empty");
		m_boardState.SetActiveSafely(_1: false);
	}

	public void SetSelectState(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	private void OnClick()
	{
		if (m_assistInfo != null && ActionOnClick != null)
		{
			ActionOnClick(AssistId);
		}
	}
}
