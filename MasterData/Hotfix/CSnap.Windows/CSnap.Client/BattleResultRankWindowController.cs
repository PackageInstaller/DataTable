#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using DG.Tweening;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleResultRankWindowController : AWindowController
{
	[SerializeField]
	[Header("段位动画延迟时间")]
	private float Step1_Delay = 0.5f;

	[SerializeField]
	[Header("跳过按钮延迟时间")]
	private float Step2_Delay = 1.5f;

	private uint m_stepTimerToken;

	private MonoBattleResultRankWindowController monoData;

	private ModelBattleSettle _modelBattleSettle;

	private ModelBattleSeason _modelBattleSeason;

	private BattleUserData cur_Data;

	private bool isUpBigDan;

	private int disaplayDan;

	private int disaplayDanScore;

	private uint timerToken;

	private Dictionary<int, Image> sliderMap;

	private int m_beginDan;

	private int m_endDan;

	private int m_orgDan;

	private int m_curDan;

	private const string RankWinAni_Path = "Ani_BattleResultRankWindowController_Win";

	private const string RankLoseAni_Path = "Ani_BattleResultRankWindowController_Lose";

	private const string RankIconUpAni_Path = "Ani_BattleResultRankWindowController_Level";

	private const string RankIconDownAni_Path = "Ani_BattleResultRankWindowController_Demotion";

	private Animation ani_rank;

	private Animation ani_rankIcon;

	protected override void OnOpen()
	{
		_modelBattleSettle = ModelFacade4All.GetModel<ModelBattleSettle>();
		_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		InitView();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearStepTimer();
		ClearTimer();
	}

	protected override void OnReset()
	{
	}

	private void InitView()
	{
		m_beginDan = 0;
		m_endDan = 0;
		m_orgDan = 0;
		m_curDan = 0;
		BattleSettleData curBattleData = _modelBattleSettle.CurBattleData;
		if (curBattleData.userDatas != null)
		{
			BattleUserData battleUserData = null;
			foreach (BattleUserData userData in curBattleData.userDatas)
			{
				if (userData.isOwner)
				{
					battleUserData = userData;
				}
			}
			cur_Data = battleUserData;
		}
		if (cur_Data == null)
		{
			Log.Error($"[BattleSettle] cur_Data == null, {curBattleData.roomId}！");
			return;
		}
		cur_Data.userStatistic.TryGetValue(10, out var value);
		cur_Data.userStatistic.TryGetValue(11, out var value2);
		cur_Data.userStatistic.TryGetValue(12, out var value3);
		cur_Data.userStatistic.TryGetValue(13, out var value4);
		cur_Data.userStatistic.TryGetValue(15, out var value5);
		cur_Data.userStatistic.TryGetValue(16, out var value6);
		cur_Data.userStatistic.TryGetValue(17, out var value7);
		cur_Data.userStatistic.TryGetValue(18, out var value8);
		cur_Data.userStatistic.TryGetValue(28, out var value9);
		cur_Data.userStatistic.TryGetValue(29, out var value10);
		long num = value4 - value8;
		m_orgDan = (int)value;
		m_curDan = (int)value2;
		long num2 = value4 - value3;
		bool flag = num2 > 0;
		if (value9 > 0)
		{
			flag = true;
		}
		UIUtils.SetActive(monoData.goBgDowngrade, !flag);
		UIUtils.SetActive(monoData.goBgUpgrade, flag);
		UIUtils.SetActive(monoData.goDanProtect, value9 > 0);
		monoData.txtValue.SetText(LongToStringCache.ToStringCached(value4));
		if (flag)
		{
			monoData.txtRankScoreValue.SetText("+" + LongToStringCache.ToStringCached(num2));
		}
		else
		{
			monoData.txtRankScoreValue.SetText(LongToStringCache.ToStringCached(num2));
		}
		List<SettleStatisticData> list = CollectionPool<List<SettleStatisticData>, SettleStatisticData>.Get();
		if (num > 0)
		{
			list.Add(new SettleStatisticData(166748uL, num, UIUtils.Color_b6b5b5));
		}
		list.Add(new SettleStatisticData(_modelBattleSettle.GetStatisticLanId(USER_STATISTIC_TYPE.TierBaseScore), value5));
		if (value6 != 0L)
		{
			list.Add(new SettleStatisticData(_modelBattleSettle.GetStatisticLanId(USER_STATISTIC_TYPE.TierPreformanceScore), value6));
		}
		if (value7 != 0L)
		{
			list.Add(new SettleStatisticData(_modelBattleSettle.GetStatisticLanId(USER_STATISTIC_TYPE.TierOpponentStrengthScore), value7));
		}
		if (value10 != 0L)
		{
			list.Add(new SettleStatisticData(_modelBattleSettle.GetStatisticLanId(USER_STATISTIC_TYPE.AFKPenalty), value10, UIUtils.Color_ff423a));
		}
		monoData.scrollInfo.Clear();
		monoData.scrollInfo.UpdateScrollView(list);
		Dictionary<int, LadderTier> dataMap = PbConfigManager.GetTables().TbLadderTier.DataMap;
		dataMap.TryGetValue(m_curDan, out var value11);
		int num3 = m_curDan;
		int num4 = num3;
		int num5 = m_curDan - 1;
		LadderTier value12;
		while (num5 > 0 && dataMap.TryGetValue(num5, out value12) && value12.GroupID == value11.GroupID)
		{
			num3 = num5;
			num5--;
		}
		m_beginDan = num3;
		LadderTier value13;
		for (int i = m_curDan + 1; dataMap.TryGetValue(i, out value13); i++)
		{
			if (value13.GroupID != value11.GroupID)
			{
				break;
			}
			num4 = i;
		}
		m_endDan = num4;
		if (sliderMap == null)
		{
			sliderMap = CollectionPool<Dictionary<int, Image>, KeyValuePair<int, Image>>.Get();
		}
		sliderMap.Clear();
		monoData.listSlider.IdleAll();
		for (int j = num3; j <= num4; j++)
		{
			Transform child = monoData.listSlider.AddListItem().transform.GetChild(0);
			if (child != null && child.gameObject.TryGetComponent<Image>(out var component))
			{
				sliderMap.Add(j, component);
				if (m_orgDan > j)
				{
					component.fillAmount = 1f;
				}
				else if (m_orgDan < j)
				{
					component.fillAmount = 0f;
				}
			}
		}
		dataMap.TryGetValue(num4, out var value14);
		if (value14.ScoreRange.Count >= 2)
		{
			monoData.txtMax.SetText(IntToStringCache.ToStringCached(value14.ScoreRange.get_Item(1)));
		}
		int num6 = m_curDan - m_orgDan;
		UIUtils.SetActive(monoData.goNormalTitle, num6 == 0);
		UIUtils.SetActive(monoData.goUpgradeTitle, num6 > 0);
		UIUtils.SetActive(monoData.goDowngradeTitle, num6 < 0);
		UIUtils.SetActive(monoData.btnSkip.gameObject, flag: false);
		string animation = (flag ? "Ani_BattleResultRankWindowController_Win" : "Ani_BattleResultRankWindowController_Lose");
		ani_rank.Play(animation);
		ani_rank.get_Item(animation).time = 0f;
		if (m_beginDan > m_orgDan && num6 > 0)
		{
			isUpBigDan = true;
			disaplayDan = m_beginDan;
			disaplayDanScore = 0;
		}
		else if (m_endDan < m_orgDan && num6 < 0)
		{
			isUpBigDan = false;
			disaplayDan = m_endDan;
			disaplayDanScore = -1;
		}
		else
		{
			isUpBigDan = false;
			disaplayDan = m_orgDan;
			disaplayDanScore = (int)value3;
		}
		SetDisaplayTier();
	}

	private void ClearStepTimer()
	{
		if (m_stepTimerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_stepTimerToken);
			m_stepTimerToken = 0u;
		}
	}

	private void DrawStep1()
	{
		if (!isUpBigDan && disaplayDan != m_curDan)
		{
			ani_rankIcon.Play();
		}
		LadderTier dan = PbConfigManager.GetTables().TbLadderTier.Get(disaplayDan);
		cur_Data.userStatistic.TryGetValue(13, out var value);
		SetSliderDoTween(dan, disaplayDanScore, (int)value);
		ClearStepTimer();
		m_stepTimerToken = MonoSingleton<TimerManager>.Instance.AddTimer(DrawStep2, Step2_Delay);
	}

	private void DrawStep2()
	{
		UIUtils.SetActive(monoData.btnSkip.gameObject, flag: true);
	}

	private void SetDisaplayTier()
	{
		LadderTier ladderTier = PbConfigManager.GetTables().TbLadderTier.Get(disaplayDan);
		LadderTier ladderTier2 = PbConfigManager.GetTables().TbLadderTier.Get(m_curDan);
		if (isUpBigDan)
		{
			if (ladderTier2 != null)
			{
				TierRes tbTierRes = ladderTier2.GetTbTierRes();
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.rawimgRankIconOrg);
				UIUtils.SetImageAsync(tbTierRes.TierIcon, monoData.rawimgRankIconOrg2);
				monoData.txtGradeOrg.SetText((ulong)tbTierRes.TierName);
			}
		}
		else if (ladderTier != null)
		{
			TierRes tbTierRes2 = ladderTier.GetTbTierRes();
			UIUtils.SetImageAsync(tbTierRes2.TierIcon, monoData.rawimgRankIconOrg);
			UIUtils.SetImageAsync(tbTierRes2.TierIcon, monoData.rawimgRankIconOrg2);
			monoData.txtGradeOrg.SetText((ulong)tbTierRes2.TierName);
		}
		if (!isUpBigDan && disaplayDan != m_curDan && ladderTier2 != null)
		{
			TierRes tbTierRes3 = ladderTier2.GetTbTierRes();
			UIUtils.SetImageAsync(tbTierRes3.TierIcon, monoData.rawimgRankIconCur);
			UIUtils.SetImageAsync(tbTierRes3.TierIcon, monoData.rawimgRankIconCur2);
			monoData.txtGradeCur.SetText((ulong)tbTierRes3.TierName);
		}
		string animation = ((disaplayDan > m_curDan) ? "Ani_BattleResultRankWindowController_Demotion" : "Ani_BattleResultRankWindowController_Level");
		ani_rankIcon.Play(animation);
		ani_rankIcon.get_Item(animation).time = 0f;
		ani_rankIcon.Sample();
		ani_rankIcon.Stop();
		SetSlider(ladderTier, disaplayDanScore);
		ClearStepTimer();
		m_stepTimerToken = MonoSingleton<TimerManager>.Instance.AddTimer(DrawStep1, Step1_Delay);
	}

	private void SetSlider(LadderTier dan, int score)
	{
		Image image = sliderMap.get_Item(dan.ID);
		int num = dan.ScoreRange.get_Item(1) - dan.ScoreRange.get_Item(0);
		float num2 = 0f;
		if (score < 0)
		{
			num2 = 1f;
		}
		else if (score == 0)
		{
			num2 = 0f;
		}
		else
		{
			num2 = (float)(score - dan.ScoreRange.get_Item(0)) / (float)num;
			num2 = math.clamp(num2, 0f, 1f);
		}
		image.fillAmount = num2;
	}

	private void SetSliderDoTween(LadderTier dan, int score, int targetScore)
	{
		Image image = sliderMap.get_Item(dan.ID);
		int num = dan.ScoreRange.get_Item(1) - dan.ScoreRange.get_Item(0);
		float num2 = 0f;
		if (score < 0)
		{
			num2 = 1f;
		}
		else if (score == 0)
		{
			num2 = 0f;
		}
		else
		{
			num2 = (float)(score - dan.ScoreRange.get_Item(0)) / (float)num;
			num2 = math.clamp(num2, 0f, 1f);
		}
		image.fillAmount = num2;
		float num3 = 0f;
		if (targetScore > dan.ScoreRange.get_Item(1))
		{
			num3 = 1f;
			DelayShowNextDan(dan.ID + 1, targetScore, isAdd: true);
		}
		else if (targetScore < dan.ScoreRange.get_Item(0))
		{
			num3 = 0f;
			DelayShowNextDan(dan.ID - 1, targetScore, isAdd: false);
		}
		else
		{
			num3 = (float)(targetScore - dan.ScoreRange.get_Item(0)) / (float)num;
		}
		image.DOFillAmount(num3, 1f);
	}

	private void DelayShowNextDan(int nextDan, int targetScore, bool isAdd)
	{
		ClearTimer();
		timerToken = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			LadderTier dan = PbConfigManager.GetTables().TbLadderTier.Get(nextDan);
			SetSliderDoTween(dan, (!isAdd) ? int.MaxValue : 0, targetScore);
		}, 1f);
	}

	private void ClearTimer()
	{
		if (timerToken != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken);
			timerToken = 0u;
		}
	}

	private void OnBtnSkipClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleResultDisplayWindowController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResultRankWindowController>();
			ani_rank = monoData.Root.GetComponent<Animation>();
			ani_rankIcon = monoData.grpCenter.GetComponent<Animation>();
			UIUtils.SetActive(monoData.goIsMax, flag: false);
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSkip.onClick.AddListener(OnBtnSkipClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSkip.onClick.RemoveListener(OnBtnSkipClick);
	}
}
