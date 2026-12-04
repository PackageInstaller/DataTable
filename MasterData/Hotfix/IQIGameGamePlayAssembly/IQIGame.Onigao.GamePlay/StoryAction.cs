using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class StoryAction : IReusableClassWithFree, IReusableClass
{
	public int id;

	protected UIStory ui;

	protected StoryActionData data;

	private CancellationTokenSource _cancel;

	[ClassPoolCheckIgnore]
	private bool _isDisposing;

	private readonly Dictionary<EStoryActionDynamicKey, object> _dynamicParam = new Dictionary<EStoryActionDynamicKey, object>();

	public GameObject root { get; private set; }

	public uint MaxStore => 5u;

	public bool Initialize(UIStory ui, GameObject root, StoryActionData data)
	{
		this.ui = ui;
		this.root = root;
		this.data = data;
		return OnInitialize(root, data);
	}

	public void BindDynamic(EStoryActionDynamicKey key, object value)
	{
		_dynamicParam.set_Item(key, value);
		OnBindDynamic(key, value);
	}

	protected virtual void OnBindDynamic(EStoryActionDynamicKey key, object value)
	{
	}

	protected T GetDynamic<T>(EStoryActionDynamicKey key)
	{
		if (_dynamicParam.TryGetValue(key, out var value) && value is T)
		{
			return (T)value;
		}
		return default;
	}

	public void BeforeStart()
	{
		OnBeforeStart();
	}

	public async UniTask Start()
	{
		if (_isDisposing)
		{
			return;
		}
		CancellationTokenSource cancel = (_cancel = new CancellationTokenSource());
		try
		{
			await OnStart(cancel.Token);
		}
		catch (OperationCanceledException)
		{
			if (_cancel == cancel)
			{
				OnActionCancel();
			}
		}
		finally
		{
			if (_cancel == cancel)
			{
				_cancel = null;
			}
			cancel.Dispose();
		}
	}

	public void Update(float dt)
	{
		OnUpdate(dt);
	}

	public void BeforeEnd()
	{
		OnBeforeEnd();
	}

	public async UniTask End()
	{
		if (_isDisposing)
		{
			return;
		}
		CancellationTokenSource cancel = _cancel;
		CancellationTokenSource cancel2 = (_cancel = new CancellationTokenSource());
		try
		{
			cancel?.Cancel();
			if (_cancel == cancel2 && !_isDisposing)
			{
				await OnEnd(cancel2.Token);
			}
		}
		catch (OperationCanceledException)
		{
			if (_cancel == cancel2)
			{
				OnActionCancel();
			}
		}
		finally
		{
			if (_cancel == cancel2)
			{
				_cancel = null;
			}
			cancel2.Dispose();
		}
	}

	public void Dispose()
	{
		if (_isDisposing)
		{
			return;
		}
		_isDisposing = true;
		try
		{
			OnDispose();
			CancellationTokenSource cancel = _cancel;
			cancel?.Cancel();
			if (_cancel == cancel)
			{
				_cancel = null;
			}
			_dynamicParam.Clear();
			Free();
		}
		finally
		{
			_isDisposing = false;
		}
	}

	protected virtual bool OnInitialize(GameObject root, StoryActionData data)
	{
		return true;
	}

	protected virtual void OnBeforeStart()
	{
	}

	protected virtual async UniTask OnStart(CancellationToken cancel)
	{
	}

	protected virtual void OnUpdate(float dt)
	{
	}

	protected virtual void OnBeforeEnd()
	{
	}

	protected virtual async UniTask OnEnd(CancellationToken cancel)
	{
	}

	protected virtual void OnDispose()
	{
	}

	protected virtual void OnActionCancel()
	{
	}

	public virtual void OnReset()
	{
		_dynamicParam.Clear();
		root = null;
		data = null;
		_cancel = null;
		ui = null;
		id = 0;
	}

	public abstract void Free();
}
