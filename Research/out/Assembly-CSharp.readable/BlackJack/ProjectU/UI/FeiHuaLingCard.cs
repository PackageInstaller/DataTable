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

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void Inflate(ConfigDataFeiHuaLingInfo p1, int p2)
	{
		m_feiHuaLingCfg = p1;
		m_missionId = p1?.MissionId ?? 0;
		SetContentText(p1.GetLocContent());
		RefreshViewState(p2);
	}

	public void RefreshViewState(int p1)
	{
		ViewState viewState = ViewState.Lock;
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(m_missionId);
		if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
		{
			viewState = ViewState.CanUnlock;
		}
		else if (GameStaticVar.gamePlayer._0024tyD(m_missionId))
		{
			viewState = ViewState.Normal;
		}
		SetViewState(viewState);
	}

	public FeiHuaLingCard SetViewState(ViewState p1)
	{
		m_viewState = p1;
		switch (p1)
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

	public void SetContentText(string p1)
	{
		m_txtContent.SetTextSafely(p1);
		if (!m_txtContent.supportRichText)
		{
			m_txtContent.supportRichText = true;
		}
	}
}
