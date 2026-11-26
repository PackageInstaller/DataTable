using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysDungeonSettlement")]
public class pageAbbysDungeonSettlement : Page, IEscSystem, IUISystem
{
	public enum StarLevel
	{
		StarB = 1,
		StarA,
		StarS
	}

	private const string TXT_TIMER = "txt_timer";

	private const string BTN_QUIT = "btn_quit";

	private const string LLIST_CONDITION = "llist_condition";

	private const string GO_NEXTBTN = "go_nextbtn";

	private const string BTN_NEXT = "btn_next";

	private const string GO_STAR_S = "go_starS";

	private const string GO_STAR_A = "go_starA";

	private const string GO_STAR_B = "go_starB";

	private const string GO_BOARD = "go_board";

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private LButtonBinderWrap<UnityAction> m_btnQuit;

	private LButtonBinderWrap<UnityAction> m_btnNext;

	private GameObjectBinderWrapBool m_goNextBtn;

	private LListBinderModuleWrap<cellAbbysLevelConditionItem> m_llistCondition;

	private GameObjectBinderWrapBool m_goStarS;

	private GameObjectBinderWrapBool m_goStarA;

	private GameObjectBinderWrapBool m_goStarB;

	private GameObjectBinderWrapBool m_goBoard;

	private const string ANIM = "anim";

	private Animation animation;

	private AbbysInsideSingleSettleOption m_abbysOption;

	private AbbysStore m_abbysStore;

	private ModuleHeroShow m_HeroShow;

	private TDAbbysLevel m_abbysLevelConfig;

	private TimerComponent m_timer;

	private Tween m_timerTween;

	public override void BindComponent()
	{
		base.BindComponent();
		animation = bind.GetComponent<Animation>("anim");
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_timer", bind);
		m_btnQuit = new LButtonBinderWrap<UnityAction>("btn_quit", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_goNextBtn = new GameObjectBinderWrapBool("go_nextbtn", bind);
		m_llistCondition = new LListBinderModuleWrap<cellAbbysLevelConditionItem>("llist_condition", bind, this);
		m_goStarS = new GameObjectBinderWrapBool("go_starS", bind);
		m_goStarA = new GameObjectBinderWrapBool("go_starA", bind);
		m_goStarB = new GameObjectBinderWrapBool("go_starB", bind);
		m_goBoard = new GameObjectBinderWrapBool("go_board", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistCondition.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_abbysOption = options as AbbysInsideSingleSettleOption;
		m_btnQuit.Add = OnExitClick;
		m_btnNext.Add = OnNextClick;
		m_HeroShow = AddModule<ModuleHeroShow, GameObject>(this, bind.GetComponent<RectTransform>("moduleHeroShow")?.gameObject);
		if (m_HeroShow == null)
		{
			MJLog.LogError("战斗结算UI， 未找到HeroShow模块");
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		HeroEntity entity = controllingHeroEntity.GetEntity<HeroEntity>();
		HeroShowData data = new HeroShowData
		{
			Id = entity.data.heroConfig.id,
			ClothingId = AzurWorld.heroMgr.GetUsingClothingId(entity.data.UUID, entity.data.heroConfig.id),
			FinishCallback = DaleyInitPage
		};
		m_llistCondition.SetOnAddAction(OnRefreshConditionUI);
		int num = 0;
		for (int i = 0; i < m_abbysStore.curFightLevelCfg.challengeDes.Count; i++)
		{
			if (IsStarCompleted(m_abbysOption.m_starNum, i))
			{
				num++;
			}
		}
		m_goStarS.Value = num == 3;
		m_goStarA.Value = num == 2;
		m_goStarB.Value = num == 1;
		m_goBoard.Value = false;
		UIManager.OpenCutin(1);
		m_HeroShow.InitData(data);
	}

	public override void OnClose()
	{
		m_timer.ClearTimer();
		m_timerTween?.Kill();
		m_timerTween = null;
		base.OnClose();
	}

	private void OnRefreshConditionUI(GameObject obj, int index, bool flag, cellAbbysLevelConditionItem cell)
	{
		cell.OnRefreshUI(m_abbysOption != null && IsStarCompleted(m_abbysOption.m_starNum, index), m_abbysStore.curFightLevelCfg.challengeDes.get_Item(index).value);
	}

	private bool IsStarCompleted(int starNum, int index)
	{
		return (starNum & (1 << index)) != 0;
	}

	private void DaleyInitPage()
	{
		UIManager.CloseCutin();
		m_timer.AddTimerOnce("DaleyInit_Page", (float _) =>
		{
			OnInitPage();
		}, 0.16f);
	}

	private void OnInitPage()
	{
		animation.Play("anim_abbys_settle_dungeon_in");
		m_goBoard.Value = true;
		AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement");
		m_txtTime.Value = m_abbysStore.SecondsToMinuteSecondString(-1.0).ToString();
		int _currentNum = 0;
		m_timer.AddTimerOnce("playAnim_in", (float _) =>
		{
			m_timerTween = DOTween.To(() => _currentNum, (int x) =>
			{
				m_txtTime.Value = m_abbysStore.SecondsToMinuteSecondString(x).ToString();
			}, m_abbysOption.m_Dungeon_AllLevelTime, 0.825f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Time");
			});
		}, 0.566f);
		m_abbysLevelConfig = m_abbysStore.OnGetNextLevel(m_abbysStore.curFightLevelCfg);
		m_goNextBtn.Value = m_abbysLevelConfig != default(TDAbbysLevel);
		m_llistCondition.Count = m_abbysStore.curFightLevelCfg.challengeDes.Count;
		for (int num = 0; num < m_abbysStore.curFightLevelCfg.challengeDes.Count; num++)
		{
			if (IsStarCompleted(m_abbysOption.m_starNum, num))
			{
				m_timer.AddTimerOnce($"conditionAudio{num}", (float _) =>
				{
					AudioManager.Play("Play_SFX_System_UI_EnTrust_Settlement_Achievement");
				}, (15f + 2f * (float)num) / 30f);
			}
		}
	}

	private void OnNextClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		UIManager.Open("pageAbbysLevelPreparation", new ArgsCellAbbysLevelOptions
		{
			levelCfg = m_abbysLevelConfig,
			level = m_abbysStore.OnGetCurLevelIndex(m_abbysLevelConfig) + 1
		});
	}

	private void OnExitClick()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		UIManager.Close(name);
		StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeQuit();
	}

	private void QuitAbyssChallengeForRotationUpdate()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData(forceMain: true, showRotationResetNotice: true);
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			if (errorCode <= 0)
			{
				UIManager.Close(name);
			}
		});
	}

	public void OnEsc()
	{
		OnExitClick();
	}
}
