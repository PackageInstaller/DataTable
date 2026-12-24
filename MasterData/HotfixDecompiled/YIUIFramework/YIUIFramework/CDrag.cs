namespace YIUIFramework
{
	[AddComponentMenu("YIUI/CDrag")]
	public class CDrag : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		private bool canDrag = true;

		[SerializeField]
		private bool dragInCenter;

		private Vector3 offset;

		private Camera canvasCamera;

		[SerializeField]
		private bool enableScaleZoom;

		[SerializeField]
		private float zoomFactor;

		private bool isApplyScaleZoom;

		private Vector3 originScale;

		private LoopScrollRect parentScrollRect;

		private bool canScroll = true;

		public bool CanDrag
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1482))
				{
					return WrappersManagerImpl.GetPatch(1482).__Gen_Wrap_21(this);
				}
				return canDrag;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1483))
				{
					WrappersManagerImpl.GetPatch(1483).__Gen_Wrap_22(this, value);
				}
				else if (canDrag != value)
				{
					canDrag = value;
				}
			}
		}

		public event Action onBeginDragEvent;

		public event Action<Vector3> onDragEvent;

		public event Action onEndDragEvent;

		public void DragChangeScale()
		{
			if (WrappersManagerImpl.IsPatched(1484))
			{
				WrappersManagerImpl.GetPatch(1484).__Gen_Wrap_11(this);
			}
			else if (dragInCenter && enableScaleZoom && !isApplyScaleZoom)
			{
				if (originScale == Vector3.zero)
				{
					originScale = transform.localScale;
				}
				isApplyScaleZoom = true;
				Vector3 localScale = originScale * (1f + zoomFactor);
				transform.localScale = localScale;
			}
		}

		public void DragReleaseResetScale()
		{
			if (WrappersManagerImpl.IsPatched(1485))
			{
				WrappersManagerImpl.GetPatch(1485).__Gen_Wrap_11(this);
			}
			else if (dragInCenter && enableScaleZoom && isApplyScaleZoom)
			{
				isApplyScaleZoom = false;
				transform.localScale = originScale;
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1486))
			{
				WrappersManagerImpl.GetPatch(1486).__Gen_Wrap_11(this);
			}
			else
			{
				canvasCamera = Singleton<PanelMgr>.Inst.UICamera;
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(1487))
			{
				WrappersManagerImpl.GetPatch(1487).__Gen_Wrap_11(this);
			}
		}

		public void SetCanScroll(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1488))
			{
				WrappersManagerImpl.GetPatch(1488).__Gen_Wrap_22(this, value);
			}
			else
			{
				canScroll = value;
			}
		}

		public void SetScrollRect(LoopScrollRect rect)
		{
			if (WrappersManagerImpl.IsPatched(1489))
			{
				WrappersManagerImpl.GetPatch(1489).__Gen_Wrap_12(this, rect);
			}
			else
			{
				parentScrollRect = rect;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1490))
			{
				WrappersManagerImpl.GetPatch(1490).__Gen_Wrap_12(this, eventData);
			}
			else
			{
				if (eventData.button != PointerEventData.InputButton.Left)
				{
					return;
				}
				if (parentScrollRect != null && canScroll)
				{
					parentScrollRect.OnBeginDrag(eventData);
				}
				if (CanDrag)
				{
					DragChangeScale();
					Vector3 vector = canvasCamera.ScreenToWorldPoint(eventData.position);
					if (!dragInCenter)
					{
						offset = transform.position - new Vector3(vector.x, vector.y, transform.position.z);
					}
					onBeginDragEvent?.Invoke();
				}
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1491))
			{
				WrappersManagerImpl.GetPatch(1491).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				if (parentScrollRect != null && canScroll)
				{
					parentScrollRect.OnDrag(eventData);
				}
				Vector3 vector = canvasCamera.ScreenToWorldPoint(eventData.position);
				Vector3 vector2 = (dragInCenter ? new Vector3(vector.x, vector.y, transform.position.z) : (new Vector3(vector.x, vector.y, transform.position.z) + offset));
				onDragEvent?.Invoke(vector2);
				if (CanDrag)
				{
					DragChangeScale();
					transform.position = vector2;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1492))
			{
				WrappersManagerImpl.GetPatch(1492).__Gen_Wrap_12(this, eventData);
			}
			else if (eventData.button == PointerEventData.InputButton.Left)
			{
				if (parentScrollRect != null && canScroll)
				{
					parentScrollRect.OnEndDrag(eventData);
				}
				DragReleaseResetScale();
				onEndDragEvent?.Invoke();
			}
		}
	}
}
