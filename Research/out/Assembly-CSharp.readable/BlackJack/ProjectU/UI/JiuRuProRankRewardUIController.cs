using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankRewardUIController : UIControllerBase
{
	private GameObjectPool<JiuRuProRankRewardItemUIController> m_itemPool = new GameObjectPool<JiuRuProRankRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Panels/PointRace/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Detail/Panels/Prefabs/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuProRankRewardItemUIController>(m_rewardItemObj);
		m_itemPool.Setup(m_rewardItemObj, m_rewardRoot);
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel()
	{
		int num = 0;
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (jiuRuProEntryInfo != null && jiuRuProEntryInfo.Config != null)
		{
			num = jiuRuProEntryInfo.Config.NormalGroupId;
		}
		m_itemPool.Deactive();
		foreach (ConfigDataJiuRuProRankRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuRuProRankRewardInfo().Values)
		{
			if (value.GroupID == num)
			{
				bool p = false;
				JiuRuProRankRewardItemUIController jiuRuProRankRewardItemUIController = m_itemPool.Allocate(out p);
				if (p)
				{
					jiuRuProRankRewardItemUIController.Init();
				}
				jiuRuProRankRewardItemUIController.UpdateItem(value.ID);
			}
		}
	}
}
