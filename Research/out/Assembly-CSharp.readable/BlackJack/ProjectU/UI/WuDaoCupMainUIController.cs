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

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(WuDaoCupMainViewData p1)
	{
		if (p1 == null)
		{
			UpdateSectItems(null);
			m_challengeButton.SetActiveSafely(p2: false);
			m_resetButton.SetActiveSafely(p2: false);
			return;
		}
		m_data = p1;
		m_difficultyText.SetTextSafely((p1.CurrentDifficulty > 0) ? p1.CurrentDifficulty.ToString() : "-");
		m_timeText.SetTextSafely(p1.ActivityTimeText);
		SetStateSafely(m_difficultyStateCtrl, GetDifficultyState(p1));
		SetStateSafely(m_progressStateCtrl, GetProgressState(p1.ProsperityLevel));
		SetStateSafely(m_titleGroupStateCtrl, GetTitleState(p1.ProsperityLevel));
		m_resetButton.SetActiveSafely(p1.HasAnyFinishedLevel);
		UpdateSectItems(p1.SectItems);
		UpdateChallengeItem(p1.ChallengeItem);
	}

	public void PlayLevelUpEffect(bool p1 = false)
	{
		foreach (WuDaoCupSectItemUIController sectItemCtrl in m_sectItemCtrlList)
		{
			if (sectItemCtrl.gameObject.activeSelf)
			{
				sectItemCtrl.PlayLevelUpEffect(p1);
			}
		}
		if (m_data != null && m_data.ChallengeItem != null && !m_data.ChallengeItem.IsLocked)
		{
			m_challengeEffect.SetActiveSafely(!p1);
		}
		if (!p1)
		{
			CancelInvoke("ResetLevelUpEffect");
			Invoke("ResetLevelUpEffect", 1.5f);
		}
	}

	private void ResetLevelUpEffect()
	{
		PlayLevelUpEffect(p1: true);
	}

	private void UpdateSectItems(List<WuDaoCupSectItemData> p1)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < m_sectItemCtrlList.Count; i++)
		{
			bool flag = i < num;
			m_sectItemCtrlList.get_Item(i).SetActiveSafely(flag);
			if (flag)
			{
				m_sectItemCtrlList.get_Item(i).UpdateItem(p1.get_Item(i));
			}
		}
	}

	private void UpdateChallengeItem(WuDaoCupSectItemData p1)
	{
		bool flag = p1 != null;
		m_challengeButton.SetActiveSafely(flag);
		if (flag)
		{
			m_challengeNameText.SetTextSafely((p1.SectConfig != null) ? p1.SectConfig.Name : string.Empty);
			SetStateSafely(m_challengeStateCtrl, p1.IsLocked ? "Locked" : "Unlock");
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

	private void OnSectItemClick(WuDaoCupSectItemData p1)
	{
		if (EventOnSectItemClick != null)
		{
			EventOnSectItemClick(p1);
		}
	}

	private string GetDifficultyState(WuDaoCupMainViewData p1)
	{
		if (p1 == null || p1.EntryConfig == null || p1.EntryConfig.Difficulties == null || p1.EntryConfig.Difficulties.Count == 0 || p1.CurrentDifficulty <= 0)
		{
			return "Normal";
		}
		int num = p1.EntryConfig.Difficulties.IndexOf(p1.CurrentDifficulty);
		if (num < 0)
		{
			if (p1.CurrentDifficulty >= 70)
			{
				return "Challenge";
			}
			if (p1.CurrentDifficulty < 50)
			{
				return "Normal";
			}
			return "Hard";
		}
		if (num <= 0)
		{
			return "Normal";
		}
		if (p1.EntryConfig.Difficulties.Count > 2 && num >= p1.EntryConfig.Difficulties.Count - 1)
		{
			return "Challenge";
		}
		return "Hard";
	}

	private string GetProgressState(int p1)
	{
		int num = Mathf.Clamp(p1, 0, 6);
		if (num > 0)
		{
			return $"Grid_{num:00}";
		}
		return "Grid_None";
	}

	private string GetTitleState(int p1)
	{
		int num = Mathf.Clamp(p1, 1, 6);
		return $"Title_{num:00}";
	}

	private void SetStateSafely(CommonUIStateController p1, string p2)
	{
		if (p1 != null && !string.IsNullOrEmpty(p2))
		{
			p1.SetToUIStateExtra(p2);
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
