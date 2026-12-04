using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Scale : StoryAction
{
	private float _scale;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Scale storyActionData_Scale)
		{
			_scale = storyActionData_Scale.scale;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		bool flag = root.transform.localScale.x < 0f;
		Vector3 localScale = Vector3.one * _scale;
		if (flag)
		{
			localScale.x = 0f - localScale.x;
		}
		root.transform.localScale = localScale;
	}

	public override void OnReset()
	{
		base.OnReset();
		_scale = 0f;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
