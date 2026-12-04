using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_MoveFree : StoryAction
{
	private EStoryActionInOut _type;

	private int _startPoint;

	private Vector3 _startShifting;

	private int _endPoint;

	private Vector3 _endShifting;

	private float _duration;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_MoveFree storyActionData_MoveFree)
		{
			_type = storyActionData_MoveFree.type;
			_duration = storyActionData_MoveFree.duration;
			_startPoint = storyActionData_MoveFree.startPoint;
			_startShifting = new Vector3(storyActionData_MoveFree.startShifting.x, storyActionData_MoveFree.startShifting.y, 0f);
			_endPoint = storyActionData_MoveFree.endPoint;
			_endShifting = new Vector3(storyActionData_MoveFree.endShifting.x, storyActionData_MoveFree.endShifting.y, 0f);
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		if (_type == EStoryActionInOut.Out)
		{
			return;
		}
		GameObject speakerPoint = ui.GetSpeakerPoint(_startPoint);
		GameObject speakerPoint2 = ui.GetSpeakerPoint(_endPoint);
		Vector3 position = speakerPoint.transform.position + _startShifting;
		position.z = root.transform.position.z;
		root.transform.position = position;
		Vector3 endValue = speakerPoint2.transform.position + _endShifting;
		endValue.z = root.transform.position.z;
		await DOTween.To(() => root ? root.transform.position : Vector3.zero, (Vector3 x) =>
		{
			if ((bool)root)
			{
				root.transform.position = new Vector3(x.x, x.y, root.transform.position.z);
			}
		}, endValue, _duration).PlayAsync(cancel);
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		if (_type == EStoryActionInOut.In)
		{
			return;
		}
		GameObject speakerPoint = ui.GetSpeakerPoint(_startPoint);
		GameObject speakerPoint2 = ui.GetSpeakerPoint(_endPoint);
		Vector3 position = speakerPoint.transform.position + _startShifting;
		position.z = root.transform.position.z;
		root.transform.position = position;
		Vector3 endValue = speakerPoint2.transform.position + _endShifting;
		endValue.z = root.transform.position.z;
		await DOTween.To(() => root ? root.transform.position : Vector3.zero, (Vector3 x) =>
		{
			if ((bool)root)
			{
				root.transform.position = new Vector3(x.x, x.y, root.transform.position.z);
			}
		}, endValue, _duration).PlayAsync(cancel);
	}

	public override void OnReset()
	{
		base.OnReset();
		_type = EStoryActionInOut.In;
		_duration = 0f;
		_startPoint = 0;
		_startShifting = default;
		_endPoint = 0;
		_endShifting = default;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
