using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelUIController : UIControllerBase
{
	private SixXuanXuRankTeamDamageUIController m_teamDamageCtrl;

	private readonly List<ConfigDataSixXuanXuLevelInfo> m_levelConfigList = new List<ConfigDataSixXuanXuLevelInfo>();

	private readonly List<SixXuanXuLevelNodeUIController> m_levelNodeCtrls = new List<SixXuanXuLevelNodeUIController>();

	private readonly List<SixXuanXuLevelNodeUIController> m_challengeNodeCtrls = new List<SixXuanXuLevelNodeUIController>();

	private readonly List<SixXuanXuLevelTalismanSlotUIController> m_slotCtrls = new List<SixXuanXuLevelTalismanSlotUIController>();

	private readonly List<SixXuanXuTalismanSlotViewData> m_slotViewDataList = new List<SixXuanXuTalismanSlotViewData>();

	private readonly List<UIPlayingEffectInfo> m_levelNodeShowEffects = new List<UIPlayingEffectInfo>();

	private readonly List<UIPlayingEffectInfo> m_slotUnlockEffects = new List<UIPlayingEffectInfo>();

	private readonly List<int> m_preparedUnlockSlotIndices = new List<int>();

	[AutoBind("./Detail/MidGroup11/MidItem_UnLock/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_magnifierButton;

	[AutoBind("./Detail/TeamDamage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamDamageRoot;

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

	public event Action<CharSimpleInfo> EventOnRecordHeroItemClick;

	public event Action<ConfigDataSixXuanXuLevelInfo> EventOnLevelNodeClick;

	public event Action<SixXuanXuLevelTalismanSlotUIController, SixXuanXuTalismanSlotViewData> EventOnSlotClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLevelNodeCtrls();
		InitTalismanSlotCtrls();
		m_teamDamageCtrl = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageUIController>(m_teamDamageRoot);
		m_teamDamageCtrl.EventOnHeroItemClick += OnRecordHeroItemClick;
		m_teamDamageCtrl.HidePanel(p1: true);
	}

	public override void Clear()
	{
		if (m_teamDamageCtrl != null)
		{
			m_teamDamageCtrl.EventOnHeroItemClick -= OnRecordHeroItemClick;
		}
		m_teamDamageCtrl = null;
		EventOnRecordHeroItemClick = null;
		ClearLevelNodeEvents();
		ClearTalismanSlotEvents();
		m_levelConfigList.Clear();
		m_slotViewDataList.Clear();
		m_preparedUnlockSlotIndices.Clear();
		EventOnLevelNodeClick = null;
		EventOnSlotClick = null;
		base.Clear();
	}

	public void UpdateLayerView(int p1, int p2, int p3, IEnumerable<ConfigDataSixXuanXuLevelInfo> p4, IList<int> p5)
	{
		HideChallengeRecord();
		m_layerText.SetTextSafely(UIUtility.GetComplexChineseNumber(p2));
		m_layerTotalText.SetTextSafely("/" + UIUtility.GetComplexChineseNumber(Math.Max(1, p3)));
		m_prevLayerButton.SetActiveSafely(p2 > 1);
		m_nextLayerButton.SetActiveSafely(p2 < p3);
		SetTitle(p1);
		FillLevelConfigList(p4);
		bool flag = IsChallengeLayer(m_levelConfigList);
		bool flag2 = flag && IsLayerUnlockTimeLocked(p1, m_levelConfigList);
		m_levelNodeRoot.SetActiveSafely(!flag);
		m_challengeNodeRoot.SetActiveSafely(flag);
		m_challengeTimeLockRoot.SetActiveSafely(flag & flag2);
		m_challengeTimeUnlockRoot.SetActiveSafely(flag && !flag2);
		if (flag)
		{
			if (flag2)
			{
				m_challengeTimeLockText.SetTextSafely(GetLayerUnlockTimeLockTip(p1, m_levelConfigList));
			}
			else
			{
				UpdateDamageRewardState(p1);
			}
		}
		UpdateLevelNodes(p1, flag, flag2);
		UpdateSlots(p1, p5);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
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

	public void PrepareUnlockedSlotUIProcess(int p1)
	{
		CollectUnlockedSlotIndices(p1, m_preparedUnlockSlotIndices);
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

	private void CollectUnlockedSlotIndices(int p1, List<int> p2)
	{
		p2.Clear();
		if (p1 <= 0 || m_slotViewDataList.Count <= 0)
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
		int num2 = Math.Max(0, num - p1);
		int num3 = Math.Min(num, m_slotCtrls.Count);
		for (int j = num2; j < num3; j++)
		{
			if (j >= 0 && j < m_slotViewDataList.Count)
			{
				SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData = m_slotViewDataList.get_Item(j);
				if (sixXuanXuTalismanSlotViewData != null && sixXuanXuTalismanSlotViewData.IsUnlocked && !(m_slotCtrls.get_Item(j) == null))
				{
					p2.Add(j);
				}
			}
		}
	}

	private void SetTitle(int p1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo != null)
		{
			string p2 = configDataSixXuanXuEntryInfo.Name;
			SetTitleText(m_titleText0, p2, 0);
			SetTitleText(m_titleText1, p2, 1);
			SetTitleText(m_titleText2, p2, 2);
			SetTitleText(m_titleText3, p2, 3);
		}
	}

	private void SetTitleText(Text p1, string p2, int p3)
	{
		p1.SetTextSafely((!string.IsNullOrEmpty(p2) && p3 < p2.Length) ? p2.get_Chars(p3).ToString() : string.Empty);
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

	private void AddLevelNodeCtrl(GameObject p1, List<SixXuanXuLevelNodeUIController> p2)
	{
		SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelNodeUIController>(p1);
		if (!(sixXuanXuLevelNodeUIController == null))
		{
			sixXuanXuLevelNodeUIController.EventOnClick -= OnLevelNodeClick;
			sixXuanXuLevelNodeUIController.EventOnClick += OnLevelNodeClick;
			p2.Add(sixXuanXuLevelNodeUIController);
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

	private void AddTalismanSlotCtrl(GameObject p1)
	{
		SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelTalismanSlotUIController>(p1);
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

	private void FillLevelConfigList(IEnumerable<ConfigDataSixXuanXuLevelInfo> p1)
	{
		m_levelConfigList.Clear();
		if (p1 == null)
		{
			return;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in p1)
		{
			if (item != null)
			{
				m_levelConfigList.Add(item);
			}
		}
	}

	private void UpdateLevelNodes(int p1, bool p2, bool p3)
	{
		if (p2)
		{
			UpdateStaticLevelNodes(m_levelNodeCtrls, null, p1);
			UpdateStaticLevelNodes(m_challengeNodeCtrls, p3 ? null : m_levelConfigList, p1);
		}
		else
		{
			UpdateStaticLevelNodes(m_levelNodeCtrls, m_levelConfigList, p1);
			UpdateStaticLevelNodes(m_challengeNodeCtrls, null, p1);
		}
	}

	private void CollectLevelNodeShowEffects(IList<SixXuanXuLevelNodeUIController> p1)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = p1.get_Item(i);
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

	private void UpdateStaticLevelNodes(IList<SixXuanXuLevelNodeUIController> p1, IList<ConfigDataSixXuanXuLevelInfo> p2, int p3)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p2?.Count ?? 0;
		for (int i = 0; i < p1.Count; i++)
		{
			SixXuanXuLevelNodeUIController sixXuanXuLevelNodeUIController = p1.get_Item(i);
			if (!(sixXuanXuLevelNodeUIController == null))
			{
				sixXuanXuLevelNodeUIController.UpdateView(p3, (i < num) ? p2.get_Item(i) : null);
			}
		}
	}

	private void UpdateSlots(int p1, IList<int> p2)
	{
		SixXuanXuUtil.FillTalismanSlotViewDataList(p1, p2, m_slotViewDataList);
		for (int i = 0; i < m_slotCtrls.Count; i++)
		{
			SixXuanXuLevelTalismanSlotUIController sixXuanXuLevelTalismanSlotUIController = m_slotCtrls.get_Item(i);
			if (!(sixXuanXuLevelTalismanSlotUIController == null))
			{
				sixXuanXuLevelTalismanSlotUIController.UpdateView((i < m_slotViewDataList.Count) ? m_slotViewDataList.get_Item(i) : null);
			}
		}
	}

	private void UpdateDamageRewardState(int p1)
	{
		m_magnifierButton.SetActiveSafely(SixXuanXuUtil.GetBossLevelDamage(p1) > 0);
		m_challengeDamageRewardButtonRedPoint.SetActiveSafely(SixXuanXuUtil.HasDamageRewardRedPoint(p1));
		m_challengeDamageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(SixXuanXuUtil.GetBossLevelDamage(p1), p2: false, p3: false));
		SixXuanXuCompletionInfo challengeDamageRewardCompletionInfo = SixXuanXuUtil.GetChallengeDamageRewardCompletionInfo(p1);
		bool flag = challengeDamageRewardCompletionInfo.TotalCount <= 0 || challengeDamageRewardCompletionInfo.CompletedCount >= challengeDamageRewardCompletionInfo.TotalCount;
		string text = UIUtility.AddColorTag(challengeDamageRewardCompletionInfo.CompletedCount.ToString(), "#EC9321");
		m_challengeDamageRewardText.SetTextSafely(text + "/" + challengeDamageRewardCompletionInfo.TotalCount);
		if (m_challengeDamageRewardStateCtrl != null)
		{
			m_challengeDamageRewardStateCtrl.SetToUIStateExtra(flag ? "GetAll" : "NotGetAll");
		}
	}

	private bool IsChallengeLayer(IList<ConfigDataSixXuanXuLevelInfo> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in p1)
		{
			if (SixXuanXuUtil.IsChallengeLevel(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsLayerUnlockTimeLocked(int p1, IList<ConfigDataSixXuanXuLevelInfo> p2)
	{
		if (p2 == null)
		{
			return false;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in p2)
		{
			if (SixXuanXuUtil.IsLevelUnlockTimeLocked(p1, item))
			{
				return true;
			}
		}
		return false;
	}

	private string GetLayerUnlockTimeLockTip(int p1, IList<ConfigDataSixXuanXuLevelInfo> p2)
	{
		if (p2 == null)
		{
			return string.Empty;
		}
		foreach (ConfigDataSixXuanXuLevelInfo item in p2)
		{
			if (SixXuanXuUtil.IsLevelUnlockTimeLocked(p1, item))
			{
				return SixXuanXuUtil.GetLevelUnlockTimeLockTip(p1, item);
			}
		}
		return string.Empty;
	}

	private void OnLevelNodeClick(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (EventOnLevelNodeClick != null)
		{
			EventOnLevelNodeClick(p1);
		}
	}

	private void OnSlotClick(SixXuanXuLevelTalismanSlotUIController p1, SixXuanXuTalismanSlotViewData p2)
	{
		if (EventOnSlotClick != null)
		{
			EventOnSlotClick(p1, p2);
		}
	}

	public void ShowChallengeRecord(SixXuanXuRankDetailInfo p1, ConfigDataSixXuanXuEntryInfo p2)
	{
		if (m_teamDamageCtrl != null)
		{
			m_teamDamageCtrl.ShowPanel(p1, p2);
		}
	}

	public void HideChallengeRecord()
	{
		if (m_teamDamageCtrl != null)
		{
			m_teamDamageCtrl.HidePanel(p1: true);
		}
	}

	private void OnRecordHeroItemClick(CharSimpleInfo p1)
	{
		if (EventOnRecordHeroItemClick != null)
		{
			EventOnRecordHeroItemClick(p1);
		}
	}
}
