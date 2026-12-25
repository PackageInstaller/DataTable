using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanRewardPreviewUIController : UIControllerBase
{
	private GameObjectPool<YunShanRewardPreviewItemUIController> m_pool = new GameObjectPool<YunShanRewardPreviewItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/RewardListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		YunShanRewardPreviewItemUIController yunShanRewardPreviewItemUIController = GameObjectUtility.AddControllerToGameObject<YunShanRewardPreviewItemUIController>(m_itemObj);
		m_pool.Setup(yunShanRewardPreviewItemUIController.gameObject, m_itemRoot);
		m_itemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(List<ItemInfo> p1)
	{
		m_pool.Deactive();
		foreach (ItemInfo item in p1)
		{
			bool p2 = false;
			YunShanRewardPreviewItemUIController yunShanRewardPreviewItemUIController = m_pool.Allocate(out p2);
			if (p2)
			{
				yunShanRewardPreviewItemUIController.Init();
			}
			yunShanRewardPreviewItemUIController.UpdateItem(item);
		}
	}
}
