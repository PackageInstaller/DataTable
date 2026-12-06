using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Lobby.World.Furniture.InteractDoor;

[Serializable]
public class TweenDoorAnim
{
	public Vector3 StartPos;

	public Vector3 EndPos;

	public float Duration = 0.3f;

	public Ease Ease = Ease.Linear;

	public Transform Transform;

	private TweenerCore<Vector3, Vector3, VectorOptions> _doLocalMove;

	private TweenCallback onCompleteCallback;

	private void LPGHBBNLIFA()
	{
		Transform.localPosition = StartPos;
		_doLocalMove = Transform.DOLocalMove(EndPos, Duration);
		_doLocalMove.SetEase(Ease);
		_doLocalMove.SetAutoKill(autoKillOnCompletion: false);
		_doLocalMove.Pause();
		TweenerCore<Vector3, Vector3, VectorOptions> doLocalMove = _doLocalMove;
		doLocalMove.onStepComplete = (TweenCallback)Delegate.Combine(doLocalMove.onStepComplete, new TweenCallback(LCJPHCHEHGO));
	}

	public void JGKLGBBEHLE(TweenCallback NBMEINEPCOJ = null)
	{
		if (!(Transform == null))
		{
			if (_doLocalMove == null)
			{
				LPGHBBNLIFA();
			}
			onCompleteCallback = NBMEINEPCOJ;
			_doLocalMove.PlayBackwards();
		}
	}

	public void KMAEJMCOBHJ()
	{
		Transform.localPosition = StartPos;
		Transform.DOLocalMove(EndPos, Duration).SetEase(Ease);
	}

	public void JDBONNOJLGD(TweenCallback NBMEINEPCOJ = null)
	{
		if (!(Transform == null))
		{
			if (_doLocalMove == null)
			{
				LPGHBBNLIFA();
			}
			onCompleteCallback = NBMEINEPCOJ;
			_doLocalMove.PlayForward();
		}
	}

	private void LCJPHCHEHGO()
	{
		if (onCompleteCallback != null)
		{
			onCompleteCallback();
			onCompleteCallback = null;
		}
	}
}
