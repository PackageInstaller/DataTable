using CSnap.Core;
using CustomGamePlay;
using DG.Tweening;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class GuideTouchPanelController : MonoBehaviour
{
	public GameObject goLeft;

	public GameObject goRight;

	public GameObject goNeedle;

	public float Duration = 1f;

	public float DelayBetweenLoops;

	private static readonly Vector2 leftPos = new Vector2(-90f, 0f);

	private static readonly Vector2 rightPos = new Vector2(90f, 0f);

	private static readonly Vector2 upPos = new Vector2(0f, 90f);

	private static readonly Vector2 downPos = new Vector2(0f, -90f);

	private GuideTouchDirect arrowDirect;

	private Sequence moveSequence;

	private PlayerAimViewComponent _playerAimViewComponent;

	private float _startRotationY;

	private float rotateTargetY;

	public bool StartUpdate;

	public void Update()
	{
		if (_playerAimViewComponent != null)
		{
			CalcAngle();
		}
	}

	private void CalcAngle(bool force = false)
	{
		_startRotationY = NormalizeAngle(_playerAimViewComponent.LogicAimRotation.y);
		GuideTouchDirect guideTouchDirect = ((Mathf.DeltaAngle(_startRotationY, rotateTargetY) > 0f) ? GuideTouchDirect.Right : GuideTouchDirect.Left);
		if ((arrowDirect != guideTouchDirect) | force)
		{
			arrowDirect = guideTouchDirect;
			RefreshStatus();
		}
	}

	public void Init(float targetY)
	{
		StartUpdate = true;
		rotateTargetY = targetY;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				_playerAimViewComponent = entity.GetComponent<PlayerAimViewComponent, Game>();
				CalcAngle(force: true);
			}
		}
	}

	private void RefreshStatus()
	{
		UIUtils.SetActive(goLeft, arrowDirect == GuideTouchDirect.Left);
		UIUtils.SetActive(goRight, arrowDirect == GuideTouchDirect.Right);
		RectTransform rect = goNeedle.GetComponent<RectTransform>();
		Vector2 startPosition;
		Vector2 endValue;
		switch (arrowDirect)
		{
		default:
			return;
		case GuideTouchDirect.Left:
			startPosition = rightPos;
			endValue = leftPos;
			break;
		case GuideTouchDirect.Right:
			startPosition = leftPos;
			endValue = rightPos;
			break;
		case GuideTouchDirect.Up:
			startPosition = downPos;
			endValue = upPos;
			break;
		case GuideTouchDirect.Down:
			startPosition = upPos;
			endValue = downPos;
			break;
		}
		if (moveSequence != null && moveSequence.IsActive())
		{
			moveSequence.Kill();
		}
		rect.anchoredPosition = startPosition;
		moveSequence = DOTween.Sequence();
		moveSequence.Append(rect.DOAnchorPos(endValue, Duration).SetEase(Ease.OutQuad));
		moveSequence.AppendCallback(() =>
		{
			rect.anchoredPosition = startPosition;
		});
		moveSequence.AppendInterval(DelayBetweenLoops);
		moveSequence.SetLoops(-1, LoopType.Restart);
	}

	public void StopMovement()
	{
		StartUpdate = false;
		if (moveSequence != null && moveSequence.IsActive())
		{
			moveSequence.Kill();
		}
	}

	public void Disable()
	{
		StopMovement();
		_playerAimViewComponent = null;
	}

	private float NormalizeAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}
}
