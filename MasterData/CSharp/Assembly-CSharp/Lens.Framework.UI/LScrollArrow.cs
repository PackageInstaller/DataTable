using System;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LScrollArrow : MonoBehaviour
{
	[SerializeField]
	public GameObject start;

	[SerializeField]
	public GameObject end;

	[FormerlySerializedAs("yScrollRect")]
	[FormerlySerializedAs("scrollRect")]
	[SerializeField]
	public LScrollRect lScrollRect;

	[SerializeField]
	public ScrollRect uScrollRect;

	private Action<bool, Action> startAction;

	private Action<bool, Action> endAction;

	private bool startLastState;

	private bool endLastState;

	private bool stateInit;

	private void Awake()
	{
		if (lScrollRect == null)
		{
			lScrollRect = gameObject.GetComponentInParent<LScrollRect>();
		}
		if (uScrollRect == null)
		{
			uScrollRect = gameObject.GetComponentInParent<ScrollRect>();
		}
		OnScroll(Vector2.zero);
	}

	private void OnEnable()
	{
		if ((bool)lScrollRect)
		{
			lScrollRect.onValueChanged.AddListener(OnScroll);
		}
		if ((bool)uScrollRect)
		{
			uScrollRect.onValueChanged.AddListener(OnScroll);
		}
		stateInit = false;
		OnScroll(Vector2.zero);
	}

	private void OnDisable()
	{
		if ((bool)lScrollRect)
		{
			lScrollRect.onValueChanged.RemoveListener(OnScroll);
		}
		if ((bool)uScrollRect)
		{
			uScrollRect.onValueChanged.RemoveListener(OnScroll);
		}
	}

	public void OnSetAction(Action<bool, Action> _startAction, Action<bool, Action> _endAction)
	{
		startAction = _startAction;
		endAction = _endAction;
	}

	public void OnScroll(Vector2 change)
	{
		if (lScrollRect != null)
		{
			if (!lScrollRect.scrollingNeeded)
			{
				start.SetActive(value: false);
				end.SetActive(value: false);
			}
			else
			{
				float value = lScrollRect.normalizedPosition.get_Item((int)lScrollRect.direction);
				OnSetArrowState(value);
			}
		}
		else
		{
			if (!(uScrollRect != null))
			{
				return;
			}
			RectTransform rectTransform = ((uScrollRect.viewport != null) ? uScrollRect.viewport : ((RectTransform)uScrollRect.transform));
			if (uScrollRect.content == null || rectTransform == null)
			{
				start.SetActive(value: false);
				end.SetActive(value: false);
				return;
			}
			RectTransform content = uScrollRect.content;
			bool flag = uScrollRect.vertical && content.rect.height * content.lossyScale.y > rectTransform.rect.height * rectTransform.lossyScale.y + 0.01f;
			bool flag2 = uScrollRect.horizontal && content.rect.width * content.lossyScale.x > rectTransform.rect.width * rectTransform.lossyScale.x + 0.01f;
			if (!(flag | flag2))
			{
				start.SetActive(value: false);
				end.SetActive(value: false);
			}
			else
			{
				float value2 = (flag ? uScrollRect.verticalNormalizedPosition : uScrollRect.horizontalNormalizedPosition);
				OnSetArrowState(value2);
			}
		}
	}

	private void OnSetArrowState(float value)
	{
		bool flag = value > 0f;
		bool flag2 = value < 1f;
		if (startAction != null)
		{
			if (!stateInit)
			{
				start.ActiveTrans(flag2);
			}
			else if (startLastState != flag2)
			{
				onSetStartNodeState(flag2);
			}
		}
		else
		{
			start.ActiveTrans(flag2);
		}
		if (endAction != null)
		{
			if (!stateInit)
			{
				end.ActiveTrans(flag);
			}
			else if (endLastState != flag)
			{
				onSetEndNodeState(flag);
			}
		}
		else
		{
			end.SetActive(flag);
		}
		stateInit = true;
	}

	private void onSetEndNodeState(bool state)
	{
		end.ActiveTrans(isActive: true);
		endAction(state, () =>
		{
			end.SetActive(state);
		});
		endLastState = state;
	}

	private void onSetStartNodeState(bool state)
	{
		start.ActiveTrans(isActive: true);
		startAction(state, () =>
		{
			start.SetActive(state);
		});
		startLastState = state;
	}
}
