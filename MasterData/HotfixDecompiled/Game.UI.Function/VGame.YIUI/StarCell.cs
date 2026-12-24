namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class StarCell : Image
	{
		[SerializeField]
		[HideInInspector]
		public UnityEngine.Vector2Int Index = UnityEngine.Vector2Int.zero;

		[SerializeField]
		private cfg.Board.ECellType _type;

		public void SetSize(float w, float h)
		{
						goto __obf_state_72_default;
			__obf_state_72_2:
				if (((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.y != h)
				{
					goto IL_00a4;
				}
				return;
			__obf_state_72_1:
				((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta = (new Vector2(w, h));
				((Graphic)(this)).SetAllDirty();
				return;
			__obf_state_72_default:
				{
					((Graphic)(this)).color = (Color.yellow);
					if (((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.x == w)
					{
						goto __obf_state_72_2;
					}
					goto IL_00a4;
				}
			IL_00a4:
				goto __obf_state_72_1;


		}

		public unsafe void SetPos(int x, int y)
		{
			((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Index)))->x = (x);
			((UnityEngine.Vector2Int*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Index)))->y = (y);
			((RectTransform)(((Graphic)(this)).rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).anchoredPosition = (new Vector2((float)y * ((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.x, (float)ExprUtility.Multiply((-1), (x)) * ((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.y));
		}
	}
}
