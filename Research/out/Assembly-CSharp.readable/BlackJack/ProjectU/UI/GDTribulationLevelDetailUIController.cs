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

	public UIProcess CreateShowPanelState(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateView(ConfigDataGDTribulationLevelInfo p1, ConfigDataBattleSceneInfo p2)
	{
		if (p1 != null)
		{
			if (p1.NormalBattleInfo != null)
			{
				m_descText.SetTextSafely(p1.NormalBattleInfo.SceneDesc);
				UpdateRewardInfo(p1.NormalBattleInfo);
			}
			else
			{
				UpdateRewardInfo(null);
			}
			if (p2 != null)
			{
				m_levelValueText.SetTextSafely(p2.DefaultNpcLevel);
				UpdateAchievementInfo(p2);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemPool.Setup(m_rewardItemProto, m_rewardItemRoot);
		m_rewardItemProto.SetActiveSafely(p2: false);
	}

	private void UpdateRewardInfo(ConfigDataGDTribulationNormalBattleInfo p1)
	{
		m_rewardItemPool.Deactive();
		m_rewardItemInfos.Clear();
		if (p1 == null)
		{
			return;
		}
		UIUtility.AddItemInfoToListByDropGroup(p1.FirstPassDropId, m_rewardItemInfos);
		m_rewardItemInfos.Sort(UIUtility.OnBagItemSort);
		bool p2 = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1.ID)?.FirstPass ?? false;
		foreach (ItemInfo rewardItemInfo in m_rewardItemInfos)
		{
			bool p3 = false;
			GDTribulationLevelDetailRewardItemUIController gDTribulationLevelDetailRewardItemUIController = m_rewardItemPool.Allocate(out p3);
			if (gDTribulationLevelDetailRewardItemUIController != null)
			{
				gDTribulationLevelDetailRewardItemUIController.UpdateItem(rewardItemInfo, p2);
			}
		}
		m_rewardItemInfos.Clear();
	}

	private void UpdateAchievementInfo(ConfigDataBattleSceneInfo p1)
	{
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024HVb(p1, BattleType.BattleType_None);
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
