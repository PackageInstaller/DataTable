using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class MasterPlayer : Player
{
	private int _gem;

	private int _gold;

	private int _rmbGem;

	private int _stamina;

	private int _maxStaminia;

	private int _friendPoint;

	private int _talentPoint;

	private int _spiritPoint;

	private long _staminiaAddTime;

	public long NameUpdateAt { get; set; }

	public string SessionID { get; set; } = string.Empty;

	public string NetToken { get; set; } = string.Empty;

	public int Gem
	{
		get
		{
			return _gem;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error gem num: " + value);
				return;
			}
			if (_gem != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeGem>()?.Invoke(value);
			}
			_gem = value;
		}
	}

	public int Gold
	{
		get
		{
			return _gold;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error gold num: " + value);
				return;
			}
			if (_gold != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeGold>()?.Invoke(value);
			}
			_gold = value;
		}
	}

	public int RmbGem
	{
		get
		{
			return _rmbGem;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error gold num: " + value);
				return;
			}
			if (_rmbGem != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeRmbGem>()?.Invoke(value);
			}
			_rmbGem = value;
		}
	}

	public int Stamina
	{
		get
		{
			return _stamina;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error stamina num: " + value);
				return;
			}
			if (_stamina != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeStamina>()?.Invoke(value, _maxStaminia);
				if (value < _stamina && _staminiaAddTime == 0L && value < MaxStaminia)
				{
					StartStaminiaLoopCheck(0f);
				}
			}
			if (MaxStaminia > 0 && value >= MaxStaminia && _staminiaAddTime > 0)
			{
				_staminiaAddTime = 0L;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateStaminaTime>()?.Invoke(0L);
			}
			bool flag = _stamina != value;
			_stamina = value;
			if (flag)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterStaminaChange>()?.Invoke(_stamina);
			}
		}
	}

	public int MaxStaminia
	{
		get
		{
			return _maxStaminia;
		}
		set
		{
			if (_maxStaminia != 0 && _maxStaminia != value && _staminiaAddTime == 0L && Stamina < value)
			{
				StartStaminiaLoopCheck(0f);
			}
			_maxStaminia = value;
			Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeStamina>()?.Invoke(_stamina, _maxStaminia);
		}
	}

	public int StaminaLimit
	{
		get
		{
			int num = (int)GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_PLAYER_MAX_STAMINA);
			if (num != 0)
			{
				return num;
			}
			return 999;
		}
	}

	public long StaminiaAddTime => _staminiaAddTime;

	public int FriendPoint
	{
		get
		{
			return _friendPoint;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error stamina num: " + value);
				return;
			}
			if (_friendPoint != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeFriendPoint>()?.Invoke(value);
			}
			_friendPoint = value;
		}
	}

	public int SpiritPoint
	{
		get
		{
			return _spiritPoint;
		}
		set
		{
			if (value < 0)
			{
				Debug.LogError("error spiritPoint num: " + value);
				return;
			}
			if (_spiritPoint != value)
			{
				Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeSpiritPoint>()?.Invoke(value);
			}
			_spiritPoint = value;
		}
	}

	public MasterPlayer()
	{
		for (int i = 0; i < _lastDataRefreshTime.Length; i++)
		{
			_lastDataRefreshTime[i] = float.MaxValue;
		}
	}

	public override bool IsMaster()
	{
		return true;
	}

	public void Proto_BuddySystem_unlock(int in_buddyId)
	{
		Singleton<GameOnlineManager>.Get().ApiRequest(Proto_Buddy_unlockBuddy.GetUrl(), (Proto_Buddy_unlockBuddy proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				PackageSystem.Proto_regetPlayerBuddyInfo(null);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, in_buddyId);
	}

	public void Proto_TeamSystem_addBuddy(int pos, int buddyID)
	{
		int thispos = pos;
		Singleton<GameOnlineManager>.Get().ApiRequest(Proto_Team_AddToTeam.GetUrl(), (Proto_Team_AddToTeam proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				TeamSubSystem.Current().AddBuddy(thispos, BuddySubSystem.GetBuddy(buddyID));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, pos, buddyID);
	}

	public void Proto_TeamSystem_addBuddy(int buddyID)
	{
		Singleton<GameOnlineManager>.Get().ApiRequest(Proto_Team_AddToTeam.GetUrl(), (Proto_Team_AddToTeam proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				GetAll();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, 1, buddyID);
	}

	public void GetAll()
	{
		string url = Proto_Team_getAll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_getAll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.TeamSubSystem.Init(proto.DATA.curTeamId, proto.DATA._list);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_TeamSystem_removeBuddy(int buddyID)
	{
		Singleton<GameOnlineManager>.Get().ApiRequest(Proto_Team_DelToTeam.GetUrl(), (Proto_Team_DelToTeam proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				TeamSubSystem.Current().RemoveBuddy(buddyID);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, buddyID);
	}

	public void StartStaminiaLoopCheck(float in_intervalTime)
	{
		GameTimer.Clear(GameTimer.TIMER_STAMINIA, ignoreAction: true);
		GameTimer.Create(GameTimer.TIMER_STAMINIA, in_intervalTime, null, proto_checkstamina);
	}

	private void proto_checkstamina()
	{
		_staminiaAddTime = 0L;
		string url = Proto_checkstamina.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_checkstamina proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				if (proto.DATA.nextTime != 0L)
				{
					int a = (int)(proto.DATA.nextTime - proto.CURRENT_TIME / 1000);
					a = Mathf.Max(a, 1) + 1;
					_staminiaAddTime = Singleton<GameOnlineManager>.Get().ApiServerTimeSec + a;
					Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateStaminaTime>()?.Invoke(_staminiaAddTime);
					StartStaminiaLoopCheck(a);
				}
				MaxStaminia = proto.DATA.maxStamina;
				Stamina = proto.DATA.curStamina;
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}
}
