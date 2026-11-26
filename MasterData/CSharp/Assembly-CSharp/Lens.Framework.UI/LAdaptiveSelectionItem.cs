using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(PolygonCollider2D))]
public class LAdaptiveSelectionItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, ICanvasRaycastFilter
{
	[Header("Size")]
	[SerializeField]
	private float normalWidth = 160f;

	[SerializeField]
	private float selectedWidth = 240f;

	[SerializeField]
	private float normalHeight = 220f;

	[SerializeField]
	private float selectedHeight = 300f;

	[Header("Animation")]
	[SerializeField]
	private float animationDuration = 0.2f;

	[SerializeField]
	private AnimationCurve animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[FormerlySerializedAs("animationSpeed")]
	[SerializeField]
	[HideInInspector]
	private float legacyAnimationSpeed = -1f;

	[SerializeField]
	[HideInInspector]
	private bool migratedLegacyAnimationSpeed;

	[Header("Visual")]
	[SerializeField]
	private RectTransform animatedTarget;

	[SerializeField]
	private Vector3 normalScale = Vector3.one;

	[SerializeField]
	private Vector3 selectedScale = new Vector3(1.08f, 1.08f, 1f);

	[Header("Events")]
	[SerializeField]
	private UnityEvent onSelected;

	[SerializeField]
	private UnityEvent onDeselected;

	[SerializeField]
	private UnityEvent onHoverEnter;

	[SerializeField]
	private UnityEvent onHoverExit;

	private LAdaptiveSelectionGroup group;

	private RectTransform rectTransform;

	private PolygonCollider2D interactionCollider;

	private float currentProgress;

	private float targetProgress;

	private bool isSelected;

	private bool isHovered;

	public float CurrentWidth { get; private set; }

	public float CurrentHeight { get; private set; }

	public bool IsAnimating => !Mathf.Approximately(currentProgress, targetProgress);

	public float SetNormalWidth
	{
		set
		{
			normalWidth = value;
			if (rectTransform != null && animatedTarget != null)
			{
				ApplyState(forceRebuild: true);
			}
		}
	}

	public float GetSelectWidth => selectedWidth;

	private void Awake()
	{
		MigrateLegacyAnimationSpeedIfNeeded();
		rectTransform = GetComponent<RectTransform>();
		interactionCollider = GetComponent<PolygonCollider2D>();
		InitializeRectTransform(rectTransform, resetAnchoredPosition: true);
		if (animatedTarget == null)
		{
			animatedTarget = rectTransform;
		}
		if (animatedTarget != null)
		{
			InitializeRectTransform(animatedTarget, animatedTarget == rectTransform);
		}
		ApplyState(forceRebuild: true);
	}

	private void OnValidate()
	{
		MigrateLegacyAnimationSpeedIfNeeded();
		animationDuration = Mathf.Max(0.01f, animationDuration);
		if (interactionCollider == null)
		{
			interactionCollider = GetComponent<PolygonCollider2D>();
		}
	}

	private void OnEnable()
	{
		if (group == null && transform.parent != null)
		{
			group = transform.parent.GetComponent<LAdaptiveSelectionGroup>();
		}
		if (group != null)
		{
			group.RegisterItem(this);
		}
	}

	private void OnDisable()
	{
		if (isHovered)
		{
			isHovered = false;
			onHoverExit?.Invoke();
		}
		if (group != null)
		{
			group.UnregisterItem(this);
		}
	}

	private void Update()
	{
		if (!Mathf.Approximately(currentProgress, targetProgress))
		{
			if (animationDuration <= 0f)
			{
				currentProgress = targetProgress;
			}
			else
			{
				currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, Time.unscaledDeltaTime / animationDuration);
			}
			ApplyState(forceRebuild: false);
			if (group != null)
			{
				group.MarkLayoutDirty();
			}
		}
	}

	public void BindGroup(LAdaptiveSelectionGroup selectionGroup)
	{
		group = selectionGroup;
	}

	public void RegisterOnSelected(UnityAction callback)
	{
		onSelected?.AddListener(callback);
	}

	public void UnregisterOnSelected(UnityAction callback)
	{
		onSelected?.RemoveListener(callback);
	}

	public void RegisterOnDeselected(UnityAction callback)
	{
		onDeselected?.AddListener(callback);
	}

	public void UnregisterOnDeselected(UnityAction callback)
	{
		onDeselected?.RemoveListener(callback);
	}

	public void RegisterOnHoverEnter(UnityAction callback)
	{
		onHoverEnter?.AddListener(callback);
	}

	public void UnregisterOnHoverEnter(UnityAction callback)
	{
		onHoverEnter?.RemoveListener(callback);
	}

	public void RegisterOnHoverExit(UnityAction callback)
	{
		onHoverExit?.AddListener(callback);
	}

	public void UnregisterOnHoverExit(UnityAction callback)
	{
		onHoverExit?.RemoveListener(callback);
	}

	public void SetSelected(bool isSelected, bool immediate)
	{
		bool flag = this.isSelected != isSelected;
		this.isSelected = isSelected;
		targetProgress = (isSelected ? 1f : 0f);
		if (immediate)
		{
			currentProgress = targetProgress;
		}
		ApplyState(immediate);
		if (flag)
		{
			if (isSelected)
			{
				onSelected?.Invoke();
			}
			else
			{
				onDeselected?.Invoke();
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (group != null && !group.ShouldIgnoreItemClick())
		{
			group.SelectItem(this);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!isHovered)
		{
			isHovered = true;
			onHoverEnter?.Invoke();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (isHovered)
		{
			isHovered = false;
			onHoverExit?.Invoke();
		}
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		if (interactionCollider == null || !interactionCollider.enabled || !interactionCollider.gameObject.activeInHierarchy)
		{
			return true;
		}
		if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, sp, eventCamera, out var worldPoint))
		{
			return false;
		}
		return interactionCollider.OverlapPoint(worldPoint);
	}

	private void ApplyState(bool forceRebuild)
	{
		float t = animationCurve.Evaluate(currentProgress);
		CurrentWidth = Mathf.Lerp(normalWidth, selectedWidth, t);
		CurrentHeight = Mathf.Lerp(normalHeight, selectedHeight, t);
		animatedTarget.localScale = Vector3.Lerp(normalScale, selectedScale, t);
		SetLayoutSize(CurrentWidth, CurrentHeight);
		if (group != null)
		{
			group.MarkLayoutDirty();
		}
	}

	public void SetLayoutPosition(Vector2 anchoredPosition)
	{
		rectTransform.anchoredPosition = anchoredPosition;
	}

	public Vector2 GetAnchoredPosition()
	{
		return rectTransform.anchoredPosition;
	}

	public float GetTargetWidthForLayout(bool selectedInLayout)
	{
		if (!selectedInLayout)
		{
			return normalWidth;
		}
		return selectedWidth;
	}

	public float GetNormalWidthForViewport()
	{
		return normalWidth;
	}

	public void SetLayoutSize(float width, float height)
	{
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
	}

	private void MigrateLegacyAnimationSpeedIfNeeded()
	{
		if (!migratedLegacyAnimationSpeed)
		{
			if (legacyAnimationSpeed > 0f)
			{
				animationDuration = 1f / legacyAnimationSpeed;
				legacyAnimationSpeed = -1f;
			}
			migratedLegacyAnimationSpeed = true;
		}
	}

	private void InitializeRectTransform(RectTransform target, bool resetAnchoredPosition)
	{
		target.anchorMin = new Vector2(0.5f, 0.5f);
		target.anchorMax = new Vector2(0.5f, 0.5f);
		target.pivot = new Vector2(0.5f, 0.5f);
		if (resetAnchoredPosition)
		{
			target.anchoredPosition = Vector2.zero;
		}
	}
}
