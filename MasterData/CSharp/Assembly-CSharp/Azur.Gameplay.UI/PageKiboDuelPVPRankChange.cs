using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelPVPRankChange")]
public class PageKiboDuelPVPRankChange : Page, IEscSystem, IUISystem
{
	protected const string BTN_CLOSE = "btn_close";

	protected const string FILL_AMOUT_BLUR_BAR = "fillAmout_blurBar";

	protected const string FILL_AMOUT_YELLOW_BAR = "fillAmout_yellowBar";

	protected const string FILL_AMOUT_RED_BAR = "fillAmout_redBar";

	protected const string TOGGLE_IS_WIN_BG = "toggle_isWinBg";

	protected const string TOGGLE_ARROW = "toggle_arrow";

	protected const string TOGGLE_IS_RANK_CHANGE = "toggle_isRankChange";

	protected const string IMG_RANK_ICON = "img_rankIcon";

	protected const string TEXT_CUR_POINTS = "text_curPoints";

	protected const string TEXT_CHANGE_POINTS = "text_changePoints";

	protected const string TEXT_RANK_POINTS = "text_rankPoints";

	protected const string ACTIVE_MULTI_WIN = "active_multiWin";

	protected const string TEXT_MULTI_WIN = "text_multiWin";

	protected const string TEXT_RANK_CHANGE = "text_rankChange";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string COLOR_ADD_SCORE = "color_addScore";

	protected const string TEXT_RANK = "text_rank";

	protected const string COLOR_CUR_SCORE = "color_curScore";

	protected const string TIPS_RANK_IMG = "tips_rank_img";

	protected const string TEXT_RANK_DESC_TIPS = "text_rank_desc_tips";

	protected const string ACTIVE_RANKING_TIPS = "active_rankingTips";

	protected const string ACTIVE_TOUCH_SCREEN = "active_touchScreen";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LImageBinderWrapFloat m_fillAmoutBlurBar;

	protected LImageBinderWrapFloat m_fillAmoutYellowBar;

	protected LImageBinderWrapFloat m_fillAmoutRedBar;

	protected LToggleBinderWrapBool m_toggleIsWinBg;

	protected LToggleBinderWrapBool m_toggleArrow;

	protected LToggleBinderWrapBool m_toggleIsRankChange;

	protected LImageBinderWrap<string> m_imgRankIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textCurPoints;

	protected LTextMeshProUGUIBinderWrap<string> m_textChangePoints;

	protected LTextMeshProUGUIBinderWrap<string> m_textRankPoints;

	protected GameObjectBinderWrapBool m_activeMultiWin;

	protected LTextMeshProUGUIBinderWrap<string> m_textMultiWin;

	protected LTextMeshProUGUIBinderWrap<string> m_textRankChange;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LTextMeshProUGUIBinderWrapColor m_colorAddScore;

	protected LTextMeshProUGUIBinderWrap<string> m_textRank;

	protected LTextMeshProUGUIBinderWrapColor m_colorCurScore;

	protected LImageBinderWrap<string> m_tipsRankImg;

	protected LTextMeshProUGUIBinderWrap<string> m_textRankDescTips;

	protected GameObjectBinderWrapBool m_activeRankingTips;

	protected GameObjectBinderWrapBool m_activeTouchScreen;

	protected const string MODULE_RANK_SHOW = "moduleRankShow";

	protected const string MODULE_RANK_SHOW_CHANGE_PRE = "moduleRankShowChangePre";

	protected const string MODULE_RANK_SHOW_CHANGE_END = "moduleRankShowChangeEnd";

	protected const string MODULE_PROGRESS_BAR = "ModuleProgressBar";

	protected const string PAGE_KIBO_DUEL_PVP_RANK_CHANGE_NEW = "pageKiboDuelPVPRankChange_New";

	protected const string PROGRESSBAR_BLUE = "progressbar_blue";

	protected const string PROGRESSBAR_YELLOW = "progressbar_yellow";

	protected const string RANK_ICON_CURRENT = "rank_icon_current";

	protected const string RANK_ICON_NEXT = "rank_icon_next";

	protected const string TEXT_TOUCH_SCREEN = "text_touchScreen";

	protected RectTransform m_moduleRankShow;

	protected RectTransform m_moduleRankShowChangePre;

	protected RectTransform m_moduleRankShowChangeEnd;

	protected Animator m_moduleProgressBar;

	protected Animation m_pageKiboDuelPvprankChangeNew;

	protected LImage m_progressbarBlue;

	protected LImage m_progressbarYellow;

	protected LDynamicChild m_rankIconCurrent;

	protected LDynamicChild m_rankIconNext;

	protected LTextMeshProUGUI m_textTouchScreen;

	private ModuleRankShow m_ModuleRankShowCur;

	private ModuleRankShow m_ModuleRankShowChangePre;

	private ModuleRankShow m_ModuleRankShowChangeEnd;

	private KiboArenaRankInfo m_rankInfo;

	private const float BARINCREASETIME = 5f;

	private TimerComponent m_TimerComponent;

	private bool m_enableQuit;

	private bool m_isTouchScreenHintHiddenForGamepad;

	private const string RANKPREFABPATH = "Assets/Arts/UI_FX/PetDuel/PVPRank/prefab/fx_ui_petpvp_rankicon_0{0}.prefab";

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleRankShow = bind.GetComponent<RectTransform>("moduleRankShow");
		m_moduleRankShowChangePre = bind.GetComponent<RectTransform>("moduleRankShowChangePre");
		m_moduleRankShowChangeEnd = bind.GetComponent<RectTransform>("moduleRankShowChangeEnd");
		m_moduleProgressBar = bind.GetComponent<Animator>("ModuleProgressBar");
		m_pageKiboDuelPvprankChangeNew = bind.GetComponent<Animation>("pageKiboDuelPVPRankChange_New");
		m_progressbarBlue = bind.GetComponent<LImage>("progressbar_blue");
		m_progressbarYellow = bind.GetComponent<LImage>("progressbar_yellow");
		m_rankIconCurrent = bind.GetComponent<LDynamicChild>("rank_icon_current");
		m_rankIconNext = bind.GetComponent<LDynamicChild>("rank_icon_next");
		m_textTouchScreen = bind.GetComponent<LTextMeshProUGUI>("text_touchScreen");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_fillAmoutBlurBar = new LImageBinderWrapFloat("fillAmout_blurBar", bind);
		m_fillAmoutYellowBar = new LImageBinderWrapFloat("fillAmout_yellowBar", bind);
		m_fillAmoutRedBar = new LImageBinderWrapFloat("fillAmout_redBar", bind);
		m_toggleIsWinBg = new LToggleBinderWrapBool("toggle_isWinBg", bind);
		m_toggleArrow = new LToggleBinderWrapBool("toggle_arrow", bind);
		m_toggleIsRankChange = new LToggleBinderWrapBool("toggle_isRankChange", bind);
		m_imgRankIcon = new LImageBinderWrap<string>("img_rankIcon", bind);
		m_textCurPoints = new LTextMeshProUGUIBinderWrap<string>("text_curPoints", bind);
		m_textChangePoints = new LTextMeshProUGUIBinderWrap<string>("text_changePoints", bind);
		m_textRankPoints = new LTextMeshProUGUIBinderWrap<string>("text_rankPoints", bind);
		m_activeMultiWin = new GameObjectBinderWrapBool("active_multiWin", bind);
		m_textMultiWin = new LTextMeshProUGUIBinderWrap<string>("text_multiWin", bind);
		m_textRankChange = new LTextMeshProUGUIBinderWrap<string>("text_rankChange", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_colorAddScore = new LTextMeshProUGUIBinderWrapColor("color_addScore", bind);
		m_textRank = new LTextMeshProUGUIBinderWrap<string>("text_rank", bind);
		m_colorCurScore = new LTextMeshProUGUIBinderWrapColor("color_curScore", bind);
		m_tipsRankImg = new LImageBinderWrap<string>("tips_rank_img", bind);
		m_textRankDescTips = new LTextMeshProUGUIBinderWrap<string>("text_rank_desc_tips", bind);
		m_activeRankingTips = new GameObjectBinderWrapBool("active_rankingTips", bind);
		m_activeTouchScreen = new GameObjectBinderWrapBool("active_touchScreen", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_ModuleRankShowCur = AddModuleMulti<ModuleRankShow, GameObject>(this, m_moduleRankShow?.gameObject);
		m_ModuleRankShowChangePre = AddModuleMulti<ModuleRankShow, GameObject>(this, m_moduleRankShowChangePre?.gameObject);
		m_ModuleRankShowChangeEnd = AddModuleMulti<ModuleRankShow, GameObject>(this, m_moduleRankShowChangeEnd?.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_btnClose.Add = OnClick_Close;
		m_TimerComponent.AddTimerOnce("enableClickWait", (float t) =>
		{
			m_enableQuit = true;
		}, 2f);
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (m_rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
		}
		RefreshRankChangeView((int)m_rankInfo.total_point, (int)m_rankInfo.pre_point);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RefreshTouchScreenHint();
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		RestoreTouchScreenHint();
		m_progressbarBlue.DOKill();
		m_progressbarYellow.DOKill();
		base.OnClose();
	}

	public void RefreshRankChangeView(int curPoints, int prePoints)
	{
		int num = CalRankByPoints(curPoints);
		int num2 = CalRankByPoints(prePoints);
		TDKiboDuelCompetitionRank confCur = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(num);
		TDKiboDuelCompetitionRank data = TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetData(num2);
		m_textRank.Value = data.name.value;
		m_imgRankIcon.Value = confCur.numIcon[0];
		m_activeRankingTips.Value = false;
		string value = confCur.rankTip.value;
		if (!string.IsNullOrEmpty(value))
		{
			m_activeRankingTips.Value = true;
			m_textRankDescTips.Value = value;
			m_tipsRankImg.Value = confCur.rankTipIcon[0];
		}
		bool flag = num2 != num;
		bool flag2 = curPoints > prePoints;
		int rewardRank = TDKiboDuelCompetitionRankTable.GetRewardRank(num);
		int rewardRank2 = TDKiboDuelCompetitionRankTable.GetRewardRank(num2);
		string prefab = $"Assets/Arts/UI_FX/PetDuel/PVPRank/prefab/fx_ui_petpvp_rankicon_0{rewardRank}.prefab";
		string prefab2 = $"Assets/Arts/UI_FX/PetDuel/PVPRank/prefab/fx_ui_petpvp_rankicon_0{rewardRank2}.prefab";
		flag2 = CheckIsWin() == EKiboArenaResult.Win;
		if (flag)
		{
			m_rankIconCurrent.SetPrefab(prefab2);
			m_rankIconNext.SetPrefab(prefab);
		}
		else
		{
			m_rankIconCurrent.SetPrefab(prefab2);
		}
		if (flag2)
		{
			if (m_rankInfo.streak > 1)
			{
				m_activeMultiWin.Value = true;
				m_textMultiWin.Value = m_rankInfo.streak.ToString();
			}
			else
			{
				m_activeMultiWin.Value = false;
			}
			m_textCurPoints.Value = curPoints.ToString();
			m_textChangePoints.Value = $"(+{curPoints - prePoints})";
			ColorUtility.TryParseHtmlString("#5394e3", out var color);
			m_colorAddScore.Value = color;
			m_colorCurScore.Value = color;
		}
		else
		{
			m_activeMultiWin.Value = false;
			m_textCurPoints.Value = curPoints.ToString();
			m_textChangePoints.Value = $"(-{prePoints - curPoints})";
			ColorUtility.TryParseHtmlString("#a56d6d", out var color2);
			m_colorAddScore.Value = color2;
			m_colorCurScore.Value = color2;
		}
		m_toggleIsWinBg.Value = flag2;
		m_activeArrow.Value = flag;
		m_toggleIsRankChange.Value = !flag;
		if (!flag)
		{
			int rankStartScore = TDKiboDuelCompetitionRankTable.GetRankStartScore(num);
			int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(num);
			int num3 = curPoints - rankStartScore;
			int num4 = prePoints - rankStartScore;
			int num5 = rankEndScore - rankStartScore;
			m_textRankPoints.Value = $"/{rankEndScore}";
			if (flag2)
			{
				float num6;
				float num7;
				if (num5 == 0)
				{
					num6 = 1f;
					num7 = 1f;
				}
				else
				{
					num6 = (float)num4 / (float)num5;
					num7 = (float)num3 / (float)num5;
				}
				m_fillAmoutYellowBar.Value = num6;
				m_fillAmoutRedBar.Value = 0f;
				m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_normal_increase");
				m_TimerComponent.AddTimerOnce("anim_petpvprank_normal_increase", (float t) =>
				{
					m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_upgrade_idle");
				}, 0.533f);
				if (num6 != num7)
				{
					m_moduleProgressBar.SetBool("exp_increase", value: true);
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_24_RankPoints_Increased");
					float duration = (num7 - num6) * 5f;
					RunTweenAnim(m_progressbarBlue, num6, num7, duration, () =>
					{
						GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_24_RankPoints_Increased_Stop");
						m_moduleProgressBar.SetBool("exp_increase", value: false);
					});
				}
				return;
			}
			float num8;
			float num9;
			if (num5 == 0)
			{
				num8 = 1f;
				num9 = 1f;
			}
			else
			{
				num8 = (float)num4 / (float)num5;
				num9 = (float)num3 / (float)num5;
			}
			m_fillAmoutBlurBar.Value = 0f;
			m_fillAmoutYellowBar.Value = num8;
			m_fillAmoutRedBar.Value = num8;
			m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_normal_decrease");
			m_TimerComponent.AddTimerOnce("anim_petpvprank_normal_decrease", (float t) =>
			{
				m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_downgrade_idle");
			}, 0.533f);
			if (num8 != num9)
			{
				m_moduleProgressBar.SetBool("exp_decrease", value: true);
				GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_26_RankPoints_Decreased");
				float duration2 = (num8 - num9) * 5f;
				RunTweenAnim(m_progressbarYellow, num8, num9, duration2, () =>
				{
					GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_26_RankPoints_Decreased_Stop");
					m_moduleProgressBar.SetBool("exp_decrease", value: false);
				});
			}
			return;
		}
		bool flag3 = num > num2;
		m_textRankChange.Value = (flag3 ? TDWordsTable.Get("ui_kiboDuel_68") : TDWordsTable.Get("ui_kiboDuel_69"));
		m_toggleArrow.Value = flag3;
		int rankStartScore2 = TDKiboDuelCompetitionRankTable.GetRankStartScore(num2);
		int rankEndScore2 = TDKiboDuelCompetitionRankTable.GetRankEndScore(num2);
		int rankStartScore3 = TDKiboDuelCompetitionRankTable.GetRankStartScore(num);
		int rankEndScore3 = TDKiboDuelCompetitionRankTable.GetRankEndScore(num);
		int num10 = curPoints - rankStartScore3;
		int num11 = prePoints - rankStartScore2;
		int num12 = rankEndScore2 - rankStartScore2;
		int totalCurRankPoints = rankEndScore3 - rankStartScore3;
		m_textRankPoints.Value = $"/{rankEndScore3}";
		if (flag2)
		{
			float num13 = (float)num11 / (float)num12;
			float endValue;
			if (totalCurRankPoints == 0)
			{
				endValue = 1f;
			}
			else
			{
				endValue = (float)num10 / (float)totalCurRankPoints;
			}
			m_fillAmoutYellowBar.Value = num13;
			m_fillAmoutRedBar.Value = 0f;
			m_moduleProgressBar.SetBool("exp_increase", value: true);
			m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_normal_increase");
			float duration3 = (1f - num13) * 5f;
			RunTweenAnim(m_progressbarBlue, num13, 1f, duration3, () =>
			{
				m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_change_upgrade");
				GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_25_Rank_Up");
				m_rankIconCurrent.transform.GetChild(0).GetComponent<Animator>().SetBool("upgrade", value: true);
				m_TimerComponent.AddTimerOnce("anim_petpvprank_change_upgrade", (float t) =>
				{
					m_textRank.Value = confCur.name.value;
					m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_upgrade_idle");
					if (totalCurRankPoints == 0)
					{
						m_fillAmoutYellowBar.Value = 1f;
					}
					else
					{
						m_fillAmoutYellowBar.Value = 0f;
						float duration5 = endValue * 5f;
						RunTweenAnim(m_progressbarBlue, 0f, endValue, duration5, () =>
						{
							m_moduleProgressBar.SetBool("exp_increase", value: false);
						});
					}
				}, 1.5f);
			});
			return;
		}
		float num14 = (float)num11 / (float)num12;
		float endValue2 = (float)num10 / (float)totalCurRankPoints;
		m_fillAmoutRedBar.Value = num14;
		m_fillAmoutBlurBar.Value = 0f;
		m_moduleProgressBar.SetBool("exp_decrease", value: true);
		m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_normal_decrease");
		float duration4 = num14 * 5f;
		RunTweenAnim(m_progressbarYellow, num14, 0f, duration4, () =>
		{
			m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_change_downgrade");
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_27_Rank_Down");
			m_rankIconCurrent.transform.GetChild(0).GetComponent<Animator>().SetBool("downgrade", value: true);
			m_TimerComponent.AddTimerOnce("anim_petpvprank_change_downgrade", (float t) =>
			{
				m_textRank.Value = confCur.name.value;
				m_pageKiboDuelPvprankChangeNew.Play("anim_petpvprank_downgrade_idle");
				m_fillAmoutRedBar.Value = 1f;
				float duration5 = (1f - endValue2) * 5f;
				RunTweenAnim(m_progressbarYellow, 1f, endValue2, duration5, () =>
				{
					m_moduleProgressBar.SetBool("exp_decrease", value: false);
				});
			}, 1f);
		});
	}

	public void RefreshRankResetView(int curPoints)
	{
		m_ModuleRankShowCur.RefreshView(EKiboArenaRankShowType.RankReset, curPoints);
	}

	public void OnEsc()
	{
		if (m_enableQuit)
		{
			UIManager.Close(name);
		}
	}

	private void RefreshTouchScreenHint()
	{
		m_activeTouchScreen.Value = !InputManager.IsEnableGamePad;
		if (InputManager.IsEnableGamePad)
		{
			m_textTouchScreen.enabled = false;
			m_isTouchScreenHintHiddenForGamepad = true;
		}
		else
		{
			RestoreTouchScreenHint();
		}
	}

	private void RestoreTouchScreenHint()
	{
		if (m_isTouchScreenHintHiddenForGamepad)
		{
			m_textTouchScreen.enabled = true;
			m_isTouchScreenHintHiddenForGamepad = false;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshTouchScreenHint();
	}

	private void OnClick_Close()
	{
		if (m_enableQuit)
		{
			UIManager.Close(name);
		}
	}

	private void RunTweenAnim(LImage iamgeBar, float startValue, float endValue, float duration, Action onComplete = null)
	{
		iamgeBar.fillAmount = startValue;
		iamgeBar.DOFillAmount(endValue, duration).SetEase(Ease.InOutCubic).OnComplete(() =>
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	private int CalRankByPoints(int points)
	{
		int count = TDKiboDuelCompetitionRankTable.GetCount();
		for (int i = 0; i < count; i++)
		{
			int id = TDKiboDuelCompetitionRankTable.GetId(i);
			int rankEndScore = TDKiboDuelCompetitionRankTable.GetRankEndScore(id);
			if (points <= rankEndScore)
			{
				return id;
			}
		}
		return TDKiboDuelCompetitionRankTable.GetId(count - 1);
	}

	private EKiboArenaResult CheckIsWin()
	{
		EKiboArenaResult result = EKiboArenaResult.Win;
		switch (AzurWorld.KiboDuelArenaMgr.KiboDuelArenaResultInfo.result)
		{
		case KiboDuelFinType.KiboDuelFinDraw:
			result = EKiboArenaResult.Draw;
			break;
		case KiboDuelFinType.KiboDuelFinCamp1Win:
			result = ((AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Blue) ? EKiboArenaResult.Win : EKiboArenaResult.Lose);
			break;
		case KiboDuelFinType.KiboDuelFinCamp2Win:
			result = ((AzurWorld.KiboDuelSystemMgr.playerCampType == ECampType.Red) ? EKiboArenaResult.Win : EKiboArenaResult.Lose);
			break;
		}
		return result;
	}
}
