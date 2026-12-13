using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FeiHuaLingCard : UIControllerBase
{
	public enum ViewState
	{
		Normal,
		CanUnlock,
		Lock
	}

	public ConfigDataFeiHuaLingInfo m_feiHuaLingCfg;

	public int m_missionId;

	public ViewState m_viewState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtContent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetContentText(string.Empty);
		SetViewState(ViewState.Lock);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void Inflate(ConfigDataFeiHuaLingInfo _1, int _1)
	{
		m_feiHuaLingCfg = _1;
		m_missionId = _1?.MissionId ?? 0;
		SetContentText(_1.GetLocContent());
		RefreshViewState(_1);
	}

	public void RefreshViewState(int _1)
	{
		ViewState viewState = ViewState.Lock;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024URD(m_missionId);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			viewState = ViewState.CanUnlock;
		}
		else if (GameStaticVar.gamePlayer._0024ZRD(m_missionId))
		{
			viewState = ViewState.Normal;
		}
		SetViewState(viewState);
	}

	public FeiHuaLingCard SetViewState(ViewState _1)
	{
		m_viewState = _1;
		switch (_1)
		{
		case ViewState.Normal:
			m_stateCtrl.SetToUIStateExtra("Normal");
			break;
		case ViewState.CanUnlock:
			m_stateCtrl.SetToUIStateExtra("CanWrite");
			break;
		case ViewState.Lock:
			m_stateCtrl.SetToUIStateExtra("None");
			break;
		}
		return this;
	}

	public void SetContentText(string _1)
	{
		m_txtContent.SetTextSafely(_1);
		if (!m_txtContent.supportRichText)
		{
			m_txtContent.supportRichText = true;
		}
	}
}
