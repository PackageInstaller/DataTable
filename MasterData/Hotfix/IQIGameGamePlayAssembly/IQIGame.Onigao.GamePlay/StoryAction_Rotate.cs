using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Rotate : StoryAction
{
	private Vector3 _angle;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		if (data is StoryActionData_Rotate storyActionData_Rotate)
		{
			_angle = storyActionData_Rotate.angle;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		root.transform.rotation = Quaternion.Euler(_angle);
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override void OnReset()
	{
		base.OnReset();
		_angle = Vector3.zero;
	}
}
