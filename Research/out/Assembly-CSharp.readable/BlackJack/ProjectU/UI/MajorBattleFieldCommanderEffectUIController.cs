using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldCommanderEffectUIController : UIControllerBase
{
	private readonly GameObjectPool<MajorBattleFieldCommanderEffectItemUIController> m_pool = new GameObjectPool<MajorBattleFieldCommanderEffectItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backgroundButton;

	[AutoBind("./Root/EffectGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/EffectGroup/InfoGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_template;

	[AutoBind("./Root/EffectGroup/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	public UIProcess CreateShowPanelState(bool p1)
	{
		if (m_panelState == null)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_template, m_content);
		m_template.SetActiveSafely(p2: false);
	}

	public void Refresh(List<ConfigDataMajorBattleFieldCommanderEffectGroupInfo> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			MajorBattleFieldCommanderEffectItemUIController majorBattleFieldCommanderEffectItemUIController = m_pool.Refresh(i, out var _);
			if (majorBattleFieldCommanderEffectItemUIController != null)
			{
				majorBattleFieldCommanderEffectItemUIController.Refresh(p1.get_Item(i));
			}
		}
		m_pool.DeactiveFrom(p1.Count);
	}
}
