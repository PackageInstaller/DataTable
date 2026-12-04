using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GameplayAreaModularConfigMgr : Singleton<GameplayAreaModularConfigMgr>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadModularConfig_003Ed__4<T> : IAsyncStateMachine where T : ISerializeByteBuf, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public GameplayAreaModularConfigMgr _003C_003E4__this;

		public string cfgPath;

		public ResLoader customLoader;

		private ResLoader _003CresLoader_003E5__2;

		private UniTask<TextAsset>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GameplayAreaModularConfigMgr gameplayAreaModularConfigMgr = _003C_003E4__this;
			T result2;
			try
			{
				ISerializeByteBuf value;
				UniTask<TextAsset>.Awaiter awaiter;
				if (num != 0)
				{
					value = null;
					if (gameplayAreaModularConfigMgr._mcCache.TryGetValue(cfgPath, out value))
					{
						goto IL_0174;
					}
					_003CresLoader_003E5__2 = customLoader ?? ResLoader.Create();
					awaiter = _003CresLoader_003E5__2.LoadABAssetAwait<TextAsset>(cfgPath).GetAwaiter();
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
				TextAsset result = awaiter.GetResult();
				if (!(result == null))
				{
					try
					{
						value = new ByteBuf(result.bytes).DeSerializeObject<T>();
					}
					catch (Exception e)
					{
						LogGame.LogException(e);
						result2 = default;
						goto end_IL_000e;
					}
					if (customLoader == null)
					{
						_003CresLoader_003E5__2.Put2Pool();
						_003CresLoader_003E5__2 = null;
					}
					if (gameplayAreaModularConfigMgr._pathQueue.Count == 5)
					{
						string key = gameplayAreaModularConfigMgr._pathQueue.Dequeue();
						gameplayAreaModularConfigMgr._mcCache.Remove(key);
					}
					gameplayAreaModularConfigMgr._mcCache.Add(cfgPath, value);
					gameplayAreaModularConfigMgr._pathQueue.Enqueue(cfgPath);
					_003CresLoader_003E5__2 = null;
					goto IL_0174;
				}
				LogGame.LogError("读取模块化配置失败。Path " + cfgPath);
				result2 = default;
				goto end_IL_000e;
				IL_0174:
				if (value is IModularConfig modularConfig)
				{
					modularConfig.Init();
				}
				result2 = (T)value;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private const int CacheSize = 5;

	private Dictionary<string, ISerializeByteBuf> _mcCache = new Dictionary<string, ISerializeByteBuf>(5);

	private Queue<string> _pathQueue = new Queue<string>(5);

	private GameplayAreaModularConfigMgr()
	{
	}

	[AsyncStateMachine(typeof(_003CLoadModularConfig_003Ed__4<>))]
	public UniTask<T> LoadModularConfig<T>(string cfgPath, ResLoader customLoader = null) where T : ISerializeByteBuf, new()
	{
		_003CLoadModularConfig_003Ed__4<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cfgPath = cfgPath;
		stateMachine.customLoader = customLoader;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
