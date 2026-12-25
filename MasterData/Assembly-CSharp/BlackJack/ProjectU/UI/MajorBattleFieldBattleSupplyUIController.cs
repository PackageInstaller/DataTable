using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldBattleSupplyUIController : UIControllerBase
{
	private readonly GameObjectPool<MajorBattleFieldSupplyEffectUIController> m_items = new GameObjectPool<MajorBattleFieldSupplyEffectUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/Detail/BufGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemContent;

	[AutoBind("./Root/Detail/BufGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_items.Setup(m_itemTemplate, m_itemContent);
		m_itemTemplate.SetActiveSafely(p2: false);
	}

	public void Refresh(Dictionary<int, ConfigDataMajorBattleFieldSupplyBattleEffectInfo> p1, int p2)
	{
		int p3 = 0;
		foreach (ConfigDataMajorBattleFieldSupplyBattleEffectInfo value in p1.Values)
		{
			m_items.Refresh(p3++, out var _).Refresh(value, p2);
		}
		m_items.DeactiveFrom(p3);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
