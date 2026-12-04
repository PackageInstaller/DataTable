using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class Entity : IPoolObject, IReusableClass, ILinkedListNode
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public Entity _003C_003E4__this;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			Entity entity = _003C_003E4__this;
			EntityLoadState result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				if (entity._isLoading)
				{
					LogGame.LogError("Entity.Load 不能连续调用。");
					result = EntityLoadState.Error;
				}
				else if (entity.isLoaded)
				{
					result = EntityLoadState.CompleteFromPool;
				}
				else
				{
					if (entity.loader != null)
					{
						entity._isLoading = true;
						awaiter = entity.loader.LoadABAssetAwait<GameObject>(entity.AssetName).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c2;
					}
					LogGame.LogError("Entity.Load loader is null");
					result = EntityLoadState.Error;
				}
				goto end_IL_000e;
				IL_00c2:
				GameObject result2 = awaiter.GetResult();
				entity._isLoading = false;
				if (entity.loader == null)
				{
					result = EntityLoadState.Error;
				}
				else if (result2 == null)
				{
					result = EntityLoadState.Error;
				}
				else
				{
					entity.gameObject = UnityEngine.Object.Instantiate(result2);
					entity.transform = entity.gameObject.transform;
					entity.OnLoadComplete();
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

	private float m_LastUseTime;

	private bool _isLoading;

	public int Id { get; private set; }

	public string AssetName { get; set; }

	internal EntityGroup EntityGroup { get; set; }

	public float LastUseTime => m_LastUseTime;

	public GameObject gameObject { get; private set; }

	public Transform transform { get; private set; }

	protected ResLoader loader { get; private set; }

	public virtual uint MaxStore => 50u;

	public bool isLoaded => gameObject != null;

	ILinkedListNode ILinkedListNode.Next { get; set; }

	ILinkedListNode ILinkedListNode.Previous { get; set; }

	public virtual void OnInit(string assetName)
	{
		AssetName = assetName;
		loader = ResLoader.Create();
	}

	public void SetGroup(EntityGroup entityGroup)
	{
		EntityGroup = entityGroup;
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

	public virtual void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
	}

	public virtual void OnGetFromPool()
	{
		if (isLoaded)
		{
			gameObject.SetActive(value: true);
		}
		m_LastUseTime = Time.realtimeSinceStartup;
	}

	public virtual void OnLoadComplete()
	{
	}

	public virtual void OnPutBackToPool()
	{
		if (isLoaded)
		{
			gameObject.SetActive(value: false);
		}
		Clear();
		m_LastUseTime = Time.realtimeSinceStartup;
	}

	private void Clear()
	{
		m_LastUseTime = 0f;
		Id = 0;
	}

	public virtual void OnReset()
	{
		ResLoader resLoader = loader;
		loader = null;
		resLoader?.Put2Pool();
		Clear();
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		gameObject = null;
		transform = null;
		AssetName = null;
		EntityGroup = null;
		_isLoading = false;
	}
}
