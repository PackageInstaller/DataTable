using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramLimitedDiagramUIController : UIControllerBase
{
	private GameObjectPool<EightDiagramLimitedDiagramItemUIController> m_itemPool = new GameObjectPool<EightDiagramLimitedDiagramItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBGButton;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/ListScrollView/Viewport/Prefab/AssistItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPrefab.SetActive(value: false);
		m_itemPool.Setup(m_itemPrefab, m_content);
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<int> p1)
	{
		m_itemPool.Deactive();
		ConfigDataEightDiagramEntryInfo curEntryInfo = EightDiagramUtils.GetCurEntryInfo();
		if (curEntryInfo == null)
		{
			return;
		}
		foreach (int assist in curEntryInfo.AssistList)
		{
			ConfigDataEightDiagramAssistInfo configDataEightDiagramAssistInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramAssistInfo(assist);
			EightDiagramLimitedDiagramItemUIController eightDiagramLimitedDiagramItemUIController = m_itemPool.Allocate(out var _);
			if (p1.Contains(configDataEightDiagramAssistInfo.ID))
			{
				eightDiagramLimitedDiagramItemUIController.UpdateView(configDataEightDiagramAssistInfo.ID, p2: true);
			}
			else
			{
				eightDiagramLimitedDiagramItemUIController.UpdateView(configDataEightDiagramAssistInfo.ID, p2: false);
			}
		}
	}
}
