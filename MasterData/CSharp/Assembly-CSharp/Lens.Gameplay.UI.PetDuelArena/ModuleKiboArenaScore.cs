using Azur.Gameplay.Core;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.PausableClock;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboArenaScore : UIModule, IUpdateSystem
{
	protected const string TXT_PLAYER = "txt_player";

	protected const string TXT_ENEMY = "txt_enemy";

	protected const string TXT_TIME = "txt_time";

	protected const string PLAYER_SLIDER = "playerSlider";

	protected const string ENEMY_SLIDER = "enemySlider";

	protected LTextMeshProUGUIBinderWrap<string> m_txtPlayer;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnemy;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LSliderBinderWrapFloat m_playerSlider;

	protected LSliderBinderWrapFloat m_enemySlider;

	protected const string GO_TIMER = "goTimer";

	protected const string ENEMY_RANGE = "EnemyRange";

	protected const string PLAYER_RANGE = "PlayerRange";

	protected const string PLAYER_ROOT = "PlayerRoot";

	protected const string ENEMY_ROOT = "EnemyRoot";

	protected const string PLAYER_LINE_ROOT = "PlayerLineRoot";

	protected const string ENEMY_LINE_ROOT = "EnemyLineRoot";

	protected const string PLAYER_FILL = "PlayerFill";

	protected const string ENEMY_FILL = "EnemyFill";

	protected Animator m_goTimer;

	protected RectTransform m_enemyRange;

	protected RectTransform m_playerRange;

	protected RectTransform m_playerRoot;

	protected RectTransform m_enemyRoot;

	protected RectTransform m_playerLineRoot;

	protected RectTransform m_enemyLineRoot;

	protected RectTransform m_playerFill;

	protected RectTransform m_enemyFill;

	private Animator _animator;

	private Animator _animator_player;

	private Animator _animator_enemy;

	private ulong endTime;

	private bool isPaused;

	private int maxScore;

	private Vector2 ScoreSize;

	private bool isServerPaused;

	private int lastSelfScore = -1;

	private int lastEnemyScore = -1;

	private float _playerHurtCooldown;

	private float _enemyHurtCooldown;

	private const float MinAnimInterval = 0.166f;

	private const float minHp = 0.01f;

	private int LimitTime;

	private TimerComponent m_timer;

	private bool m_mainUIShowPlayed;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goTimer = bind.GetComponent<Animator>("goTimer");
		m_enemyRange = bind.GetComponent<RectTransform>("EnemyRange");
		m_playerRange = bind.GetComponent<RectTransform>("PlayerRange");
		m_playerRoot = bind.GetComponent<RectTransform>("PlayerRoot");
		m_enemyRoot = bind.GetComponent<RectTransform>("EnemyRoot");
		m_playerLineRoot = bind.GetComponent<RectTransform>("PlayerLineRoot");
		m_enemyLineRoot = bind.GetComponent<RectTransform>("EnemyLineRoot");
		m_playerFill = bind.GetComponent<RectTransform>("PlayerFill");
		m_enemyFill = bind.GetComponent<RectTransform>("EnemyFill");
		m_txtPlayer = new LTextMeshProUGUIBinderWrap<string>("txt_player", bind);
		m_txtEnemy = new LTextMeshProUGUIBinderWrap<string>("txt_enemy", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_playerSlider = new LSliderBinderWrapFloat("playerSlider", bind);
		m_enemySlider = new LSliderBinderWrapFloat("enemySlider", bind);
	}

	public override void Created()
	{
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusEndTimeChanged, OnServerEndTimeChanged);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshScore, OnRefreshScore);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.OnPause, OnPause);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.OnResume, OnResume);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		AzurWorld.WorldElapseMgr.RegisterEvent(WorldElapseEvent.ServerPause, OnServerPause);
		InitTime();
		maxScore = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_TARGET_SCORE").intVal;
		LimitTime = TDGameTable.GetData("KIBO_DUEL_COUNTDOWN_TIME").intVal;
		m_timer = AddComponent<TimerComponent>();
		SetLineCount();
		OnRefreshScore(EKiboArenaSystemEvent.RefreshScore, null);
		_animator = gameObject.GetComponent<Animator>();
		_animator_player = m_playerRoot.GetComponent<Animator>();
		_animator_enemy = m_enemyRoot.GetComponent<Animator>();
		_animator?.SetBool("Show", value: false);
		_animator_player?.SetBool("Show", value: false);
		_animator_enemy?.SetBool("Show", value: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AzurWorld.KiboArenaSystemMgr.mainUIShowDispatched)
		{
			OnMainUIShow(EKiboArenaSystemEvent.MainUIShow, null);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_mainUIShowPlayed = false;
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusEndTimeChanged, OnServerEndTimeChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshScore, OnRefreshScore);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.OnPause, OnPause);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.OnResume, OnResume);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		AzurWorld.WorldElapseMgr.UnregisterEvent(WorldElapseEvent.ServerPause, OnServerPause);
		m_timer.ClearTimer();
	}

	private void SetLineCount()
	{
		int kiboEntityCount = AzurWorld.KiboDuelArenaMgr.GetKiboEntityCount();
		for (int i = 0; i < m_playerLineRoot.childCount; i++)
		{
			m_playerLineRoot.GetChild(i).gameObject.SetActive(i < kiboEntityCount);
		}
		int kiboEntityCount2 = AzurWorld.KiboDuelArenaMgr.GetKiboEntityCount(isSelf: false);
		for (int j = 0; j < m_enemyLineRoot.childCount; j++)
		{
			m_enemyLineRoot.GetChild(j).gameObject.SetActive(j < kiboEntityCount2);
		}
	}

	private void OnRefreshScore(EKiboArenaSystemEvent e, VarList v)
	{
		int score = StoreManager.GetStore<KiboArenaStore>().GetScore(isSelf: true);
		int score2 = StoreManager.GetStore<KiboArenaStore>().GetScore(isSelf: false);
		m_txtPlayer.Value = score.ToString();
		m_txtEnemy.Value = score2.ToString();
		m_playerSlider.Value = (float)score * 1f / (float)maxScore;
		m_enemySlider.Value = (float)score2 * 1f / (float)maxScore;
		if (lastSelfScore >= 0 && score < lastSelfScore)
		{
			float a = (float)lastSelfScore * 1f / (float)maxScore;
			float a2 = (float)score * 1f / (float)maxScore;
			Vector2 anchorMin = m_playerRange.anchorMin;
			Vector2 anchorMax = m_playerRange.anchorMax;
			anchorMin.x = 1f - Mathf.Max(a, 0.01f);
			anchorMax.x = 1f - Mathf.Max(a2, 0.01f);
			m_playerRange.anchorMin = anchorMin;
			m_playerRange.anchorMax = anchorMax;
			if (_playerHurtCooldown <= 0f)
			{
				_animator_player?.SetTrigger("Hurt");
				_playerHurtCooldown = 0.166f;
			}
		}
		if (lastEnemyScore >= 0 && score2 < lastEnemyScore)
		{
			float a3 = (float)lastEnemyScore * 1f / (float)maxScore;
			float a4 = (float)score2 * 1f / (float)maxScore;
			Vector2 anchorMin2 = m_enemyRange.anchorMin;
			Vector2 anchorMax2 = m_enemyRange.anchorMax;
			anchorMin2.x = 1f - Mathf.Max(a3, 0.01f);
			anchorMax2.x = 1f - Mathf.Max(a4, 0.01f);
			m_enemyRange.anchorMin = anchorMin2;
			m_enemyRange.anchorMax = anchorMax2;
			if (_enemyHurtCooldown <= 0f)
			{
				_animator_enemy?.SetTrigger("Hurt");
				_enemyHurtCooldown = 0.166f;
			}
		}
		lastSelfScore = score;
		lastEnemyScore = score2;
	}

	private void OnServerStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		InitTime();
	}

	private void OnServerEndTimeChanged(EKiboDuelArenaEvent e, VarList v)
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
		{
			endTime = v.GetUlong(0);
		}
	}

	private void InitTime()
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
		{
			endTime = AzurWorld.KiboDuelArenaMgr.statusEndtime;
		}
	}

	private void OnPause(EKiboArenaSystemEvent e, VarList v)
	{
		isPaused = true;
	}

	private void OnResume(EKiboArenaSystemEvent e, VarList v)
	{
		isPaused = false;
	}

	public void OnServerPause(WorldElapseEvent e, VarList v)
	{
		bool flag = v.GetBool(0);
		isServerPaused = flag;
	}

	private void OnMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		if (!m_mainUIShowPlayed)
		{
			m_mainUIShowPlayed = true;
			_animator?.SetBool("Show", value: false);
			_animator_player?.SetBool("Show", value: false);
			_animator_enemy?.SetBool("Show", value: false);
			m_timer.AddTimerOnce("MainUIShow1", (float f) =>
			{
				_animator?.SetBool("Show", value: true);
			}, 0.916f);
			m_timer.AddTimerOnce("MainUIShow2", (float f) =>
			{
				_animator_player?.SetBool("Show", value: true);
				_animator_enemy?.SetBool("Show", value: true);
			}, 1.216f);
		}
	}

	public void OnUpdate(float time)
	{
		if (isPaused || isServerPaused)
		{
			return;
		}
		if (_playerHurtCooldown > 0f)
		{
			_playerHurtCooldown -= time;
		}
		if (_enemyHurtCooldown > 0f)
		{
			_enemyHurtCooldown -= time;
		}
		if (endTime == 0L)
		{
			return;
		}
		PausableClockManager pausableClockMgr = AzurWorld.PausableClockMgr;
		if (pausableClockMgr == null)
		{
			return;
		}
		ulong num = (ulong)(pausableClockMgr.dungeonNowMS / 1000);
		if (num >= endTime)
		{
			m_txtTime.Value = "0";
			return;
		}
		ulong num2 = endTime - num;
		num2 = ((num2 != 0) ? num2 : 0);
		m_txtTime.Value = $"{num2}";
		if (num2 <= (ulong)LimitTime)
		{
			m_goTimer?.SetTrigger("Warning");
		}
	}
}
