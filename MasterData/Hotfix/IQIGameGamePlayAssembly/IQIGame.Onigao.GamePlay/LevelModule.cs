using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class LevelModule : Singleton<LevelModule>, CNetLevel, INetClientModule
{
	public static CNetLevel NetCore => Singleton<LevelModule>.Instance;

	private LevelModule()
	{
	}

	void CNetLevel.SC_localNotifyCreateLevel(ISession session, LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD)
	{
		CreateLocalLevel(playerPOD, createLevelPOD).Forget();
	}

	private async UniTaskVoid CreateLocalLevel(LogicPlayerPOD playerPOD, CreateLevelPOD createLevelPOD)
	{
		await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.Level, (createLevelPOD.cid, createLevelPOD.regionCid, true));
		try
		{
			LogicHelper.Router = new ClientProtocolRouter();
			LogicHelper.OnPlayerEnterLevel = (long pid, long levelId) =>
			{
				NetCore.CS_localNotifyEnterLevel(levelId);
			};
			LogicHelper.SaveLevel = (long _, long levelId, LevelSavePOD savePOD) =>
			{
				RequestSaveLevelPOD requestSaveLevelPOD = new RequestSaveLevelPOD
				{
					levelCid = savePOD.cid,
					levelId = levelId,
					saveData = savePOD,
					saveVersion = savePOD.saveVersion
				};
				NetCore.CS_localRequestSave(requestSaveLevelPOD);
			};
			LogicHelper.OnPlayerLeaveLevel = (long pid, long levelId) =>
			{
				NetCore.CS_localNotifyExitLevel(levelId);
			};
			Singleton<PreallocatedGUID>.Instance.AddGuid(createLevelPOD.preallocatedId);
			Singleton<CLevelLogicModule>.Instance.InitLocalLevel(createLevelPOD, (LevelSavePOD)createLevelPOD.saveData, playerPOD);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			try
			{
				Singleton<CLevelLogicModule>.Instance.ShutdownLocalLevelService();
				LogicHelper.Router = NullProtocolRouter.Inst;
				LogicHelper.OnPlayerEnterLevel = null;
				LogicHelper.SaveLevel = null;
				LogicHelper.OnPlayerLeaveLevel = null;
				if (!Singleton<GameplayAreaManager>.Instance.isOutOfGame)
				{
					NetCore.CS_localNotifyExitLevel(createLevelPOD.id);
					Singleton<LevelPlayModule>.Instance.levelPlay?.BeforeLeaveLevel();
					if (Singleton<CreateRoleModule>.Instance.IsCompleteCreateRole() || Singleton<CreateRoleModule>.Instance.IsJumpCreateRole())
					{
						await Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion();
					}
					else
					{
						Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
					}
				}
			}
			catch (Exception e2)
			{
				LogGame.LogException(e2);
				if (!Singleton<GameplayAreaManager>.Instance.isOutOfGame)
				{
					Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
				}
			}
			finally
			{
				Singleton<LevelPlayModule>.Instance.CancelLevelSwitchTask();
			}
		}
	}

	void CNetLevel.SC_localS2CNotifyDataSyncEvent(ISession session, DataSyncEventPOD eventPOD)
	{
		LogicDataSyncModule.Instance.OnSyncDataEvent(eventPOD);
	}

	void CNetLevel.SC_localNotifyShutdownLevel(ISession session, long levelId)
	{
		Singleton<CLevelLogicModule>.Instance.ShutdownLocalLevelService();
	}

	ISession CNetLevel.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
