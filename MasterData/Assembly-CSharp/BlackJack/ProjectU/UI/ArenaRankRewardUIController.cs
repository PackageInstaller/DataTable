using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaRankRewardUIController : UIControllerBase
{
	private readonly List<RankRewardItemUIController> m_controllers = new List<RankRewardItemUIController>();

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Detail/RewardListItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rewardItemPrefab;

	[AutoBind("./Detail/RewardListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_parent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnCloseButtonCallBack);
		Initialize();
	}

	public override void Clear()
	{
		base.Clear();
		foreach (RankRewardItemUIController controller in m_controllers)
		{
			controller.Clear();
		}
		m_controllers.Clear();
	}

	public void ShowOrHideRankRewardPanel(bool _1)
	{
		transform.SetActiveSafely(_1);
	}

	private void Initialize()
	{
		List<ConfigDataArenaLevelInfo> list = ConfigDataLoader.Instance.GetAllConfigDataArenaLevelInfo().Values.ToList();
		list.Sort((ConfigDataArenaLevelInfo configDataArenaLevelInfo, ConfigDataArenaLevelInfo configDataArenaLevelInfo2) =>
		{
			if (configDataArenaLevelInfo.UpgradePoints > configDataArenaLevelInfo2.UpgradePoints)
			{
				return -1;
			}
			return (configDataArenaLevelInfo.UpgradePoints < configDataArenaLevelInfo2.UpgradePoints) ? 1 : 0;
		});
		foreach (ConfigDataArenaLevelInfo item in list)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_rewardItemPrefab, m_parent);
			GameObjectUtility.AddControllerToGameObject<RankRewardItemUIController>(gameObject);
			RankRewardItemUIController component = gameObject.GetComponent<RankRewardItemUIController>();
			component.UpdatView(item);
			gameObject.SetActiveSafely(_1: true);
			m_controllers.Add(component);
		}
	}

	private void OnCloseButtonCallBack(UIControllerBase _1)
	{
		ShowOrHideRankRewardPanel(_1: false);
	}
}
