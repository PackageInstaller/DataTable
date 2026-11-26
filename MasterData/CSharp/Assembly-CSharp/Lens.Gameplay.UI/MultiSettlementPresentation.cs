using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI;

public sealed class MultiSettlementPresentation
{
	private sealed class Role
	{
		public ulong PlayerId;

		public int HeroId;

		public int ClothingId;

		public AvatarData Avatar;
	}

	private enum EState
	{
		Idle,
		Loading,
		Ready,
		Failed
	}

	private sealed class Slot
	{
		public string StateName;

		public HeroTimelineModule Timeline;

		public bool Loaded;
	}

	private const string MainState = "Mvp";

	private const string SideState = "nonMvp";

	private const string StateMachinePath = "UI/Dungeon/timeline_dungeon_stateMachine.asset";

	private const float PlayTimeout = 15f;

	private readonly List<Role> _roles = new List<Role>();

	private readonly List<Slot> _slots = new List<Slot>();

	private EState _state;

	private bool _active;

	private bool _hasResult;

	private int _templateId;

	private bool _visible;

	private bool _playStarted;

	private Action _onPlaying;

	private int _timerId;

	private float _deadline;

	public int MainHeroId
	{
		get
		{
			if (_roles.Count <= 0)
			{
				return 0;
			}
			return _roles.get_Item(0).HeroId;
		}
	}

	public void Init()
	{
		_active = true;
		TryPrepare();
	}

	public void SaveResult(SCTeamPlayerSettlementInfo sync)
	{
		if (_hasResult)
		{
			return;
		}
		_hasResult = true;
		_roles.Clear();
		foreach (TeamPlayerSettlementItemInfo info in sync.infoes)
		{
			if (TryCreateRole(info.playerId, out var role))
			{
				if (info.playerId == sync.mvpPlayerId)
				{
					_roles.Insert(0, role);
				}
				else
				{
					_roles.Add(role);
				}
			}
		}
		if (_roles.Count > 0 && _roles.get_Item(0).PlayerId != sync.mvpPlayerId)
		{
			_roles.Clear();
		}
		TryPrepare();
	}

	private static bool TryCreateRole(ulong playerId, out Role role)
	{
		if (StoreManager.GetStore<MultiTeamStore>().TryGetTeamDatByPlayerId((int)playerId, out var data))
		{
			AvatarData avatarData = null;
			data.newWardrobe?.GetAvatarData(ref avatarData);
			role = new Role
			{
				PlayerId = playerId,
				HeroId = data.MainHeroPos,
				ClothingId = (data.TryGetHeroById(data.MainHeroPos, out var data2) ? data2.ClothingId : data.MainHeroPos),
				Avatar = avatarData
			};
			return true;
		}
		ulong mainControl = AzurWorld.formationMgr.GetFormation(AzurWorld.formationMgr.GetCurFormationType()).mainControl;
		HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
		if (playerId != AzurWorld.playerMgr.myPlayerId || hero == null)
		{
			role = null;
			return false;
		}
		role = new Role
		{
			PlayerId = playerId,
			HeroId = hero.configId,
			ClothingId = AzurWorld.heroMgr.GetUsingClothingId(mainControl, hero.configId),
			Avatar = AzurWorld.avatarMgr?.GetSelfData()
		};
		return true;
	}

	public void PrepareForTest(int templateId, List<(int heroId, int clothingId)> roles)
	{
		Release();
		_templateId = templateId;
		_hasResult = true;
		foreach (var (heroId, clothingId) in roles)
		{
			_roles.Add(new Role
			{
				HeroId = heroId,
				ClothingId = clothingId
			});
		}
		Init();
	}

	private void TryPrepare()
	{
		if (!_active || !_hasResult || _state != EState.Idle)
		{
			return;
		}
		TDDungeonTeamsettlementTemplate data = TDBaseTable<TDDungeonTeamsettlementTemplateTable, TDDungeonTeamsettlementTemplate, int>.GetData((_templateId != 0) ? _templateId : AzurWorld.proxyCenter.curWorldId);
		if (data == null || _roles.Count == 0)
		{
			SetState(EState.Failed);
			return;
		}
		SetState(EState.Loading);
		for (int i = 0; i < _roles.Count && i < 3; i++)
		{
			List<float> values = i switch
			{
				1 => data.pos2, 
				0 => data.pos1, 
				_ => data.pos3, 
			};
			List<float> values2 = i switch
			{
				1 => data.rot2, 
				0 => data.rot1, 
				_ => data.rot3, 
			};
			Load(_roles.get_Item(i), (i == 0) ? "Mvp" : "nonMvp", ToVector3(values), ToVector3(values2));
		}
		TryCompleteLoad();
	}

	private void Load(Role role, string stateName, Vector3 position, Vector3 rotation)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((role.ClothingId > 0) ? role.ClothingId : role.HeroId);
		if (TDBaseTable<TDHeroTable, TDHero, int>.GetData(role.HeroId) == null || data.uiperform == null || data.uiperform.Length == 0)
		{
			MJLog.LogError("[MultiSettlement] timeline config missing hero={0}, clothing={1}", role.HeroId, role.ClothingId, ELogModule.MultiTeam);
			return;
		}
		string text = data.uiperform[0];
		string timelinePath = "Timeline/UI/Dungeon/" + text.Substring(text.LastIndexOf('/') + 1);
		Slot slot = new Slot
		{
			StateName = stateName,
			Timeline = new HeroTimelineModule()
		};
		_slots.Add(slot);
		slot.Timeline.InitHeroTimeline(timelinePath, string.Empty, stateName, null, new ActorLoadSpec
		{
			AssetType = EAssetType.Actor,
			HeroConfigId = role.HeroId,
			ClothingId = role.ClothingId,
			Sex = (int)GameUtil.GetSexByHeroId(role.HeroId),
			CustomAvatarData = role.Avatar
		}, 0, stateName == "nonMvp", () =>
		{
			if (_slots.Contains(slot))
			{
				slot.Loaded = true;
				if (slot.Timeline.IsInitialized)
				{
					slot.Timeline.SetRootPosition(position);
					slot.Timeline.SetRootRotation(Quaternion.Euler(rotation));
				}
				else
				{
					MJLog.LogError("[MultiSettlement] timeline load failed player={0}, hero={1}", role.PlayerId, role.HeroId, ELogModule.MultiTeam);
				}
				slot.Timeline.SetVisible(visible: false);
				TryCompleteLoad();
			}
		}, "UI/Dungeon/timeline_dungeon_stateMachine.asset", playOnLoaded: false);
	}

	private void TryCompleteLoad()
	{
		if (_state != EState.Loading)
		{
			return;
		}
		foreach (Slot slot in _slots)
		{
			if (!slot.Loaded)
			{
				return;
			}
		}
		SetState((_slots.Count > 0 && _slots.get_Item(0).Timeline.IsInitialized) ? EState.Ready : EState.Failed);
		TryPlay();
	}

	public void Play(Action onPlaying)
	{
		_onPlaying = onPlaying;
		_visible = true;
		_playStarted = false;
		StopTimer();
		_deadline = Time.realtimeSinceStartup + 15f;
		_timerId = TimerMgr.instance.Repeat((float _) =>
		{
			TryPlay();
		}, 0.05f, -1, "MultiSettlementPresentation.Play");
		TryPlay();
	}

	private void TryPlay()
	{
		if (!_visible || _onPlaying == null)
		{
			return;
		}
		if (_state == EState.Loading)
		{
			if (Time.realtimeSinceStartup >= _deadline)
			{
				FinishPlay("load timeout");
			}
			return;
		}
		if (_state != EState.Ready)
		{
			FinishPlay(_state.ToString());
			return;
		}
		if (!_playStarted)
		{
			_playStarted = true;
			foreach (Slot slot in _slots)
			{
				if (slot.Timeline.IsInitialized)
				{
					slot.Timeline.SetVisible(visible: true);
					if (slot.StateName == "nonMvp")
					{
						slot.Timeline.ForcePlay("nonMvp");
						continue;
					}
					slot.Timeline.ClearPlayback();
					slot.Timeline.Play(slot.StateName);
				}
			}
		}
		if (AreAllPlaying())
		{
			FinishPlay("playing");
		}
		else if (Time.realtimeSinceStartup >= _deadline)
		{
			FinishPlay("play timeout");
		}
	}

	private bool AreAllPlaying()
	{
		foreach (Slot slot in _slots)
		{
			if (slot.Timeline.IsInitialized)
			{
				PlayableDirector activePlayableDirector = slot.Timeline.GetActivePlayableDirector();
				if (activePlayableDirector == null || activePlayableDirector.state != PlayState.Playing)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void FinishPlay(string reason)
	{
		StopTimer();
		Action onPlaying = _onPlaying;
		_onPlaying = null;
		onPlaying?.Invoke();
	}

	public void Hide()
	{
		_visible = false;
		_onPlaying = null;
		StopTimer();
		foreach (Slot slot in _slots)
		{
			slot.Timeline.SetVisible(visible: false);
		}
	}

	public void Release()
	{
		_active = false;
		Hide();
		foreach (Slot slot in _slots)
		{
			slot.Timeline.Destroy();
		}
		_slots.Clear();
		_roles.Clear();
		_hasResult = false;
		_templateId = 0;
		SetState(EState.Idle);
	}

	private void StopTimer()
	{
		if (_timerId != 0)
		{
			TimerMgr.instance.Stop(_timerId);
			_timerId = 0;
		}
	}

	private void SetState(EState state)
	{
		if (_state != state)
		{
			_state = state;
		}
	}

	private static Vector3 ToVector3(IList<float> values)
	{
		if (values == null || values.Count != 3)
		{
			return Vector3.zero;
		}
		return new Vector3(values.get_Item(0), values.get_Item(1), values.get_Item(2));
	}
}
