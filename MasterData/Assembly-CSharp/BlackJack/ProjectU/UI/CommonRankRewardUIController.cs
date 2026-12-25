using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonRankRewardUIController : UIControllerBase
{
	private GameObjectPool<CommonRankRewardItemUIController> m_itemPool = new GameObjectPool<CommonRankRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/Panels/PointRace/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_itemRoot;

	[AutoBind("./Detail/Panels/PointRace/ScrollView/Viewport/Content/KnockOutItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemObj;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CommonRankRewardItemUIController>(m_itemObj);
		m_itemPool.Setup(m_itemObj, m_itemRoot.gameObject);
		m_itemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		m_itemPool.Deactive();
		foreach (ConfigDataRankingListRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataRankingListRewardInfo().Values)
		{
			if (value.GroupID == p1)
			{
				bool p2 = false;
				CommonRankRewardItemUIController commonRankRewardItemUIController = m_itemPool.Allocate(out p2);
				if (p2)
				{
					commonRankRewardItemUIController.Init();
				}
				commonRankRewardItemUIController.UpdateItem(value.ID);
			}
		}
		Vector2 anchoredPosition = m_itemRoot.anchoredPosition;
		anchoredPosition.y = 0f;
		m_itemRoot.anchoredPosition = anchoredPosition;
	}

	public void SetRewardScrollRect()
	{
		foreach (CommonRankRewardItemUIController item in m_itemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetScrollRect();
			}
		}
	}
}
