using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.Game;

public class TimelineAssetInfo : IPoolObject, IReusableClass, ILinkedListNode
{
	public class TimelineGameObject
	{
		public string path;

		public GameObject gameObject;

		public Entity entity { get; private set; }

		public TimelineAssetInfo info { get; private set; }

		public void Initialize(string path, TimelineAssetInfo info)
		{
			this.path = path;
			this.info = info;
			entity = ManagerCenter.Entity.Get(path, ManagerCenter.Timeline.timelineEffectGroupID);
		}

		public void FreeEntity()
		{
			info = null;
			if (this.entity != null)
			{
				Entity entity = this.entity;
				this.entity = null;
				ManagerCenter.Entity.HideEntity(entity);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public TimelineAssetInfo _003C_003E4__this;

		private UniTask<TimelineAsset>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineAssetInfo timelineAssetInfo = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<TimelineAsset>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (timelineAssetInfo._isLoading)
				{
					LogGame.LogError("TimelineAssetInfo.Load 不能连续调用。");
					result = EntityLoadState.Error;
				}
				else
				{
					if (!timelineAssetInfo.isLoaded)
					{
						timelineAssetInfo._isLoading = true;
						awaiter = timelineAssetInfo.loader.LoadABAssetAwait<TimelineAsset>(timelineAssetInfo.AssetName).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a6;
					}
					result = EntityLoadState.CompleteFromPool;
				}
				goto end_IL_000e;
				IL_00a6:
				TimelineAsset result2 = awaiter.GetResult();
				timelineAssetInfo.asset = result2;
				timelineAssetInfo._isLoading = false;
				if (timelineAssetInfo.loader == null)
				{
					result = EntityLoadState.Error;
				}
				else if (timelineAssetInfo.asset == null)
				{
					result = EntityLoadState.Error;
				}
				else
				{
					timelineAssetInfo.OnLoadComplete();
					result = EntityLoadState.CompleteByLoad;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFetchGameObject_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TimelineGameObject> _003C_003Et__builder;

		public TimelineAssetInfo _003C_003E4__this;

		public string path;

		private TimelineGameObject _003CrGo_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			TimelineAssetInfo timelineAssetInfo = _003C_003E4__this;
			TimelineGameObject result;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00de;
				}
				if (timelineAssetInfo.Id != 0)
				{
					_003CrGo_003E5__2 = new TimelineGameObject();
					if (!ManagerCenter.Entity.HasEntityGroup(ManagerCenter.Timeline.timelineEffectGroupID))
					{
						ManagerCenter.Entity.EnableGroup(ManagerCenter.Timeline.timelineEffectGroupID);
					}
					_003CrGo_003E5__2.Initialize(path, timelineAssetInfo);
					timelineAssetInfo._gameObjects.Add(_003CrGo_003E5__2);
					awaiter = _003CrGo_003E5__2.entity.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00de;
				}
				result = null;
				goto end_IL_000e;
				IL_00de:
				if (awaiter.GetResult() == EntityLoadState.Error)
				{
					timelineAssetInfo.FreeGameObject(_003CrGo_003E5__2);
					result = null;
				}
				else
				{
					_003CrGo_003E5__2.gameObject = _003CrGo_003E5__2.entity.gameObject;
					result = _003CrGo_003E5__2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrGo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrGo_003E5__2 = null;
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

	public const int RefInfoID = 1;

	public const int RefStoryNpcID = 2;

	private List<TimelineGameObject> _gameObjects = new List<TimelineGameObject>();

	private bool _isLoading;

	private float m_LastUseTime;

	public int Id { get; private set; }

	public TimelineAsset asset { get; set; }

	private ResLoader loader { get; set; }

	public uint MaxStore => 30u;

	public ILinkedListNode Next { get; set; }

	public ILinkedListNode Previous { get; set; }

	public string AssetName { get; set; }

	public float LastUseTime => m_LastUseTime;

	public bool isLoaded => asset != null;

	public void OnReset()
	{
		Clear();
		ResLoader resLoader = loader;
		loader = null;
		resLoader?.Put2Pool();
		asset = null;
		AssetName = null;
		_isLoading = false;
	}

	public void OnInit(string assetName)
	{
		AssetName = assetName;
		loader = ResLoader.Create();
	}

	public void OnLoadComplete()
	{
	}

	public void OnGetFromPool()
	{
		m_LastUseTime = Time.realtimeSinceStartup;
	}

	public void OnPutBackToPool()
	{
		Clear();
		m_LastUseTime = Time.realtimeSinceStartup;
	}

	public void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
	}

	private void Clear()
	{
		m_LastUseTime = 0f;
		Id = 0;
		List<TimelineGameObject> list = ListPool<TimelineGameObject>.Get();
		list.AddRange(_gameObjects);
		_gameObjects.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).FreeEntity();
		}
		ListPool<TimelineGameObject>.Put(list);
	}

	public void SetId(int entityId)
	{
		Id = entityId;
	}

	[AsyncStateMachine(typeof(_003CLoad_003Ed__43))]
	public UniTask<EntityLoadState> Load()
	{
		_003CLoad_003Ed__43 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFetchGameObject_003Ed__44))]
	public UniTask<TimelineGameObject> FetchGameObject(string path)
	{
		_003CFetchGameObject_003Ed__44 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<TimelineGameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void FreeGameObject(TimelineGameObject tlGo)
	{
		if (_gameObjects.Remove(tlGo))
		{
			tlGo.FreeEntity();
		}
	}
}
