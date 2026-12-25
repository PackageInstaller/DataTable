using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuRankRaceUIController : UIControllerBase
{
	private GameObjectPool<JianghuRankRaceToggleItemUIController> m_togglePool = new GameObjectPool<JianghuRankRaceToggleItemUIController>();

	private const string ItemPoolName = "RanItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	public ButtonEx m_backButton;

	public GameObject m_toggleRoot;

	public GameObject m_toggleItemObj;

	public LoopScrollRect m_scrollRect;

	public EasyObjectPool m_easyObjectPool;

	public GameObject m_ranItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ranItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_ranItemObj);
		GameObjectUtility.AddControllerToGameObject<JianghuRankRaceItemUIController>(m_ranItemObj);
		m_easyObjectPool.GetPoolInfoByName("RanItem").prefab = m_ranItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("RanItem" != p1))
		{
			JianghuRankRaceItemUIController component = p2.GetComponent<JianghuRankRaceItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel()
	{
	}

	private void OnRewardItemFill(UIControllerBase p1)
	{
		_ = p1 as JianghuRankRaceItemUIController == null;
	}
}
