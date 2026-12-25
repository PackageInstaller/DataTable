using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelryRewardRecordUIController : UIControllerBase
{
	private GameObjectPool<WishJewelryRewardRecordItemUIController> m_itemPool = new GameObjectPool<WishJewelryRewardRecordItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordRoot;

	[AutoBind("./Detail/DescScrollView/Viewport/Part1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<WishJewelryRewardRecordItemUIController>(m_recordItemObj);
		m_itemPool.Setup(m_recordItemObj, m_recordRoot);
		m_recordItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(p1);
		m_itemPool.Deactive();
		foreach (WishJewelrySelectRecordInfo selectedRecordInfo in poolInfo.SelectedRecordInfos)
		{
			m_itemPool.Allocate().UpdateItem(selectedRecordInfo);
		}
		RectTransform component = m_recordRoot.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.y = 0f;
		component.anchoredPosition = anchoredPosition;
	}
}
