using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Move : StoryAction
{
	private EStoryActionInOut _type;

	private int _point;

	private float _duration;

	private Vector3 _shifting;

	private Tweener _tweener;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Move storyActionData_Move)
		{
			_type = storyActionData_Move.type;
			_point = storyActionData_Move.point;
			_duration = storyActionData_Move.duration;
			_shifting = new Vector3(storyActionData_Move.shifting.x, storyActionData_Move.shifting.y, 0f);
			return true;
		}
		return false;
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		if (_type != EStoryActionInOut.Out)
		{
			Vector3 position = ui.GetSpeakerPoint(_point).transform.position;
			position.z = root.transform.position.z;
			root.transform.position = position + _shifting;
		}
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		if (_type == EStoryActionInOut.Out)
		{
			return;
		}
		int dynamic = GetDynamic<int>(EStoryActionDynamicKey.SelfPoint);
		GameObject speakerPoint = ui.GetSpeakerPoint(_point);
		GameObject rTargetPoint = ui.GetSpeakerPoint(dynamic);
		Vector3 position = speakerPoint.transform.position + _shifting;
		position.z = root.transform.position.z;
		root.transform.position = position;
		_tweener = DOTween.To(() =>
		{
			if ((bool)root)
			{
				Vector3 position2 = root.transform.position;
				position2.z = rTargetPoint.transform.position.z;
				return position2;
			}
			return Vector3.zero;
		}, (Vector3 x) =>
		{
			if ((bool)root)
			{
				root.transform.position = new Vector3(x.x, x.y, root.transform.position.z);
			}
		}, rTargetPoint.transform.position, _duration);
		await _tweener.PlayAsync(cancel);
	}

	protected override void OnBeforeEnd()
	{
		base.OnBeforeEnd();
		if (_type != EStoryActionInOut.In)
		{
			int dynamic = GetDynamic<int>(EStoryActionDynamicKey.SelfPoint);
			Vector3 position = ui.GetSpeakerPoint(dynamic).transform.position;
			position.z = root.transform.position.z;
			root.transform.position = position;
		}
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		if (_type == EStoryActionInOut.In)
		{
			return;
		}
		int dynamic = GetDynamic<int>(EStoryActionDynamicKey.SelfPoint);
		GameObject speakerPoint = ui.GetSpeakerPoint(dynamic);
		GameObject rTargetPoint = ui.GetSpeakerPoint(_point);
		Vector3 position = speakerPoint.transform.position;
		position.z = root.transform.position.z;
		root.transform.position = position;
		Vector3 endValue = rTargetPoint.transform.position + _shifting;
		_tweener = DOTween.To(() =>
		{
			if ((bool)root)
			{
				Vector3 position2 = root.transform.position;
				position2.z = rTargetPoint.transform.position.z;
				return position2;
			}
			return Vector3.zero;
		}, (Vector3 x) =>
		{
			if ((bool)root)
			{
				root.transform.position = new Vector3(x.x, x.y, root.transform.position.z);
			}
		}, endValue, _duration);
		await _tweener.PlayAsync(cancel);
	}

	public override void OnReset()
	{
		base.OnReset();
		_type = EStoryActionInOut.In;
		_point = 0;
		_duration = 0f;
		_shifting = default;
		if (_tweener != null)
		{
			_tweener.Kill();
			_tweener = null;
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
