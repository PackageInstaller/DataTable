using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Queue : StoryAction
{
	private List<StoryAction> _actions = new List<StoryAction>();

	private bool _isEnding;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Queue storyActionData_Queue)
		{
			for (int i = 0; i < storyActionData_Queue.actions.Count; i++)
			{
				StoryActionConfig storyActionConfig = StoryActionGlobal.Get(storyActionData_Queue.actions.get_Item(i));
				if (storyActionConfig != null)
				{
					StoryAction action = StoryFactoryClient.GetAction(ui, root, storyActionConfig);
					if (action != null)
					{
						_actions.Add(action);
					}
				}
			}
			return true;
		}
		return false;
	}

	protected override void OnBindDynamic(EStoryActionDynamicKey key, object value)
	{
		base.OnBindDynamic(key, value);
		for (int i = 0; i < _actions.Count; i++)
		{
			_actions.get_Item(i).BindDynamic(key, value);
		}
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		for (int i = 0; i < _actions.Count; i++)
		{
			_actions.get_Item(i).BeforeStart();
		}
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		for (int i = 0; i < _actions.Count; i++)
		{
			if (_isEnding)
			{
				break;
			}
			await _actions.get_Item(i).Start();
		}
	}

	protected override void OnUpdate(float dt)
	{
		base.OnUpdate(dt);
		for (int i = 0; i < _actions.Count; i++)
		{
			_actions.get_Item(i).Update(dt);
		}
	}

	protected override void OnBeforeEnd()
	{
		base.OnBeforeEnd();
		for (int i = 0; i < _actions.Count; i++)
		{
			_actions.get_Item(i).BeforeEnd();
		}
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		_isEnding = true;
		for (int i = 0; i < _actions.Count; i++)
		{
			await _actions.get_Item(i).End();
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		for (int i = 0; i < _actions.Count; i++)
		{
			_actions.get_Item(i).Dispose();
		}
		_actions.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		_isEnding = false;
		_actions.Clear();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
