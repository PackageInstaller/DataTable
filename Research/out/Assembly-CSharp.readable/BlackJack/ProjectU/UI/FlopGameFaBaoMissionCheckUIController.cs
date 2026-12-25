using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoMissionCheckUIController : UIControllerBase
{
	public FlopGameFaBaoMissionListUIController m_leftFabaoCtrl;

	public FlopGameFaBaoMissionListUIController m_rightFabaoCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBgBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftGroup;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftFabaoCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoMissionListUIController>(m_leftGroup);
		m_rightFabaoCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoMissionListUIController>(m_rightGroup);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_leftFabaoCtrl != null)
		{
			m_leftFabaoCtrl.Clear();
		}
		if (m_rightFabaoCtrl != null)
		{
			m_rightFabaoCtrl.Clear();
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(bool p1 = true)
	{
		int p2 = 0;
		int p3 = 0;
		TearlessGateGameInfo tearlessGateGameInfo = GameStaticVar.gamePlayer._0024rDD();
		if (tearlessGateGameInfo != null)
		{
			if (tearlessGateGameInfo.UsedFaBaoList.Count > 0)
			{
				p2 = tearlessGateGameInfo.UsedFaBaoList.get_Item(0);
			}
			if (tearlessGateGameInfo.UsedFaBaoList.Count > 1)
			{
				p3 = tearlessGateGameInfo.UsedFaBaoList.get_Item(1);
			}
		}
		m_leftFabaoCtrl.RefreshView(p2, p1);
		m_rightFabaoCtrl.RefreshView(p3, p1);
	}
}
