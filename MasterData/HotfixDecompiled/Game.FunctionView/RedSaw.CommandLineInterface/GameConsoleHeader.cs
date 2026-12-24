namespace RedSaw.CommandLineInterface
{
	[RequireComponent(typeof(Image))]
	public class GameConsoleHeader : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
	{
		[SerializeField]
		private Color hoverColor = Color.white;

		private Image headerImage;

		private Color normalColor;

		private RectTransform movTarget;

		private Vector2 movPos;

		private bool shouldMov;

		private Vector2 startPos;

		public void Init(RectTransform target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new Exception("GameConsoleHeader must attach to a GameObject with Image component");
				case 1:
					normalColor = ((Graphic)(headerImage)).color;
					return;
				}
				movTarget = target;
				headerImage = ((UnityEngine.Component)(this)).GetComponent<Image>();
				num = ((UnityEngine.Object)(headerImage) == (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			((Graphic)(headerImage)).color = (hoverColor);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			((Graphic)(headerImage)).color = (normalColor);
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			shouldMov = (byte)(1) != 0;
			startPos = ((PointerEventData)(eventData)).position;
			movPos = (Vector2)(((Transform)(movTarget)).position);
		}

		public void OnPointerMove(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (shouldMov)
					{
						break;
					}
					return;
				case 1:
				{
					Vector2 vector = (((PointerEventData)(eventData)).position) - (startPos);
					((Transform)(movTarget)).position = ((Vector3)((movPos) + (vector)));
					return;
				}
				}
				num = 1;
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			shouldMov = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
