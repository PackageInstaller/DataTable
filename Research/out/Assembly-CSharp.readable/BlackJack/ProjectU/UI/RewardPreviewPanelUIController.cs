using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RewardPreviewPanelUIController : UIControllerBase
{
	private GameObjectPool<RewardPreviewPanelItemUIController> m_rewardItemPool = new GameObjectPool<RewardPreviewPanelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./PanelRoot/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_closeButtonRect;

	[AutoBind("./PanelRoot/ScrollView/Viewport/Content/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<RewardPreviewPanelItemUIController>(m_itemDummy);
		foreach (GameObject child in m_content.GetChildren())
		{
			child.SetActiveSafely(p2: false);
		}
		m_rewardItemPool.Setup(m_itemDummy, m_content);
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<ItemInfo> p1, List<ItemInfo> p2, GameObject p3)
	{
		m_rewardItemPool.Deactive();
		foreach (ItemInfo item in p1)
		{
			RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController = m_rewardItemPool.Allocate(out var p4);
			if (p4)
			{
				rewardPreviewPanelItemUIController.RegisterDefaultItemClick();
			}
			rewardPreviewPanelItemUIController.SetItemInfo(item);
		}
		foreach (ItemInfo item2 in p2)
		{
			RewardPreviewPanelItemUIController rewardPreviewPanelItemUIController2 = m_rewardItemPool.Allocate(out var p5);
			if (p5)
			{
				rewardPreviewPanelItemUIController2.RegisterDefaultItemClick();
			}
			rewardPreviewPanelItemUIController2.SetItemInfo(item2, p2: false);
		}
		if (p3 == null)
		{
			return;
		}
		Transform transform = p3.transform;
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		gameObject.transform.position = new Vector3(position.x, position.y, gameObject.transform.position.z);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Rect rect = base.transform.parent.gameObject.GetComponent<RectTransform>().rect;
		float num = component.rect.height / 2f;
		if (component.anchoredPosition.y + num > rect.height * 1f / 2f)
		{
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, rect.height * 1f / 2f - num);
		}
		else if (component.anchoredPosition.y - num < (0f - rect.height) * 1f / 2f)
		{
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, (0f - rect.height) * 1f / 2f + num);
		}
		m_closeButtonRect.anchoredPosition = new Vector2(0f - component.anchoredPosition.x, 0f - component.anchoredPosition.y);
		Canvas componentInChildren = base.transform.root.GetComponentInChildren<Canvas>();
		if (componentInChildren != null)
		{
			RectTransform component2 = componentInChildren.GetComponent<RectTransform>();
			if (component2 != null)
			{
				m_closeButtonRect.SetWidth(component2.rect.width + 100f);
				m_closeButtonRect.SetHeight(component2.rect.height + 100f);
			}
		}
	}
}
