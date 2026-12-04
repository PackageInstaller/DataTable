using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class ProcedureGame : ProcedureBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBehaviacOnMainThread_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public ProcedureGame _003C_003E4__this;

		public string path;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ProcedureGame procedureGame = _003C_003E4__this;
			byte[] result;
			try
			{
				SwitchToMainThreadAwaitable.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = UniTask.SwitchToMainThread().GetAwaiter();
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
				awaiter.GetResult();
				result = procedureGame.LoadBehaviac(path);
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

	public static EnterGameType enterMode;

	public static bool forceLogicServer;

	static ProcedureGame()
	{
		ExSignalTrack.SetReceiverCreator((PlayableDirector _) => new ExSignalReceiver());
	}

	public override void OnEnter()
	{
		Singleton<BehaviacGlobal>.Instance.Init((string path) => (Thread.CurrentThread.ManagedThreadId == ManagerCenter.mainThreadId) ? LoadBehaviac(path) : LoadBehaviacOnMainThread(path).AsTask().Result);
		Singleton<CFStateMachineManager>.Instance.Init(new CFSMViewResLoaderCreater(), new CFSMBlackBoard(), () => Application.targetFrameRate);
		SkillFactory.SetLoadFunc((string path) => SkillViewUtil.Load(path));
		Singleton<GameplayAreaManager>.Instance.OnEnterGame();
		ManagerCenter.UI.onUIShowHide += OnUIShowHide;
		switch (enterMode)
		{
		case EnterGameType.Level:
			TestLevelPlay().Forget();
			break;
		case EnterGameType.Battle:
			TestBattle();
			break;
		case EnterGameType.Login:
			EnterGameMain().Forget();
			break;
		}
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		MsgDispatcher.Broadcast(MsgEventType.UIShowHide, windowType, createConfig, isShow, curVisualFullScreenCount);
	}

	[AsyncStateMachine(typeof(_003CLoadBehaviacOnMainThread_003Ed__5))]
	private UniTask<byte[]> LoadBehaviacOnMainThread(string path)
	{
		_003CLoadBehaviacOnMainThread_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<byte[]>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private byte[] LoadBehaviac(string path)
	{
		ResLoader resLoader = ResLoader.Create();
		TextAsset textAsset = resLoader.LoadABAsset<TextAsset>(path);
		if (textAsset == null)
		{
			return null;
		}
		byte[] bytes = textAsset.bytes;
		resLoader.Put2Pool();
		return bytes;
	}

	private async UniTask EnterGameMain()
	{
		if (!Singleton<CreateRoleModule>.Instance.IsCompleteCreateRole() && !Singleton<CreateRoleModule>.Instance.IsJumpCreateRole())
		{
			await Singleton<CreateRoleModule>.Instance.StartHasRoleCreateStep();
			return;
		}
		await HotUpdateEntry.StartPatchWithUI(2);
		if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
		{
			return;
		}
		Singleton<LoginModule>.Instance.ExitLoginView();
		await Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion();
		List<StoryPOD> list = new List<StoryPOD>(GameDataCenter.PlayerData.curStory);
		foreach (StoryPOD pod in list)
		{
			if (TableCenter.storyDialog.Get(pod.storyCid).NeedRecoverNotInLevel)
			{
				await Singleton<StoryManager>.Instance.StartPlayStoryById(pod.storyCid, 0, null, EStoryMode.System);
				GameDataCenter.PlayerData.curStory.Remove(pod);
			}
		}
		if (Singleton<GuideModule>.Instance.recoveryGuideID != 0)
		{
			Singleton<GuideModule>.Instance.RecoveryGuide().Forget();
		}
		else if (Singleton<GuideModule>.Instance.currentGuideCfg == null)
		{
			await Singleton<SignInModule>.Instance.TryAutoOpenSignIn();
		}
	}

	private async UniTask TestLevelPlay()
	{
		CreateLevelPOD levelPOD = Singleton<FakeDataCenter>.Instance.levelPOD;
		await Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.Level, (levelPOD.cid, 0, true));
		Singleton<CLevelLogicModule>.Instance.InitLocalLevel(levelPOD, Singleton<FakeDataCenter>.Instance.levelSavePOD, Singleton<FakeDataCenter>.Instance.CreateLogicPlayerPOD());
	}

	private void TestBattle()
	{
		UpdateUIMgr.CloseUI();
		GameObject.Find("LaunchCamera").SetActive(value: false);
		CreateBattlePOD battlePOD = Singleton<FakeDataCenter>.Instance.CreateBattlePOD();
		Singleton<CBattleLogicModule>.Instance.InitLocalBattle(battlePOD, Singleton<FakeDataCenter>.Instance.CreateLogicPlayerPOD());
	}

	public override void OnLeave()
	{
		if (HotUpdateEntry.IsStagePatchRunning)
		{
			LogGame.LogError("阶段资源更新期间离开游戏流程，退出游戏。");
			PatchLogicUtility.QuitGame();
		}
		Singleton<GameplayAreaManager>.Instance.QuitGame();
		Singleton<BehaviacGlobal>.Instance.Shutdown();
		ManagerCenter.UI.onUIShowHide -= OnUIShowHide;
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}
}
