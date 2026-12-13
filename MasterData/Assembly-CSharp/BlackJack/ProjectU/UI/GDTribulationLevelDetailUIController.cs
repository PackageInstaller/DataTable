using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLevelDetailUIController : UIControllerBase
{
	private readonly GameObjectPool<GDTribulationLevelDetailRewardItemUIController> m_rewardItemPool = new GameObjectPool<GDTribulationLevelDetailRewardItemUIController>();

	private readonly List<ItemInfo> m_rewardItemInfos = new List<ItemInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Root/Detail/InfoGroup/Level/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Root/Detail/InfoGroup/Ach/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementValueText;

	[AutoBind("./Root/Detail/InfoGroup/Ach", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Root/Detail/BatlleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardItemProto;

	public UIProcess CreateShowPanelState(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdateView(ConfigDataGDTribulationLevelInfo _1, ConfigDataBattleSceneInfo _1)
	{
		if (_1 != null)
		{
			if (_1.NormalBattleInfo != null)
			{
				m_descText.SetTextSafely(_1.NormalBattleInfo.SceneDesc);
				UpdateRewardInfo(_1.NormalBattleInfo);
			}
			else
			{
				UpdateRewardInfo(null);
			}
			if (_1 != null)
			{
				m_levelValueText.SetTextSafely(_1.DefaultNpcLevel);
				UpdateAchievementInfo(_1);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPool.Setup(m_rewardItemProto, m_rewardItemRoot);
		m_rewardItemProto.SetActiveSafely(_1: false);
	}

	private void UpdateRewardInfo(ConfigDataGDTribulationNormalBattleInfo _1)
	{
		m_rewardItemPool.Deactive();
		m_rewardItemInfos.Clear();
		if (_1 == null)
		{
			return;
		}
		UIUtility.AddItemInfoToListByDropGroup(_1.FirstPassDropId, m_rewardItemInfos);
		m_rewardItemInfos.Sort(UIUtility.OnBagItemSort);
		bool flag = GDTribulationMainUtil.GetGDTribulationLevelInfo(_1.ID)?.FirstPass ?? false;
		foreach (ItemInfo rewardItemInfo in m_rewardItemInfos)
		{
			bool _2 = false;
			GDTribulationLevelDetailRewardItemUIController gDTribulationLevelDetailRewardItemUIController = m_rewardItemPool.Allocate(out _2);
			if (gDTribulationLevelDetailRewardItemUIController != null)
			{
				gDTribulationLevelDetailRewardItemUIController.UpdateItem(rewardItemInfo, flag);
			}
		}
		m_rewardItemInfos.Clear();
	}

	private void UpdateAchievementInfo(ConfigDataBattleSceneInfo _1)
	{
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024avb(_1, BattleType.BattleType_None);
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataBattleAchievementInfo item in list)
		{
			if (!item.IsHide)
			{
				if (AchievementUtility.IsAchievementCompleted(item.ID))
				{
					num2++;
				}
				num++;
			}
		}
		m_achievementValueText.SetTextSafely($"{num2}/{num}");
	}
}
