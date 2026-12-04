using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;

namespace IQIGame.Onigao.GamePlay;

public class CreateRoleModule : Singleton<CreateRoleModule>
{
	private enum EnumCreateRoleStep
	{
		Default,
		RegisterAndLogin,
		Plot1,
		CreateRole,
		Plot2D,
		Plot2,
		Plot3,
		GetRole,
		Plot4,
		CityBattle1,
		Plot5,
		CompleteLevel100,
		End
	}

	private const int PLOT1 = 1001;

	private const int Plot2D = 1002;

	private const int PLOT2 = 101001002;

	private const int PLOT3 = 101001003;

	private const int PLOT4 = 101001004;

	private const int PLOT5 = 101001005;

	private const int CITYBATTLE1 = 1;

	private const int LEVEL100_REGIONID = 10001;

	private const int DEFAULT_MAINCITY_PORTAL_MCID = 100121;

	public const int ForewordLevelCompleteQuestCid = 20010013;

	private AutoResetUniTaskCompletionSource completeLevelSource;

	private bool isInit;

	private CancellationTokenSource tokenSource;

	public int completeLastStep { get; set; }

	public bool notEnterFormalSceneYet => GameDataCenter.PlayerData.forewordProgress < 11;

	public bool isCreateRoleComplete => GameDataCenter.PlayerData.forewordProgress >= 12;

	public bool isCityBattle1Complete => GameDataCenter.PlayerData.forewordProgress >= 9;

	private CreateRoleModule()
	{
	}

	public async UniTask StartHasRoleCreateStep()
	{
		TryInit();
		completeLastStep = GameDataCenter.PlayerData.forewordProgress;
		completeLastStep = Math.Max(3, completeLastStep);
		await ExecuteHasRoleCreateStep(tokenSource.Token);
	}

	private bool CheckForewordLevelIsComplete()
	{
		return Singleton<QuestModule>.Instance.GetQuestStatus(20010013) == QuestStatusAll.Committed;
	}

	public async UniTask StartNoRoleCreateStep()
	{
		TryInit();
		completeLastStep = 1;
		await ExecuteNoRoleStep(tokenSource.Token);
	}

	public bool IsCompleteCreateRole()
	{
		if (Math.Max(completeLastStep, GameDataCenter.PlayerData.forewordProgress) < 11)
		{
			return CheckForewordLevelIsComplete();
		}
		return true;
	}

	public bool IsJumpCreateRole()
	{
		return Singleton<DevelopSettingModule>.Instance.GetIsOn(DevelopSettingModule.DevelopSettingType.JumpPrologue);
	}

	public bool IsCompleteStep(int step)
	{
		return GameDataCenter.PlayerData.forewordProgress >= step;
	}

	public void Clear()
	{
		isInit = false;
		completeLastStep = 0;
		RemoveMsgListener();
		if (tokenSource != null)
		{
			tokenSource.Cancel();
			tokenSource = null;
		}
		Singleton<CLevelLogicModule>.Instance.ShutdownLocalLevelService();
		Singleton<CBattleLogicModule>.Instance.ShutdownLocalBattle();
		Singleton<BattleManager>.Instance.ShutDown();
		Singleton<StoryManager>.Instance.ForceShutDownSync();
		Singleton<UniAnimModule>.Instance.Dispose();
		Singleton<PuzzleAdvModule>.Instance.Dispose();
	}

	private void TryInit()
	{
		if (tokenSource == null)
		{
			tokenSource = new CancellationTokenSource();
		}
		if (!isInit)
		{
			isInit = true;
			AddMsgListener();
		}
	}

	private void AddMsgListener()
	{
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommited);
		MsgDispatcher.AddListener(MsgEventType.GameplayAreaSceneLoaded, OnGameplayAreaSceneLoaded);
	}

	private void RemoveMsgListener()
	{
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommited);
		MsgDispatcher.RemoveListener(MsgEventType.GameplayAreaSceneLoaded, OnGameplayAreaSceneLoaded);
	}

	private void OnGameplayAreaSceneLoaded()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.MainCity && completeLastStep < 12 && CheckForewordLevelIsComplete())
		{
			SaveStepToServer(12);
		}
	}

	private void OnQuestCommited(List<int> questCid)
	{
		if (questCid.Contains(20010013) && completeLevelSource != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = completeLevelSource;
			completeLevelSource = null;
			autoResetUniTaskCompletionSource.TrySetResult();
		}
	}

	private async UniTask ExecuteNoRoleStep(CancellationToken token = default(CancellationToken))
	{
		if (IsJumpCreateRole())
		{
			await ExecuteNextStep(EnumCreateRoleStep.CreateRole, token);
			return;
		}
		for (EnumCreateRoleStep step = EnumCreateRoleStep.Default; step <= EnumCreateRoleStep.CreateRole; step++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (!IsFinishStep(step))
			{
				try
				{
					await ExecuteNextStep(step, token);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					LogGame.LogError($"执行没有角色的创角流程步骤：{step} 异常：{ex2.Message}");
					LogGame.LogException(ex2);
					break;
				}
			}
		}
	}

	private async UniTask ExecuteHasRoleCreateStep(CancellationToken token = default(CancellationToken))
	{
		if (IsJumpCreateRole())
		{
			return;
		}
		for (EnumCreateRoleStep step = EnumCreateRoleStep.CreateRole; step < EnumCreateRoleStep.End; step++)
		{
			if (token.IsCancellationRequested)
			{
				break;
			}
			if (!IsFinishStep(step))
			{
				try
				{
					await ExecuteNextStep(step, token);
					SaveStepToServer((int)step);
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					LogGame.LogError($"执行有角色的创角流程步骤：{step} 异常：{ex2.Message}");
					LogGame.LogException(ex2);
					break;
				}
			}
		}
	}

	private bool IsFinishStep(EnumCreateRoleStep step)
	{
		return completeLastStep >= (int)step;
	}

	private async UniTask ExecuteNextStep(EnumCreateRoleStep step, CancellationToken token = default(CancellationToken))
	{
		switch (step)
		{
		case EnumCreateRoleStep.Plot1:
			await Singleton<StoryManager>.Instance.StartPlayStoryById(1001);
			break;
		case EnumCreateRoleStep.CreateRole:
		{
			AutoResetUniTaskCompletionSource createRoleTaskSource = AutoResetUniTaskCompletionSource.Create();
			UD_RoleCreate data = UD_RoleCreate.NewFromPool().Sync(createRoleTaskSource);
			await ManagerCenter.UI.ShowWindowAsync<UIRoleCreate>(data);
			await createRoleTaskSource.Task;
			break;
		}
		case EnumCreateRoleStep.Plot2D:
			Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
			await Singleton<StoryManager>.Instance.StartPlayStoryById(1002);
			break;
		case EnumCreateRoleStep.Plot2:
			await Singleton<StoryManager>.Instance.StartPlayStoryById(101001002);
			break;
		case EnumCreateRoleStep.Plot3:
			await Singleton<StoryManager>.Instance.StartPlayStoryById(101001003);
			break;
		case EnumCreateRoleStep.GetRole:
			await Singleton<GetFirstHeroModule>.Instance.Play();
			break;
		case EnumCreateRoleStep.Plot4:
			await Singleton<StoryManager>.Instance.StartPlayStoryById(101001004);
			break;
		case EnumCreateRoleStep.CityBattle1:
			Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.Story, null);
			await Singleton<BattleManager>.Instance.CreateLocalFakeBattle(1);
			break;
		case EnumCreateRoleStep.Plot5:
			await Singleton<StoryManager>.Instance.StartPlayStoryById(101001005);
			break;
		case EnumCreateRoleStep.CompleteLevel100:
			Singleton<LoginModule>.Instance.ExitLoginView();
			await GameScenePlayUtil.TeleportInGame(10001, 0, igNoreConfirm: true);
			completeLevelSource = AutoResetUniTaskCompletionSource.Create();
			try
			{
				await completeLevelSource.Task;
				token.ThrowIfCancellationRequested();
				await HotUpdateEntry.StartPatchWithUI(2);
				token.ThrowIfCancellationRequested();
				if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
				{
					throw new OperationCanceledException("序章后资源更新已请求退出或重启");
				}
				await GameScenePlayUtil.TeleportInGame(TableCenter.global.DefaultMainCityRegionId, 100121, igNoreConfirm: true);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception e)
			{
				LogGame.LogError("进入关卡100异常");
				LogGame.LogException(e);
				throw;
			}
			break;
		case EnumCreateRoleStep.RegisterAndLogin:
			break;
		}
	}

	private void SaveStepToServer(int step)
	{
		completeLastStep = step;
		PlayerModule.NetCore.CS_uploadForewordProgress(step);
	}
}
