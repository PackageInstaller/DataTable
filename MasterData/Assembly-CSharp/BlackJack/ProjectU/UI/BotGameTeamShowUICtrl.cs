using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameTeamShowUICtrl : UIControllerBase
{
	private BotGameBattleResultContext m_context;

	private BotGameFormationSceneController m_sceneCtrl;

	private BotGameBattleResultNameGroupUICtrl m_nameGroupCtrl;

	private List<CharSimplestInfo> m_sceneFormationInfos;

	private List<int> m_sceneShowSlotIndexes;

	private Action m_actionOnEntranceEnd;

	private bool m_showHonourButton;

	private bool m_isEntrancePlaying;

	private bool m_isResultPending;

	private int m_nextShowIndex;

	private float m_nextShowTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BgGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgGroup;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/HonourButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_honourButton;

	[AutoBind("./Root/LowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lowerGroup;

	[AutoBind("./Root/LowerGroup/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_detailButton;

	[AutoBind("./Root/LowerGroup/ItemGroup/Item_01/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalDamageText;

	[AutoBind("./Root/LowerGroup/ItemGroup/Item_02/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalBeDamagedText;

	[AutoBind("./Root/LowerGroup/ItemGroup/Item_03/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalHealText;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nameGroupCtrl = BotGameBattleResultNameGroupUICtrl.CreatePrefab(m_nameRoot.transform);
		m_nameGroupCtrl.HideAll();
		HideResultUI();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(BotGameBattleResultContext _1, BotGameFormationSceneController _1, bool _1, bool _1, bool _1, Action _1)
	{
		if (_1 != null && _1.IsValid)
		{
			m_context = _1;
			m_sceneCtrl = _1;
			m_showHonourButton = _1;
			m_sceneFormationInfos = _1.GetSceneFormationInfos();
			m_sceneShowSlotIndexes = _1.GetSceneShowSlotIndexes();
			m_nameGroupCtrl.UpdateView(_1);
			m_totalDamageText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.BattleDisplayInfo.TotalDamage));
			m_totalBeDamagedText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.BattleDisplayInfo.TotalBeDamaged));
			m_totalHealText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.BattleDisplayInfo.TotalHeal));
			if (_1)
			{
				StartEntrance(_1);
			}
			else
			{
				ShowFinal(_1);
			}
		}
	}

	public void SetPageVisible(bool _1)
	{
		if (!_1)
		{
			StopEntrance();
		}
		gameObject.SetActiveSafely(_1);
	}

	public void BeginEntrance()
	{
		if (m_isEntrancePlaying)
		{
			m_nextShowTime = Time.unscaledTime + 0.5f;
		}
	}

	public void TickEntrance()
	{
		if ((!m_isEntrancePlaying && !m_isResultPending) || Time.unscaledTime < m_nextShowTime)
		{
			return;
		}
		if (m_isResultPending)
		{
			m_isResultPending = false;
			ShowResultUI();
			Action actionOnEntranceEnd = m_actionOnEntranceEnd;
			m_actionOnEntranceEnd = null;
			actionOnEntranceEnd?.Invoke();
			return;
		}
		int num = m_sceneShowSlotIndexes.get_Item(m_nextShowIndex);
		m_sceneCtrl.ShowCharacter(num, m_sceneFormationInfos.get_Item(num));
		m_nameGroupCtrl.ShowItem(num);
		m_nextShowIndex++;
		if (m_nextShowIndex >= m_sceneShowSlotIndexes.Count)
		{
			m_isEntrancePlaying = false;
			m_isResultPending = true;
			m_nextShowTime = Time.unscaledTime + 0.5f;
		}
		else if (m_nextShowIndex == 3)
		{
			m_nextShowTime = Time.unscaledTime + 2f;
		}
		else
		{
			m_nextShowTime = Time.unscaledTime + ((m_nextShowIndex < 3) ? 0.3f : 0.2f);
		}
	}

	public void StopEntrance()
	{
		m_isEntrancePlaying = false;
		m_isResultPending = false;
		m_actionOnEntranceEnd = null;
	}

	public override void Clear()
	{
		StopEntrance();
		m_context = null;
		m_sceneCtrl = null;
		m_sceneFormationInfos = null;
		m_sceneShowSlotIndexes = null;
		base.Clear();
	}

	private void StartEntrance(Action _1)
	{
		StopEntrance();
		HideResultUI();
		m_nameGroupCtrl.HideAll();
		m_sceneCtrl.ClearCharacters();
		m_nextShowIndex = 0;
		m_nextShowTime = float.MaxValue;
		m_actionOnEntranceEnd = _1;
		m_isEntrancePlaying = true;
	}

	private void ShowFinal(bool _1)
	{
		StopEntrance();
		if (_1)
		{
			m_sceneCtrl.UpdateCharacters(m_sceneFormationInfos);
		}
		m_nameGroupCtrl.ShowAll();
		ShowResultUI();
		m_mainStateCtrl.SetToUIStateExtra("Show", true);
	}

	private void HideResultUI()
	{
		m_bgGroup.SetActiveSafely(_1: false);
		m_lowerGroup.SetActiveSafely(_1: false);
		m_backButton.SetActiveSafely(_1: false);
		m_detailButton.SetActiveSafely(_1: false);
		m_honourButton.SetActiveSafely(_1: false);
	}

	private void ShowResultUI()
	{
		m_bgGroup.SetActiveSafely(_1: true);
		m_lowerGroup.SetActiveSafely(_1: true);
		m_backButton.SetActiveSafely(_1: true);
		m_detailButton.SetActiveSafely(_1: true);
		m_honourButton.SetActiveSafely(m_showHonourButton);
	}
}
