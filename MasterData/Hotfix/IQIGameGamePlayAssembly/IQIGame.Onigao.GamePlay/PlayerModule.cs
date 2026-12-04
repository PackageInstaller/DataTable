using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerModule : Singleton<PlayerModule>, CNetPlayer, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCSSetBirthday_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int birthDay;

		private UniTask<CNetPlayer.SetBirthdayResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<CNetPlayer.SetBirthdayResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_setBirthday(birthDay).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					GameDataCenter.PlayerData.birthday = birthDay;
					long serverTimeMillis = Singleton<GameServerModule>.Instance.ServerTimeMillis;
					GameDataCenter.PlayerData.birthdayChangeTime = Singleton<GameServerModule>.Instance.GetDateTime(serverTimeMillis);
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PlayerPreferenceBool playerPrefsShowPet = new PlayerPreferenceBool("Game_ShowAllPet", defaultValue: true);

	public static CNetPlayer NetCore => Singleton<PlayerModule>.Instance;

	private PlayerModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.pid = playerPOD.pid;
		GameDataCenter.PlayerData.uid = playerPOD.uid;
		GameDataCenter.PlayerData.guid = playerPOD.guid;
		GameDataCenter.PlayerData.openId = playerPOD.openId;
		GameDataCenter.PlayerData.roleCid = playerPOD.roleCid;
		GameDataCenter.PlayerData.createTime = playerPOD.createTime;
		GameDataCenter.PlayerData.areaId = playerPOD.areaId;
		GameDataCenter.PlayerData.gameServerId = playerPOD.gameServerId;
		GameDataCenter.PlayerData.sdkName = playerPOD.sdkName;
		GameDataCenter.PlayerData.channelNo = playerPOD.channelNo;
		GameDataCenter.PlayerData.level = playerPOD.level;
		GameDataCenter.PlayerData.exp = playerPOD.exp;
		GameDataCenter.PlayerData.playerName = playerPOD.playerName;
		GameDataCenter.PlayerData.avatar = playerPOD.avatar;
		GameDataCenter.PlayerData.avatarFrame = playerPOD.avatarFrame;
		GameDataCenter.PlayerData.intro = playerPOD.intro;
		GameDataCenter.PlayerData.title = playerPOD.title;
		GameDataCenter.PlayerData.payPoint = playerPOD.payPoint;
		GameDataCenter.PlayerData.sumPay = playerPOD.sumPay;
		GameDataCenter.PlayerData.functionTypes = playerPOD.functionTypes;
		GameDataCenter.PlayerData.playerParams = playerPOD.playerParams;
		GameDataCenter.PlayerData.forewordProgress = playerPOD.forewordProgress;
		GameDataCenter.PlayerData.chatFrame = playerPOD.chatFrame;
		GameDataCenter.PlayerData.birthday = playerPOD.birthday;
		GameDataCenter.PlayerData.birthdayChangeTime = Singleton<GameServerModule>.Instance.GetDateTime(playerPOD.birthdayChangeTime.SecToMilliTimestamp());
		GameDataCenter.PlayerData.allShowPet = playerPrefsShowPet.Value;
		RefreshUnlockAvatarAndFrames(playerPOD);
		GameDataCenter.PlayerData.todayGiveGiftCount = playerPOD.todayGiveGiftCount;
		GameDataCenter.PlayerData.todayDatingCount = playerPOD.todayDatingCount;
		GameDataCenter.PlayerData.finishedDatingList = playerPOD.finishedDatingList;
		GameDataCenter.PlayerData.basicItems = playerPOD.basicItems;
		GameDataCenter.PlayerData.nextRecoveryEnergyTime = playerPOD.nextRecoveryEnergyTime;
		GameDataCenter.PlayerData.lastLoginTime = Singleton<GameServerModule>.Instance.GetDateTime(playerPOD.lastLoginTime.SecToMilliTimestamp());
		GameDataCenter.PlayerData.curStory = playerPOD.currStory;
		GameDataCenter.PlayerData.lastChangeNameTime = playerPOD.lastChangeNameTime;
	}

	public void ClearModule()
	{
	}

	private void UpdatePlayerInfo(UpdatePlayerInfoPOD podUpdate, out int oldIntValue, out object oldObjValue)
	{
		oldIntValue = 0;
		oldObjValue = null;
		PlayerData playerData = GameDataCenter.PlayerData;
		switch (podUpdate.key)
		{
		case PlayerInfoKey.Exp:
			oldIntValue = playerData.exp;
			playerData.exp = podUpdate.intValue;
			break;
		case PlayerInfoKey.Level:
			oldIntValue = playerData.level;
			playerData.level = podUpdate.intValue;
			break;
		case PlayerInfoKey.PayPoint:
			oldIntValue = playerData.payPoint;
			playerData.payPoint = podUpdate.intValue;
			break;
		case PlayerInfoKey.Name:
			oldObjValue = playerData.playerName;
			playerData.playerName = podUpdate.stringValue;
			break;
		case PlayerInfoKey.Avatar:
			oldObjValue = playerData.avatar;
			playerData.avatar = podUpdate.intValue;
			break;
		case PlayerInfoKey.AvatarFrame:
			oldIntValue = playerData.avatarFrame;
			playerData.avatarFrame = podUpdate.intValue;
			break;
		case PlayerInfoKey.Title:
			oldIntValue = playerData.title;
			playerData.title = podUpdate.intValue;
			break;
		case PlayerInfoKey.Intro:
			oldObjValue = playerData.intro;
			playerData.intro = podUpdate.stringValue;
			break;
		case PlayerInfoKey.SumPay:
			oldIntValue = playerData.sumPay;
			playerData.sumPay = podUpdate.intValue;
			break;
		}
	}

	public bool PlayerAvatarIsUnlock(int cid)
	{
		CfgPlayerAvatar cfgPlayerAvatar = TableCenter.playerAvatar.Get(cid);
		if (!cfgPlayerAvatar.IsLock)
		{
			return true;
		}
		if (GameDataCenter.PlayerData.unlockAvatars.Contains(cid))
		{
			return true;
		}
		if (cfgPlayerAvatar.Affiliated != 0 && GameDataCenter.PlayerData.hero.dicCidHero.get_Item(cfgPlayerAvatar.Affiliated).isGeted)
		{
			return true;
		}
		return false;
	}

	private void RefreshUnlockAvatarAndFrames(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.unlockAvatars = new List<int>();
		foreach (CfgPlayerAvatar data in TableCenter.playerAvatar.DataList)
		{
			if (!data.IsLock)
			{
				GameDataCenter.PlayerData.unlockAvatars.Add(data.Id);
			}
		}
		GameDataCenter.PlayerData.unlockAvatars.AddRange(playerPOD.unlockAvatars);
		GameDataCenter.PlayerData.unlockAvatarFrames = new List<int>();
		foreach (CfgPlayerAvatarFrame data2 in TableCenter.playerAvatarFrame.DataList)
		{
			if (!data2.IsLock)
			{
				GameDataCenter.PlayerData.unlockAvatarFrames.Add(data2.Id);
			}
		}
		GameDataCenter.PlayerData.unlockAvatarFrames.AddRange(playerPOD.unlockAvatarFrames);
	}

	public HeroData GetPlayerAvatarHeroData()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		FormationData defaultFormationData = playerData.formation.defaultFormationData;
		playerData.hero.FindHeroDataByCid(defaultFormationData.captainHeroCid, out var heroData);
		return heroData;
	}

	public void OnAllShowPetChange(bool isOn)
	{
		GameDataCenter.PlayerData.allShowPet = isOn;
		playerPrefsShowPet.Value = isOn;
		MsgDispatcher.Broadcast(MsgEventType.PetModelShowChange);
	}

	[AsyncStateMachine(typeof(_003CCSSetBirthday_003Ed__11))]
	public UniTask<bool> CSSetBirthday(int birthDay)
	{
		_003CCSSetBirthday_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.birthDay = birthDay;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	void CNetPlayer.SC_notifyFunctionTypeOpen(ISession session, int functionTypeId)
	{
		GameDataCenter.PlayerData.functionTypes.Add(functionTypeId);
		Singleton<FunctionModule>.Instance.TryShowFunctionOn(functionTypeId);
		MsgDispatcher.Broadcast(MsgEventType.FunctionOpen, functionTypeId);
	}

	void CNetPlayer.SC_notifyUnlockEvent(ISession session, int eventCid)
	{
	}

	void CNetPlayer.SC_notifyEnergyRecovery(ISession session, int energy, int nextRecoveryEnergyTime)
	{
		if (GameDataCenter.PlayerData != null)
		{
			GameDataCenter.PlayerData.nextRecoveryEnergyTime = nextRecoveryEnergyTime;
		}
	}

	void CNetPlayer.SC_updatePlayerGlobalBuff(ISession session, List<GlobalBuffPOD> globalBuffs)
	{
	}

	void CNetPlayer.SC_notifyUnLockAvatar(ISession session, int avatarId, bool remove)
	{
		if (!remove)
		{
			GameDataCenter.PlayerData.unlockAvatars.Add(avatarId);
		}
		else
		{
			GameDataCenter.PlayerData.unlockAvatars.Remove(avatarId);
		}
	}

	void CNetPlayer.SC_notifyRedDot(ISession session, Dictionary<int, int> redDots)
	{
	}

	void CNetPlayer.SC_notifyUpdatePlayerParams(ISession session, int paramID, int value)
	{
		GameDataCenter.PlayerData.playerParams.set_Item(paramID, value);
	}

	void CNetPlayer.SC_notifyEffectNotice(ISession session, int effectType, List<int> effectParams, int num)
	{
	}

	void CNetPlayer.SC_notifyDailyReset(ISession session, DailyResetPOD dailyReset)
	{
		GameDataCenter.PlayerData.todayGiveGiftCount = 0;
		GameDataCenter.PlayerData.todayDatingCount = 0;
		Singleton<ExchangeModule>.Instance.NotifyExchangeRecords(dailyReset.exchangeRecords);
		MsgDispatcher.Broadcast(MsgEventType.DailyReset, dailyReset);
	}

	void CNetPlayer.SC_notifyUnLockAvatarFrame(ISession session, int avatarFrame, bool remove)
	{
		if (!remove)
		{
			GameDataCenter.PlayerData.unlockAvatarFrames.Add(avatarFrame);
		}
		else
		{
			GameDataCenter.PlayerData.unlockAvatarFrames.Remove(avatarFrame);
		}
	}

	void CNetPlayer.SC_notifyUnLockTitle(ISession session, int title, bool remove)
	{
	}

	void CNetPlayer.SC_notifyExecution(ISession session, int id)
	{
	}

	void CNetPlayer.SC_notifyAvatarTimelimit(ISession session, Dictionary<int, int> avatarTimelimit)
	{
	}

	void CNetPlayer.SC_notifyAvatarFrameTimelimit(ISession session, Dictionary<int, int> avatarFrameTimelimit)
	{
	}

	void CNetPlayer.SC_notifyTitleTimelimit(ISession session, Dictionary<int, int> titleTimelimit)
	{
	}

	void CNetPlayer.SC_updatePlayerInfo(ISession session, UpdatePlayerInfoPOD update)
	{
		UpdatePlayerInfo(update, out var oldIntValue, out var oldObjValue);
		if (update.key == PlayerInfoKey.Level && update.intValue > oldIntValue)
		{
			PlayLevelUpEffect();
		}
		MsgDispatcher.Broadcast(MsgEventType.PlayerInfoChanged, update.key);
		MsgDispatcher.Broadcast(MsgEventType.PlayerInfoChangedWithOldIntValue, update.key, oldIntValue);
		MsgDispatcher.Broadcast(MsgEventType.PlayerInfoChangedWithOldObjValue, update.key, oldObjValue);
		PODPool<UpdatePlayerInfoPOD>.Put(update);
	}

	private void PlayLevelUpEffect()
	{
		GameplayAreaManager instance = Singleton<GameplayAreaManager>.Instance;
		if (!instance.isSceneReady)
		{
			return;
		}
		IGameplaySceneArea curSceneArea = instance.curSceneArea;
		TViewEntity playerAvatarEntity = curSceneArea.GetPlayerAvatarEntity();
		if (playerAvatarEntity != null && !playerAvatarEntity.isTransformNull)
		{
			if (!(curSceneArea.entityGroupCtrl is TEffectPlayController tEffectPlayController))
			{
				LogGame.LogError("玩家升级特效播放失败：当前场景不支持自动回收特效。");
				return;
			}
			CfgResource cfgResource = TableCenter.resource.Get(100062);
			tEffectPlayController.ShowEffectAutoHide(playerAvatarEntity.transform, cfgResource.Url, Vector3.zero).Forget();
		}
	}

	ISession CNetPlayer.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetPlayer.SC_notifyUnlockMusic(ISession session, int cid)
	{
		Singleton<MusicLibraryModule>.Instance.OnNotifyUnlockMusic(cid);
	}

	void CNetPlayer.SC_notifyUnlockCustomUIBG(ISession session, int cid)
	{
		Singleton<CustomBackgroundModule>.Instance.OnNotifyUnlockBg(cid);
	}

	void CNetPlayer.SC_notifyUnlockChatEmojiGroup(ISession session, int group)
	{
		Singleton<ChatModule>.Instance.AddChatEmojiGroup(group);
	}

	void CNetPlayer.SC_notifyUnlockChatFrames(ISession session, int cid)
	{
		Singleton<ChatModule>.Instance.AddChatFrame(cid);
	}

	void CNetPlayer.SC_notifyUnlockAccessory(ISession session, int cid)
	{
		Singleton<SkinModule>.Instance.AddAccessory(cid);
	}

	void CNetPlayer.SC_notifyUnlockProfileTheme(ISession session, int id)
	{
		Singleton<PlayerProfileModule>.Instance.AddUnlockProfileCardThemes(id);
	}

	void CNetPlayer.SC_notifyUpdateWorldBossHighestRank(ISession session, int type, int value)
	{
		Singleton<PlayerProfileModule>.Instance.UpdateWorldBossHighestRank(type, value);
	}
}
