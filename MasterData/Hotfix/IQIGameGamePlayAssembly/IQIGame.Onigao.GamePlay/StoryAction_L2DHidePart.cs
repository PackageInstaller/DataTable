using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_L2DHidePart : StoryAction
{
	private ELive2DModelPart _part;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_L2DHidePart storyActionData_L2DHidePart)
		{
			_part = storyActionData_L2DHidePart.partType;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		int dynamic = GetDynamic<int>(EStoryActionDynamicKey.L2D);
		(Singleton<UniAnimModule>.Instance.Get(dynamic) as Live2D)?.HideModelPart(_part);
	}

	public override void OnReset()
	{
		base.OnReset();
		_part = ELive2DModelPart.None;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
