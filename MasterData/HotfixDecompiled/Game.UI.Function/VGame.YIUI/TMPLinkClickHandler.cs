namespace VGame.YIUI
{
	public class TMPLinkClickHandler : MonoBehaviour, ICanvasRaycastFilter, IPointerClickHandler, IEventSystemHandler
	{
		private TMP_Text _text;

		private Action<string> _callback;

		public void SetCallback(TMP_Text text, Action<string> callback)
		{
			_text = text;
			_callback = callback;
		}

		public void ClearCallback()
		{
			_callback = null;
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((TMP_TextUtilities.FindIntersectingLink((TMP_Text)(_text), ((Vector3)(screenPoint)), (Camera)(eventCamera)) == -1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((_callback == null) ? 1 : 2);
			}
		}

		public unsafe void OnPointerClick(PointerEventData eventData)
		{
			int num2 = default;
						goto __obf_state_27_default;
			__obf_state_27_0:
				num2 = TMP_TextUtilities.FindIntersectingLink((TMP_Text)(_text), ((Vector3)(((PointerEventData)(eventData)).position)), (Camera)(((PointerEventData)(eventData)).pressEventCamera));
				if (num2 == -1)
				{
					return;
				}
				goto __obf_state_27_1;
			__obf_state_27_default:
				if (_callback == null)
				{
					return;
				}
				goto __obf_state_27_0;
			__obf_state_27_1:
				_callback(((TMP_LinkInfo*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((TMP_Text)(_text)).textInfo.linkInfo[num2])))->GetLinkID());
				return;


		}

		private void OnDestroy()
		{
			_callback = null;
		}
	}
}
