using Lens.Framework.Managers;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using YooAsset;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LDragButton", 38)]
public class LDragButton : LButton, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, ILDropZoneItem
{
	[SerializeField]
	public class ButtonDragEvent : UnityEvent2<Vector2>
	{
	}

	[SerializeField]
	public bool moveWithDrag;

	public bool moveSelf = true;

	public bool hideOnDrag;

	public bool blockRayCastWhenDrag;

	public bool dragCancelClick;

	private bool isDragging;

	[SerializeField]
	private int m_dropIndex;

	[SerializeField]
	private string m_dragBeginAudioEvent;

	[SerializeField]
	private string m_dragAudioEvent;

	[SerializeField]
	private string m_dragEndAudioEvent;

	private RectTransform m_Rectform;

	[SerializeField]
	private RectTransform m_DragObjParent;

	[SerializeField]
	private Canvas m_Canvas;

	private RectTransform m_CanvasRectTransform;

	public Vector2 KeepWindowInCanvas;

	private Vector2 m_localPoint;

	public CanvasGroup canvasGroup;

	public GameObject dragObj;

	[SerializeField]
	private ButtonDragEvent m_OnDrag = new ButtonDragEvent();

	[SerializeField]
	private ButtonDragEvent m_OnDragOut = new ButtonDragEvent();

	[SerializeField]
	private ButtonDragEvent m_OnDragBegin = new ButtonDragEvent();

	[SerializeField]
	private ButtonDragEvent m_OnDragEnd = new ButtonDragEvent();

	[SerializeField]
	private ButtonDragEvent m_OnDragOutEnd = new ButtonDragEvent();

	public RectTransform DragObjParent
	{
		get
		{
			return m_DragObjParent;
		}
		set
		{
			m_DragObjParent = value;
		}
	}

	public ButtonDragEvent onDrag
	{
		get
		{
			return m_OnDrag;
		}
		set
		{
			m_OnDrag = value;
		}
	}

	public ButtonDragEvent onDragOut
	{
		get
		{
			return m_OnDragOut;
		}
		set
		{
			m_OnDragOut = value;
		}
	}

	public ButtonDragEvent onDragBegin
	{
		get
		{
			return m_OnDragBegin;
		}
		set
		{
			m_OnDragBegin = value;
		}
	}

	public ButtonDragEvent onDragEnd
	{
		get
		{
			return m_OnDragEnd;
		}
		set
		{
			m_OnDragEnd = value;
		}
	}

	public ButtonDragEvent onDragOutEnd
	{
		get
		{
			return m_OnDragOutEnd;
		}
		set
		{
			m_OnDragOutEnd = value;
		}
	}

	public int DropIndex
	{
		get
		{
			return m_dropIndex;
		}
		set
		{
			m_dropIndex = value;
		}
	}

	protected override void Start()
	{
		base.Start();
		if (m_Canvas != null)
		{
			m_CanvasRectTransform = m_Canvas.GetComponent<RectTransform>();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!m_isInBtn)
		{
			onDragOut.Invoke(eventData.position);
		}
		onDrag.Invoke(eventData.position);
		if (!string.IsNullOrEmpty(m_dragAudioEvent))
		{
			LButton.playAudioProvider?.Invoke("buttonDragAudio", m_dragAudioEvent);
		}
		if (moveWithDrag && m_Rectform != null)
		{
			if (m_Canvas != null)
			{
				Vector3 vector = ScreenToCanvas(eventData.position) - ScreenToCanvas(eventData.position - eventData.delta);
				m_Rectform.localPosition += vector;
			}
			else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_DragObjParent, eventData.position, CameraManager.uiCamera, out m_localPoint))
			{
				m_Rectform.localPosition = m_localPoint;
			}
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		isDragging = true;
		onDragBegin.Invoke(eventData.position);
		if (!string.IsNullOrEmpty(m_dragBeginAudioEvent))
		{
			LButton.playAudioProvider?.Invoke("buttonDragBeginAudio", m_dragBeginAudioEvent);
		}
		if (blockRayCastWhenDrag && canvasGroup != null)
		{
			canvasGroup.blocksRaycasts = false;
		}
		if (!moveWithDrag)
		{
			return;
		}
		if (moveSelf)
		{
			m_Rectform = gameObject.GetComponent<RectTransform>();
			transform.SetParent(m_DragObjParent?.transform);
			return;
		}
		if (dragObj != null)
		{
			m_Rectform = dragObj.GetComponent<RectTransform>();
			dragObj.SetActive(value: true);
			dragObj.transform.SetParent(m_DragObjParent?.transform);
			return;
		}
		InstantiateHandle instantiateHandle = AzurAssets.Instantiate(gameObject, isAsync: false, m_DragObjParent?.transform);
		if (instantiateHandle.Result != null)
		{
			m_Rectform = instantiateHandle.Result.GetComponent<RectTransform>();
		}
	}

	public RectTransform GetDragRectForm()
	{
		return m_Rectform;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		isDragging = false;
		if (!m_isInBtn)
		{
			onDragOutEnd.Invoke(eventData.position);
		}
		onDragEnd.Invoke(eventData.position);
		if (!string.IsNullOrEmpty(m_dragEndAudioEvent))
		{
			LButton.playAudioProvider?.Invoke("buttonDragEndAudio", m_dragEndAudioEvent);
		}
		if (blockRayCastWhenDrag && canvasGroup != null)
		{
			canvasGroup.blocksRaycasts = true;
		}
		if (m_Rectform != null && !moveSelf)
		{
			if (dragObj != null)
			{
				dragObj.SetActive(value: false);
			}
			else if (m_Rectform.gameObject != null)
			{
				Object.Destroy(m_Rectform.gameObject);
			}
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (!dragCancelClick || !isDragging)
		{
			base.OnPointerClick(eventData);
		}
	}

	private Vector3 ScreenToCanvas(Vector3 screenPosition)
	{
		Vector2 sizeDelta = m_CanvasRectTransform.sizeDelta;
		Vector3 result;
		Vector2 vector;
		Vector2 vector2;
		if (m_Canvas.renderMode == RenderMode.ScreenSpaceOverlay || (m_Canvas.renderMode == RenderMode.ScreenSpaceCamera && m_Canvas.worldCamera == null))
		{
			result = screenPosition;
			vector = Vector2.zero;
			vector2 = sizeDelta;
		}
		else
		{
			Ray ray = m_Canvas.worldCamera.ScreenPointToRay(screenPosition);
			if (!new Plane(m_CanvasRectTransform.forward, m_CanvasRectTransform.position).Raycast(ray, out var enter))
			{
				return Vector3.zero;
			}
			Vector3 position = ray.origin + ray.direction * enter;
			result = m_CanvasRectTransform.InverseTransformPoint(position);
			vector = -Vector2.Scale(sizeDelta, m_CanvasRectTransform.pivot);
			vector2 = Vector2.Scale(sizeDelta, Vector2.one - m_CanvasRectTransform.pivot);
		}
		result.x = Mathf.Clamp(result.x, vector.x + KeepWindowInCanvas.x, vector2.x - KeepWindowInCanvas.x);
		result.y = Mathf.Clamp(result.y, vector.y + KeepWindowInCanvas.y, vector2.y - KeepWindowInCanvas.y);
		return result;
	}

	public new void ClearBindings()
	{
		m_OnDrag?.RemoveAllListeners();
		m_OnDragBegin?.RemoveAllListeners();
		m_OnDragEnd?.RemoveAllListeners();
		m_OnDragOut?.RemoveAllListeners();
		m_OnDragOutEnd?.RemoveAllListeners();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ClearBindings();
	}
}
