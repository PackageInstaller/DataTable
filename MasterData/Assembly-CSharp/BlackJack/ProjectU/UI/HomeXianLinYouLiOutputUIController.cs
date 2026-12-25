using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinYouLiOutputUIController : UIControllerBase
{
	private GameObjectPool<HomeXianLinYouLiOutputItemController> m_cityItemPool = new GameObjectPool<HomeXianLinYouLiOutputItemController>();

	[Header("主UI状态控制器")]
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[Header("返回按钮")]
	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[Header("CityItem挂载Content")]
	[AutoBind("./Detail/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_contentTransform;

	[Header("城市条目")]
	[AutoBind("./Detail/ScrollRect/ViewPort/Content/CityItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cityItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitCityItemPool();
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<HomeXianLinYouLiOutputItemController.OutputInfo> p1)
	{
		m_cityItemPool.Deactive();
		foreach (HomeXianLinYouLiOutputItemController.OutputInfo item in p1)
		{
			HomeXianLinYouLiOutputItemController homeXianLinYouLiOutputItemController = m_cityItemPool.Allocate();
			homeXianLinYouLiOutputItemController.UpdateInfo(item);
			homeXianLinYouLiOutputItemController.SetUIState("Normal");
		}
	}

	private void InitCityItemPool()
	{
		m_cityItem.SetActive(value: false);
		m_cityItemPool.Setup(m_cityItem, m_contentTransform.gameObject);
	}
}
