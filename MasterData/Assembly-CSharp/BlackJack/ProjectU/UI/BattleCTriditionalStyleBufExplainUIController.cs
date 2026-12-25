using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufExplainUIController : UIControllerBase
{
	private GameObjectPool<BattleCTriditionalStyleBufExplainUIItemBig> m_itemPool = new GameObjectPool<BattleCTriditionalStyleBufExplainUIItemBig>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backBtn;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeBtn;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/ScrollView/Viewport/Content/ItemBigGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_itemPrefab, m_content);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(List<int> p1)
	{
		int i = 0;
		for (int num = p1?.Count ?? 0; i < num; i++)
		{
			m_itemPool.Refresh(i, out var _).UpdateItem(p1.get_Item(i), i);
		}
		m_itemPool.DeactiveFrom(i);
	}
}
