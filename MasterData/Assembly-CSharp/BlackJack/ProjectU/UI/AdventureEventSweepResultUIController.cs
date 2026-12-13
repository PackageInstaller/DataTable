using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepResultUIController : UIControllerBase
{
	private GameObjectPool<RewardItemWithTagUIController> m_rewardsPool = new GameObjectPool<RewardItemWithTagUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ItemGroup/ItemGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/TeamExpGroup/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progressBar;

	[AutoBind("./Detail/TeamExpGroup/LevelTitleText/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelValueText;

	[AutoBind("./Detail/TeamExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_expValueText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/ItemGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_againButton;

	[AutoBind("./Detail/BGImages/InfoImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_infoImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath);
		m_rewardsPool.Setup(asset, m_content);
	}

	public void CleanComponent()
	{
		m_rewardsPool.Destroy();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "ShowSweep" : "Close", false, true));
	}

	public void UpdateRewards(List<BagItem> _1, int _1, int _1, int _1, int _1)
	{
		m_rewardsPool.Deactive();
		foreach (BagItem item in _1)
		{
			bool _2 = true;
			RewardItemWithTagUIController rewardItemWithTagUIController = m_rewardsPool.Allocate(out _2);
			if (_2)
			{
				rewardItemWithTagUIController.Init();
			}
			if (item.m_type == ItemType.ItemType_Soul)
			{
				rewardItemWithTagUIController.SetItemInfo(item, item.m_count > 1);
			}
			else
			{
				rewardItemWithTagUIController.SetItemInfo(item, item.m_count > 0);
			}
			rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			rewardItemWithTagUIController.ItemCtrl.SetEnableItemClick(_1: true);
		}
		m_levelValueText.text = _1.ToString();
		int num = _1 - _1;
		for (int i = _1; i < _1; i++)
		{
			ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(i);
			num += configDataPlayerLevelInfo?.Exp ?? 0;
		}
		m_expValueText.text = num.ToString();
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1);
		float fillAmount = ((configDataPlayerLevelInfo2 == null) ? 1f : ((float)_1 / (float)configDataPlayerLevelInfo2.Exp));
		m_progressBar.fillAmount = fillAmount;
	}

	public void UpdateLevelExp(int _1, int _1, int _1, int _1)
	{
		int num = _1 - _1;
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1);
		ConfigDataPlayerLevelInfo configDataPlayerLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataPlayerLevelInfo(_1);
		float num2 = ((configDataPlayerLevelInfo == null) ? 1f : ((float)_1 / (float)configDataPlayerLevelInfo.Exp));
		float num3 = ((configDataPlayerLevelInfo2 == null) ? 1f : ((float)_1 / (float)configDataPlayerLevelInfo.Exp));
		StopAllCoroutines();
		StartCoroutine(UIUtility.AddProgressBar(m_progressBar, num2, num3, num, 0.15f, null, 0.1f, () =>
		{
			m_levelValueText.text = _1.ToString();
		}));
	}
}
