using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class Player : IDisposable
{
	public static readonly int SHOW_BUDDY_SLOT_MAX = 4;

	private const float _TIME_DATA_DIRTY_SECONDS = 120f;

	private int _level = 1;

	protected float[] _lastDataRefreshTime = new float[10];

	private int _portrait_headId;

	private int _portrait_boxId;

	private int _expGainRecently;

	private int[] _showBuddys = new int[SHOW_BUDDY_SLOT_MAX];

	public int UserID { get; set; } = -1;

	public string ReportId { get; set; } = "";

	public string Code { get; set; }

	public int LineNumber { get; set; } = -1;

	public string Name { get; set; } = string.Empty;

	public string Sign { get; set; }

	public int LoginDays { get; set; } = 1;

	public int Sex { get; set; }

	public long CreateTime { get; set; }

	public string CreateTimeStr { get; set; }

	public int LikeNum { get; set; }

	public bool FirstCharge { get; set; }

	public int Disposition { get; set; }

	public bool BlockPM { get; set; }

	public bool Disposed { get; private set; }

	public int NetPlayerSkinId { get; set; }

	public int NetPlayerLoginTime { get; set; }

	public int NetPlayerOffTime { get; set; }

	public int TitleID { get; set; }

	public int OnlineCompositeValue { get; set; }

	public int Level { get; set; }

	public int Exp { get; private set; }

	public BuddySystem BuddySubSystem { get; }

	public PackageSystem PackageSubSystem { get; }

	public TeamSystem TeamSubSystem { get; }

	public ShowGirlSystem ShowGirlSystem { get; }

	public FateSystem FateSystem { get; }

	public int Portrait_headId
	{
		get
		{
			if (PackageSubSystem.CheckPortraitIsExpire(_portrait_headId))
			{
				return PackageSubSystem.GetDefalutPortraitId(0);
			}
			return _portrait_headId;
		}
		set
		{
			_portrait_headId = value;
		}
	}

	public int Portrait_boxId
	{
		get
		{
			if (PackageSubSystem.CheckPortraitIsExpire(_portrait_boxId))
			{
				return PackageSubSystem.GetDefalutPortraitId(1);
			}
			return _portrait_boxId;
		}
		set
		{
			_portrait_boxId = value;
		}
	}

	public int Cover { get; set; }

	public int CurrentPlayerExpGain
	{
		get
		{
			return _expGainRecently;
		}
		set
		{
			_expGainRecently = value;
		}
	}

	public int CurrentBuddyExpGain { get; set; }

	public int OriLevel { get; private set; }

	public int OriExp { get; private set; }

	public int[] ShowBuddys => _showBuddys;

	public Player()
	{
		_lastDataRefreshTime[0] = float.MinValue;
		_lastDataRefreshTime[1] = float.MinValue;
		_lastDataRefreshTime[3] = float.MinValue;
		_lastDataRefreshTime[4] = float.MinValue;
		_lastDataRefreshTime[7] = float.MinValue;
		_lastDataRefreshTime[9] = float.MinValue;
		PackageSubSystem = new PackageSystem(this);
		BuddySubSystem = new BuddySystem(this);
		TeamSubSystem = new TeamSystem(this);
		ShowGirlSystem = new ShowGirlSystem(this);
		FateSystem = new FateSystem(this);
	}

	public void Dispose()
	{
		PackageSubSystem.Dispose();
		TeamSubSystem.Dispose();
		BuddySubSystem.Dispose();
		ShowGirlSystem.Dispose();
		FateSystem.Dispose();
		Disposed = true;
	}

	public virtual bool IsMaster()
	{
		return false;
	}

	public void AsyncRefresh(int in_requestDataFlag, bool in_forceRequestNetData, Action<Player> in_asyncGot)
	{
		if (((!in_forceRequestNetData) ? getNetRequestDataFlag(in_requestDataFlag) : in_requestDataFlag) == 0)
		{
			in_asyncGot?.Invoke(this);
		}
		else
		{
			proto_Buddy_getUserData(in_requestDataFlag, in_asyncGot);
		}
	}

	public void UpdateShowBuddy(int[] shows)
	{
		if (shows != null)
		{
			for (int i = 0; i < _showBuddys.Length; i++)
			{
				if (i < shows.Length)
				{
					_showBuddys[i] = shows[i];
				}
			}
		}
		else
		{
			for (int j = 0; j < _showBuddys.Length; j++)
			{
				_showBuddys[j] = 0;
			}
		}
	}

	public void UpdateShowBuddy(int slot, int buddy)
	{
		if (slot >= 0 && slot < _showBuddys.Length)
		{
			_showBuddys[slot] = buddy;
		}
	}

	public void AddNewShowBuddy(int buddy)
	{
		for (int i = 0; i < 3; i++)
		{
			if (i < _showBuddys.Length && _showBuddys[i] == 0)
			{
				_showBuddys[i] = buddy;
				break;
			}
		}
	}

	public void UpdatePlayerExp(int current, int add)
	{
		OriLevel = Level;
		OriExp = current;
		int total = current + add;
		TryRequestUpgradePlayerLevel(total);
	}

	private void TryRequestUpgradePlayerLevel(int total)
	{
		if (total <= 0)
		{
			return;
		}
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(Level);
		if (data == null)
		{
			return;
		}
		int max = data.needExp;
		if (total >= max)
		{
			if (Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(Level + 1) != null)
			{
				string url = Proto_Player_upgrade.GetUrl();
				Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_upgrade proto, string errorOrText) =>
				{
					if (proto != null && proto.RESULT == 1)
					{
						if (proto.DATA != null && proto.DATA.addItemList != null)
						{
							PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
						}
						if (proto.DATA.success == 1)
						{
							int level = Level + 1;
							Level = level;
							MonoSingleton<ChannelSDKBridge>.Get().updateUserInfo_levelup((Sex == 1) ? "男" : "女", UserID.ToString(), Name, Level.ToString(), CreateTime, proto.CURRENT_TIME.ToString());
							total -= max;
							Exp = total;
							Singleton<SignalManager>.Get().Find<Signal_Player__MasterDataChangeLevel>()?.Invoke();
							Singleton<SystemOpenManager>.Get().CheckSystemUnlock();
							Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
							MonoSingleton<ChannelSDKBridge>.Get().CallBack_onUpdateRoleInfo(Level);
							TryRequestUpgradePlayerLevel(total);
						}
						else
						{
							Level = proto.DATA.playerInfo.level;
							Exp = proto.DATA.playerInfo.exp;
							Debug.LogError("Upgrade player level failed: " + proto.DATA.ToString());
						}
						if (MonoSingleton<ChannelSDKBridge>.Valid() && Singleton<PlayerManager>.Get().Master.UserID == UserID)
						{
							MonoSingleton<ChannelSDKBridge>.Get().updateRole(UserID.ToString(), Name);
						}
					}
					else
					{
						Debug.LogError("Response error: " + errorOrText);
					}
				});
			}
			else
			{
				Exp = max;
			}
		}
		else
		{
			Exp = total;
		}
	}

	public void UpgradePlayerLevel(int _level, Action _action)
	{
	}

	private int getNetRequestDataFlag(int in_requestDataFlag)
	{
		int num = 0;
		for (int i = 0; i < 10; i++)
		{
			if ((in_requestDataFlag & (1 << i)) != 0 && Time.realtimeSinceStartup - _lastDataRefreshTime[i] > 120f)
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	private void refreshData_baseInfo(string in_name, int in_clearanceLevel, int in_disposition, int in_create_time, int in_portrait, int in_portraitFrame, int in_netSkinId, int in_loginTime, int in_offTime, int in_titleId, int in_compositeValue, int in_coreId)
	{
		if (_lastDataRefreshTime[0] != float.MaxValue)
		{
			_lastDataRefreshTime[0] = Time.realtimeSinceStartup;
		}
		Name = in_name;
		Disposition = in_disposition;
		_level = in_clearanceLevel;
		CreateTime = in_create_time;
		_lastDataRefreshTime[0] = float.MaxValue;
		Portrait_headId = in_portrait;
		Portrait_boxId = in_portraitFrame;
		NetPlayerSkinId = in_netSkinId;
		NetPlayerLoginTime = in_loginTime;
		NetPlayerOffTime = in_offTime;
		TitleID = in_titleId;
		OnlineCompositeValue = in_compositeValue;
	}

	private void refreshData_baseInfoExt(int in_abilityExp, int in_skillExp, int in_experanceExp, int in_like)
	{
		if (_lastDataRefreshTime[7] != float.MaxValue)
		{
			_lastDataRefreshTime[7] = Time.realtimeSinceStartup;
		}
		LikeNum = in_like;
	}

	private void refreshData_buddy(ProtoData_characterInfo[] in_buddyList, int buddyID)
	{
		if (_lastDataRefreshTime[1] != float.MaxValue)
		{
			_lastDataRefreshTime[1] = Time.realtimeSinceStartup;
		}
		BuddySubSystem.Refresh(in_buddyList, buddyID);
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.CheckAndAddShowGirl();
	}

	private void refreshData_equipItem(ProtoData_Item[] in_items)
	{
		if (_lastDataRefreshTime[9] != float.MaxValue)
		{
			_lastDataRefreshTime[9] = Time.realtimeSinceStartup;
		}
		PackageSubSystem.ProtoPhrase_netPlayerItemListAppend(in_items);
	}

	private void refreshData_team(ProtoData_TeamInfo in_teamData)
	{
		if (_lastDataRefreshTime[3] != float.MaxValue)
		{
			_lastDataRefreshTime[3] = Time.realtimeSinceStartup;
		}
		if (in_teamData != null && in_teamData.TEAM_LIST != null && in_teamData.TEAM_LIST._list != null)
		{
			TeamSubSystem.Init(in_teamData.TEAM_LIST.curTeamId, in_teamData.TEAM_LIST._list);
		}
	}

	private void proto_Buddy_getUserData(int in_requestDataFlag, Action<Player> in_asyncGot)
	{
		string url = Proto_Buddy_getUserData.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Buddy_getUserData proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoParse_Buddy_getUserData(in_requestDataFlag, proto.USER_DATA, in_asyncGot);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, UserID, in_requestDataFlag);
	}

	public void ProtoParse_Buddy_getUserData(int in_requestDataFlag, Proto_Buddy_getUserData_userData in_data, Action<Player> in_asyncGot)
	{
		if (in_data != null)
		{
			if (in_data.SUMMARY_DATA != null && (in_requestDataFlag & 1) != 0)
			{
				refreshData_baseInfo(in_data.SUMMARY_DATA.name, in_data.SUMMARY_DATA.level, in_data.SUMMARY_DATA.disposition, in_data.SUMMARY_DATA.buddy_create_time, in_data.SUMMARY_DATA.portrait, in_data.SUMMARY_DATA.box, in_data.SUMMARY_DATA.sel_skinid, in_data.SUMMARY_DATA.loginTime, in_data.SUMMARY_DATA.offTime, in_data.SUMMARY_DATA.titleId, in_data.SUMMARY_DATA.comval, in_data.SUMMARY_DATA.cover);
			}
			if (in_data._NEWEQUIP_DATA != null && (in_requestDataFlag & 0x200) != 0)
			{
				refreshData_equipItem(in_data._NEWEQUIP_DATA);
			}
			if (in_data._BUDDY_LIST != null && (in_requestDataFlag & 2) != 0)
			{
				refreshData_buddy(in_data._BUDDY_LIST, in_data.CUR_BUDDYID);
			}
			if (in_data.TEAM_DATA != null && (in_requestDataFlag & 8) != 0)
			{
				refreshData_team(in_data.TEAM_DATA);
			}
			if (in_data.SIMPLE_DATA != null && (in_requestDataFlag & 0x80) != 0)
			{
				refreshData_baseInfoExt(in_data.SIMPLE_DATA.ability, in_data.SIMPLE_DATA.skill, in_data.SIMPLE_DATA.experience, in_data.SIMPLE_DATA.like_num);
			}
		}
		in_asyncGot?.Invoke(this);
	}

	public int GetRealPortraitId()
	{
		return _portrait_headId;
	}

	public int GetRealBoxId()
	{
		return _portrait_boxId;
	}

	public void CheckPlayerPortraitExpire()
	{
		if (PackageSubSystem.CheckPortraitIsExpire(_portrait_headId))
		{
			int defalutPortraitId = PackageSubSystem.GetDefalutPortraitId(0);
			proto_Player_setPortrait(defalutPortraitId);
		}
		if (PackageSubSystem.CheckPortraitIsExpire(_portrait_boxId))
		{
			int defalutPortraitId2 = PackageSubSystem.GetDefalutPortraitId(1);
			proto_Player_setPortrait(defalutPortraitId2);
		}
	}

	public void proto_Player_setPortrait(int portraitId)
	{
		string url = Proto_Player_setPortrait.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setPortrait proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portraitId);
				if (data != null)
				{
					if (data.type == 0)
					{
						Singleton<PlayerManager>.Get().Master.Portrait_headId = portraitId;
					}
					else
					{
						Singleton<PlayerManager>.Get().Master.Portrait_boxId = portraitId;
					}
					Singleton<SignalManager>.Get().Find<Signal_PlayerInfo_SetPortraitSuccess>()?.Invoke();
				}
			}
			else
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_Set_Fail"));
			}
		}, portraitId);
	}
}
