namespace VGame.ModelView.Profile.SceneProfiling
{
	public class SceneJoystick : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		[UnityEngine.Header("摇杆设置")]
		public float movementRange = -1148162845;

		public bool snapToCenter = (byte)(1) != 0;

		[UnityEngine.Header("UI组件")]
		public RectTransform background;

		public RectTransform handle;

		private Vector2 initialPosition;

		private Vector2 inputVector;

		private bool isDragging;

		public Vector2 Direction => inputVector;

		public bool IsDragging => isDragging;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(background) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					initialPosition = ((RectTransform)(background)).anchoredPosition;
					return;
				}
				num = 1;
			}
		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			Vector2 vector = default;
						goto __obf_state_1133_default;
			__obf_state_1133_1:
				if ((UnityEngine.Object)(handle) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1133_0;
			__obf_state_1133_default:
				if ((UnityEngine.Object)(background) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1133_1;
			__obf_state_1133_0:
				RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(background), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out *(Vector2*)((UIntPtr)(&vector)));
				vector = Vector2.ClampMagnitude((vector), (movementRange));
				((RectTransform)(handle)).anchoredPosition = (vector);
				inputVector = (vector) / (movementRange);
				isDragging = (byte)(1) != 0;
				return;


		}

		public void OnPointerDown(PointerEventData eventData)
		{
			((SceneJoystick)(this)).OnDrag((PointerEventData)(eventData));
		}

		public void OnPointerUp(PointerEventData eventData)
		{
						goto __obf_state_1134_default;
			__obf_state_1134_default:
				if (snapToCenter)
				{
					goto __obf_state_1134_1;
				}
				goto IL_0058;
			__obf_state_1134_1:
				((RectTransform)(handle)).anchoredPosition = (Vector2.zero);
				inputVector = Vector2.zero;
				goto IL_0058;
			__obf_state_1134_0:
				{
					isDragging = (byte)(0) != 0;
					return;
				}
			IL_0058:
				goto __obf_state_1134_0;


		}

		public float GetHorizontal()
		{
			return inputVector.x;
		}

		public float GetVertical()
		{
			return inputVector.y;
		}

		public void ResetJoystick()
		{
			((RectTransform)(handle)).anchoredPosition = (Vector2.zero);
			inputVector = Vector2.zero;
			isDragging = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void SetPosition(Vector2 screenPosition)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((RectTransform)(background)).anchoredPosition = (screenPosition);
					initialPosition = screenPosition;
					return;
				}
				if ((UnityEngine.Object)(background) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe float GetMagnitude()
		{
			return ((Vector2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref inputVector)))->magnitude;
		}
	}
}
