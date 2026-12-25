using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringLevelUIController : UIControllerBase
{
	private List<HotSpringLevelUIItemUIController> m_itemCtrlList = new List<HotSpringLevelUIItemUIController>();

	private List<GameObject> m_levelGOList = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/Detail/PoolLevel1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level1ItemGO;

	[AutoBind("./Root/Detail/PoolLevel2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level2ItemGO;

	[AutoBind("./Root/Detail/PoolLevel3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level3ItemGO;

	[AutoBind("./Root/Detail/PoolLevel4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_level4ItemGO;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelGOList.AddRange(new GameObject[4] { m_level1ItemGO, m_level2ItemGO, m_level3ItemGO, m_level4ItemGO });
		foreach (GameObject levelGO in m_levelGOList)
		{
			HotSpringLevelUIItemUIController item = GameObjectUtility.AddControllerToGameObject<HotSpringLevelUIItemUIController>(levelGO);
			m_itemCtrlList.Add(item);
		}
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		int num = 0;
		foreach (ConfigDataHotSpringLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataHotSpringLevelInfo().Values)
		{
			m_itemCtrlList.get_Item(num).UpdateView(value);
			num++;
		}
	}
}
