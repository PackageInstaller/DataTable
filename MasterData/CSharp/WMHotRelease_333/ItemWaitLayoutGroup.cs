using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemWaitLayoutGroup : HotBehaviour
{
	public enum LayoutDirection
	{
		Horizontal,
		Vertical
	}

	public ScrollRect ScrollRectCtrl;

	public RectTransform CanShowRectTransform;

	public LayoutDirection direction;

	public float spacing = 10f;

	public Vector2 Padding;

	public Vector2 ExceptSize;

	public bool delayLayout = true;

	public float ItemWaitTime;

	public bool OnDisableNeedReplay = true;

	public bool IsAllItemPlayAnim;

	public bool PlayAnimCanDrag;

	public bool NeedSetContentSize = true;

	private RectTransform contentRect;

	private List<RectTransform> childRectTransforms = new List<RectTransform>();

	private Coroutine _coroutine;

	private int _canShowItem = 1;

	private float _areaWidth;

	private float _areaHeight;

	private bool _defaultHor;

	private bool _defaultVer;

	private Vector2 childSize = Vector2.zero;

	private void OnEnable()
	{
		if (ItemWaitTime != 0f && _coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = StartCoroutine(ItemShowDelay());
		}
	}

	private void Awake()
	{
		contentRect = transform as RectTransform;
		if (!PlayAnimCanDrag && ScrollRectCtrl != null)
		{
			_defaultHor = ScrollRectCtrl.horizontal;
			_defaultVer = ScrollRectCtrl.vertical;
		}
	}

	public void RefreshItemPos()
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		childRectTransforms.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			RectTransform component = transform.GetChild(i).GetComponent<RectTransform>();
			if (component != null)
			{
				childRectTransforms.Add(component);
			}
		}
		if (delayLayout)
		{
			StartCoroutine(DelayedLayout());
		}
		else
		{
			Layout();
		}
	}

	private IEnumerator ItemShowDelay()
	{
		SetScrollRectDrag(canDrag: false);
		for (int i = 0; i < transform.childCount; i++)
		{
			if (i <= _canShowItem - 1)
			{
				transform.GetChild(i).gameObject.SetActive(value: false);
				try
				{
					transform.GetChild(i).gameObject.GetComponent<Animator>().enabled = false;
				}
				catch
				{
					Debug.LogWarning("Item未绑定Animator");
				}
			}
		}
		for (int j = 0; j < transform.childCount; j++)
		{
			if (j <= _canShowItem - 1)
			{
				transform.GetChild(j).gameObject.SetActive(value: true);
				try
				{
					transform.GetChild(j).gameObject.GetComponent<Animator>().enabled = true;
				}
				catch
				{
					Debug.LogWarning("Item未绑定Animator");
				}
				yield return new WaitForSeconds(ItemWaitTime);
			}
		}
		SetScrollRectDrag(canDrag: true);
		if (transform.childCount > 0)
		{
			float animLength = 0f;
			try
			{
				animLength = transform.GetChild(0).GetComponent<Animator>().GetCurrentAnimatorStateInfo(0)
					.length;
			}
			catch
			{
				Debug.LogWarning("Item未绑定Animator");
			}
			yield return new WaitForSeconds(animLength);
		}
		if (!OnDisableNeedReplay)
		{
			_coroutine = null;
		}
	}

	private IEnumerator DelayedLayout()
	{
		yield return null;
		Layout();
	}

	private void Layout()
	{
		childRectTransforms.Sort((RectTransform a, RectTransform b) => (direction == LayoutDirection.Horizontal) ? a.GetSiblingIndex().CompareTo(b.GetSiblingIndex()) : a.GetSiblingIndex().CompareTo(b.GetSiblingIndex()));
		Vector2 vector = new Vector2(Padding.x, Padding.y);
		foreach (RectTransform childRectTransform in childRectTransforms)
		{
			if (childRectTransform.gameObject.activeSelf)
			{
				childSize = childRectTransform.rect.size;
				if (direction == LayoutDirection.Horizontal)
				{
					childRectTransform.anchorMin = new Vector2(0f, 0.5f);
					childRectTransform.anchorMax = new Vector2(0f, 0.5f);
					childRectTransform.anchoredPosition = new Vector2(vector.x + childSize.x / 2f, vector.y);
					vector.x += childSize.x + spacing;
				}
				else
				{
					childRectTransform.anchorMin = new Vector2(0.5f, 1f);
					childRectTransform.anchorMax = new Vector2(0.5f, 1f);
					childRectTransform.anchoredPosition = new Vector2(vector.x, vector.y - childSize.y / 2f);
					vector.y -= childSize.y + spacing;
				}
			}
		}
		_areaWidth = CanShowRectTransform.rect.width;
		_areaHeight = CanShowRectTransform.rect.height;
		if (NeedSetContentSize)
		{
			if (direction == LayoutDirection.Horizontal)
			{
				Vector2 sizeDelta = new Vector2(Mathf.Max(vector.x + Padding.x + ExceptSize.x, _areaWidth), _areaHeight * (1f - contentRect.anchorMax.y + contentRect.anchorMin.y));
				contentRect.sizeDelta = sizeDelta;
			}
			else
			{
				Vector2 sizeDelta2 = new Vector2(_areaWidth * (1f - contentRect.anchorMax.x + contentRect.anchorMin.x), Mathf.Max(0f - vector.y + Padding.y + ExceptSize.y, _areaHeight));
				contentRect.sizeDelta = sizeDelta2;
			}
		}
		if (ItemWaitTime == 0f)
		{
			return;
		}
		if (!IsAllItemPlayAnim)
		{
			if (direction == LayoutDirection.Horizontal)
			{
				for (float num = Padding.x + childSize.x; num + spacing + childSize.x <= _areaWidth; num += spacing + childSize.x)
				{
					_canShowItem++;
				}
			}
			else
			{
				for (float num2 = Padding.y + childSize.y; num2 + spacing + childSize.y <= _areaHeight; num2 += spacing + childSize.y)
				{
					_canShowItem++;
				}
			}
			_canShowItem++;
		}
		else
		{
			_canShowItem = childRectTransforms.Count;
		}
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(ItemShowDelay());
	}

	private void SetScrollRectDrag(bool canDrag)
	{
		if (!(ScrollRectCtrl == null) && !PlayAnimCanDrag)
		{
			if (canDrag)
			{
				ScrollRectCtrl.horizontal = _defaultHor;
				ScrollRectCtrl.vertical = _defaultVer;
			}
			else
			{
				ScrollRectCtrl.horizontal = false;
				ScrollRectCtrl.vertical = false;
			}
		}
	}
}
