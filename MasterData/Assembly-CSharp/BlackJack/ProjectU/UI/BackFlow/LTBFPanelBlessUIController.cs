using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelBlessUIController : LTBFPanelBaseUIController
{
	private GameObjectPool<LTBFBlessItemUIController> m_blessItemsPool = new GameObjectPool<LTBFBlessItemUIController>();

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bannerRoot;

	[AutoBind("./ScrollView/Viewport/Content/ActivityRecommendItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bannerProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blessItemsPool.Setup(m_bannerProto, m_bannerRoot);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		base.UpdatePanel(_1, _1);
		ConfigDataBackFlowBlessItemInfo[] array = GameStaticVar.gamePlayer._0024JOd();
		m_blessItemsPool.Deactive();
		ConfigDataBackFlowBlessItemInfo[] array2 = array;
		foreach (ConfigDataBackFlowBlessItemInfo configDataBackFlowBlessItemInfo in array2)
		{
			m_blessItemsPool.Allocate().FillInfo(configDataBackFlowBlessItemInfo);
		}
	}
}
