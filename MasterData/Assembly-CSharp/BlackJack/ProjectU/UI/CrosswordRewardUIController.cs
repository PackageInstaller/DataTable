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
		m_rewardItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(ConfigDataProgressRewardInfo _1, int _1)
	{
		m_rewardItemPool.Deactive();
		for (int i = 0; i < _1.Progress.Count; i++)
		{
			int num = _1.Progress.get_Item(i);
			int num2 = ((_1.Rewards.Count > i) ? _1.Rewards.get_Item(i) : 0);
			bool _2 = false;
			CrosswordRewardItemUIController crosswordRewardItemUIController = m_rewardItemPool.Allocate(out _2);
			if (_2)
			{
				crosswordRewardItemUIController.Init();
				crosswordRewardItemUIController.EventOnItemClick += OnRewardItemClick;
			}
			crosswordRewardItemUIController.UpdateItem(i, _1.ID, num, num2);
		}
		_1 = Mathf.Min(_1, _1.Progress.Count);
		m_compLevelText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip), _1));
		m_processSlider.value = (float)_1 * 1f / (float)_1.Progress.Count;
		m_processText.SetTextSafely($"{_1}/{_1.Progress.Count}");
	}

	private void OnRewardItemClick(int _1, GameObject _1)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(_1, _1);
		}
	}
}
