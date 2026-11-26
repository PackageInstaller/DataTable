using System;
using DG.Tweening;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
public class LScrollListViewSampleAnim : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IDisposable
{
	public class ListEventInt : UnityEvent<int>
	{
	}

	private float curVelocity;

	[Header("拖动动画配置")]
	public float _ExRange = 35f;

	public float _Damping = 20f;

	public float _Force = 1f;

	public float _StopDistance = 72.5f;

	public float _StopSpeed = 30f;

	public Transform _OriTarget;

	public float _VelocityMax = 1000f;

	private bool isOnDrag;

	public float _Speed = 1f;

	public float _ItemWidth = 145f;

	public float _ShowAnimDelay = 0.5f;

	public bool isStopTrigger;

	public float _StopAinmSpeed = 2f;

	public float _StopAinmIndex = 0.5f;

	public LScrollListViewSampleAnim m_bindList;

	private int _ItemNums;

	private float totalWidth;

	private Vector3 lastPosition;

	private float deltaX;

	private bool isDataDirty = true;

	private Vector3 targetPos;

	private LScrollListItemView[] items;

	private int curIndex;

	private float lastTime;

	private bool curShow;

	private bool stopped = true;

	private bool dispose;

	[Header("点击动画配置")]
	public float clickAnimDuring = 0.33f;

	private bool onClickAnim;

	public Camera uiCamera;

	private Sequence _sequence;

	public ListEventInt OnSelectCallback = new ListEventInt();

	[Header("界面刷新配置")]
	public Animation contentFreshAnim;

	public string contentInitAnim;

	public string contentHideAnim;

	public string contentShowAnim;

	[Header("背景随动配置")]
	public Transform _BGTransform;

	public float _MaxBgOffset = 100f;

	public LScrollListItemView[] _OffsetNoticeItems;

	public Transform _BGVelocityTransform;

	public float _MaxVelocityOffset = 100f;

	public float _BgVelocityFactor = 1f;

	public float _BgVelocityDampTime = 0.2f;

	private float _BgVelocity;

	public LScrollListItemView _BgVelocityItem;

	private Vector3 inputPos;

	private Vector3 curPos;

	private Vector3 bgPos;

	public Action<PointerEventData> mOnBeginDragActionWithData;

	public Action<PointerEventData> mOnDragingActionWithData;

	public Action<PointerEventData> mOnEndDragActionWithData;

	public void UpdateScrollListData()
	{
		uiCamera = ((CameraManager.uiCamera != null) ? CameraManager.uiCamera : GameObject.Find("[UI Camera]").GetComponent<Camera>());
		items = GetComponentsInChildren<LScrollListItemView>();
		_ItemNums = items.Length;
		if (_ItemNums > 0)
		{
			totalWidth = (float)(_ItemNums - 1) * _ItemWidth;
			if (curIndex < 0)
			{
				curIndex = 0;
			}
		}
	}

	public void UpdateItemNums(bool includeInactive = false)
	{
		items = GetComponentsInChildren<LScrollListItemView>(includeInactive);
		_ItemNums = items.Length;
		if (_ItemNums > 0)
		{
			totalWidth = (float)(_ItemNums - 1) * _ItemWidth;
			if (curIndex < 0)
			{
				curIndex = 0;
			}
		}
	}

	private void OnEnable()
	{
		UpdateScrollListData();
		InitWithIndex((curIndex >= 0) ? curIndex : 0);
	}

	private void OnDisable()
	{
		Reset();
	}

	private void Reset()
	{
		if (curIndex != -1 && curShow)
		{
			items[curIndex].Init(isBig: false);
			if (contentFreshAnim != null)
			{
				contentFreshAnim.Stop();
				contentFreshAnim.Play(contentInitAnim);
			}
		}
		curIndex = -1;
		curShow = false;
		onClickAnim = false;
	}

	public void SetIndex(int i)
	{
		if (i >= 0 && i < _ItemNums && !onClickAnim && i != curIndex)
		{
			Vector3 localPosition = _OriTarget.localPosition;
			localPosition.x = (float)(-i) * _ItemWidth;
			onClickAnim = true;
			curVelocity = 0f;
			stopped = true;
			isOnDrag = false;
			if (_sequence != null)
			{
				_sequence.Kill();
			}
			_sequence = DOTween.Sequence();
			_sequence.Append(_OriTarget.DOLocalMove(localPosition, clickAnimDuring).SetEase(Ease.OutQuint));
			_sequence.Join(DOTween.To((float v) =>
			{
			}, 0f, 0f, clickAnimDuring / 2f).OnComplete(() =>
			{
				UIContentShow();
			}));
			_sequence.OnComplete(ClickAnimFinish);
			_sequence.Play();
		}
	}

	public int GetCurIndex()
	{
		return curIndex;
	}

	public void StopToIndex(int i)
	{
		_ = curIndex;
		if (i >= 0 && i < _ItemNums)
		{
			Vector3 localPosition = _OriTarget.localPosition;
			localPosition.x = (float)(-i) * _ItemWidth;
			onClickAnim = true;
			curVelocity = 0f;
			stopped = true;
			isOnDrag = false;
			if (_sequence != null)
			{
				_sequence.Kill();
			}
			_sequence = DOTween.Sequence();
			_sequence.Append(_OriTarget.DOLocalMove(localPosition, clickAnimDuring).SetEase(Ease.OutQuad));
			_sequence.OnComplete(ClickAnimFinish);
			_sequence.Play();
		}
	}

	private void InterruptAnim()
	{
		if (_sequence.IsPlaying())
		{
			stopped = false;
		}
		if (_sequence != null)
		{
			_sequence.Kill();
		}
		onClickAnim = false;
	}

	private void ClickAnimFinish()
	{
		onClickAnim = false;
	}

	public void InitWithIndex(int i)
	{
		if (i >= 0 && i < _ItemNums)
		{
			Reset();
			Vector3 localPosition = _OriTarget.localPosition;
			localPosition.x = (float)(-i) * _ItemWidth;
			_OriTarget.localPosition = localPosition;
			onClickAnim = true;
			curVelocity = 0f;
			stopped = true;
			isOnDrag = false;
			curIndex = i;
			onClickAnim = false;
		}
	}

	private void UIContentShow()
	{
		OnSelectCallback?.Invoke(curIndex);
		if (contentFreshAnim != null)
		{
			contentFreshAnim.Stop();
			contentFreshAnim.Play(contentShowAnim);
		}
		curShow = true;
	}

	private void UIContentHide()
	{
		if (contentFreshAnim != null)
		{
			contentFreshAnim.Stop();
			contentFreshAnim.Play(contentHideAnim);
		}
		curShow = false;
	}

	private void SetInputVector(float x, float y, float z)
	{
		inputPos.x = x;
		inputPos.y = y;
		inputPos.z = 100f;
	}

	private void Update()
	{
		if (isOnDrag)
		{
			stopped = false;
			SetInputVector(Input.mousePosition.x, Input.mousePosition.y, 100f);
			if (isDataDirty)
			{
				lastPosition = uiCamera.ScreenToWorldPoint(inputPos);
				isDataDirty = false;
				return;
			}
			curPos = uiCamera.ScreenToWorldPoint(inputPos);
			curPos -= lastPosition;
			deltaX = (_OriTarget.worldToLocalMatrix * curPos).x;
			lastPosition = uiCamera.ScreenToWorldPoint(inputPos);
			curVelocity = deltaX / Time.deltaTime * _Speed;
			if (_OriTarget.localPosition.x > 0f)
			{
				float num = 0f - _OriTarget.localPosition.x;
				curVelocity += _Force * num * 1f;
			}
			else if (_OriTarget.localPosition.x < 0f - totalWidth)
			{
				float num = 0f - _OriTarget.localPosition.x - totalWidth;
				curVelocity += _Force * num * 1f;
			}
			else
			{
				float num2 = 0f - (_OriTarget.localPosition.x + deltaX) + _StopDistance;
				int num3 = (int)(num2 / _ItemWidth);
				_ = num2 % _ItemWidth;
				if (num3 >= 0 && num2 >= 0f && num3 < _ItemNums)
				{
					if (curIndex != num3)
					{
						if (curShow)
						{
							UIContentHide();
						}
						curIndex = num3;
						lastTime = 0f;
					}
					else
					{
						lastTime += Time.deltaTime;
						if (lastTime >= _ShowAnimDelay && !curShow)
						{
							UIContentShow();
						}
					}
				}
			}
			targetPos = _OriTarget.localPosition;
			targetPos.x += curVelocity * Time.deltaTime;
			targetPos.x = Mathf.Min(_ExRange, targetPos.x);
			targetPos.x = Mathf.Max(0f - totalWidth - _ExRange, targetPos.x);
			_OriTarget.localPosition = targetPos;
		}
		else
		{
			if (!stopped)
			{
				if (_OriTarget.localPosition.x >= _ExRange || _OriTarget.localPosition.x <= 0f - totalWidth - _ExRange)
				{
					curVelocity = 0f;
				}
				float num4 = 0f - (_OriTarget.localPosition.x + curVelocity * Time.deltaTime) + _StopDistance;
				int num5 = (int)(num4 / _ItemWidth);
				float num6 = num4 % _ItemWidth;
				if (num4 < 0f)
				{
					curVelocity -= _Force * _StopSpeed * 3f;
				}
				if (num5 >= _ItemNums)
				{
					curVelocity += _Force * _StopSpeed * 3f;
				}
				if (num5 >= 0 && num4 >= 0f && num5 < _ItemNums)
				{
					if (num6 <= _StopDistance && num6 >= 0f)
					{
						if (curVelocity > 0f)
						{
							curVelocity = Mathf.Max(curVelocity - _Force * _StopSpeed, 0f);
						}
						else
						{
							curVelocity -= _Force * _StopSpeed;
						}
					}
					else if (num6 <= 2f * _StopDistance && num6 >= _StopDistance)
					{
						if (curVelocity >= 0f)
						{
							curVelocity += _Force * _StopSpeed;
						}
						else
						{
							curVelocity = Mathf.Min(curVelocity + _Force * _StopSpeed, 0f);
						}
					}
					if (curVelocity > _Damping)
					{
						curVelocity -= _Damping;
					}
					else if (curVelocity < 0f - _Damping)
					{
						curVelocity += _Damping;
					}
					else
					{
						curVelocity = 0f;
					}
					if (Mathf.Abs(num6 - _StopDistance) <= _StopDistance / 5f && Mathf.Abs(curVelocity) <= _Force * _StopSpeed)
					{
						StopToIndex(num5);
					}
				}
			}
			if (!stopped)
			{
				curVelocity = Mathf.Max(curVelocity, 0f - _VelocityMax);
				curVelocity = Mathf.Min(curVelocity, _VelocityMax);
				targetPos = _OriTarget.localPosition;
				targetPos.x += _Speed * curVelocity * Time.deltaTime;
				targetPos.x = Mathf.Min(_ExRange, targetPos.x);
				targetPos.x = Mathf.Max(0f - totalWidth - _ExRange, targetPos.x);
				_OriTarget.localPosition = targetPos;
			}
		}
		_ = onClickAnim;
		float num7 = 0f - _OriTarget.localPosition.x + _StopDistance;
		int num8 = (int)(num7 / _ItemWidth);
		if (num8 >= 0 && num7 >= 0f && num8 < _ItemNums)
		{
			if (curIndex != num8)
			{
				if (curShow)
				{
					UIContentHide();
				}
				curIndex = num8;
				lastTime = 0f;
			}
			else
			{
				lastTime += Time.deltaTime;
				if (lastTime >= _ShowAnimDelay && !curShow)
				{
					UIContentShow();
				}
			}
		}
		else
		{
			if (curShow)
			{
				UIContentHide();
			}
			curIndex = -1;
			lastTime = 0f;
		}
		float num9 = num7 / _ItemWidth - 0.5f;
		if (isStopTrigger && m_bindList != null)
		{
			if (m_bindList.stopped && curVelocity <= _StopAinmSpeed)
			{
				SetCellWithIndex(num9);
			}
			else
			{
				SetCellWithIndex(_StopAinmIndex);
			}
		}
		else
		{
			SetCellWithIndex(num9);
		}
		if (_BGTransform != null)
		{
			bgPos = _BGTransform.localPosition;
			num9 += 0.5f;
			bgPos.x = Mathf.Lerp(0f - _MaxBgOffset, _MaxBgOffset, num9 / (float)(items.Length + 1));
			_BGTransform.localPosition = bgPos;
		}
		if (_OffsetNoticeItems != null && _OffsetNoticeItems.Length != 0)
		{
			float index = Mathf.Lerp(0f, 1f, num9 / (float)(items.Length + 1));
			LScrollListItemView[] offsetNoticeItems = _OffsetNoticeItems;
			for (int i = 0; i < offsetNoticeItems.Length; i++)
			{
				offsetNoticeItems[i].Set(index);
			}
			_BgVelocityItem?.Set(Mathf.Abs(bgPos.x) / _MaxVelocityOffset);
		}
		if (_BGVelocityTransform != null)
		{
			bgPos = _BGVelocityTransform.localPosition;
			float target = Mathf.Clamp(curVelocity * _BgVelocityFactor, 0f - _MaxVelocityOffset, _MaxVelocityOffset);
			bgPos.x = Mathf.SmoothDamp(bgPos.x, target, ref _BgVelocity, _BgVelocityDampTime);
			_BGVelocityTransform.localPosition = bgPos;
			_BgVelocityItem?.Set(Mathf.Abs(bgPos.x) / _MaxVelocityOffset);
		}
	}

	private void SetCellWithIndex(float index)
	{
		for (int i = 0; i < items.Length; i++)
		{
			items[i].Set(index - (float)i);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (items.Length >= 2)
		{
			if (onClickAnim)
			{
				InterruptAnim();
			}
			isOnDrag = true;
			isDataDirty = true;
			mOnBeginDragActionWithData?.Invoke(eventData);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		isOnDrag = false;
		isDataDirty = true;
		mOnEndDragActionWithData?.Invoke(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		mOnDragingActionWithData?.Invoke(eventData);
	}

	public void Dispose()
	{
		_sequence.Kill();
	}
}
