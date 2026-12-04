using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LocalLogicManager : Singleton<LocalLogicManager>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitLogicHelper_003Eg__GetTbCfgStoryFuncOnMainThread_007C17_3_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<StoryConfig> _003C_003Et__builder;

		public string tbName;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			StoryConfig result;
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
				ResLoader resLoader = ResLoader.Create();
				string assetName = "Res/12_ModuleCfg/Story/" + LanguageGlobal.GetLanguageStr() + "/" + tbName.ToLower() + ".bytes";
				StoryConfig storyConfig = StoryFactory.Create(resLoader.LoadABAsset<TextAsset>(assetName).bytes);
				resLoader.Put2Pool();
				result = storyConfig;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CInitLogicHelper_003Eg__GGetBehavScriptOnMainThread_007C17_4_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ConfigBehavScript> _003C_003Et__builder;

		public string name;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ConfigBehavScript result;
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
				ResLoader resLoader = ResLoader.Create();
				string behavScriptPath = PathConstant.GetBehavScriptPath(name);
				TextAsset textAsset = resLoader.LoadABAsset<TextAsset>(behavScriptPath);
				if (textAsset == null)
				{
					resLoader.Put2Pool();
					result = null;
				}
				else
				{
					ConfigBehavScript configBehavScript = new ByteBuf(textAsset.bytes).DeSerializeObject<ConfigBehavScript>();
					resLoader.Put2Pool();
					result = configBehavScript;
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

	private bool inited;

	private uint m_LogicUpdateTimerId;

	public LocalLogicClientSession localLogicClientSession { get; private set; }

	public LocalLogicServerSession localLogicServerSession { get; private set; }

	public LogicPlayer logicPlayer { get; private set; }

	private LocalLogicManager()
	{
	}

	public void Init(LogicPlayerPOD playerPod)
	{
		if (inited)
		{
			InitPlayer(playerPod);
			return;
		}
		inited = true;
		InitLogicHelper();
		LocalLogicServerNetHandler.Instance.Init();
		localLogicClientSession = new LocalLogicClientSession();
		localLogicServerSession = new LocalLogicServerSession();
		InitPlayer(playerPod);
		Singleton<SLevelLogicModule>.Instance.LogicStart();
		Singleton<SBattleLogicModule>.Instance.LogicStart();
		TimerType timerType = TimerType.FixTime;
		m_LogicUpdateTimerId = Singleton<TimerManager>.Instance.StartTimer(LogicUpdate, 1f / 30f, -1, timerType);
	}

	private void InitPlayer(LogicPlayerPOD playerPod)
	{
		logicPlayer = new LogicPlayer(playerPod);
		logicPlayer.session = localLogicServerSession;
		logicPlayer.isOnline = true;
	}

	private void InitLogicHelper()
	{
		LogicHelper.AllocGUID = Singleton<PreallocatedGUID>.Instance.ConsumeId;
		LogicHelper.LogicServerId = "0";
		LogicHelper.TimeProvider = () => (Singleton<GameServerModule>.Instance.CurrSession != null) ? Singleton<GameServerModule>.Instance.ServerTimeMillis : DateTimeOffset.Now.ToUnixTimeMilliseconds();
		LogicHelper.GetTbCfgStory = (string tbName) => GetTbCfgStoryFuncOnMainThread(tbName).AsTask().Result;
		LogicHelper.GetBehavScript = (string name) => GGetBehavScriptOnMainThread(name).AsTask().Result;
		[AsyncStateMachine(typeof(_003C_003CInitLogicHelper_003Eg__GGetBehavScriptOnMainThread_007C17_4_003Ed))]
		static UniTask<ConfigBehavScript> GGetBehavScriptOnMainThread(string name)
		{
			_003C_003CInitLogicHelper_003Eg__GGetBehavScriptOnMainThread_007C17_4_003Ed stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ConfigBehavScript>.Create();
			stateMachine.name = name;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}
		[AsyncStateMachine(typeof(_003C_003CInitLogicHelper_003Eg__GetTbCfgStoryFuncOnMainThread_007C17_3_003Ed))]
		static UniTask<StoryConfig> GetTbCfgStoryFuncOnMainThread(string tbName)
		{
			_003C_003CInitLogicHelper_003Eg__GetTbCfgStoryFuncOnMainThread_007C17_3_003Ed stateMachine = default;
			stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<StoryConfig>.Create();
			stateMachine.tbName = tbName;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
			return stateMachine._003C_003Et__builder.Task;
		}
	}

	public void Shutdown()
	{
		if (inited)
		{
			inited = false;
			if (m_LogicUpdateTimerId != 0)
			{
				Singleton<TimerManager>.Instance.StopTimer(m_LogicUpdateTimerId);
				m_LogicUpdateTimerId = 0u;
			}
			Singleton<SLevelLogicModule>.Instance.LogicStop();
			Singleton<SBattleLogicModule>.Instance.LogicStop();
			localLogicClientSession = null;
			localLogicServerSession = null;
			inited = false;
			LocalLogicServerNetHandler.Instance.Shutdown();
		}
	}

	private void LogicUpdate()
	{
		try
		{
			Singleton<SLevelLogicModule>.Instance.LogicOnUpdate();
			Singleton<SBattleLogicModule>.Instance.LogicOnUpdate();
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
	}
}
