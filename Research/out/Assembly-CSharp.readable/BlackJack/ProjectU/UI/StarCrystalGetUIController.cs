using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalGetUIController : UIControllerBase
{
	private UIItemList<StarCrystalGetItem> m_itemList = new UIItemList<StarCrystalGetItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/TipGroup/Tip1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGetItem;

	[AutoBind("./Detail/TipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemRoot;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(StarCrystalSlotType p1)
	{
		m_itemList.ClearItem();
		List<ConfigDataItemInfo> p2 = new List<ConfigDataItemInfo>();
		StarCrystalUtils.GetStarCrystalItemCfgs(ref p2, p1);
		foreach (ConfigDataItemInfo item in p2)
		{
			m_itemList.CreateItem().ShowItem(item);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Create(m_goItemRoot, m_goItemRoot.transform, m_goGetItem, 3);
	}
}
