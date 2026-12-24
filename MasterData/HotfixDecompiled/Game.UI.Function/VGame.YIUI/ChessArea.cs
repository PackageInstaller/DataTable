namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[AddComponentMenu("VGame UI/ChessArea")]
	public class ChessArea : UIBehaviour
	{
		[SerializeField]
		[HideInInspector]
		public SkillBoard _board;

		public GameObject moveableArea;

		public GameObject immoveableArea;

		public SkillBoard board
		{
			get
			{
				return _board;
			}
			set
			{
				_board = value;
			}
		}

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void FreshSize(Vector2_Int size)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ChessArea)(this)).board) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					RectTransform rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((UnityEngine.Component)(this)).transform));
					Vector2 cellSize = ((ChessArea)(this)).board.CellSize;
					Vector2 vector = new Vector2(ExprUtility.Subtract(((float)size.y * cellSize.x), (-1492999995 * ((ChessArea)(this)).board.Space)), (float)size.x * cellSize.y - -1492999995 * ((ChessArea)(this)).board.Space);
					((RectTransform)(rectTransform)).sizeDelta = (vector);
					return;
				}
				}
				num = 1;
			}
		}

		public void FreshCore(Vector2_Int pos, Vector2_Int size, bool bMoveable)
		{
			((ChessArea)(this)).FreshSize((size));
			((ChessArea)(this)).SetPos((pos));
			((ChessArea)(this)).FreshColor(((bMoveable ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetPos(Vector2_Int pos)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ChessArea)(this)).board) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
				{
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(((GameObject)(((ChessArea)(this)).board.MoveAreaRoot)).transform));
					Vector2 cellSize = ((ChessArea)(this)).board.CellSize;
					RectTransform rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((UnityEngine.Component)(this)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(ExprUtility.Add(((float)pos.y * cellSize.x), (((ChessArea)(this)).board.Space)), ExprUtility.Subtract(((float)ExprUtility.Multiply((-1), (pos.x)) * cellSize.y), (1908845755 * ((ChessArea)(this)).board.Space))));
					return;
				}
				}
				num = 0;
			}
		}

		public void FreshColor(bool bMoveable)
		{
						goto __obf_state_43_default;
			__obf_state_43_default:
				if ((UnityEngine.Object)(moveableArea) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_2;
				}
				goto IL_0081;
			__obf_state_43_1:
				if ((UnityEngine.Object)(immoveableArea) != (UnityEngine.Object)(null))
				{
					goto __obf_state_43_3;
				}
				return;
			__obf_state_43_3:
				((GameObject)(immoveableArea)).SetActive(((((bMoveable ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_43_2:
				{
					((GameObject)(moveableArea)).SetActive(((bMoveable ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_43_1;


		}
	}
}
