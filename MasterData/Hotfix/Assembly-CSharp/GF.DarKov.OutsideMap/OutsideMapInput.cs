using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GF.DarKov.OutsideMap;

public sealed class OutsideMapInput : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IScrollHandler, IPointerDownHandler, IPointerUpHandler, IInitializePotentialDragHandler
{
	[Tooltip("地图补足视口后，每侧额外拖动余量（UI 单位）。运行时修改立即生效；关闭页面后不保存。")]
	[SerializeField]
	[Range(0f, 600f)]
	private float _scrollPadding = 100f;

	internal Action<Vector2, Vector2, Camera> ABBPJDGKBJH;

	internal Action<float> CPKMPFHDBDO;

	internal Action<float> HKECNELAPPM;

	internal Action OKLKJLAPMGP;

	internal Action GKJPMNAEEOP;

	private readonly HashSet<int> EBJOADOEBLC = new HashSet<int>();

	private float OPCCJHJLKPE;

	internal float NNKANAIHFAK => Mathf.Max(0f, _scrollPadding);

	public void OnInitializePotentialDrag(PointerEventData DMLAAAJAFLL)
	{
		DMLAAAJAFLL.useDragThreshold = true;
	}

	public void OnDrag(PointerEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.button == PointerEventData.InputButton.Left && Input.touchCount <= 1)
		{
			ABBPJDGKBJH?.Invoke(DMLAAAJAFLL.position - DMLAAAJAFLL.delta, DMLAAAJAFLL.position, DMLAAAJAFLL.pressEventCamera);
		}
	}

	private void OnDisable()
	{
		EBJOADOEBLC.Clear();
		OPCCJHJLKPE = 0f;
		GKJPMNAEEOP?.Invoke();
	}

	public void OnBeginDrag(PointerEventData DMLAAAJAFLL)
	{
		GetComponent<ScrollRect>()?.OnEndDrag(DMLAAAJAFLL);
	}

	public void OnPointerDown(PointerEventData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.button == PointerEventData.InputButton.Left)
		{
			EBJOADOEBLC.Add(DMLAAAJAFLL.pointerId);
		}
	}

	public void OnScroll(PointerEventData DMLAAAJAFLL)
	{
		CPKMPFHDBDO?.Invoke(DMLAAAJAFLL.scrollDelta.y);
	}

	public void OnPointerUp(PointerEventData DMLAAAJAFLL)
	{
		EBJOADOEBLC.Remove(DMLAAAJAFLL.pointerId);
		OPCCJHJLKPE = 0f;
	}

	private void Update()
	{
		OKLKJLAPMGP?.Invoke();
		if (Input.touchCount != 2)
		{
			OPCCJHJLKPE = 0f;
			return;
		}
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled || touch2.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Canceled)
		{
			OPCCJHJLKPE = 0f;
			return;
		}
		if (!EBJOADOEBLC.Contains(touch.fingerId) || !EBJOADOEBLC.Contains(touch2.fingerId))
		{
			OPCCJHJLKPE = 0f;
			return;
		}
		float num = Vector2.Distance(touch.position, touch2.position);
		if (OPCCJHJLKPE > 0.01f && num > 0.01f)
		{
			HKECNELAPPM?.Invoke(num / OPCCJHJLKPE);
		}
		OPCCJHJLKPE = num;
	}
}
