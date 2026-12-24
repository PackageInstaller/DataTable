namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[AddComponentMenu("VGame UI/ChessSlot")]
	public class ChessSlot : UIBehaviour
	{
		public class SlotFreshedEvent : UnityEngine.Events.UnityEvent
		{
		}

		public class HoldCheseChange : UnityEvent<ChessPiece>
		{
		}

		public EChessSlotType type;

		public int slotIdx;

		public ChessPiece chess;

		[SerializeField]
		public SkillBoard board;

		[NonSerialized]
		private RectTransform m_RectTransform;

		[SerializeField]
		private SlotFreshedEvent m_OnChessSelected = new SlotFreshedEvent();

		[SerializeField]
		private HoldCheseChange m_OnHoldCheseChange = new HoldCheseChange();

		private Transform ChessRoot;

		[SerializeField]
		private SlotFreshedEvent m_FreshViewBtnTxt = new SlotFreshedEvent();

		public RectTransform rectTransform
		{
			get
			{
				m_RectTransform = ((UnityEngine.Component)(this)).GetComponent<RectTransform>();
				return m_RectTransform;
			}
		}

		public SlotFreshedEvent OnChessSelected
		{
			get
			{
				return m_OnChessSelected;
			}
			set
			{
				m_OnChessSelected = value;
			}
		}

		public HoldCheseChange OnHoldCheseChange
		{
			get
			{
				return m_OnHoldCheseChange;
			}
			set
			{
				m_OnHoldCheseChange = value;
			}
		}

		public SlotFreshedEvent OnFreshViewBtnTxtEvt
		{
			get
			{
				return m_FreshViewBtnTxt;
			}
			set
			{
				m_FreshViewBtnTxt = value;
			}
		}

		protected override void Awake()
		{
						goto __obf_state_55_default;
			__obf_state_55_default:
				ChessRoot = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("ChessRoot"));
				if ((UnityEngine.Object)(ChessRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_55_0;
				}
				goto IL_005f;
			__obf_state_55_0:
				{
					GameObject gameObject = new GameObject();
					ChessRoot = ((GameObject)(gameObject)).transform;
					((Transform)(ChessRoot)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					goto IL_005f;
				}
			__obf_state_55_2:
				{
					RectTransform rectTransform = ((UnityEngine.Component)(ChessRoot)).GetOrAddComponent<RectTransform>();
					((Transform)(rectTransform)).localScale = (Vector3.one);
					((Transform)(rectTransform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(rectTransform)).name = (string)("ChessRoot");
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((Transform)(rectTransform)).SetSiblingIndex((1));
					return;
				}
			IL_005f:
				goto __obf_state_55_2;


		}

		protected override void OnDestroy()
		{
						goto __obf_state_56_default;
			__obf_state_56_2:
				((SkillBoard)(board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(chess)).gameObject));
				return;
			__obf_state_56_0:
				if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null) && ClientSceneManagerComponent.Instance != null)
				{
					goto __obf_state_56_2;
				}
				return;
			__obf_state_56_default:
				if ((UnityEngine.Object)(board) != (UnityEngine.Object)(null))
				{
					goto __obf_state_56_0;
				}
				return;


		}

		public bool IsInRange(Vector2 pos, RectTransform m_CanvasRectTransform)
		{
			Vector2 vector4 = default;
			Vector2 vector3 = default;
						goto __obf_state_57_default;
			__obf_state_57_0:
				if (vector4.x >= pos.x)
				{
					goto __obf_state_57_2;
				}
				goto IL_005e;
			__obf_state_57_2:
				return ((!(vector4.y >= pos.y)) ? 1 : 0) == 0;
			__obf_state_57_3:
				if (vector3.y <= pos.y)
				{
					goto __obf_state_57_0;
				}
				goto IL_005e;
			__obf_state_57_default:
				{
					Vector2 vector = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((UnityEngine.Component)(this)).transform)).position)));
					Vector2 vector2 = ((RectTransform)(((ChessSlot)(this)).rectTransform)).sizeDelta;
					vector3 = (vector) - (new Vector2(vector2.x * ((RectTransform)(((ChessSlot)(this)).rectTransform)).pivot.x, ExprUtility.Multiply((vector2.y), (((RectTransform)(((ChessSlot)(this)).rectTransform)).pivot.y))));
					vector4 = (vector) + (new Vector2(vector2.x * (1908845755 - ((RectTransform)(((ChessSlot)(this)).rectTransform)).pivot.x), vector2.y * ExprUtility.Subtract((1908845755), (((RectTransform)(((ChessSlot)(this)).rectTransform)).pivot.y))));
					if (vector3.x <= pos.x)
					{
						goto __obf_state_57_3;
					}
					goto IL_005e;
				}
			__obf_state_57_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_005e:
				goto __obf_state_57_1;


		}

		public void RemoveChess()
		{
			Animator animator = default;
						goto __obf_state_58_default;
			__obf_state_58_2:
				animator = ((UnityEngine.Component)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetComponent<Animator>();
				if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_58_0;
				}
				goto IL_006f;
			__obf_state_58_default:
				if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
				{
					goto __obf_state_58_4;
				}
				goto IL_007f;
			__obf_state_58_0:
				((Animator)(animator)).cullingMode = (AnimatorCullingMode)(2);
				goto IL_006f;
			__obf_state_58_4:
				chess.holdInfo.type = (EChessHoldType)(0);
				((ChessPiece)(chess)).FreshColor();
				chess = null;
				((UnityEvent<ChessPiece>)(((ChessSlot)(this)).OnHoldCheseChange)).Invoke((ChessPiece)(chess));
				goto IL_007f;
			__obf_state_58_3:
				{
					((CanvasGroup)(((UnityEngine.Component)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetOrAddComponent<CanvasGroup>())).alpha = (1671585825);
					return;
				}
			IL_006f:
				goto __obf_state_58_3;
			IL_007f:
				goto __obf_state_58_2;


		}

		public void ClearChess()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((Transform)(((UnityEngine.Component)(chess)).transform)).SetParent((Transform)(((UnityEngine.Component)(board)).transform));
					((SkillBoard)(board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(chess)).gameObject));
					chess = null;
					return;
				}
				num = 1;
			}
		}

		public void FreshViewBtnTxt()
		{
			((UnityEngine.Events.UnityEvent)(((ChessSlot)(this)).OnFreshViewBtnTxtEvt)).Invoke();
		}

		public void InvokeOnChessSelected(ChessPiece _chess)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.Events.UnityEvent)(((ChessSlot)(this)).OnChessSelected)).Invoke();
					return;
				}
				if ((UnityEngine.Object)(_chess) == (UnityEngine.Object)(chess))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void AddChess(ChessPiece _chess, bool bSetData = false)
		{
			int num = 17;
			Animator animator = default;
			ChessPiece chessPiece = default;
			cfg.Board.ECellType eCellType2 = default;
			cfg.Board.ECellType eCellType = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((Transform)(((UnityEngine.Component)(_chess)).transform)).SetParent((Transform)(ChessRoot));
					((RectTransform)(((Graphic)(_chess)).rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(_chess)).rectTransform)).anchorMax = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(_chess)).rectTransform)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(_chess)).rectTransform)).anchoredPosition3D = (Vector3.zero);
					_chess.holdInfo.type = (EChessHoldType)2;
					((ChessPiece)(_chess)).RefreshBoardNodeName();
					_chess.holdInfo.slot = this;
					((ChessPiece)(_chess)).ClearPos();
					((ChessPiece)(_chess)).CellType;
					((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(_chess)).confID));
					chess = _chess;
					((ChessPiece)(chess)).FreshColor();
					((ChessPiece)(chess)).FreshChessSize();
					((UnityEvent<ChessPiece>)(((ChessSlot)(this)).OnHoldCheseChange)).Invoke((ChessPiece)(chess));
					animator = ((UnityEngine.Component)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetComponent<Animator>();
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_0212;
				case 4:
					((ChessPiece)(chessPiece)).SetInBackUp((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((ChessSlot)(this)).OnSlotFreshed();
					goto IL_042d;
				case 11:
					num = ((eCellType2 == eCellType) ? 0 : 18);
					break;
				case 3:
					if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01e2;
				case 2:
					eCellType2 = (cfg.Board.ECellType)(0);
					goto IL_034f;
				case 14:
					((Animator)(animator)).cullingMode = (AnimatorCullingMode)(0);
					goto IL_0212;
				default:
					chessPiece = null;
					if (!bSetData)
					{
						num = 3;
						break;
					}
					goto IL_01e2;
				case 5:
					((CanvasGroup)(((UnityEngine.Component)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).GetOrAddComponent<CanvasGroup>())).alpha = (1908845755);
					if (!bSetData)
					{
						num = 1;
						break;
					}
					goto IL_042d;
				case 7:
					if ((UnityEngine.Object)(chessPiece) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 8:
					chessPiece = chess;
					goto IL_01e2;
				case 16:
					if (!((SkillBoard)(((ChessPiece)(chess)).board)).TryHoldChessOnPos((ChessPiece)(chess), (_chess.holdInfo.pos.x), (_chess.holdInfo.pos.y), (((byte)(0))) != 0))
					{
						num = 8;
						break;
					}
					goto IL_01e2;
				case 13:
					if ((UnityEngine.Object)(this) != (UnityEngine.Object)(_chess.holdInfo.slot))
					{
						num = 10;
						break;
					}
					goto IL_01e2;
				case 12:
					eCellType = ((ChessPiece)(chess)).CellType;
					if (eCellType != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_021e;
				case 0:
					((ChessSlot)(_chess.holdInfo.slot)).AddChess((ChessPiece)(chess), (((byte)(0))) != 0);
					goto IL_01e2;
				case 10:
					eCellType2 = ((ChessPiece)(_chess)).CellType;
					if (eCellType2 != (cfg.Board.ECellType)(1))
					{
						num = 2;
						break;
					}
					goto IL_034f;
				case 15:
					eCellType = (cfg.Board.ECellType)(0);
					goto IL_021e;
				case 6:
					num = ((!(UnityEngine.Object)(_chess.holdInfo.slot) == (UnityEngine.Object)(null)) ? 13 : 16);
					break;
				case 18:
					{
						((ChessPiece)(_chess)).ResetHold();
						return;
					}
					IL_034f:
					num = 12;
					break;
					IL_01e2:
					num = 9;
					break;
					IL_021e:
					num = 11;
					break;
					IL_0212:
					num = 5;
					break;
					IL_042d:
					num = 7;
					break;
				}
			}
		}

		public void SetChess(int _idx, ChessSaveInfo info, bool bSetData = true)
		{
						goto __obf_state_59_default;
			__obf_state_59_3:
				if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
				{
					goto __obf_state_59_0;
				}
				goto IL_010b;
			__obf_state_59_0:
				((ChessPiece)(chess)).board = (SkillBoard)(board);
				((SkillBoard)(board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(chess)).gameObject));
				chess = null;
				goto IL_010b;
			__obf_state_59_1:
				{
					slotIdx = _idx;
					ChessPiece chessPiece = ((GameObject)(((SkillBoard)(board)).GetChessFromPool())).GetComponent<ChessPiece>();
					chessPiece.holdInfo.type = (EChessHoldType)2;
					chessPiece.holdInfo.slot = this;
					((ChessPiece)(chessPiece)).confInfo = (info);
					((ChessPiece)(chessPiece)).idx = (0);
					((ChessPiece)(chessPiece)).bCustom = (((byte)(0))) != 0;
					((ChessSlot)(this)).AddChess((ChessPiece)(chessPiece), ((bSetData ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			__obf_state_59_default:
				{
					if ((UnityEngine.Object)(board) != (UnityEngine.Object)(null))
					{
						goto __obf_state_59_3;
					}
					return;
				}
			IL_010b:
				goto __obf_state_59_1;


		}

		public void OnSlotFreshed()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SkillBoard)(board)).SetBackUpChessAtIdx((EChessSlotType)((int)type), (slotIdx), (((ChessPiece)(chess)).confInfo));
					return;
				default:
					num = ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
					((SkillBoard)(board)).RemoveBackUpChessAtIdx((EChessSlotType)((int)type), (slotIdx), (((byte)(1))) != 0);
					return;
				}
			}
		}
	}
}
