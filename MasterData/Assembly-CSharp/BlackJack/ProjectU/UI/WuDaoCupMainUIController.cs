using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupMainUIController : UIControllerBase
{
	private const string ChallengeNodeName = "WuDaoChallenge";

	private readonly List<WuDaoCupSectItemUIController> m_sectItemCtrlList = new List<WuDaoCupSectItemUIController>();

	private WuDaoCupMainViewData m_data;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/TopPanel/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_progressStateCtrl;

	[AutoBind("./Detail/TopPanel/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleGroupStateCtrl;

	[AutoBind("./Detail/LeftPanel/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_helpButton;

	[AutoBind("./Detail/BottomPanel/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Detail/BottomPanel/EquipmentButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./Detail/BottomPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultyButton;

	[AutoBind("./Detail/BottomPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateCtrl;

	[AutoBind("./Detail/BottomPanel/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./Detail/BottomPanel/DifficultySelection/TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyText;

	[AutoBind("./Detail/BottomPanel/EventTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Detail/SectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_sectItemRoot;

	[AutoBind("./Detail/SectGroup/WuDaoChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	[AutoBind("./Detail/SectGroup/WuDaoChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_challengeStateCtrl;

	[AutoBind("./Detail/SectGroup/WuDaoChallenge/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeNameText;

	[AutoBind("./Detail/SectGroup/WuDaoChallenge/Light (1)/LiZi", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_challengeEffect;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<WuDaoCupSectItemData> EventOnSectItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		BuildSectItemControllersFromChildren();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(WuDaoCupMainViewData _1)
	{
		if (_1 == null)
		{
			UpdateSectItems(null);
			m_challengeButton.SetActiveSafely(_1: false);
			m_resetButton.SetActiveSafely(_1: false);
			return;
		}
		m_data = _1;
		m_difficultyText.SetTextSafely((_1.CurrentDifficulty > 0) ? _1.CurrentDifficulty.ToString() : "-");
		m_timeText.SetTextSafely(_1.ActivityTimeText);
		SetStateSafely(m_difficultyStateCtrl, GetDifficultyState(_1));
		SetStateSafely(m_progressStateCtrl, GetProgressState(_1.ProsperityLevel));
		SetStateSafely(m_titleGroupStateCtrl, GetTitleState(_1.ProsperityLevel));
		m_resetButton.SetActiveSafely(_1.HasAnyFinishedLevel);
		UpdateSectItems(_1.SectItems);
		UpdateChallengeItem(_1.ChallengeItem);
	}

	public void PlayLevelUpEffect(bool _1 = false)
	{
		foreach (WuDaoCupSectItemUIController sectItemCtrl in m_sectItemCtrlList)
		{
			if (sectItemCtrl.gameObject.activeSelf)
			{
				sectItemCtrl.PlayLevelUpEffect(_1);
			}
		}
		if (m_data != null && m_data.ChallengeItem != null && !m_data.ChallengeItem.IsLocked)
		{
			m_challengeEffect.SetActiveSafely(!_1);
		}
		if (!_1)
		{
			CancelInvoke("ResetLevelUpEffect");
			Invoke("ResetLevelUpEffect", 1.5f);
		}
	}

	private void ResetLevelUpEffect()
	{
		PlayLevelUpEffect(_1: true);
	}

	private void UpdateSectItems(List<WuDaoCupSectItemData> _1)
	{
		int num = _1?.Count ?? 0;
		for (int i = 0; i < m_sectItemCtrlList.Count; i++)
		{
			bool flag = i < num;
			m_sectItemCtrlList.get_Item(i).SetActiveSafely(flag);
			if (flag)
			{
				m_sectItemCtrlList.get_Item(i).UpdateItem(_1.get_Item(i));
			}
		}
	}

	private void UpdateChallengeItem(WuDaoCupSectItemData _1)
	{
		bool flag = _1 != null;
		m_challengeButton.SetActiveSafely(flag);
		if (flag)
		{
			m_challengeNameText.SetTextSafely((_1.SectConfig != null) ? _1.SectConfig.Name : string.Empty);
			SetStateSafely(m_challengeStateCtrl, _1.IsLocked ? "Locked" : "Unlock");
		}
	}

	private void BuildSectItemControllersFromChildren()
	{
		if (m_sectItemRoot == null)
		{
			return;
		}
		m_sectItemCtrlList.Clear();
		for (int i = 0; i < m_sectItemRoot.childCount; i++)
		{
			Transform child = m_sectItemRoot.GetChild(i);
			if (!(child == null) && !(child.name == "WuDaoChallenge"))
			{
				WuDaoCupSectItemUIController wuDaoCupSectItemUIController = GameObjectUtility.AddControllerToGameObject<WuDaoCupSectItemUIController>(child.gameObject);
				wuDaoCupSectItemUIController.EventOnClick += OnSectItemClick;
				m_sectItemCtrlList.Add(wuDaoCupSectItemUIController);
			}
		}
	}

	private void OnSectItemClick(WuDaoCupSectItemData _1)
	{
		if (EventOnSectItemClick != null)
		{
			EventOnSectItemClick(_1);
		}
	}

	private string GetDifficultyState(WuDaoCupMainViewData _1)
	{
		if (_1 == null || _1.EntryConfig == null || _1.EntryConfig.Difficulties == null || _1.EntryConfig.Difficulties.Count == 0 || _1.CurrentDifficulty <= 0)
		{
			return "Normal";
		}
		int num = _1.EntryConfig.Difficulties.IndexOf(_1.CurrentDifficulty);
		if (num < 0)
		{
			if (_1.CurrentDifficulty >= 70)
			{
				return "Challenge";
			}
			if (_1.CurrentDifficulty < 50)
			{
				return "Normal";
			}
			return "Hard";
		}
		if (num <= 0)
		{
			return "Normal";
		}
		if (_1.EntryConfig.Difficulties.Count > 2 && num >= _1.EntryConfig.Difficulties.Count - 1)
		{
			return "Challenge";
		}
		return "Hard";
	}

	private string GetProgressState(int _1)
	{
		int num = Mathf.Clamp(_1, 0, 6);
		if (num > 0)
		{
			return $"Grid_{num:00}";
		}
		return "Grid_None";
	}

	private string GetTitleState(int _1)
	{
		int num = Mathf.Clamp(_1, 1, 6);
		return $"Title_{num:00}";
	}

	private void SetStateSafely(CommonUIStateController _1, string _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1))
		{
			_1.SetToUIStateExtra(_1);
		}
	}

	public override void Clear()
	{
		foreach (WuDaoCupSectItemUIController sectItemCtrl in m_sectItemCtrlList)
		{
			if (sectItemCtrl != null)
			{
				sectItemCtrl.EventOnClick -= OnSectItemClick;
			}
		}
		EventOnSectItemClick = null;
		CancelInvoke("ResetLevelUpEffect");
		base.Clear();
	}
}
