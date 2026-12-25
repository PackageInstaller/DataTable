using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordRewardUIController : UIControllerBase
{
	private GameObjectPool<CrosswordRewardItemUIController> m_rewardItemPool = new GameObjectPool<CrosswordRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./RewardGroup/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./TopRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_compLevelText;

	[AutoBind("./TopRoot/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_processSlider;

	[AutoBind("./TopRoot/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	public event Action<int, GameObject> EventOnRewardItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CrosswordRewardItemUIController>(m_rewardItemObj);
		m_rewardItemPool.Setup(m_rewardItemObj, m_rewardItemRoot);
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(ConfigDataProgressRewardInfo p1, int p2)
	{
		m_rewardItemPool.Deactive();
		for (int i = 0; i < p1.Progress.Count; i++)
		{
			int p3 = p1.Progress.get_Item(i);
			int p4 = ((p1.Rewards.Count > i) ? p1.Rewards.get_Item(i) : 0);
			bool p5 = false;
			CrosswordRewardItemUIController crosswordRewardItemUIController = m_rewardItemPool.Allocate(out p5);
			if (p5)
			{
				crosswordRewardItemUIController.Init();
				crosswordRewardItemUIController.EventOnItemClick += OnRewardItemClick;
			}
			crosswordRewardItemUIController.UpdateItem(i, p1.ID, p3, p4);
		}
		p2 = Mathf.Min(p2, p1.Progress.Count);
		m_compLevelText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), p2));
		m_processSlider.value = (float)p2 * 1f / (float)p1.Progress.Count;
		m_processText.SetTextSafely($"{p2}/{p1.Progress.Count}");
	}

	private void OnRewardItemClick(int p1, GameObject p2)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(p1, p2);
		}
	}
}
