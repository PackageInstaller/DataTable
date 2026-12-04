using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class FogLoader
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadFog_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public FogLoader _003C_003E4__this;

		public string path;

		public int sceneCid;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FogLoader fogLoader = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (!fogLoader._fogs.TryGetValue(path, out var value))
				{
					if (fogLoader._sceneCid != sceneCid)
					{
						fogLoader.Clear();
					}
					fogLoader._sceneCid = sceneCid;
					if (fogLoader._resLoader == null)
					{
						fogLoader._resLoader = ResLoader.Create();
					}
					awaiter = fogLoader._resLoader.LoadABAssetAwait<GameObject>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c9;
				}
				result = value;
				goto end_IL_000e;
				IL_00c9:
				GameObject result2 = awaiter.GetResult();
				if (result2 == null || fogLoader._resLoader == null)
				{
					result = null;
				}
				else
				{
					value = result2.Instantiate();
					value.SetActive(value: false);
					value.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
					RectTransform rectTransform = value.transform as RectTransform;
					if (rectTransform == null)
					{
						rectTransform = value.AddComponent<RectTransform>();
						LogGame.LogError("地图迷雾预设的transform不是RectTransform，请尽快修改。迷雾路径：" + path + ".");
					}
					rectTransform.anchoredPosition = Vector2.zero;
					fogLoader._fogs.Add(path, value);
					result = value;
				}
				end_IL_000e:;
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

	private ResLoader _resLoader;

	private Dictionary<string, GameObject> _fogs = new Dictionary<string, GameObject>();

	private int _sceneCid;

	[AsyncStateMachine(typeof(_003CLoadFog_003Ed__3))]
	public UniTask<GameObject> LoadFog(int sceneCid, string path)
	{
		_003CLoadFog_003Ed__3 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.sceneCid = sceneCid;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		foreach (KeyValuePair<string, GameObject> fog in _fogs)
		{
			UnityEngine.Object.Destroy(fog.Value);
		}
		_fogs.Clear();
		if (_resLoader != null)
		{
			ResLoader resLoader = _resLoader;
			_resLoader = null;
			resLoader.Put2Pool();
		}
		_sceneCid = 0;
	}
}
