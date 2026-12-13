using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelUIController : UIControllerBase
{
	private readonly List<ConfigDataSixXuanXuLevelInfo> m_levelConfigList = new List<ConfigDataSixXuanXuLevelInfo>();

	private readonly List<SixXuanXuLevelNodeUIController> m_levelNodeCtrls = new List<SixXuanXuLevelNodeUIController>();

	private readonly List<SixXuanXuLevelNodeUIController> m_challengeNodeCtrls = new List<SixXuanXuLevelNodeUIController>();

	private readonly List<SixXuanXuLevelTalismanSlotUIController> m_slotCtrls = new List<SixXuanXuLevelTalismanSlotUIController>();

	private readonly List<SixXuanXuTalismanSlotViewData> m_slotViewDataList = new List<SixXuanXuTalismanSlotViewData>();

	private readonly List<UIPlayingEffectInfo> m_levelNodeShowEffects = new List<UIPlayingEffectInfo>();

	private readonly List<UIPlayingEffectInfo> m_slotUnlockEffects = new List<UIPlayingEffectInfo>();

	private readonly List<int> m_preparedUnlockSlotIndices = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./BGImage_02", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_challengCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_backButton;

	[AutoBind("./Detail/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_helpButton;

	[AutoBind("./Detail/TopGroup/Image_L", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_prevLayerButton;

	[AutoBind("./Detail/TopGroup/Image_R", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_nextLayerButton;

	[AutoBind("./Detail/TopGroup/Num", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_layerText;

	[AutoBind("./Detail/TopGroup/Text (1)", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_layerTotalText;

	[AutoBind("./Detail/BottomGroup/SwitchButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_changeTalismanButton;

	[AutoBind("./Detail/BottomGroup/TaskButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_formationButton;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_challengeDamageRewardButton;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock/RedPoint", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_challengeDamageRewardButtonRedPoint;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_challengeDamageRewardStateCtrl;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock/Num", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_challengeDamageText;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_challengeDamageRewardText;

	[AutoBind("./Detail/MidGroup11/MidItem_Lock/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_challengeTimeLockText;

	[AutoBind("./Detail/MidGroup1-10", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_levelNodeRoot;

	[AutoBind("./Detail/MidGroup1-10/Item_01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_levelNodeItem01;

	[AutoBind("./Detail/MidGroup1-10/Item_02", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_levelNodeItem02;

	[AutoBind("./Detail/MidGroup1-10/Item_03", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_levelNodeItem03;

	[AutoBind("./Detail/MidGroup11", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeNodeRoot;

	[AutoBind("./Detail/MidGroup11/Item_L", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeNodeLeft;

	[AutoBind("./Detail/MidGroup11/Item_R", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeNodeRight;

	[AutoBind("./Detail/MidGroup11/MidItem_Lock", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeTimeLockRoot;

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeTimeUnlockRoot;

	[AutoBind("./Detail/BottomGroup/CardGroup/Item_01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem01;

	[AutoBind("./Detail/BottomGroup/CardGroup/Item_02", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem02;

	[AutoBind("./Detail/BottomGroup/CardGroup/Item_03", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem03;

	[AutoBind("./Detail/BottomGroup/CardGroup/Item_04", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem04;

	[AutoBind("./Detail/BottomGroup/CardGroup/Item_05", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_slotItem05;

	[AutoBind("./Detail/PanelTitle/TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText0;

	[AutoBind("./Detail/PanelTitle/TitleText1", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText1;

	[AutoBind("./Detail/PanelTitle/TitleText2", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText2;

	[AutoBind("./Detail/PanelTitle/TitleText3", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText3;

	public event Action<ConfigDataSixXuanXuLevelInfo> EventOnLevelNodeClick;

	public event Action<SixXuanXuLevelTalismanSlotUIController, SixXuanXuTalismanSlotViewData> EventOnSlotClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLevelNodeCtrls();
		InitTalismanSlotCtrls();
	}

	public override void Clear()
	{
		ClearLevelNodeEvents();
		ClearTalismanSlotEvents();
		m_levelConfigList.Clear();
		m_slotViewDataList.Clear();
		m_preparedUnlockSlotIndices.Clear();
		EventOnLevelNodeClick = null;
		EventOnSlotClick = null;
		base.Clear();
	}

	public void UpdateLayerView(int _1, int _1, int _1, IEnumerable<ConfigDataSixXuanXuLevelInfo> _1, IList<int> _1)
	{
		m_layerText.SetTextSafely(UIUtility.GetComplexChineseNumber(_1));
		m_layerTotalText.SetTextSafely("/" + UIUtility.GetComplexChineseNumber(Math.Max(1, _1)));
		m_prevLayerButton.SetActiveSafely(_1 > 1);
		m_nextLayerButton.SetActiveSafely(_1 < _1);
		SetTitle(_1);
		FillLevelConfigList(_1);
		bool flag = IsChallengeLayer(m_levelConfigList);
		bool flag2 = flag && IsLayerUnlockTimeLocked(_1, m_levelConfigList);
		m_levelNodeRoot.SetActiveSafely(!flag);
		m_challengeNodeRoot.SetActiveSafely(flag);
		m_challengeTimeLockRoot.SetActiveSafely(flag & flag2);
		m_challengeTimeUnlockRoot.SetActiveSafely(flag && !flag2);
		if (flag)
		{
			if (flag2)
			{
				m_challengeTimeLockText.SetTextSafely(GetLayerUnlockTimeLockTip(_1, m_levelConfigList));
			}
			else
			{
				UpdateDamageRewardState(_1);
			}
		}
		UpdateLevelNodes(_1, flag, flag2);
		UpdateSlots(_1, _1);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetLevelNodeShowUIProcess()
	{
		bool flag = IsChallengeLayer(m_levelConfigList);
		m_challengCtrl.SetActiveSafely(flag);
		if (flag && null != m_challengCtrl)
		{
			m_challengCtrl.SetToUIStateExtra("Show");
		}
		m_levelNodeShowEffects.Clear();
		CollectLevelNodeShowEffects(m_levelNodeCtrls);
		CollectLevelNodeShowEffects(m_challengeNodeCtrls);
		if (m_levelNodeShowEffects.Count <= 0)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, m_levelNodeShowEffects.ToArray());
	}

	public void PrepareUnlockedSlotUIProcess(int _1)
	{
		CollectUnlockedSlotIndices(_1, m_preparedUnlockSlotIndices);
		for (int i = 0; i < m_preparedUnlockSlotIndices.Count; i++)
		{
			int num = m_preparedUnlockSlotIndices.get_Item(i);
			if (num >= 0 && num < m_slotCtrls.Count)
			{
				SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = m_slotCtrls.get_Item(num);
				if (sixXuanXuLevelTalismanSlotUIController != null)
				{
					sixXuanXuLevelTalismanSlotUIController.SetUnlockPrepareState();
				}
			}
		}
	}

	public void RestorePreparedUnlockedSlotState()
	{
		if (m_preparedUnlockSlotIndices.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_preparedUnlockSlotIndices.Count; i++)
		{
			int num = m_preparedUnlockSlotIndices.get_Item(i);
			if (num >= 0 && num < m_slotCtrls.Count)
			{
				SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = m_slotCtrls.get_Item(num);
				if (!(sixXuanXuLevelTalismanSlotUIController == null))
				{
					sixXuanXuLevelTalismanSlotUIController.UpdateView((num < m_slotViewDataList.Count) ? m_slotViewDataList.get_Item(num) : null);
				}
			}
		}
		m_preparedUnlockSlotIndices.Clear();
	}

	public UIProcess GetUnlockedSlotUIProcess()
	{
		if (m_preparedUnlockSlotIndices.Count <= 0)
		{
			return null;
		}
		m_slotUnlockEffects.Clear();
		for (int i = 0; i < m_preparedUnlockSlotIndices.Count; i++)
		{
			int num = m_preparedUnlockSlotIndices.get_Item(i);
			if (num < 0 || num >= m_slotCtrls.Count)
			{
				continue;
			}
			SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = m_slotCtrls.get_Item(num);
			if (!(sixXuanXuLevelTalismanSlotUIController == null))
			{
				UIPlayingEffectInfo unlockUIPlayingEffectInfo = sixXuanXuLevelTalismanSlotUIController.GetUnlockUIPlayingEffectInfo();
				if (unlockUIPlayingEffectInfo != null)
				{
					m_slotUnlockEffects.Add(unlockUIPlayingEffectInfo);
				}
			}
		}
		if (m_slotUnlockEffects.Count <= 0)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, m_slotUnlockEffects.ToArray());
	}

	private void CollectUnlockedSlotIndices(int _1, List<int> _1)
	{
		_1.Clear();
		if (_1 <= 0 || m_slotViewDataList.Count <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < m_slotViewDataList.Count; i++)
		{
			if (m_slotViewDataList.get_Item(i) != null && m_slotViewDataList.get_Item(i).IsUnlocked)
			{
				num++;
			}
		}
		int num2 = Math.Max(0, num - _1);
		int num3 = Math.Min(num, m_slotCtrls.Count);
		for (int j = num2; j < num3; j++)
		{
			if (j >= 0 && j < m_slotViewDataList.Count)
			{
				SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData = m_slotViewDataList.get_Item(j);
				if (sixXuanXuTalismanSlotViewData != null && sixXuanXuTalismanSlotViewData.IsUnlocked && !(m_slotCtrls.get_Item(j) == null))
				{
					_1.Add(j);
				}
			}
		}
	}

	private void SetTitle(int _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo != null)
		{
			string text = configDataSixXuanXuEntryInfo.Name;
			SetTitleText(m_titleText0, text, 0);
			SetTitleText(m_titleText1, text, 1);
			SetTitleText(m_titleText2, text, 2);
			SetTitleText(m_titleText3, text, 3);
		}
	}

	private void SetTitleText(Text _1, string _1, int _1)
	{
		_1.SetTextSafely((!string.IsNullOrEmpty(_1) && _1 < _1.Length) ? _1.get_Chars(_1).ToString() : string.Empty);
	}

	private void InitLevelNodeCtrls()
	{
		ClearLevelNodeEvents();
		AddLevelNodeCtrl(m_levelNodeItem01, m_levelNodeCtrls);
		AddLevelNodeCtrl(m_levelNodeItem02, m_levelNodeCtrls);
		AddLevelNodeCtrl(m_levelNodeItem03, m_levelNodeCtrls);
		AddLevelNodeCtrl(m_challengeNodeLeft, m_challengeNodeCtrls);
		AddLevelNodeCtrl(m_challengeNodeRight, m_challengeNodeCtrls);
	}

	private void AddLevelNodeCtrl(GameObject _1, List<SixXuanXuLevelNodeUIController> _1)
	{
		SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelNodeUIController>(_1);
		if (!(sixXuanXuLevelNodeUIController == null))
		{
			sixXuanXuLevelNodeUIController.EventOnClick -= OnLevelNodeClick;
			sixXuanXuLevelNodeUIController.EventOnClick += OnLevelNodeClick;
			_1.Add(sixXuanXuLevelNodeUIController);
		}
	}

	private void ClearLevelNodeEvents()
	{
		foreach (SixXuanXuLevelNodeUIController levelNodeCtrl in m_levelNodeCtrls)
		{
			if (levelNodeCtrl != null)
			{
				levelNodeCtrl.EventOnClick -= OnLevelNodeClick;
			}
		}
		foreach (SixXuanXuLevelNodeUIController challengeNodeCtrl in m_challengeNodeCtrls)
		{
			if (challengeNodeCtrl != null)
			{
				challengeNodeCtrl.EventOnClick -= OnLevelNodeClick;
			}
		}
		m_levelNodeCtrls.Clear();
		m_challengeNodeCtrls.Clear();
	}

	private void InitTalismanSlotCtrls()
	{
		ClearTalismanSlotEvents();
		AddTalismanSlotCtrl(m_slotItem01);
		AddTalismanSlotCtrl(m_slotItem02);
		AddTalismanSlotCtrl(m_slotItem03);
		AddTalismanSlotCtrl(m_slotItem04);
		AddTalismanSlotCtrl(m_slotItem05);
	}

	private void AddTalismanSlotCtrl(GameObject _1)
	{
		SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelTalismanSlotUIController>(_1);
		if (!(sixXuanXuLevelTalismanSlotUIController == null))
		{
			sixXuanXuLevelTalismanSlotUIController.EventOnClick -= OnSlotClick;
			sixXuanXuLevelTalismanSlotUIController.EventOnClick += OnSlotClick;
			m_slotCtrls.Add(sixXuanXuLevelTalismanSlotUIController);
		}
	}

	private void ClearTalismanSlotEvents()
	{
		foreach (SixXuanXuLevelTalismanSlotUIController slotCtrl in m_slotCtrls)
		{
			if (slotCtrl != null)
			{
				slotCtrl.EventOnClick -= OnSlotClick;
			}
		}
		m_slotCtrls.Clear();
	}

	private void FillLevelConfigList(IEnumerable<ConfigDataSixXuanXuLevelInfo> _1)
	{
		m_levelConfigList.Clear();
		if (_1 == null)
		{
			return;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in _1)
		{
			if (item != null)
			{
				m_levelConfigList.Add(item);
			}
		}
	}

	private void UpdateLevelNodes(int _1, bool _1, bool _1)
	{
		if (_1)
		{
			UpdateStaticLevelNodes(m_levelNodeCtrls, null, _1);
			UpdateStaticLevelNodes(m_challengeNodeCtrls, _1 ? null : m_levelConfigList, _1);
		}
		else
		{
			UpdateStaticLevelNodes(m_levelNodeCtrls, m_levelConfigList, _1);
			UpdateStaticLevelNodes(m_challengeNodeCtrls, null, _1);
		}
	}

	private void CollectLevelNodeShowEffects(IList<SixXuanXuLevelNodeUIController> _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = _1.get_Item(i);
			if (!(sixXuanXuLevelNodeUIController == null))
			{
				UIPlayingEffectInfo showUIPlayingEffectInfo = sixXuanXuLevelNodeUIController.GetShowUIPlayingEffectInfo();
				if (showUIPlayingEffectInfo != null)
				{
					m_levelNodeShowEffects.Add(showUIPlayingEffectInfo);
				}
			}
		}
	}

	private void UpdateStaticLevelNodes(IList<SixXuanXuLevelNodeUIController> _1, IList<ConfigDataSixXuanXuLevelInfo> _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1?.Count ?? 0;
		for (int i = 0; i < _1.Count; i++)
		{
			SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = _1.get_Item(i);
			if (!(sixXuanXuLevelNodeUIController == null))
			{
				sixXuanXuLevelNodeUIController.UpdateView(_1, (i < num) ? _1.get_Item(i) : null);
			}
		}
	}

	private void UpdateSlots(int _1, IList<int> _1)
	{
		SixXuanXuUtil.FillTalismanSlotViewDataList(_1, _1, m_slotViewDataList);
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = m_slotCtrls.get_Item(i);
			if (!(sixXuanXuLevelTalismanSlotUIController == null))
			{
				sixXuanXuLevelTalismanSlotUIController.UpdateView((i < m_slotViewDataList.Count) ? m_slotViewDataList.get_Item(i) : null);
			}
		}
	}

	private void UpdateDamageRewardState(int _1)
	{
		m_challengeDamageRewardButtonRedPoint.SetActiveSafely(SixXuanXuUtil.HasDamageRewardRedPoint(_1));
		m_challengeDamageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(SixXuanXuUtil.GetBossLevelDamage(_1), false, false));
		SixXuanXuCompletionInfo challengeDamageRewardCompletionInfo = SixXuanXuUtil.GetChallengeDamageRewardCompletionInfo(_1);
		bool flag = challengeDamageRewardCompletionInfo.TotalCount <= 0 || challengeDamageRewardCompletionInfo.CompletedCount >= challengeDamageRewardCompletionInfo.TotalCount;
		string text = UIUtility.AddColorTag(challengeDamageRewardCompletionInfo.CompletedCount.ToString(), "#EC9321");
		m_challengeDamageRewardText.SetTextSafely(text + "/" + challengeDamageRewardCompletionInfo.TotalCount);
		if (m_challengeDamageRewardStateCtrl != null)
		{
			m_challengeDamageRewardStateCtrl.SetToUIStateExtra(flag ? "GetAll" : "NotGetAll");
		}
	}

	private bool IsChallengeLayer(IList<ConfigDataSixXuanXuLevelInfo> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in _1)
		{
			if (SixXuanXuUtil.IsChallengeLevel(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsLayerUnlockTimeLocked(int _1, IList<ConfigDataSixXuanXuLevelInfo> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in _1)
		{
			if (SixXuanXuUtil.IsLevelUnlockTimeLocked(_1, item))
			{
				return true;
			}
		}
		return false;
	}

	private string GetLayerUnlockTimeLockTip(int _1, IList<ConfigDataSixXuanXuLevelInfo> _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in _1)
		{
			if (SixXuanXuUtil.IsLevelUnlockTimeLocked(_1, item))
			{
				return SixXuanXuUtil.GetLevelUnlockTimeLockTip(_1, item);
			}
		}
		return string.Empty;
	}

	private void OnLevelNodeClick(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (EventOnLevelNodeClick != null)
		{
			EventOnLevelNodeClick(_1);
		}
	}

	private void OnSlotClick(SixXuanXuLevelTalismanSlotUIController _1, SixXuanXuTalismanSlotViewData _1)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(_1, _1);
		}
	}
}
