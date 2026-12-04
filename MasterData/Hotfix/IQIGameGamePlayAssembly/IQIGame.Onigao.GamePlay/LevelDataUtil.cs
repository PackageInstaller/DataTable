using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class LevelDataUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetGamePlayConfig_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LevelRegionPackConfig> _003C_003Et__builder;

		public int regionCid;

		private UniTask<LevelRegionPackConfig>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LevelRegionPackConfig result;
			try
			{
				LevelRegionPackConfig levelRegionPackConfig;
				UniTask<LevelRegionPackConfig>.Awaiter awaiter;
				if (num != 0)
				{
					levelRegionPackConfig = null;
					LevelPlayController levelPlay = Singleton<LevelPlayModule>.Instance.levelPlay;
					if (Singleton<LevelPlayModule>.Instance.inLevelPlay && levelPlay.isLocal && levelPlay.gameplayConfigsForLocal.TryGetValue(regionCid, out var value))
					{
						levelRegionPackConfig = value;
						goto IL_00e4;
					}
					CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(regionCid);
					if (cfgRegionInstance.GameArea != 2)
					{
						LogGame.LogError($"region {regionCid} 配置的GameArea不是 {2}");
					}
					awaiter = LevelPlayUtil.LoadRegionCfg(cfgRegionInstance).GetAwaiter();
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
				levelRegionPackConfig = awaiter.GetResult();
				goto IL_00e4;
				IL_00e4:
				result = levelRegionPackConfig;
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

	public static bool IsEntityTag(int sign)
	{
		return sign <= 65535;
	}

	[AsyncStateMachine(typeof(_003CGetGamePlayConfig_003Ed__1))]
	public static UniTask<LevelRegionPackConfig> GetGamePlayConfig(int regionCid)
	{
		_003CGetGamePlayConfig_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LevelRegionPackConfig>.Create();
		stateMachine.regionCid = regionCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static long GetPushEntityNodeId(int xIndex, int yIndex)
	{
		return ((long)xIndex << 16) | (uint)yIndex;
	}
}
