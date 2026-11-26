using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.TeamMatch.Material;
using UnityEngine;

namespace Lens.Gameplay.UI;

public abstract class ModuleBattleChainHudBase : UIModule
{
	protected const string TXT_COUNTDOWN = "txt_countdown";

	protected const string FILL_PROGRESS_L = "fill_progress";

	protected const string FILL_PROGRESS_R = "fill_progress_r";

	protected const string GO_ROOT = "go_root";

	protected const string ANIM_IN = "anim_battle_chainhud_in";

	protected const string ANIM_OUT = "anim_battle_chainhud_out";

	protected const float HIDE_ANIM_DURATION = 0.265f;

	private const float FILL_MIN_L = 0.068f;

	private const float FILL_MIN_R = 0.12f;

	protected TimerComponent _timer;

	protected LImageCacheComponent _imgCache;

	protected ulong _breakCombineEndTime;

	protected float _totalDurationSec;

	protected int _playerNum;

	protected bool _isHiding;

	protected const string HEARHEAD_IMG = "head1";

	private static readonly string[,] HERO_BADGE_KEYS = new string[3, 3]
	{
		{ "go_heroIcon1_p1", "go_heroIcon1_p2", "go_heroIcon1_p3" },
		{ "go_heroIcon2_p1", "go_heroIcon2_p2", "go_heroIcon2_p3" },
		{ "go_heroIcon3_p1", "go_heroIcon3_p2", "go_heroIcon3_p3" }
	};

	private static readonly string[] HERO_BADGE_IMG_KEYS = new string[3] { "img_heroIcon1_badge", "img_heroIcon2_badge", "img_heroIcon3_badge" };

	protected static readonly string[] HERO_BADGE_BG_PATHS = new string[3] { "UI/Atlas/BattleChain_Page/tex_battle_chain_hero_bg1p.png", "UI/Atlas/BattleChain_Page/tex_battle_chain_hero_bg3p.png", "UI/Atlas/BattleChain_Page/tex_battle_chain_hero_bg2p.png" };

	protected MonsterData _curMonsterData;

	protected bool m_isDestroy;

	protected bool m_isShow;

	private readonly Dictionary<ulong, Texture2D> _preloadHeadTextures = new Dictionary<ulong, Texture2D>();

	private readonly HashSet<ulong> _preloadRequested = new HashSet<ulong>();

	private GameObject[,] _heroBadgeGos;

	private LImage[] _heroBadgeImgs;

	private int[] _heroBadgeLoadedPos;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_imgCache = new LImageCacheComponent(GetImageCacheCount(), OnImageCacheCollect);
		_totalDurationSec = (float)TDGameTable.GetData("LINK_WINDOW_DURATION_TIME").intVal / 1000f;
		bind.SetBool("go_root", val: false);
		m_isDestroy = false;
		PreloadHeroIcons();
		InitHeroBadgeCache();
	}

	public override void OnOpen()
	{
		ExternalManager.AddEvent(EExternalEventType.BreakCombineStateChange, OnBreakCombineStateChange);
		ExternalManager.AddEvent(EExternalEventType.BreakCombinePlayerJoin, OnBreakCombinePlayerJoin);
		PreloadHeroIcons();
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.BreakCombineStateChange, OnBreakCombineStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.BreakCombinePlayerJoin, OnBreakCombinePlayerJoin);
		_timer.RemoveTimer(GetTimerKey());
		_timer.RemoveTimer(GetHideDelayTimerKey());
		_isHiding = false;
	}

	public override void Destroy()
	{
		_imgCache?.Destroy();
		_imgCache = null;
		ReleasePreloadHeroIcons();
		base.Destroy();
		m_isDestroy = true;
	}

	protected void PreloadHeroIcons()
	{
		ITeamMatchBattleAdapter teamMatchBattleAdapter = AzurWorld.MultipleDungeonMgr?.CurBattleAdapter;
		if (teamMatchBattleAdapter == null)
		{
			return;
		}
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			teamMatchBattleAdapter.GetDataList(value);
			foreach (MultTeamNumData item in value)
			{
				if (item == null)
				{
					continue;
				}
				ulong playerId = (ulong)item.PlayerId;
				if (playerId == 0L || !_preloadRequested.Add(playerId) || !item.TryGetHeroById(item.MainHeroPos, out var data))
				{
					continue;
				}
				int heroId = data.HeroId;
				if (heroId != num && heroId != num2)
				{
					continue;
				}
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 4, (Texture2D texture) =>
				{
					if (!(texture == null))
					{
						if (m_isDestroy)
						{
							PhotoManager.ReleaseTexture(texture);
						}
						else
						{
							if (_preloadHeadTextures.TryGetValue(playerId, out var value2) && value2 != texture)
							{
								PhotoManager.ReleaseTexture(value2);
							}
							_preloadHeadTextures.set_Item(playerId, texture);
						}
					}
				}, heroId);
			}
		}
	}

	private void ReleasePreloadHeroIcons()
	{
		foreach (KeyValuePair<ulong, Texture2D> preloadHeadTexture in _preloadHeadTextures)
		{
			if (preloadHeadTexture.Value != null)
			{
				PhotoManager.ReleaseTexture(preloadHeadTexture.Value);
			}
		}
		_preloadHeadTextures.Clear();
		_preloadRequested.Clear();
	}

	private void OnBreakCombineStateChange(BaseEventArgs args)
	{
		if (ServiceProxy.Instance.Get<SkillService>().IsCombineHud())
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	private void OnBreakCombinePlayerJoin(BaseEventArgs args)
	{
		if (!m_isShow || _curMonsterData == null || !(args is CommonIntEventArgs { intArg: >0 } e))
		{
			return;
		}
		ulong num = (ulong)e.intArg;
		List<MonsterData.BreakCombinePlayerInfo> breakCombineTriggeredPlayers = _curMonsterData.GetBreakCombineTriggeredPlayers();
		for (int i = 0; i < breakCombineTriggeredPlayers.Count; i++)
		{
			if (breakCombineTriggeredPlayers.get_Item(i).playerUuid == num)
			{
				RefreshHeroIconAt(i, breakCombineTriggeredPlayers);
				break;
			}
		}
	}

	protected virtual void Show()
	{
		SkillService skillService = ServiceProxy.Instance.Get<SkillService>();
		if (!skillService.IsCombineHud())
		{
			Hide();
		}
		else
		{
			if (!skillService.IsAnyMonsterInBreakCombineState(out var monsterData))
			{
				return;
			}
			_playerNum = monsterData.BreakCombinePlayerNum;
			if (!ShouldHandlePlayerNum(_playerNum))
			{
				Hide();
				return;
			}
			if (_isHiding)
			{
				_isHiding = false;
				_timer.RemoveTimer(GetHideDelayTimerKey());
			}
			bool num = !m_isShow || _curMonsterData != monsterData;
			if (!m_isShow)
			{
				bind.SetBool("go_root", val: true);
				StopAnimation("anim_battle_chainhud_in");
				PlayAnimation("anim_battle_chainhud_in");
			}
			m_isShow = true;
			_breakCombineEndTime = monsterData.BreakCombineCoolDownEndTime;
			_curMonsterData = monsterData;
			if (num)
			{
				ResetHeroIcons();
				RefreshHeroIcons(monsterData);
			}
			_timer.RemoveTimer(GetTimerKey());
			_timer.AddTimer(GetTimerKey(), UpdateCountdown);
		}
	}

	protected virtual void Hide()
	{
		m_isShow = false;
		if (!_isHiding)
		{
			_timer.RemoveTimer(GetTimerKey());
			_curMonsterData = null;
			_isHiding = true;
			PlayAnimation("anim_battle_chainhud_out");
			_timer.AddTimerOnce(GetHideDelayTimerKey(), OnHideAnimFinished, 0.265f);
		}
	}

	private void OnHideAnimFinished(float deltaTime)
	{
		_isHiding = false;
		bind.SetBool("go_root", val: false);
	}

	private string GetHideDelayTimerKey()
	{
		return GetTimerKey() + "_HideAnim";
	}

	protected abstract bool ShouldHandlePlayerNum(int playerNum);

	protected abstract int GetImageCacheCount();

	protected abstract string GetTimerKey();

	protected abstract void ResetHeroIcons();

	protected abstract void RefreshHeroIcons(MonsterData monsterData);

	protected abstract void RefreshHeroIconAt(int index, List<MonsterData.BreakCombinePlayerInfo> players);

	protected void SetHeroIcon(int index, List<MonsterData.BreakCombinePlayerInfo> players, string goKey, string imgKey, string imgMainKey)
	{
		if (index < players.Count && players.get_Item(index).heroId != 0)
		{
			SetHeroBadge(index, GetPlayerTeamPos(players.get_Item(index).playerUuid));
			int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
			int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
			int num3 = (int)players.get_Item(index).playerUuid;
			uint heroId = players.get_Item(index).heroId;
			if (heroId == num || heroId == num2)
			{
				ShowHeroIconGo(goKey);
				bind.Get<LImage>(imgKey).enabled = false;
				if (AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(num3) == null)
				{
					return;
				}
				bind.Get<LImage>(imgMainKey).enabled = false;
				if (_preloadHeadTextures.TryGetValue((ulong)num3, out var value) && value != null)
				{
					bind.Get<LImage>(imgMainKey).enabled = true;
					Rect rect = new Rect(0f, 0f, value.width, value.height);
					Vector2 pivot = Vector2.one * 0.5f;
					bind.SetSprite(imgMainKey, Sprite.Create(value, rect, pivot));
					return;
				}
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((ulong)num3, 4, (Texture2D texture) =>
				{
					if (texture != null)
					{
						bind.Get<LImage>(imgMainKey).enabled = true;
						if (m_isDestroy)
						{
							PhotoManager.ReleaseTexture(texture);
						}
						else
						{
							Rect rect2 = new Rect(0f, 0f, texture.width, texture.height);
							Vector2 pivot2 = Vector2.one * 0.5f;
							Sprite val = Sprite.Create(texture, rect2, pivot2);
							bind.SetSprite(imgMainKey, val);
						}
					}
				}, (int)heroId);
				return;
			}
			ShowHeroIconGo(goKey);
			bind.Get<LImage>(imgMainKey).enabled = false;
			bind.Get<LImage>(imgKey).enabled = true;
			MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(num3);
			if (teamDataInPlayerId != null)
			{
				if (!teamDataInPlayerId.TryGetHeroById((int)heroId, out var data))
				{
					return;
				}
				if (data.ClothingId > 0)
				{
					TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.ClothingId);
					if (data2 != null && data2.avatarTexture.Length > 1)
					{
						bind.Get<LImage>(imgKey).LoadSprite(data2.avatarTexture[1], isAtlas: true, ELImageLoadType.ForceSync);
					}
				}
				else
				{
					TDHeroClothing data3 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((int)heroId);
					if (data3 != null && data3.avatarTexture.Length > 1)
					{
						bind.Get<LImage>(imgKey).LoadSprite(data3.avatarTexture[1], isAtlas: true, ELImageLoadType.ForceSync);
					}
				}
			}
			else
			{
				TDHeroClothing data4 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((int)heroId);
				if (data4 != null && data4.avatarTexture.Length > 1)
				{
					bind.Get<LImage>(imgKey).LoadSprite(data4.avatarTexture[1], isAtlas: true, ELImageLoadType.ForceSync);
				}
			}
		}
		else
		{
			bind.SetBool(goKey, val: false);
			SetHeroBadge(index, -1);
		}
	}

	private int GetPlayerTeamPos(ulong playerUuid)
	{
		return (AzurWorld.MultipleDungeonMgr?.CurBattleAdapter?.GetTeamDataInPlayerId((long)playerUuid))?.TeamPos ?? (-1);
	}

	private void InitHeroBadgeCache()
	{
		int num = Math.Min(Math.Min(GetImageCacheCount(), HERO_BADGE_KEYS.GetLength(0)), HERO_BADGE_IMG_KEYS.Length);
		int length = HERO_BADGE_KEYS.GetLength(1);
		_heroBadgeGos = new GameObject[num, length];
		_heroBadgeImgs = new LImage[num];
		_heroBadgeLoadedPos = new int[num];
		for (int i = 0; i < num; i++)
		{
			_heroBadgeLoadedPos[i] = -1;
			_heroBadgeImgs[i] = bind.Get<LImage>(HERO_BADGE_IMG_KEYS[i]);
			for (int j = 0; j < length; j++)
			{
				_heroBadgeGos[i, j] = bind.Get<GameObject>(HERO_BADGE_KEYS[i, j]);
			}
		}
	}

	private void SetHeroBadge(int slotIndex, int teamPos)
	{
		if (_heroBadgeGos == null || slotIndex < 0 || slotIndex >= _heroBadgeGos.GetLength(0))
		{
			return;
		}
		if (_heroBadgeImgs != null && slotIndex < _heroBadgeImgs.Length)
		{
			LImage lImage = _heroBadgeImgs[slotIndex];
			if (lImage != null && teamPos >= 0 && teamPos < HERO_BADGE_BG_PATHS.Length && _heroBadgeLoadedPos[slotIndex] != teamPos)
			{
				string text = HERO_BADGE_BG_PATHS[teamPos];
				if (!string.IsNullOrEmpty(text))
				{
					lImage.LoadSprite(text, isAtlas: true, ELImageLoadType.ForceSync);
					_heroBadgeLoadedPos[slotIndex] = teamPos;
				}
			}
		}
		int length = _heroBadgeGos.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			GameObject gameObject = _heroBadgeGos[slotIndex, i];
			if (gameObject != null)
			{
				gameObject.SetActive(i == teamPos);
			}
		}
	}

	private void ShowHeroIconGo(string goKey)
	{
		bind.SetBool(goKey, val: true);
		GameObject gameObject = bind.Get<GameObject>(goKey);
		Animation animation = ((gameObject != null) ? gameObject.GetComponent<Animation>() : null);
		if (animation == null)
		{
			return;
		}
		AnimationState animationState = null;
		IEnumerator enumerator = animation.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				animationState = (AnimationState)enumerator.Current;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (!(animationState == null))
		{
			animation.Stop();
			animation.Play(animationState.name);
		}
	}

	private void OnImageCacheCollect()
	{
		if (_curMonsterData != null)
		{
			RefreshHeroIcons(_curMonsterData);
		}
	}

	private void UpdateCountdown(float deltaTime)
	{
		if (_breakCombineEndTime == 0L)
		{
			return;
		}
		ulong num = (ulong)TimeUtility.NowMillisecond;
		if (num >= _breakCombineEndTime)
		{
			bind.SetString("txt_countdown", "0");
			bind.SetFloat("fill_progress", 0.068f);
			bind.SetFloat("fill_progress_r", 0.12f);
			return;
		}
		float num2 = (float)(_breakCombineEndTime - num) / 1000f;
		bind.SetString("txt_countdown", Mathf.CeilToInt(num2).ToString());
		if (_totalDurationSec > 0f)
		{
			float t = Mathf.Clamp01(num2 / _totalDurationSec);
			float val = Mathf.Lerp(0.068f, 1f, t);
			float val2 = Mathf.Lerp(0.12f, 1f, t);
			bind.SetFloat("fill_progress", val);
			bind.SetFloat("fill_progress_r", val2);
		}
	}
}
