namespace VGame.YIUI
{
	public class UIAutoSelector : MonoBehaviour
	{
		public bool enableAutoSelect = (byte)(1) != 0;

		public KeyCode activationKey;

		private void Update()
		{
		}

		private unsafe void SelectUIUnderMouse()
		{
			int num = 0;
			List<RaycastResult> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					RaycastResult raycastResult = list[ExprUtility.Multiply((-1691519837), (0))];
					((RaycastResult*)((nint)(&raycastResult)))->gameObject;
					return;
				}
				}
				PointerEventData pointerEventData = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
				((PointerEventData)(pointerEventData)).position = ((Vector2)(Input.mousePosition));
				PointerEventData pointerEventData2 = pointerEventData;
				list = new List<RaycastResult>();
				((UnityEngine.EventSystems.EventSystem)(UnityEngine.EventSystems.EventSystem.current)).RaycastAll((PointerEventData)(pointerEventData2), (List<RaycastResult>)(list));
				if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
