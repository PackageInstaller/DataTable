namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[AddComponentMenu("VGame UI/ChessPiece")]
	public class ChessPiece : Image, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass156_0
		{
			public ChessPiece <>4__this;

			public Vector2_Int newPos;

			public ChessHoldInfo oldHoldInfo;

			internal void <OnPointerUp>b__1(CommonPopupCallbackData callbackData)
			{
				((ChessPiece)(<>4__this)).MsgCallBack((CommonPopupCallbackData)(callbackData), (newPos), (oldHoldInfo));
			}

			internal void <OnPointerUp>b__0(CommonPopupCallbackData callbackData)
			{
				((ChessPiece)(<>4__this)).SellMsgCallBack((CommonPopupCallbackData)(callbackData), (oldHoldInfo));
			}
		}

		[SerializeField]
		[HideInInspector]
		public bool _bCustom;

		[HideInInspector]
		public ChessHoldInfo holdInfo;

		[HideInInspector]
		public bool bInitSize;

		[HideInInspector]
		public int _idx;

		[SerializeField]
		[HideInInspector]
		public ChessSaveInfo _confInfo = new ChessSaveInfo
		{
			id = 0,
			level = 0
		};

		[SerializeField]
		[HideInInspector]
		protected Vector2_Int _Size = Vector2_Int.one;

		protected Vector2 CellSize = new Vector2(479382049, 479382049);

		[SerializeField]
		[HideInInspector]
		public SkillBoard _board;

		[SerializeField]
		[HideInInspector]
		protected cfg.Board.ECellType _type;

		[SerializeField]
		[HideInInspector]
		public int star;

		[SerializeField]
		[HideInInspector]
		public int oldStar;

		[SerializeField]
		[HideInInspector]
		public FP attr = (FP)(0);

		[SerializeField]
		[HideInInspector]
		public FP oldAttr = (FP)(0);

		[SerializeField]
		[HideInInspector]
		public bool _bBuff;

		[SerializeField]
		[HideInInspector]
		public bool bOldBuff;

		[SerializeField]
		[HideInInspector]
		protected Vector2_Int _Pos;

		private Canvas m_Canvas;

		private RectTransform m_CanvasRectTransform;

		public GameObject CharacterTipsRoot;

		public GameObject FeatureTipsRoot;

		public GameObject showRoot;

		public TextMeshProUGUI text;

		public List<Image> icons = new List<Image>();

		public Image linkCover;

		public Image idxImage;

		public TextMeshProUGUI idxText;

		public TextMeshProUGUI attrText;

		public RectTransform againstAttrRoot;

		public GameObject againstAttrDisplayRoot;

		public TextMeshProUGUI againstAttrText;

		public GameObject RegionBadgeRoot;

		public Color RegionBadgeOccupiedColor;

		public Image[] RegionBadgeBackgrounds;

		public Image[] RegionBadgeIcons;

		public Image RarityBar;

		[HideInInspector]
		public GameObject tagRoot;

		public GameObject characterRoot;

		[SerializeField]
		private UIStateBinder characterColor;

		public GameObject otherRoot;

		public RectTransform TapLvRoot;

		public TextMeshProUGUI TapLvText;

		public GameObject onBuffCellLabel;

		public Image BuffCellIcon;

		private Color? originalBuffCellIconColor;

		public GameObject LessStarRoot;

		public GameObject MoreStarRoot;

		public TextMeshProUGUI MoreStarText;

		public GameObject MaxStarRoot;

		public GameObject NoStarRoot;

		public TextMeshProUGUI StarDelta_Add;

		public TextMeshProUGUI StarDelta_Reduce;

		public Animator StarEffectAnime;

		public UIStateBinder RarityStateBinder;

		public GameObject bCommodityGo;

		public GameObject CharacterViewBtn;

		public TextMeshProUGUI CharacterViewTxt;

		private CanvasGroup canvasGroup;

		private const int Play_ui_battle_move_avatar_drag = 30066;

		private const int Play_ui_battle_move_avatar_put = 30067;

		private const int Play_ui_battle_move_card_drag = 30068;

		private const int Play_ui_battle_move_card_put = 30069;

		public bool bInDrag;

		public bool bStartDrag;

		private Vector3 lastPos;

		private bool bLockNoDrag;

		private Vector2_Int lastDragPos;

		private TipsArea featureTipsArea;

		private RectInt? dragTipsCells;

		private (int target, bool perStep, EChessCheckRange range)? dragRequirement;

		private bool _pressed;

		private float _pressedTime;

		public float LongPressDuration = -300083321;

		public bool bCustom
		{
			get
			{
				return _bCustom;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
						return;
					case 4:
						((ChessPiece)(this)).SetCustom();
						goto IL_00f5;
					case 6:
						((ChessPiece)(this)).LoadFromConf();
						goto IL_00f5;
					default:
						if (value != _bCustom)
						{
							num = 3;
							break;
						}
						return;
					case 0:
						if (holdInfo.type == (EChessHoldType)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 5;
							break;
						}
						return;
					case 3:
						_bCustom = value;
						num = ((!_bCustom) ? 6 : 4);
						break;
					case 5:
						{
							if ((UnityEngine.Object)(((ChessPiece)(this)).board))
							{
								num = 2;
								break;
							}
							return;
						}
						IL_00f5:
						num = 0;
						break;
					}
				}
			}
		}

		public bool bShowIdx
		{
			get
			{
								goto __obf_state_44_default;
				__obf_state_44_default:
					if ((UnityEngine.Object)(((ChessPiece)(this)).board) != (UnityEngine.Object)(null))
					{
						goto __obf_state_44_1;
					}
					goto IL_0084;
				__obf_state_44_2:
					if (((ChessPiece)(this)).idx != 0)
					{
						goto __obf_state_44_4;
					}
					goto IL_0084;
				__obf_state_44_4:
					return holdInfo.type == (EChessHoldType)(1);
				__obf_state_44_1:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1))
					{
						goto __obf_state_44_2;
					}
					goto IL_0084;
				__obf_state_44_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0084:
					goto __obf_state_44_0;


			}
		}

		public int idx
		{
			get
			{
				return _idx;
			}
			set
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						_idx = value;
						return;
					case 3:
						num = ((holdInfo.type != (EChessHoldType)(1)) ? 2 : 1);
						break;
					case 1:
						((SkillBoard)(((ChessPiece)(this)).board)).SetChessIdx((ChessPiece)(this), (value), (_idx));
						((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
						return;
					case 0:
						if (value != _idx)
						{
							num = 3;
							break;
						}
						return;
					default:
						if (!((ChessPiece)(this)).bCustom)
						{
							num = 0;
							break;
						}
						return;
					}
				}
			}
		}

		public bool CanOnStage
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((VGame.Battle.Model.TeamExtraBuildData)(((ChessPiece)(this)).board.extraBuildData)).IsCharacterCanOnStage((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(this)).confID)))).DefaultLevel)).BaseInfo)).CharacterID));
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((((ChessPiece)(this)).CellType == (cfg.Board.ECellType)(1)) ? 1 : 2);
				}
			}
		}

		public int confID => _confInfo.id;

		public ChessSaveInfo confInfo
		{
			get
			{
				return _confInfo;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						_confInfo = value;
						if (!_bCustom)
						{
							num = 2;
							break;
						}
						return;
					case 2:
						((ChessPiece)(this)).LoadFromConf();
						if (holdInfo.type == (EChessHoldType)(1))
						{
							num = 1;
							break;
						}
						return;
					case 1:
						((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
						return;
					default:
						num = ((value) != (_confInfo) ? 3 : 4);
						break;
					case 4:
						_confInfo = value;
						return;
					}
				}
			}
		}

		public Vector2_Int Size
		{
			get
			{
				return _Size;
			}
			set
			{
								goto __obf_state_45_default;
				__obf_state_45_6:
					if (!bInitSize)
					{
						goto IL_0035;
					}
					return;
				__obf_state_45_4:
					value.y = 1;
					goto IL_00ed;
				__obf_state_45_2:
					value.x = 1;
					goto IL_0085;
				__obf_state_45_3:
					if (value.y < (1))
					{
						goto __obf_state_45_4;
					}
					goto IL_00ed;
				__obf_state_45_0:
					_Size = value;
					((ChessPiece)(this)).FreshData();
					bInitSize = (byte)(1) != 0;
					return;
				__obf_state_45_1:
					if (!(value) != (_Size))
					{
						goto __obf_state_45_6;
					}
					goto IL_0035;
				__obf_state_45_default:
					{
						if (value.x < (1))
						{
							goto __obf_state_45_2;
						}
						goto IL_0085;
					}
				IL_00ed:
					goto __obf_state_45_1;
				IL_0035:
					goto __obf_state_45_0;
				IL_0085:
					goto __obf_state_45_3;


			}
		}

		public SkillBoard board
		{
			get
			{
				return _board;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						m_CanvasRectTransform = ((UnityEngine.Component)(m_Canvas)).transform as RectTransform;
						return;
					}
					_board = value;
					m_Canvas = ChessPiece.FindInParents<Canvas>((GameObject)(((UnityEngine.Component)(_board)).gameObject));
					if ((UnityEngine.Object)(m_Canvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		public cfg.Board.ECellType CellType
		{
			get
			{
				return _type;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_type = value;
						((ChessPiece)(this)).FreshColor();
						return;
					}
					if (_type != value)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public bool bBuff => _bBuff;

		public Vector2_Int Pos
		{
			get
			{
				return _Pos;
			}
			set
			{
								goto __obf_state_46_default;
				__obf_state_46_2:
					_Pos = value;
					((ChessPiece)(this)).FreshCore();
					if (holdInfo.type == (EChessHoldType)(1))
					{
						goto __obf_state_46_1;
					}
					return;
				__obf_state_46_1:
					((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
					return;
				__obf_state_46_default:
					if ((_Pos) != (value))
					{
						goto __obf_state_46_2;
					}
					return;


			}
		}

		private bool HasAgainstAttrPreview
		{
			get
			{
								goto __obf_state_47_default;
				__obf_state_47_default:
					if ((UnityEngine.Object)(againstAttrRoot) != (UnityEngine.Object)(null))
					{
						goto __obf_state_47_2;
					}
					goto IL_0047;
				__obf_state_47_1:
					if (((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).activeSelf)
					{
						goto __obf_state_47_4;
					}
					goto IL_0047;
				__obf_state_47_2:
					if ((UnityEngine.Object)(againstAttrText) != (UnityEngine.Object)(null))
					{
						goto __obf_state_47_1;
					}
					goto IL_0047;
				__obf_state_47_4:
					return (string.IsNullOrEmpty(((TMP_Text)(againstAttrText)).text) ? 1 : 0) == 0;
				__obf_state_47_0:
					{
						return (byte)(0) != 0;
					}
				IL_0047:
					goto __obf_state_47_0;


			}
		}

		public void ChangeConfInfoWithOutFreshBoard(ChessSaveInfo value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ChessPiece)(this)).LoadFromConf();
					return;
				}
				_confInfo = value;
				if (!_bCustom)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void Init(SkillBoard ownerBoard)
		{
			bInitSize = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_confInfo = new ChessSaveInfo
			{
				id = ExprUtility.Multiply((-1691519837), (0)),
				level = 0
			};
			holdInfo.type = (EChessHoldType)(0);
			((ChessPiece)(this)).board = (SkillBoard)(ownerBoard);
			((UnityEngine.Object)(((UnityEngine.Component)(this)).transform)).name = (string)("Chess");
			((ChessPiece)(this)).bCustom = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			_Pos = new Vector2_Int(-1, -1);
			_Size = Vector2_Int.zero;
			_idx = ExprUtility.Multiply((-1691519837), (0));
			_bBuff = (byte)(0) != 0;
			star = ExprUtility.Multiply((-1691519837), (0));
			((ChessPiece)(this)).ResetRegionBadgeState();
		}

		public void RecordOldState()
		{
			oldStar = star;
			oldAttr = attr;
			bOldBuff = _bBuff;
		}

		public void ResetState()
		{
			cfg.Board.CChess cChess = default;
			int num2 = default;
						goto __obf_state_48_default;
			__obf_state_48_default:
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((_confInfo.id));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				if (cChess != null)
				{
					goto __obf_state_48_2;
				}
				goto IL_00d3;
			__obf_state_48_2:
				{
					int num3 = Math.Clamp(((ChessPiece)(this)).confInfo.level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					num2 = ((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))))])).Star;
					goto IL_00d3;
				}
			__obf_state_48_1:
				{
					((ChessPiece)(this)).SetState((num2), (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				}
			IL_00d3:
				goto __obf_state_48_1;


		}

		public void SetStarDelta(bool bOn, int newStar = 0)
		{
			((ChessPiece)(this)).SetStarDelta(((bOn ? ((byte)1) : ((byte)0))) != 0, (newStar), (star));
		}

		public void SetStarDelta(bool bOn, int newStar, int baseStar)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(StarDelta_Add)).transform)).parent)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(StarDelta_Add)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(StarDelta_Add)).SetText((string)(ZString.Format((string)("<sprite name=\"icon_star\">+{0}"), (newStar - baseStar))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(StarDelta_Reduce)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(StarDelta_Add)).transform)).parent)).gameObject)).SetActive((((byte)(1))) != 0);
					num = ((newStar <= baseStar) ? 3 : 5);
					break;
				case 0:
					if (!(UnityEngine.Object)(StarDelta_Reduce) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = (bOn ? 1 : 4);
					break;
				default:
					if ((UnityEngine.Object)(StarDelta_Add) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(StarDelta_Reduce)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(StarDelta_Reduce)).SetText((string)(ZString.Format((string)("<sprite name=\"icon_star\">-{0}"), (baseStar - newStar))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(StarDelta_Add)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public int SetState(int _star, bool buffState, bool bShowChangeAnime = false)
		{
			int num = ((_star == 0) ? 2 : 12);
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((attr) < (oldAttr))
					{
						goto IL_0342;
					}
					if (bShowChangeAnime)
					{
						num = 9;
						break;
					}
					goto IL_038e;
				default:
				{
					cfg.Board.CChess cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((_confInfo.id));
					int num2 = Math.Clamp(((ChessPiece)(this)).confInfo.level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					star = ((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[num2 - ExprUtility.Xor((-2097817526), (-2097817525))])).Star;
					goto IL_032c;
				}
				case 6:
					((ETTask)(((Animator)(StarEffectAnime)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Item_Chess_character_Up"))), (1913848805), (1908845755), (0)))).Coroutine();
					goto IL_0383;
				case 14:
					_bBuff = buffState;
					((ChessPiece)(this)).FreshColor();
					((Behaviour)(StarEffectAnime)).enabled = (((byte)(0))) != 0;
					if (star <= oldStar)
					{
						num = 10;
						break;
					}
					goto IL_0399;
				case 3:
					((Behaviour)(StarEffectAnime)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 5);
					break;
				case 11:
					if (star >= oldStar)
					{
						num = 7;
						break;
					}
					goto IL_0342;
				case 15:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 4:
					((ETTask)(((Animator)(StarEffectAnime)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Up"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					goto IL_0383;
				case 9:
					((Behaviour)(StarEffectAnime)).enabled = (((byte)(1))) != 0;
					((ETTask)(((Animator)(StarEffectAnime)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Nomal"))), (1913848805), (1908845755), (0)))).Coroutine();
					goto IL_038e;
				case 1:
					if ((UnityEngine.Object)(StarEffectAnime) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0383;
				case 0:
					((Behaviour)(StarEffectAnime)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1)) ? 6 : 4);
					break;
				case 5:
					((ETTask)(((Animator)(StarEffectAnime)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Down"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					goto IL_021d;
				case 13:
					((ETTask)(((Animator)(StarEffectAnime)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Item_Chess_character_Down"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					goto IL_021d;
				case 12:
					star = _star;
					goto IL_032c;
				case 10:
					if (!(attr) > (oldAttr))
					{
						num = 11;
						break;
					}
					goto IL_0399;
				case 8:
					if ((UnityEngine.Object)(StarEffectAnime) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_021d;
				case 16:
					{
						return 0;
					}
					IL_0399:
					if (bShowChangeAnime)
					{
						num = 1;
						break;
					}
					goto IL_0383;
					IL_021d:
					return -1;
					IL_0383:
					num = 15;
					break;
					IL_032c:
					num = 14;
					break;
					IL_0342:
					if (bShowChangeAnime)
					{
						num = 8;
						break;
					}
					goto IL_021d;
					IL_038e:
					num = 16;
					break;
				}
			}
		}

		protected override void Awake()
		{
			Transform transform = default;
			Transform transform4 = default;
			Transform transform3 = default;
			Transform transform2 = default;
						goto __obf_state_49_default;
			__obf_state_49_0:
				{
					GameObject gameObject5 = new GameObject();
					((Transform)(((GameObject)(gameObject5)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject5)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject5)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject5)).transform)).name = (string)("text");
					transform = ((GameObject)(gameObject5)).transform;
					goto IL_063d;
				}
			__obf_state_49_17:
				{
					GameObject gameObject4 = new GameObject();
					((Transform)(((GameObject)(gameObject4)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject4)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject4)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject4)).transform)).name = (string)("LinkCover");
					transform4 = ((GameObject)(gameObject4)).transform;
					goto IL_045e;
				}
			__obf_state_49_16:
				transform3 = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Icon"));
				if ((UnityEngine.Object)(transform3) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_15;
				}
				goto IL_0285;
			__obf_state_49_8:
				{
					Image image = ((UnityEngine.Component)(transform3)).GetOrAddComponent<Image>();
					((Graphic)(image)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Transform)(((UnityEngine.Component)(image)).transform)).SetSiblingIndex((2));
					icons.Add(image);
					goto IL_0279;
				}
			__obf_state_49_19:
				if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("TagsRoot"))) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_6;
				}
				goto IL_061c;
			__obf_state_49_9:
				transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("text"));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_0;
				}
				goto IL_063d;
			__obf_state_49_10:
				canvasGroup = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetOrAddComponent<CanvasGroup>();
				if ((UnityEngine.Object)(tagRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_19;
				}
				goto IL_092a;
			__obf_state_49_2:
				{
					GameObject gameObject3 = new GameObject();
					((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject3)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject3)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject3)).transform)).name = (string)("Root");
					transform2 = ((GameObject)(gameObject3)).transform;
					goto IL_046a;
				}
			__obf_state_49_1:
				if ((UnityEngine.Object)(text) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_9;
				}
				goto IL_0476;
			__obf_state_49_5:
				transform4 = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("LinkCover"));
				if ((UnityEngine.Object)(transform4) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_17;
				}
				goto IL_045e;
			__obf_state_49_12:
				showRoot = ((UnityEngine.Component)(transform2)).gameObject;
				goto IL_026d;
			__obf_state_49_11:
				tagRoot = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("TagsRoot")))).gameObject;
				((Transform)(((GameObject)(tagRoot)).transform)).SetSiblingIndex((4));
				goto IL_092a;
			__obf_state_49_6:
				{
					GameObject gameObject2 = new GameObject();
					((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject2)).transform)).name = (string)("TagsRoot");
					RectTransform rectTransform = ((GameObject)(gameObject2)).AddComponent<RectTransform>();
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					HorizontalLayoutGroup horizontalLayoutGroup = ((UnityEngine.Component)(rectTransform)).GetOrAddComponent<HorizontalLayoutGroup>();
					((LayoutGroup)(horizontalLayoutGroup)).childAlignment = (TextAnchor)(4);
					((HorizontalOrVerticalLayoutGroup)(horizontalLayoutGroup)).childScaleWidth = (((byte)(1))) != 0;
					((HorizontalOrVerticalLayoutGroup)(horizontalLayoutGroup)).childForceExpandWidth = (((byte)(0))) != 0;
					((HorizontalOrVerticalLayoutGroup)(horizontalLayoutGroup)).childControlWidth = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((HorizontalOrVerticalLayoutGroup)(horizontalLayoutGroup)).childControlHeight = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((HorizontalOrVerticalLayoutGroup)(horizontalLayoutGroup)).spacing = (1625819369);
					goto IL_061c;
				}
			__obf_state_49_18:
				if (icons.Count == 0)
				{
					goto __obf_state_49_16;
				}
				goto IL_0279;
			__obf_state_49_4:
				if ((UnityEngine.Object)(linkCover) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_5;
				}
				return;
			__obf_state_49_default:
				((Graphic)(this)).raycastTarget = (((byte)(1))) != 0;
				((Graphic)(this)).color = (new Color(1913848805, 1913848805, 1913848805, 1913848805));
				if ((UnityEngine.Object)(showRoot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_14;
				}
				goto IL_026d;
			__obf_state_49_3:
				linkCover = ((UnityEngine.Component)(transform4)).GetOrAddComponent<Image>();
				((Graphic)(linkCover)).raycastTarget = (((byte)(0))) != 0;
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).offsetMax = (Vector2.zero);
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).offsetMin = (Vector2.zero);
				((RectTransform)(((Graphic)(linkCover)).rectTransform)).sizeDelta = (new Vector2(454113491, 454113491));
				((Image)(linkCover)).type = (Image.Type)(ExprUtility.Xor((-2097817526), (-2097817525)));
				((Transform)(((UnityEngine.Component)(linkCover)).transform)).SetSiblingIndex((5));
				((GameObject)(((UnityEngine.Component)(linkCover)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_49_15:
				{
					GameObject gameObject = new GameObject();
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject)).transform)).name = (string)("Icon");
					transform3 = ((GameObject)(gameObject)).transform;
					goto IL_0285;
				}
			__obf_state_49_14:
				transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root"));
				if ((UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_49_2;
				}
				goto IL_046a;
			__obf_state_49_13:
				{
					text = ((UnityEngine.Component)(transform)).GetOrAddComponent<TextMeshProUGUI>();
					((Graphic)(text)).raycastTarget = (((byte)(0))) != 0;
					((TMP_Text)(text)).SetText((string)(""), (((byte)(1))) != 0);
					((Transform)(((TMP_Text)(text)).transform)).SetSiblingIndex((1));
					goto IL_0476;
				}
			IL_061c:
				goto __obf_state_49_11;
			IL_0279:
				goto __obf_state_49_10;
			IL_026d:
				goto __obf_state_49_1;
			IL_063d:
				goto __obf_state_49_13;
			IL_0285:
				goto __obf_state_49_8;
			IL_0476:
				goto __obf_state_49_18;
			IL_046a:
				goto __obf_state_49_12;
			IL_092a:
				goto __obf_state_49_4;
			IL_045e:
				goto __obf_state_49_3;


		}

		protected override void Start()
		{
		}

		protected override void OnDestroy()
		{
		}

		public static T FindInParents<T>(GameObject go) where T : UnityEngine.Component
		{
			if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
			{
				return null;
			}
			T component = go.GetComponent<T>();
			if ((UnityEngine.Object)(component) != (UnityEngine.Object)(null))
			{
				return component;
			}
			Transform transform = ((Transform)(((GameObject)(go)).transform)).parent;
			while ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) && (UnityEngine.Object)(component) == (UnityEngine.Object)(null))
			{
				component = ((UnityEngine.Component)(transform)).gameObject.GetComponent<T>();
				transform = ((Transform)(transform)).parent;
			}
			return component;
		}

		public void FreshChessSize()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Transform)(rectTransform)).localScale = (Vector3.one);
					((Transform)(rectTransform)).localPosition = (Vector3.zero);
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((GameObject)(showRoot)).SetActive((((byte)(0))) != 0);
					return;
				default:
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((UnityEngine.Component)(this)).transform));
					num = ((holdInfo.type != (EChessHoldType)2) ? 2 : 0);
					break;
				case 2:
				{
					CellSize = ((ChessPiece)(this)).board.CellSize;
					((GameObject)(showRoot)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					Vector2 vector = new Vector2((float)((ChessPiece)(this)).Size.y * CellSize.x - -1492999995 * ((ChessPiece)(this)).board.Space, ExprUtility.Subtract(((float)((ChessPiece)(this)).Size.x * CellSize.y), (ExprUtility.Multiply((-1492999995), (((ChessPiece)(this)).board.Space)))));
					((RectTransform)(rectTransform)).sizeDelta = (vector);
					return;
				}
				}
			}
		}

		public void FreshCore()
		{
			((ChessPiece)(this)).FreshChessSize();
			((ChessPiece)(this)).SetPos();
			((ChessPiece)(this)).FreshColor();
		}

		public void FreshData()
		{
			((ChessPiece)(this)).FreshCore();
		}

		public void SetPos()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CellSize = ((ChessPiece)(this)).board.CellSize;
					RectTransform rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((UnityEngine.Component)(this)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2((float)_Pos.y * CellSize.x + ((ChessPiece)(this)).board.Space, ExprUtility.Subtract((ExprUtility.Multiply((ExprUtility.Multiply((-1), (_Pos.x))), (CellSize.y))), (1908845755 * ((ChessPiece)(this)).board.Space))));
					holdInfo.pos = _Pos;
					holdInfo.slot = null;
					((ChessPiece)(this)).RefreshBoardNodeName();
					return;
				}
				case 1:
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(((GameObject)(((ChessPiece)(this)).board.CharacterChessRoot)).transform));
					goto IL_0198;
				default:
					if ((UnityEngine.Object)(((ChessPiece)(this)).board) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(((GameObject)(((ChessPiece)(this)).board.FeatureChessRoot)).transform));
					goto IL_0198;
				case 3:
					if (holdInfo.type == (EChessHoldType)(1))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)(1)) ? 4 : 1);
						break;
					}
					IL_0198:
					num = 2;
					break;
				}
			}
		}

		public void RefreshBoardNodeName()
		{
			int num = 0;
			object obj = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)(1)) ? "Feature" : "Character");
					num = 1;
					break;
				case 1:
					text = (string)obj;
					num = ((holdInfo.type != (EChessHoldType)(1)) ? 3 : 2);
					break;
				case 2:
					((UnityEngine.Object)(((UnityEngine.Component)(this)).transform)).name = (string)(ZString.Concat((string)(text), (_Pos.x), (string)("_"), (_Pos.y)));
					return;
				case 3:
					((UnityEngine.Object)(((UnityEngine.Component)(this)).transform)).name = (string)(text);
					return;
				}
			}
		}

		public bool IsHoldOnCell(int x, int y)
		{
						goto __obf_state_50_default;
			__obf_state_50_0:
				if (x < _Pos.x + ((ChessPiece)(this)).Size.x)
				{
					goto __obf_state_50_4;
				}
				goto IL_0053;
			__obf_state_50_2:
				if (y >= _Pos.y)
				{
					goto __obf_state_50_0;
				}
				goto IL_0053;
			__obf_state_50_default:
				if (x >= _Pos.x)
				{
					goto __obf_state_50_2;
				}
				goto IL_0053;
			__obf_state_50_4:
				return y < _Pos.y + ((ChessPiece)(this)).Size.y;
			__obf_state_50_3:
				{
					return (byte)(0) != 0;
				}
			IL_0053:
				goto __obf_state_50_3;


		}

		public void ClearData()
		{
			((UnityEngine.Object)(((UnityEngine.Component)(this)).transform)).name = (string)("Chess");
			((ChessPiece)(this)).CellType = (cfg.Board.ECellType)(0);
			((ChessPiece)(this)).Size = (Vector2_Int.one);
		}

		public void LoadFromConf()
		{
			int num = 1;
			bool flag = default;
			string text = default;
			cfg.Board.CChess cChess = default;
			GameObject gameObject3 = default;
			Image current = default;
			GameObject gameObject = default;
			int num2 = default;
			cfg.Board.CChessTag cChessTag = default;
			Item_RefCardIcon_1 item_RefCardIcon_ = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					flag = (byte)(0) != 0;
					text = ((cfg.Board.CChess)(cChess)).Icon;
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 4;
						break;
					}
					goto IL_00cc;
				case 4:
				{
					int num4 = ((ChessPiece)(this)).GetChessCharacterConfigID();
					text = ((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num4)))).Icon;
					goto IL_00cc;
				}
				case 3:
					((ChessPiece)(this)).ClearData();
					goto IL_046a;
				default:
					((ChessPiece)(this)).ResetRegionBadgeState();
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((_confInfo.id));
					num = ((cChess != null) ? 2 : 3);
					break;
				case 0:
					{
						List<Image>.Enumerator enumerator = icons.GetEnumerator();
						try
						{
							while (true)
							{
								IL_019a:
								num = 0;
								while (true)
								{
									GameObject gameObject4;
									int num3;
									switch (num)
									{
									case 5:
										gameObject4 = gameObject3;
										num3 = (((Behaviour)(current)).enabled ? 1 : 0);
										goto IL_0267;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013a;
										}
										num = 3;
										continue;
									case 2:
										gameObject4 = gameObject3;
										num3 = 0;
										goto IL_0267;
									case 4:
										flag = (byte)(1) != 0;
										break;
									default:
									{
										current = enumerator.Current;
										((Image)(current)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										GameObject gameObject2 = ((UnityEngine.Component)(current)).gameObject;
										if (((cfg.Board.CChess)(cChess)).Icon != "")
										{
											gameObject3 = gameObject2;
											num = 5;
										}
										else
										{
											gameObject3 = gameObject2;
											num = 2;
										}
										continue;
									}
									case 1:
										{
											((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
											if (((GameObject)(((UnityEngine.Component)(current)).gameObject)).activeSelf)
											{
												num = 4;
												continue;
											}
											break;
										}
										IL_0267:
										num2 = num3;
										gameObject = gameObject4;
										num = 1;
										continue;
									}
									goto IL_019a;
									continue;
									end_IL_013a:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 3;
						goto IL_02ae;
					}
					IL_00cc:
					num = 0;
					break;
					IL_046a:
					num = 7;
					goto IL_02ae;
					IL_02ae:
					while (true)
					{
						switch (num)
						{
						case 6:
							cChessTag = ((cfg.Board.CChess)(cChess)).Tags[0];
							item_RefCardIcon_ = YIUIFactory.GetOrCreateCommon<Item_RefCardIcon_1>((GameObject)(((GameObject)(tagRoot)).gameObject));
							if (item_RefCardIcon_ != null)
							{
								num = 5;
								continue;
							}
							break;
						case 1:
							((ChessPiece)(this)).CellType = (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type);
							((ChessPiece)(this)).Size = (new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY));
							((ChessPiece)(this)).RefreshBoardNodeName();
							num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) != (cfg.Board.ECellType)(1)) ? 0 : 4);
							continue;
						case 2:
							((GameObject)(((UnityEngine.Component)(this.text)).gameObject)).SetActive(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							((TMP_Text)(this.text)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_02e3;
						case 5:
							((Item_RefCardIcon_1)(item_RefCardIcon_)).SetTag((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
							((GameObject)(((GameObject)(tagRoot)).gameObject)).SetActive((((byte)(1))) != 0);
							break;
						case 0:
							((GameObject)(((GameObject)(otherRoot)).gameObject)).SetActive((((byte)(1))) != 0);
							((GameObject)(((GameObject)(characterRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((GameObject)(tagRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (((cfg.Board.CChess)(cChess)).Tags.Count > 0)
							{
								num = 6;
								continue;
							}
							break;
						case 4:
							((GameObject)(((GameObject)(otherRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((GameObject)(((GameObject)(characterRoot)).gameObject)).SetActive((((byte)(1))) != 0);
							break;
						default:
							if ((UnityEngine.Object)(this.text) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_02e3;
						case 7:
							{
								((ChessPiece)(this)).FreshColor();
								((ChessPiece)(this)).FreshChessSize();
								return;
							}
							IL_02e3:
							num = 1;
							continue;
						}
						break;
					}
					goto IL_046a;
				}
			}
		}

		public void FreshViewBtnTxt()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((ChessPiece)(this)).board.BShowCharacterDetail) ? 1 : 2);
					break;
				case 4:
					((ChessSlot)(holdInfo.slot)).FreshViewBtnTxt();
					return;
				case 2:
					((TMP_Text)(CharacterViewTxt)).SetText((string)("查看特性"), (((byte)(1))) != 0);
					goto IL_00cd;
				default:
					if ((UnityEngine.Object)(CharacterViewTxt) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00cd;
				case 1:
					((TMP_Text)(CharacterViewTxt)).SetText((string)("查看技能"), (((byte)(1))) != 0);
					goto IL_00cd;
				case 6:
					if ((UnityEngine.Object)(holdInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(holdInfo.slot.chess) == (UnityEngine.Object)(this))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						if (holdInfo.type == (EChessHoldType)2)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_00cd:
					num = 3;
					break;
				}
			}
		}

		public void FreshSelected(bool bSelected)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(CharacterViewBtn)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					num = ((ExprUtility.And(((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1)) ? 1 : 0), (bSelected ? 1 : 0)) != 0) ? 3 : 0);
					continue;
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30059), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((GameObject)(CharacterViewBtn)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ChessPiece)(this)).FreshViewBtnTxt();
					return;
				}
				if ((UnityEngine.Object)(CharacterViewBtn) != (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public void SetCustom()
		{
						goto __obf_state_51_default;
			__obf_state_51_0:
				((TMP_Text)(text)).SetText((string)(""), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((GameObject)(((UnityEngine.Component)(text)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_001a;
			__obf_state_51_default:
				((UnityEngine.Object)(((UnityEngine.Component)(this)).transform)).name = (string)("CustomChess");
				if ((UnityEngine.Object)(text) != (UnityEngine.Object)(null))
				{
					goto __obf_state_51_0;
				}
				goto IL_001a;
			__obf_state_51_2:
				{
					((GameObject)(((GameObject)(otherRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((GameObject)(characterRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_51_2;


		}

		public void ResetHold()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					((SkillBoard)(((ChessPiece)(this)).board)).TryHoldChessOnPos((ChessPiece)(this), (holdInfo.pos.x), (holdInfo.pos.y), (((byte)(1))) != 0);
					return;
				default:
					num = ((UnityEngine.Object)(holdInfo.slot) != (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					((ChessSlot)(holdInfo.slot)).AddChess((ChessPiece)(this), (((byte)(0))) != 0);
					return;
				case 2:
					if ((UnityEngine.Object)(((ChessPiece)(this)).board))
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		public void StartDrag(Vector3 wp, bool bLongPress = false)
		{
			int num = 5;
			int num3 = default;
			int num2 = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			bool value = default;
			Vector3 vector = default;
			cfg.Board.CChess cChess = default;
			Transform transform3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			cfg.Cultivation.EAttributeType? eAttributeType2 = default;
			cfg.Cultivation.EAttributeType? eAttributeType3 = default;
			ChessPiece chessPiece3 = default;
			Scene scene = default;
			ChessPiece chessPiece = default;
			(int, bool, EChessCheckRange)? tuple = default;
			NewbieGuideComponent newbieGuideComponent = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			Transform transform = default;
			while (true)
			{
				cfg.Cultivation.EAttributeType? eAttributeType;
				ChessPiece chessPiece2;
				(int, bool, EChessCheckRange)? tuple2;
				switch (num)
				{
				case 1:
					num3 = 0;
					num2 = ExprUtility.Add((981400800), (-981100089));
					reflectionCardShopComponent = ((Entity)(YIUIComponent.ClientScene)).ReflectionCardShopComp();
					num = ((!((ChessPiece)(this)).confInfo.bCommodity) ? 19 : 30);
					break;
				case 32:
				{
					value = (uint)((SkillBoard)(((ChessPiece)(this)).board)).GetChessOnBuffCell((ChessPiece)(this)) > (uint)(0);
					Vector3[] array = new Vector3[4];
					((RectTransform)(((Graphic)(this)).rectTransform)).GetWorldCorners((array));
					((RectTransform)(((Graphic)(this)).rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(this)).rectTransform)).anchorMin = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(this)).rectTransform)).anchorMax = (new Vector2(1671585825, 1671585825));
					vector = ((array[ExprUtility.Multiply((-1691519837), (0))]) + (array[2])) / (-1492999995);
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(this)).confID));
					num = ((((cfg.Board.CChess)(cChess)).Type != cfg.Board.ECellType.Feature) ? 7 : 20);
					break;
				}
				case 18:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((UnityEngine.Component)(transform3)).GetComponent<TextMeshProUGUI>();
					if ((object)textMeshProUGUI4 == null)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 10;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 27;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(((ChessPiece)(this)).board) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 12:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					goto IL_0520;
				case 11:
					((ChessSlot)(holdInfo.slot)).RemoveChess();
					goto IL_0322;
				case 31:
					eAttributeType2 = eAttributeType3;
					if (!eAttributeType2.HasValue)
					{
						chessPiece3 = this;
						num = 25;
					}
					else
					{
						chessPiece3 = this;
						num = 14;
					}
					break;
				case 24:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 17;
					}
					else
					{
						scene = clientScene;
						num = 22;
					}
					break;
				}
				case 15:
					chessPiece.dragRequirement = tuple;
					dragTipsCells = null;
					bInDrag = (byte)(1) != 0;
					((SkillBoard)(((ChessPiece)(this)).board)).TriggerCover((((byte)(1))) != 0, (cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType), (ChessPiece)(this));
					((ChessPiece)(this)).board.bInEdite = (byte)(1) != 0;
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(((UnityEngine.Component)(((ChessPiece)(this)).board)).transform));
					((Transform)(((UnityEngine.Component)(this)).transform)).SetAsLastSibling();
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(null));
					num = ((holdInfo.type == (EChessHoldType)(1)) ? 0 : 8);
					break;
				case 34:
				{
					Transform transform2 = ((Transform)(((ChessPiece)(this)).board.ShopArea)).FindChildByName((string)("Txt_PT"));
					if ((object)transform2 == null)
					{
						transform3 = transform2;
						num = 9;
					}
					else
					{
						transform3 = transform2;
						num = 18;
					}
					break;
				}
				case 9:
				case 10:
					if (!bLongPress)
					{
						num = 24;
						break;
					}
					return;
				case 8:
					if ((UnityEngine.Object)(holdInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0322;
				case 20:
					eAttributeType = ChessPiece.GetPlacementAttribute((cfg.numeric.ENumericId)((int)((cfg.Board.CChess)(cChess)).KeyNumeric));
					goto IL_0787;
				case 0:
					((SkillBoard)(((ChessPiece)(this)).board)).RemoveChess((ChessPiece)(this));
					goto IL_0322;
				case 19:
					num3 = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetSellPrice((((ChessPiece)(this)).confInfo.instanceID));
					goto IL_0571;
				case 13:
					return;
				case 28:
					((ChessPiece)(this)).FreshChessSize();
					((ChessPiece)(this)).FreshColor();
					num = (bLongPress ? 26 : 23);
					break;
				case 14:
					chessPiece2 = chessPiece3;
					tuple2 = ChessPiece.GetPlacementRequirement((cfg.Board.CChess)(cChess), (cfg.Cultivation.EAttributeType)((int)eAttributeType2.Value));
					goto IL_07b1;
				case 22:
				{
					NewbieGuideComponent newbieGuideComponent2 = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 13;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 29;
					}
					break;
				}
				case 27:
					((TMP_Text)(textMeshProUGUI3)).SetText((string)(ZString.Format((string)("{0}PT"), (num3))), (((byte)(1))) != 0);
					goto case 9;
				case 7:
					eAttributeType = null;
					goto IL_0787;
				case 29:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("LongPressItem"));
					return;
				case 2:
				case 33:
					num = 34;
					break;
				case 35:
					((ChessPiece)(this)).PlayDragSound();
					((ChessPiece)(this)).ShowTips((value));
					if ((UnityEngine.Object)(((ChessPiece)(this)).board.ShopArea) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto case 9;
				case 25:
					chessPiece2 = chessPiece3;
					tuple2 = null;
					goto IL_07b1;
				case 26:
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector);
					goto IL_0738;
				case 30:
					num3 = ((ReflectionCardShopComponent)(reflectionCardShopComponent)).GetBuyPrice((((ChessPiece)(this)).confInfo.instanceID));
					num2 = 300712;
					goto IL_0571;
				case 17:
					return;
				case 6:
					if (!((ChessPiece)(this)).board.allowCharacterCardDrag)
					{
						num = 12;
						break;
					}
					goto IL_0520;
				case 16:
					((TMP_Text)(textMeshProUGUI2)).SetText((string)(Lang.GetText((num2), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					goto case 2;
				case 21:
				{
					Transform transform4 = ((Transform)(((ChessPiece)(this)).board.ShopArea)).FindChildByName((string)("Txt"));
					if ((object)transform4 == null)
					{
						transform = transform4;
						num = 33;
					}
					else
					{
						transform = transform4;
						num = 3;
					}
					break;
				}
				case 3:
				{
					TextMeshProUGUI textMeshProUGUI = ((UnityEngine.Component)(transform)).GetComponent<TextMeshProUGUI>();
					if ((object)textMeshProUGUI == null)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 2;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 16;
					}
					break;
				}
				case 4:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == cfg.Board.ECellType.Feature)
					{
						num = 1;
						break;
					}
					goto case 9;
				case 23:
					{
						((Transform)(((UnityEngine.Component)(this)).transform)).position = (wp);
						goto IL_0738;
					}
					IL_0322:
					num = 28;
					break;
					IL_0738:
					num = 35;
					break;
					IL_0520:
					num = 32;
					break;
					IL_07b1:
					tuple = tuple2;
					chessPiece = chessPiece2;
					num = 15;
					break;
					IL_0571:
					num = 21;
					break;
					IL_0787:
					eAttributeType3 = eAttributeType;
					num = 31;
					break;
				}
			}
		}

		public void SwitchShowTips(bool bOn)
		{
			int num = ((!bOn) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					((Transform)(((UnityEngine.Component)(this)).transform)).SetParent((Transform)(((UnityEngine.Component)(((ChessPiece)(this)).board)).transform));
					((Transform)(((UnityEngine.Component)(this)).transform)).SetAsLastSibling();
					((ChessPiece)(this)).ShowTips((null));
					return;
				case 2:
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00dc;
				case 4:
					((GameObject)(((GameObject)(FeatureTipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00dc;
				case 5:
					if ((UnityEngine.Object)(CharacterTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00d1;
				case 1:
					((GameObject)(((GameObject)(CharacterTipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00d1;
				case 0:
					{
						((ChessPiece)(this)).SetPos();
						return;
					}
					IL_00dc:
					num = 0;
					break;
					IL_00d1:
					num = 2;
					break;
				}
			}
		}

		public void ShowTips(bool? isOnBuffCell = null)
		{
			int num = 15;
			Tips_Feature tips_Feature30 = default;
			Tips_Feature tips_Feature29 = default;
			ChessSaveInfo chessSaveInfo15 = default;
			int num33 = default;
			int? num32 = default;
			BattleBuildConf battleBuildConf = default;
			int? num5 = default;
			int num3 = default;
			ChessSaveInfo chessSaveInfo2 = default;
			Tips_Feature tips_Feature4 = default;
			Tips_Feature tips_Feature2 = default;
			Tips_Feature tips_Feature17 = default;
			Tips_Feature tips_Feature19 = default;
			ChessSaveInfo chessSaveInfo9 = default;
			int num18 = default;
			int? num30 = default;
			Tips_Feature tips_Feature23 = default;
			Tips_Feature tips_Feature25 = default;
			ChessSaveInfo chessSaveInfo12 = default;
			int num25 = default;
			int? num27 = default;
			BattleBuildConf battleBuildConf2 = default;
			Tips_Feature tips_Feature15 = default;
			Tips_Feature tips_Feature14 = default;
			ChessSaveInfo chessSaveInfo7 = default;
			int num16 = default;
			int? num15 = default;
			FP? fP5 = default;
			bool? flag2 = default;
			Tips_Feature tips_Feature21 = default;
			Tips_Feature tips_Feature20 = default;
			ChessSaveInfo chessSaveInfo10 = default;
			int num23 = default;
			int? num22 = default;
			int? num21 = default;
			cfg.Board.CChess cChess = default;
			Tips_Feature tips_Feature11 = default;
			Tips_Feature tips_Feature13 = default;
			ChessSaveInfo chessSaveInfo6 = default;
			int num12 = default;
			int? num14 = default;
			FP? fP4 = default;
			Tips_Feature tips_Feature6 = default;
			Tips_Feature tips_Feature7 = default;
			ChessSaveInfo chessSaveInfo3 = default;
			int num7 = default;
			int? num8 = default;
			FP? fP = default;
			int value = default;
			while (true)
			{
				Tips_Feature tips_Feature16;
				Tips_Feature tips_Feature18;
				ChessSaveInfo chessSaveInfo8;
				int num17;
				int? num19;
				Tips_Feature tips_Feature22;
				Tips_Feature tips_Feature24;
				ChessSaveInfo chessSaveInfo11;
				int num24;
				int? num26;
				FP? fP6;
				Tips_Feature tips_Feature;
				Tips_Feature tips_Feature3;
				ChessSaveInfo chessSaveInfo;
				int num2;
				int? num4;
				int? num6;
				Tips_Feature tips_Feature9;
				Tips_Feature tips_Feature8;
				ChessSaveInfo chessSaveInfo4;
				int num10;
				int? num9;
				FP? fP2;
				bool flag;
				switch (num)
				{
				case 0:
				{
					Tips_Feature tips_Feature31 = tips_Feature30;
					Tips_Feature tips_Feature32 = tips_Feature29;
					ChessSaveInfo chessSaveInfo16 = chessSaveInfo15;
					int num34 = num33;
					int? num35 = num32;
					BattleBuildConf curBattleConf2 = ((ChessPiece)(this)).board.curBattleConf;
					if (curBattleConf2 == null)
					{
						battleBuildConf = curBattleConf2;
						num5 = num35;
						num3 = num34;
						chessSaveInfo2 = chessSaveInfo16;
						tips_Feature4 = tips_Feature32;
						tips_Feature2 = tips_Feature31;
						num = 11;
					}
					else
					{
						battleBuildConf = curBattleConf2;
						num5 = num35;
						num3 = num34;
						chessSaveInfo2 = chessSaveInfo16;
						tips_Feature4 = tips_Feature32;
						tips_Feature2 = tips_Feature31;
						num = 8;
					}
					break;
				}
				case 2:
					if ((UnityEngine.Object)(CharacterTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 16:
					tips_Feature16 = tips_Feature17;
					tips_Feature18 = tips_Feature19;
					chessSaveInfo8 = chessSaveInfo9;
					num17 = num18;
					num30 = null;
					num19 = num30;
					goto IL_048a;
				case 5:
					tips_Feature22 = tips_Feature23;
					tips_Feature24 = tips_Feature25;
					chessSaveInfo11 = chessSaveInfo12;
					num24 = num25;
					num26 = num27;
					fP6 = null;
					goto IL_0514;
				case 11:
					tips_Feature = tips_Feature2;
					tips_Feature3 = tips_Feature4;
					chessSaveInfo = chessSaveInfo2;
					num2 = num3;
					num4 = num5;
					num6 = null;
					goto IL_04d0;
				case 12:
					tips_Feature16 = tips_Feature17;
					tips_Feature18 = tips_Feature19;
					chessSaveInfo8 = chessSaveInfo9;
					num17 = num18;
					num19 = battleBuildConf2.TotalStar;
					goto IL_048a;
				case 4:
					tips_Feature9 = tips_Feature15;
					tips_Feature8 = tips_Feature14;
					chessSaveInfo4 = chessSaveInfo7;
					num10 = num16;
					num9 = num15;
					fP2 = fP5;
					flag = (uint)((SkillBoard)(((ChessPiece)(this)).board)).GetChessOnBuffCell((ChessPiece)(this)) > (uint)(0);
					goto IL_055c;
				case 7:
					tips_Feature22 = tips_Feature23;
					tips_Feature24 = tips_Feature25;
					chessSaveInfo11 = chessSaveInfo12;
					num24 = num25;
					num26 = num27;
					fP6 = (FP)(num30.GetValueOrDefault());
					goto IL_0514;
				case 1:
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 13:
				{
					Tips_Feature tips_Feature28 = YIUIFactory.GetOrCreateCommon<Tips_Feature>((GameObject)(FeatureTipsRoot));
					ChessSaveInfo chessSaveInfo14 = _confInfo;
					int num31 = star;
					BattleBuildConf curBattleConf = ((ChessPiece)(this)).board.curBattleConf;
					if (curBattleConf == null)
					{
						battleBuildConf2 = curBattleConf;
						num18 = num31;
						chessSaveInfo9 = chessSaveInfo14;
						tips_Feature19 = tips_Feature28;
						tips_Feature17 = tips_Feature28;
						num = 16;
					}
					else
					{
						battleBuildConf2 = curBattleConf;
						num18 = num31;
						chessSaveInfo9 = chessSaveInfo14;
						tips_Feature19 = tips_Feature28;
						tips_Feature17 = tips_Feature28;
						num = 12;
					}
					break;
				}
				case 17:
					tips_Feature9 = tips_Feature15;
					tips_Feature8 = tips_Feature14;
					chessSaveInfo4 = chessSaveInfo7;
					num10 = num16;
					num9 = num15;
					fP2 = fP5;
					flag = flag2 == true;
					goto IL_055c;
				case 6:
				{
					Tips_Feature tips_Feature26 = tips_Feature21;
					Tips_Feature tips_Feature27 = tips_Feature20;
					ChessSaveInfo chessSaveInfo13 = chessSaveInfo10;
					int num28 = num23;
					int? num29 = num22;
					num30 = num21;
					if (!num30.HasValue)
					{
						num27 = num29;
						num25 = num28;
						chessSaveInfo12 = chessSaveInfo13;
						tips_Feature25 = tips_Feature27;
						tips_Feature23 = tips_Feature26;
						num = 5;
					}
					else
					{
						num27 = num29;
						num25 = num28;
						chessSaveInfo12 = chessSaveInfo13;
						tips_Feature25 = tips_Feature27;
						tips_Feature23 = tips_Feature26;
						num = 7;
					}
					break;
				}
				default:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(this)).confID));
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1)) ? 2 : 1);
					break;
				case 10:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30078), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					Tips_Character tips_Character = YIUIFactory.GetOrCreateCommon<Tips_Character>((GameObject)(CharacterTipsRoot));
					int num20 = ((ChessPiece)(this)).GetChessCharacterConfigID();
					((Tips_Character)(tips_Character)).SetData((num20), (BattleBuildConf)(((ChessPiece)(this)).board.curBattleConf));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Graphic)(this)).rectTransform));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((GameObject)(CharacterTipsRoot)).transform as RectTransform));
					((TipsArea)(((GameObject)(CharacterTipsRoot)).GetComponent<TipsArea>())).Update();
					((Tips_Character)(tips_Character)).Show();
					return;
				}
				case 14:
				{
					Tips_Feature tips_Feature10 = tips_Feature11;
					Tips_Feature tips_Feature12 = tips_Feature13;
					ChessSaveInfo chessSaveInfo5 = chessSaveInfo6;
					int num11 = num12;
					int? num13 = num14;
					FP? fP3 = fP4;
					flag2 = isOnBuffCell;
					if (!flag2.HasValue)
					{
						fP5 = fP3;
						num15 = num13;
						num16 = num11;
						chessSaveInfo7 = chessSaveInfo5;
						tips_Feature14 = tips_Feature12;
						tips_Feature15 = tips_Feature10;
						num = 4;
					}
					else
					{
						fP5 = fP3;
						num15 = num13;
						num16 = num11;
						chessSaveInfo7 = chessSaveInfo5;
						tips_Feature14 = tips_Feature12;
						tips_Feature15 = tips_Feature10;
						num = 17;
					}
					break;
				}
				case 3:
					if (((ChessPiece)(this)).board.curBattleConf != null)
					{
						num = 10;
						break;
					}
					return;
				case 9:
				{
					Tips_Feature tips_Feature5 = tips_Feature6;
					((Tips_Feature)(tips_Feature7)).SetData((chessSaveInfo3), (num7), (num8), (fP), ((byte)value != 0));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Graphic)(this)).rectTransform));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((GameObject)(FeatureTipsRoot)).transform as RectTransform));
					featureTipsArea = ((GameObject)(FeatureTipsRoot)).GetComponent<TipsArea>();
					((TipsArea)(featureTipsArea)).AlignTopOnOverflow = (((((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)(0)) ? ((byte)1) : ((byte)0))) != 0;
					((Behaviour)(featureTipsArea)).enabled = (((byte)(1))) != 0;
					((TipsArea)(featureTipsArea)).Update();
					((Tips_Feature)(tips_Feature5)).Show();
					return;
				}
				case 8:
					{
						tips_Feature = tips_Feature2;
						tips_Feature3 = tips_Feature4;
						chessSaveInfo = chessSaveInfo2;
						num2 = num3;
						num4 = num5;
						num6 = battleBuildConf.TotalCost;
						goto IL_04d0;
					}
					IL_055c:
					value = (flag ? 1 : 0);
					fP = fP2;
					num8 = num9;
					num7 = num10;
					chessSaveInfo3 = chessSaveInfo4;
					tips_Feature7 = tips_Feature8;
					tips_Feature6 = tips_Feature9;
					num = 9;
					break;
					IL_04d0:
					num21 = num6;
					num22 = num4;
					num23 = num2;
					chessSaveInfo10 = chessSaveInfo;
					tips_Feature20 = tips_Feature3;
					tips_Feature21 = tips_Feature;
					num = 6;
					break;
					IL_0514:
					fP4 = fP6;
					num14 = num26;
					num12 = num24;
					chessSaveInfo6 = chessSaveInfo11;
					tips_Feature13 = tips_Feature24;
					tips_Feature11 = tips_Feature22;
					num = 14;
					break;
					IL_048a:
					num32 = num19;
					num33 = num17;
					chessSaveInfo15 = chessSaveInfo8;
					tips_Feature29 = tips_Feature18;
					tips_Feature30 = tips_Feature16;
					num = 0;
					break;
				}
			}
		}

		public void RefreshFeatureTipsActivation(bool active)
		{
						goto __obf_state_52_default;
			__obf_state_52_2:
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((GameObject)(FeatureTipsRoot)).transform as RectTransform));
				((TipsArea)(((GameObject)(FeatureTipsRoot)).GetComponent<TipsArea>())).Update();
				return;
			__obf_state_52_default:
				if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1))
				{
					return;
				}
				goto __obf_state_52_0;
			__obf_state_52_1:
				if (((GameObject)(FeatureTipsRoot)).activeSelf)
				{
					goto __obf_state_52_3;
				}
				return;
			__obf_state_52_3:
				if (((Tips_Feature)(YIUIFactory.GetOrCreateCommon<Tips_Feature>((GameObject)(FeatureTipsRoot)))).SetFeatureActivation((active)))
				{
					goto __obf_state_52_2;
				}
				return;
			__obf_state_52_0:
				if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_52_1;
				}
				return;


		}

		internal void RefreshDragFeatureTips(bool active, DetailBoard preview, Vector2_Int pos)
		{
			int num = 28;
			Tips_Feature tips_Feature32 = default;
			ref(ulong, ulong, int?)? reference7 = default;
			DetailBoard detailBoard7 = default;
			Vector2_Int vector2_Int8 = default;
			cfg.Cultivation.EAttributeType? eAttributeType7 = default;
			(int, bool, EChessCheckRange)? tuple2 = default;
			Tips_Feature tips_Feature10 = default;
			ref(ulong, ulong, int?)? reference3 = default;
			DetailBoard detailBoard3 = default;
			Vector2_Int vector2_Int3 = default;
			cfg.Cultivation.EAttributeType? eAttributeType3 = default;
			Tips_Feature tips_Feature12 = default;
			Tips_Feature tips_Feature14 = default;
			int? num6 = default;
			Tips_Feature tips_Feature5 = default;
			ulong? num3 = default;
			(ulong, ulong, int?)? tuple = default;
			ulong? num13 = default;
			Tips_Feature tips_Feature23 = default;
			Tips_Feature tips_Feature16 = default;
			Vector2_Int vector2_Int2 = default;
			DetailBoard detailBoard2 = default;
			ref(ulong, ulong, int?)? reference2 = default;
			Tips_Feature tips_Feature4 = default;
			ChessPiece chessPiece3 = default;
			RectInt? rectInt2 = default;
			ChessPiece chessPiece = default;
			cfg.Board.CChess cChess = default;
			cfg.Cultivation.EAttributeType? eAttributeType2 = default;
			Tips_Feature tips_Feature7 = default;
			Tips_Feature tips_Feature9 = default;
			Tips_Feature tips_Feature18 = default;
			Tips_Feature tips_Feature2 = default;
			Tips_Feature tips_Feature26 = default;
			Tips_Feature tips_Feature28 = default;
			int? num18 = default;
			Tips_Feature tips_Feature24 = default;
			ref(ulong, ulong, int?)? reference5 = default;
			DetailBoard detailBoard5 = default;
			Vector2_Int vector2_Int5 = default;
			cfg.Cultivation.EAttributeType? eAttributeType5 = default;
			int num16 = default;
			Tips_Feature tips_Feature20 = default;
			Tips_Feature tips_Feature21 = default;
			int? num10 = default;
			int num11 = default;
			Tips_Feature tips_Feature19 = default;
			ulong? num8 = default;
			long num9 = default;
			while (true)
			{
				Tips_Feature tips_Feature29;
				ref(ulong, ulong, int?)? reference6;
				DetailBoard detailBoard6;
				Vector2_Int vector2_Int6;
				cfg.Cultivation.EAttributeType? eAttributeType6;
				int num19;
				Tips_Feature tips_Feature11;
				Tips_Feature tips_Feature13;
				int? num5;
				int num7;
				ChessPiece chessPiece2;
				RectInt? rectInt;
				Tips_Feature tips_Feature15;
				Tips_Feature tips_Feature6;
				Tips_Feature tips_Feature8;
				int? num4;
				Tips_Feature tips_Feature22;
				ulong? num12;
				long num14;
				Tips_Feature tips_Feature17;
				Tips_Feature tips_Feature3;
				ref(ulong, ulong, int?)? reference;
				DetailBoard detailBoard;
				Vector2_Int vector2_Int;
				cfg.Cultivation.EAttributeType? eAttributeType;
				Tips_Feature tips_Feature;
				ulong? num2;
				switch (num)
				{
				case 23:
					tips_Feature29 = tips_Feature32;
					reference6 = ref reference7;
					detailBoard6 = detailBoard7;
					vector2_Int6 = vector2_Int8;
					eAttributeType6 = eAttributeType7;
					num19 = (int)tuple2.GetValueOrDefault().Item3;
					goto IL_04dd;
				case 13:
				{
					Tips_Feature tips_Feature34 = tips_Feature10;
					ref(ulong, ulong, int?)? reference8 = ref reference3;
					DetailBoard detailBoard8 = detailBoard3;
					Vector2_Int vector2_Int9 = vector2_Int3;
					cfg.Cultivation.EAttributeType? eAttributeType8 = eAttributeType3;
					if (!tuple2.HasValue)
					{
						eAttributeType7 = eAttributeType8;
						vector2_Int8 = vector2_Int9;
						detailBoard7 = detailBoard8;
						reference7 = ref reference8;
						tips_Feature32 = tips_Feature34;
						num = 15;
					}
					else
					{
						eAttributeType7 = eAttributeType8;
						vector2_Int8 = vector2_Int9;
						detailBoard7 = detailBoard8;
						reference7 = ref reference8;
						tips_Feature32 = tips_Feature34;
						num = 23;
					}
					break;
				}
				case 9:
					tips_Feature11 = tips_Feature12;
					tips_Feature13 = tips_Feature14;
					num5 = num6;
					num7 = 0;
					goto IL_0559;
				case 5:
				{
					Tips_Feature tips_Feature35 = tips_Feature5;
					ulong? num20 = num3;
					if (!tuple.HasValue)
					{
						num13 = num20;
						tips_Feature23 = tips_Feature35;
						num = 25;
					}
					else
					{
						num13 = num20;
						tips_Feature23 = tips_Feature35;
						num = 22;
					}
					break;
				}
				case 29:
				{
					Tips_Feature tips_Feature31 = tips_Feature16;
					Vector2_Int vector2_Int7 = pos;
					if (!tuple2.HasValue)
					{
						vector2_Int2 = vector2_Int7;
						detailBoard2 = preview;
						reference2 = ref tuple;
						tips_Feature4 = tips_Feature31;
						num = 17;
					}
					else
					{
						vector2_Int2 = vector2_Int7;
						detailBoard2 = preview;
						reference2 = ref tuple;
						tips_Feature4 = tips_Feature31;
						num = 19;
					}
					break;
				}
				case 7:
					if (((GameObject)(FeatureTipsRoot)).activeSelf)
					{
						num = 0;
						break;
					}
					return;
				case 14:
					chessPiece3.dragTipsCells = rectInt2;
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 4:
					chessPiece2 = chessPiece;
					rectInt = new RectInt(pos.x, pos.y, ((ChessPiece)(this)).Size.x, ((ChessPiece)(this)).Size.y);
					goto IL_0447;
				case 0:
					tips_Feature15 = YIUIFactory.GetOrCreateCommon<Tips_Feature>((GameObject)(FeatureTipsRoot));
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(this)).confID));
					eAttributeType2 = ChessPiece.GetPlacementAttribute((cfg.numeric.ENumericId)((int)((cfg.Board.CChess)(cChess)).KeyNumeric));
					tuple2 = dragRequirement;
					tuple = null;
					if (preview != null)
					{
						tips_Feature16 = tips_Feature15;
						num = 20;
						break;
					}
					goto IL_04f5;
				case 12:
					tips_Feature6 = tips_Feature7;
					tips_Feature8 = tips_Feature9;
					num4 = null;
					goto IL_0523;
				case 18:
				{
					Tips_Feature tips_Feature33 = tips_Feature16;
					if (!tuple.HasValue)
					{
						tips_Feature9 = tips_Feature33;
						tips_Feature7 = tips_Feature33;
						num = 12;
					}
					else
					{
						tips_Feature9 = tips_Feature33;
						tips_Feature7 = tips_Feature33;
						num = 21;
					}
					break;
				}
				case 15:
					tips_Feature29 = tips_Feature32;
					reference6 = ref reference7;
					detailBoard6 = detailBoard7;
					vector2_Int6 = vector2_Int8;
					eAttributeType6 = eAttributeType7;
					num19 = 3;
					goto IL_04dd;
				default:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1))
					{
						return;
					}
					num = 2;
					break;
				case 3:
				{
					Tips_Feature tips_Feature30 = tips_Feature18;
					if (!tuple.HasValue)
					{
						tips_Feature2 = tips_Feature30;
						num = 6;
					}
					else
					{
						tips_Feature2 = tips_Feature30;
						num = 1;
					}
					break;
				}
				case 24:
					chessPiece2 = chessPiece;
					rectInt = null;
					goto IL_0447;
				case 27:
				{
					Tips_Feature tips_Feature25 = tips_Feature26;
					Tips_Feature tips_Feature27 = tips_Feature28;
					int? num17 = num18;
					if (!tuple2.HasValue)
					{
						num6 = num17;
						tips_Feature14 = tips_Feature27;
						tips_Feature12 = tips_Feature25;
						num = 9;
					}
					else
					{
						num6 = num17;
						tips_Feature14 = tips_Feature27;
						tips_Feature12 = tips_Feature25;
						num = 10;
					}
					break;
				}
				case 8:
				{
					tips_Feature15 = tips_Feature24;
					ref(ulong, ulong, int?)? reference4 = ref reference5;
					DetailBoard detailBoard4 = detailBoard5;
					Vector2_Int vector2_Int4 = vector2_Int5;
					cfg.Cultivation.EAttributeType? eAttributeType4 = eAttributeType5;
					int num15 = num16;
					TraceRt.ViewEnter((252608810));
					(ulong, ulong, int?) value = BattleAPI.GetPlacementPreview((DetailBoard)(detailBoard4), (vector2_Int4), (eAttributeType4), (EChessCheckRange)(num15));
					TraceRt.ViewExit();
					reference4 = value;
					goto IL_04f5;
				}
				case 22:
					tips_Feature22 = tips_Feature23;
					num12 = num13;
					num14 = (long)tuple.GetValueOrDefault().Item2;
					goto IL_05d5;
				case 25:
					tips_Feature22 = tips_Feature23;
					num12 = num13;
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05d5;
				case 11:
				{
					tips_Feature17 = tips_Feature20;
					bool flag = ((Tips_Feature)(tips_Feature21)).SetPlacementValue((num10), (num11));
					if (((Tips_Feature)(tips_Feature17)).SetFeatureActivation((active)) | flag)
					{
						tips_Feature18 = tips_Feature17;
						num = 16;
						break;
					}
					goto IL_057b;
				}
				case 2:
					if (preview != null)
					{
						chessPiece = this;
						num = 4;
					}
					else
					{
						chessPiece = this;
						num = 24;
					}
					break;
				case 26:
					((Tips_Feature)(tips_Feature19)).SetPlacementChecks((num8), ((ulong)num9));
					return;
				case 16:
					tips_Feature17 = tips_Feature18;
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((GameObject)(FeatureTipsRoot)).transform as RectTransform));
					goto IL_057b;
				case 20:
					tips_Feature15 = tips_Feature16;
					if (((cfg.Board.CChess)(cChess)).Type == cfg.Board.ECellType.Feature)
					{
						tips_Feature16 = tips_Feature15;
						num = 29;
						break;
					}
					goto IL_04f5;
				case 10:
					tips_Feature11 = tips_Feature12;
					tips_Feature13 = tips_Feature14;
					num5 = num6;
					num7 = tuple2.GetValueOrDefault().Item1;
					goto IL_0559;
				case 19:
					tips_Feature3 = tips_Feature4;
					reference = ref reference2;
					detailBoard = detailBoard2;
					vector2_Int = vector2_Int2;
					eAttributeType = eAttributeType2;
					goto IL_049b;
				case 21:
					tips_Feature6 = tips_Feature7;
					tips_Feature8 = tips_Feature9;
					num4 = tuple.GetValueOrDefault().Item3;
					goto IL_0523;
				case 6:
					tips_Feature = tips_Feature2;
					num2 = null;
					goto IL_05a5;
				case 17:
					tips_Feature3 = tips_Feature4;
					reference = ref reference2;
					detailBoard = detailBoard2;
					vector2_Int = vector2_Int2;
					eAttributeType = null;
					goto IL_049b;
				case 1:
					{
						tips_Feature = tips_Feature2;
						num2 = tuple.GetValueOrDefault().Item1;
						goto IL_05a5;
					}
					IL_05a5:
					num3 = num2;
					tips_Feature5 = tips_Feature;
					num = 5;
					break;
					IL_049b:
					eAttributeType3 = eAttributeType;
					vector2_Int3 = vector2_Int;
					detailBoard3 = detailBoard;
					reference3 = ref reference;
					tips_Feature10 = tips_Feature3;
					num = 13;
					break;
					IL_04f5:
					tips_Feature16 = tips_Feature15;
					num = 18;
					break;
					IL_0447:
					rectInt2 = rectInt;
					chessPiece3 = chessPiece2;
					num = 14;
					break;
					IL_057b:
					tips_Feature18 = tips_Feature17;
					num = 3;
					break;
					IL_05d5:
					num9 = num14;
					num8 = num12;
					tips_Feature19 = tips_Feature22;
					num = 26;
					break;
					IL_04dd:
					num16 = num19;
					eAttributeType5 = eAttributeType6;
					vector2_Int5 = vector2_Int6;
					detailBoard5 = detailBoard6;
					reference5 = ref reference6;
					tips_Feature24 = tips_Feature29;
					num = 8;
					break;
					IL_0559:
					num11 = num7;
					num10 = num5;
					tips_Feature21 = tips_Feature13;
					tips_Feature20 = tips_Feature11;
					num = 11;
					break;
					IL_0523:
					num18 = num4;
					tips_Feature28 = tips_Feature8;
					tips_Feature26 = tips_Feature6;
					num = 27;
					break;
				}
			}
		}

		public unsafe void OnBeginDrag(PointerEventData eventData)
		{
			int num = 6;
			IScrollHandler scrollHandler = default;
			bool flag2 = default;
			bool flag = default;
			UnityEngine.UI.LoopScrollRectBase loopScrollRectBase = default;
			ScrollRect scrollRect = default;
			float num2 = default;
			Vector2 vector3 = default;
			Vector3 vector2 = default;
			float num3 = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					scrollHandler = ((UnityEngine.Component)(((UnityEngine.Component)(holdInfo.slot)).transform)).GetComponentInParent<IScrollHandler>();
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					loopScrollRectBase = scrollHandler as UnityEngine.UI.LoopScrollRectBase;
					num = (((object)loopScrollRectBase != null) ? 14 : 1);
					break;
				case 10:
					bLockNoDrag = (byte)(1) != 0;
					goto IL_02c8;
				default:
					bStartDrag = (byte)(1) != 0;
					lastDragPos = new Vector2_Int(ExprUtility.Multiply((-996003215), (1729716958)), -2);
					if (!((SkillBoard)(((ChessPiece)(this)).board)).bCanEdite)
					{
						return;
					}
					num = 21;
					break;
				case 14:
					flag2 = ((UnityEngine.UI.LoopScrollRectBase)(scrollHandler as UnityEngine.UI.LoopScrollRectBase)).horizontal;
					num = ((!flag2) ? 5 : 12);
					break;
				case 1:
					scrollRect = scrollHandler as ScrollRect;
					if ((object)scrollRect != null)
					{
						num = 9;
						break;
					}
					goto IL_0479;
				case 17:
					if (!((double)num2 >= 1402240043))
					{
						num = 13;
						break;
					}
					goto IL_03a0;
				case 5:
					flag = ((UnityEngine.UI.LoopScrollRectBase)(loopScrollRectBase)).vScrollingNeeded;
					goto IL_0479;
				case 18:
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector3);
					vector3 = ((ChessPiece)(this)).ClampToCanvas((vector3));
					vector2 = ((Transform)(m_CanvasRectTransform)).TransformPoint(((Vector3)(vector3)));
					if (holdInfo.type == (EChessHoldType)2)
					{
						num = 23;
						break;
					}
					goto IL_04e7;
				case 13:
					if ((double)num3 <= -397615711)
					{
						goto IL_03a0;
					}
					goto IL_04e7;
				case 23:
					if (!bInDrag)
					{
						num = 19;
						break;
					}
					goto IL_04e7;
				case 7:
					if (!((GameObject)(((UnityEngine.Component)(holdInfo.slot)).gameObject)).activeSelf)
					{
						return;
					}
					num = 2;
					break;
				case 22:
					flag = ((ScrollRect)(scrollRect)).vScrollingNeeded;
					goto IL_0479;
				case 21:
					if (((ChessPiece)(this)).board.allowCharacterCardDrag && ClientSceneManagerComponent.Instance != null)
					{
						num = 18;
						break;
					}
					return;
				case 3:
					if ((double)num3 > -1364698239)
					{
						num = 10;
						break;
					}
					goto IL_02c8;
				case 11:
					((ChessPiece)(this)).StartDrag((vector2), (((byte)(0))) != 0);
					return;
				case 0:
					vector = (vector2) - (lastPos);
					num3 = ((Vector3*)((nint)(&vector)))->magnitude;
					if (((Vector3*)((nint)(&vector)))->magnitude != 1913848805)
					{
						num = 8;
						break;
					}
					return;
				case 9:
					flag2 = ((ScrollRect)(scrollHandler as ScrollRect)).horizontal;
					num = (flag2 ? 16 : 22);
					break;
				case 16:
					flag = ((ScrollRect)(scrollRect)).hScrollingNeeded;
					goto IL_0479;
				case 19:
					if (!(UnityEngine.Object)(holdInfo.slot) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					return;
				case 8:
					lastPos = vector2;
					((Vector3*)((nint)(&vector)))->Normalize();
					num2 = Mathf.Abs((vector.y));
					if (flag2)
					{
						num = 4;
						break;
					}
					goto IL_03b8;
				case 15:
					((IBeginDragHandler)(scrollHandler as IBeginDragHandler)).OnBeginDrag((PointerEventData)(eventData));
					return;
				case 12:
					flag = ((UnityEngine.UI.LoopScrollRectBase)(loopScrollRectBase)).hScrollingNeeded;
					goto IL_0479;
				case 4:
					num2 = Mathf.Abs((vector.x));
					goto IL_03b8;
				case 20:
					{
						if (!(UnityEngine.Object)(holdInfo.slot.chess) != (UnityEngine.Object)(this))
						{
							num = 7;
							break;
						}
						return;
					}
					IL_04e7:
					num = 11;
					break;
					IL_03b8:
					num = 17;
					break;
					IL_03a0:
					num = 3;
					break;
					IL_0479:
					if (!flag)
					{
						scrollHandler = null;
					}
					if (scrollHandler != null)
					{
						num = 0;
						break;
					}
					goto IL_04e7;
					IL_02c8:
					num = 15;
					break;
				}
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			int num = 1;
			ScrollRect scrollRect = default;
			UnityEngine.UI.LoopScrollRectBase loopScrollRectBase = default;
			IScrollHandler scrollHandler = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((GameObject)(CharacterTipsRoot)).SetActive((((byte)(0))) != 0);
					return;
				case 10:
					((ScrollRect)(scrollRect)).OnEndDrag((PointerEventData)(eventData));
					goto IL_02f1;
				case 18:
					((Tips_Character)(YIUIFactory.GetOrCreateCommon<Tips_Character>((GameObject)(CharacterTipsRoot)))).Hide();
					goto IL_01ab;
				case 5:
					if (!((ChessPiece)(this)).board.allowCharacterCardDrag)
					{
						return;
					}
					num = 11;
					break;
				case 7:
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0346;
				case 6:
					((Tips_Feature)(YIUIFactory.GetOrCreateCommon<Tips_Feature>((GameObject)(FeatureTipsRoot)))).Hide();
					goto IL_0346;
				case 3:
					((Behaviour)(featureTipsArea)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_0383;
				case 12:
					((UnityEngine.UI.LoopScrollRectBase)(loopScrollRectBase)).OnEndDrag((PointerEventData)(eventData));
					goto IL_02f1;
				case 17:
					if ((UnityEngine.Object)(CharacterTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				default:
					bStartDrag = (byte)(0) != 0;
					if ((UnityEngine.Object)(featureTipsArea))
					{
						num = 3;
						break;
					}
					goto IL_0383;
				case 14:
					scrollRect = scrollHandler as ScrollRect;
					if ((object)scrollRect != null)
					{
						num = 10;
						break;
					}
					goto IL_02f1;
				case 13:
					bInDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(this)).confID)))).Type)) == (cfg.Board.ECellType)(1)) ? 4 : 0);
					break;
				case 15:
					if (!bInDrag)
					{
						num = 8;
						break;
					}
					goto IL_02f1;
				case 11:
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					if (ClientSceneManagerComponent.Instance != null)
					{
						num = 19;
						break;
					}
					goto IL_02f1;
				case 19:
					if (holdInfo.type == (EChessHoldType)2)
					{
						num = 15;
						break;
					}
					goto IL_02f1;
				case 4:
					if ((UnityEngine.Object)(CharacterTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_01ab;
				case 2:
					if (((SkillBoard)(((ChessPiece)(this)).board)).bCanEdite)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					scrollHandler = ((UnityEngine.Component)(((UnityEngine.Component)(holdInfo.slot)).transform)).GetComponentInParent<IScrollHandler>();
					loopScrollRectBase = scrollHandler as UnityEngine.UI.LoopScrollRectBase;
					num = (((object)loopScrollRectBase == null) ? 14 : 12);
					break;
				case 16:
					{
						((GameObject)(FeatureTipsRoot)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0383:
					num = 2;
					break;
					IL_0346:
					num = 17;
					break;
					IL_02f1:
					num = 13;
					break;
					IL_01ab:
					num = 7;
					break;
				}
			}
		}

		public unsafe void OnDrag(PointerEventData eventData)
		{
			int num = 11;
			IScrollHandler scrollHandler = default;
			Vector3 vector2 = default;
			float num2 = default;
			Vector2_Int vector2_Int = default;
			float num4 = default;
			GameObject gameObject2 = default;
			bool flag3 = default;
			UnityEngine.UI.LoopScrollRectBase loopScrollRectBase = default;
			bool flag4 = default;
			Vector3 vector3 = default;
			bool flag = default;
			GameObject gameObject3 = default;
			int num6 = default;
			int num7 = default;
			bool flag2 = default;
			ScrollRect scrollRect = default;
			Vector2 vector = default;
			while (true)
			{
				int num3;
				GameObject gameObject;
				int num5;
				switch (num)
				{
				case 13:
					((IDragHandler)(scrollHandler as IDragHandler)).OnDrag((PointerEventData)(eventData));
					return;
				case 35:
					((ChessPiece)(this)).StartDrag((vector2), (((byte)(0))) != 0);
					return;
				default:
					if (!((SkillBoard)(((ChessPiece)(this)).board)).bCanEdite)
					{
						return;
					}
					num = 23;
					break;
				case 39:
					num3 = 0;
					goto IL_0782;
				case 31:
					if (!bInDrag)
					{
						num = 5;
						break;
					}
					goto IL_02c9;
				case 14:
					if ((double)num2 > -1364698239)
					{
						num = 20;
						break;
					}
					goto IL_02e1;
				case 36:
					if (((SkillBoard)(((ChessPiece)(this)).board)).IsOutOfBoard((ChessPiece)(this), (RectTransform)(m_CanvasRectTransform), out vector2_Int))
					{
						num = 27;
						break;
					}
					goto IL_059e;
				case 37:
					if ((UnityEngine.Object)(holdInfo.slot.chess) != (UnityEngine.Object)(this))
					{
						return;
					}
					num = 38;
					break;
				case 5:
					if (!(UnityEngine.Object)(holdInfo.slot) == (UnityEngine.Object)(null))
					{
						num = 37;
						break;
					}
					return;
				case 29:
					if (!((double)num4 >= 1402240043))
					{
						num = 40;
						break;
					}
					goto IL_0582;
				case 17:
					num3 = ((holdInfo.slot.type == (EChessSlotType)2) ? 1 : 0);
					goto IL_0782;
				case 25:
					if ((vector2_Int) != (lastDragPos))
					{
						num = 0;
						break;
					}
					goto IL_0651;
				case 18:
					gameObject = gameObject2;
					num5 = 0;
					goto IL_07ac;
				case 0:
					lastDragPos = vector2_Int;
					((SkillBoard)(((ChessPiece)(this)).board)).TryGetHoldResult((ChessPiece)(this), (vector2_Int));
					goto IL_0651;
				case 16:
					num3 = 1;
					goto IL_0782;
				case 27:
					vector2_Int = new Vector2_Int(-1, -1);
					goto IL_059e;
				case 34:
					flag3 = ((UnityEngine.UI.LoopScrollRectBase)(loopScrollRectBase)).hScrollingNeeded;
					goto IL_056a;
				case 40:
					if (!((double)num2 <= -397615711))
					{
						goto IL_0253;
					}
					goto IL_0582;
				case 4:
					gameObject = gameObject2;
					num5 = (((flag4 ? 1 : 0) == 0) ? 1 : 0);
					goto IL_07ac;
				case 38:
					if (!((GameObject)(((UnityEngine.Component)(holdInfo.slot)).gameObject)).activeSelf)
					{
						return;
					}
					num = 8;
					break;
				case 30:
					lastPos = vector2;
					((Vector3*)((nint)(&vector3)))->Normalize();
					num4 = Mathf.Abs((vector3.y));
					if (flag)
					{
						num = 15;
						break;
					}
					goto IL_046e;
				case 7:
					((GameObject)(gameObject3)).SetActive((((byte)num6)) != 0);
					goto IL_0621;
				case 6:
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector2);
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)(1))
					{
						num = 10;
						break;
					}
					goto IL_0621;
				case 26:
					flag3 = ((UnityEngine.UI.LoopScrollRectBase)(loopScrollRectBase)).vScrollingNeeded;
					goto IL_056a;
				case 21:
				{
					flag4 = (byte)num7 != 0;
					GameObject gameObject4 = ((UnityEngine.Component)(((ChessPiece)(this)).board.ShopArea)).gameObject;
					if (flag2)
					{
						gameObject2 = gameObject4;
						num = 4;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 18;
					}
					break;
				}
				case 20:
					bLockNoDrag = (byte)(1) != 0;
					goto IL_02e1;
				case 10:
					if ((UnityEngine.Object)(((ChessPiece)(this)).board.ShopArea) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0621;
				case 1:
					scrollRect = scrollHandler as ScrollRect;
					if ((object)scrollRect != null)
					{
						num = 19;
						break;
					}
					goto IL_056a;
				case 2:
					((ChessPiece)(this)).UpdateDragTips();
					return;
				case 24:
					flag3 = ((ScrollRect)(scrollRect)).vScrollingNeeded;
					goto IL_056a;
				case 33:
					flag = ((UnityEngine.UI.LoopScrollRectBase)(scrollHandler as UnityEngine.UI.LoopScrollRectBase)).horizontal;
					num = (flag ? 34 : 26);
					break;
				case 23:
					if (((ChessPiece)(this)).board.allowCharacterCardDrag && ClientSceneManagerComponent.Instance != null)
					{
						num = 9;
						break;
					}
					return;
				case 8:
					scrollHandler = ((UnityEngine.Component)(((UnityEngine.Component)(holdInfo.slot)).transform)).GetComponentInParent<IScrollHandler>();
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					loopScrollRectBase = scrollHandler as UnityEngine.UI.LoopScrollRectBase;
					num = (((object)loopScrollRectBase == null) ? 1 : 33);
					break;
				case 32:
					flag3 = ((ScrollRect)(scrollRect)).hScrollingNeeded;
					goto IL_056a;
				case 28:
					if (!bLockNoDrag)
					{
						num = 29;
						break;
					}
					goto IL_0582;
				case 3:
					flag2 = (byte)(1) != 0;
					num = ((UnityEngine.Object)(holdInfo.slot) != (UnityEngine.Object)(null) ? 12 : 39);
					break;
				case 12:
					num = ((holdInfo.slot.type == (EChessSlotType)(1)) ? 16 : 17);
					break;
				case 15:
					num4 = Mathf.Abs((vector3.x));
					goto IL_046e;
				case 19:
					flag = ((ScrollRect)(scrollHandler as ScrollRect)).horizontal;
					num = (flag ? 32 : 24);
					break;
				case 22:
					vector3 = (vector2) - (lastPos);
					num2 = ((Vector3*)((nint)(&vector3)))->magnitude;
					if (((Vector3*)((nint)(&vector3)))->magnitude != 1913848805)
					{
						num = 30;
						break;
					}
					return;
				case 9:
					{
						RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector);
						vector = ((ChessPiece)(this)).ClampToCanvas((vector));
						vector2 = ((Transform)(m_CanvasRectTransform)).TransformPoint(((Vector3)(vector)));
						if (holdInfo.type == (EChessHoldType)2)
						{
							num = 31;
							break;
						}
						goto IL_02c9;
					}
					IL_0253:
					num = 35;
					break;
					IL_07ac:
					num6 = num5;
					gameObject3 = gameObject;
					num = 7;
					break;
					IL_0651:
					num = 2;
					break;
					IL_02c9:
					num = 6;
					break;
					IL_0582:
					num = 14;
					break;
					IL_0782:
					num7 = num3;
					num = 21;
					break;
					IL_0621:
					num = 36;
					break;
					IL_059e:
					num = 25;
					break;
					IL_046e:
					num = 28;
					break;
					IL_056a:
					if (!flag3)
					{
						scrollHandler = null;
					}
					if (scrollHandler != null)
					{
						num = 22;
						break;
					}
					goto IL_0253;
					IL_02e1:
					num = 13;
					break;
				}
			}
		}

		protected unsafe Vector2 ClampToCanvas(Vector2 position)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_CanvasRectTransform) != (UnityEngine.Object)(null))
					{
						break;
					}
					return position;
				case 0:
				{
					Rect rect = ((RectTransform)(m_CanvasRectTransform)).rect;
					Rect rect2 = ((RectTransform)(((Graphic)(this)).rectTransform)).rect;
					Vector2 vector = ((Rect*)((nint)(&rect2)))->size;
					float x = Mathf.Clamp((position.x), (((Rect*)((nint)(&rect)))->xMin + vector.x / -1492999995), (ExprUtility.Subtract((((Rect*)((nint)(&rect)))->xMax), (vector.x / -1492999995))));
					float y = Mathf.Clamp((position.y), (((Rect*)((nint)(&rect)))->yMin + vector.y / -1492999995), (((Rect*)((nint)(&rect)))->yMax - ExprUtility.Divide((vector.y), (-1492999995))));
					return new Vector2(x, y);
				}
				}
				num = 0;
			}
		}

		internal unsafe static bool SharesDragEdge(RectInt card, RectInt role)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 <= 0)
					{
						goto IL_00d4;
					}
					num = 2;
					break;
				default:
					num2 = Math.Min(((RectInt*)((nint)(&card)))->xMax, ((RectInt*)((nint)(&role)))->xMax) - Math.Max(((RectInt*)((nint)(&card)))->xMin, ((RectInt*)((nint)(&role)))->xMin);
					num3 = Math.Min(((RectInt*)((nint)(&card)))->yMax, ((RectInt*)((nint)(&role)))->yMax) - Math.Max(((RectInt*)((nint)(&card)))->yMin, ((RectInt*)((nint)(&role)))->yMin);
					if (num2 == 0)
					{
						num = 4;
						break;
					}
					goto IL_00d4;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return num2 > 0;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_00d4:
					num = ((num3 != 0) ? 0 : 3);
					break;
				}
			}
		}

		private unsafe void UpdateDragTips()
		{
			int num = 3;
			Rect rect3 = default;
			ChessPiece current = default;
			float num4 = default;
			Rect rect4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (bInDrag)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					((Behaviour)(featureTipsArea)).enabled = (((byte)(0))) != 0;
					goto IL_0043;
				case 1:
					if ((UnityEngine.Object)(featureTipsArea))
					{
						num = 0;
						break;
					}
					return;
				case 7:
					((TipsArea)(featureTipsArea)).Update();
					if (!dragTipsCells.HasValue)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					if (((Behaviour)(featureTipsArea)).enabled)
					{
						num = 6;
						break;
					}
					goto IL_0043;
				case 5:
					if (((ChessPiece)(this)).CellType == cfg.Board.ECellType.Feature)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					if (((GameObject)(FeatureTipsRoot)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					{
						RectTransform rectTransform = (RectTransform)((GameObject)(FeatureTipsRoot)).transform;
						Rect rect = ((ChessPiece)(this)).CanvasRect((RectTransform)(rectTransform));
						float x = ((Rect*)((nint)(&rect)))->center.x;
						Rect rect2 = ((ChessPiece)(this)).CanvasRect((RectTransform)(((Graphic)(this)).rectTransform));
						bool flag = x < ((Rect*)((nint)(&rect2)))->center.x;
						float num2 = 1913848805;
						bool flag2 = (byte)(0) != 0;
						List<ChessPiece>.Enumerator enumerator = ((ChessPiece)(this)).board.ChessList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02a7:
								num = 3;
								while (true)
								{
									float num3;
									switch (num)
									{
									case 9:
										if (!(((Rect*)((nint)(&rect3)))->yMin >= ((Rect*)((nint)(&rect)))->yMax))
										{
											num = 6;
											continue;
										}
										break;
									case 10:
										num3 = Mathf.Min((num2), (((Rect*)((nint)(&rect3)))->xMin - ((Rect*)((nint)(&rect)))->xMax));
										goto IL_03fe;
									case 5:
										if (ChessPiece.SharesDragEdge((dragTipsCells.Value), (new RectInt(((ChessPiece)(current)).Pos.x, ((ChessPiece)(current)).Pos.y, ((ChessPiece)(current)).Size.x, ((ChessPiece)(current)).Size.y))))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										rect3 = ((ChessPiece)(this)).CanvasRect((RectTransform)(((Graphic)(current)).rectTransform));
										if (!(((Rect*)((nint)(&rect3)))->yMax <= ((Rect*)((nint)(&rect)))->yMin))
										{
											num = 9;
											continue;
										}
										break;
									case 6:
										flag2 |= ((Rect*)((nint)(&rect)))->Overlaps((rect3));
										num = ((!flag) ? 0 : 10);
										continue;
									case 8:
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1))
										{
											num = 5;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										num3 = Mathf.Max((num2), (((Rect*)((nint)(&rect3)))->xMax - ((Rect*)((nint)(&rect)))->xMin));
										goto IL_03fe;
									case 1:
										if (((Behaviour)(current)).isActiveAndEnabled)
										{
											num = 8;
											continue;
										}
										break;
									case 4:
										num2 = num4;
										break;
									case 3:
										{
											if (enumerator.MoveNext())
											{
												num = 7;
												continue;
											}
											goto end_IL_01b9;
										}
										IL_03fe:
										num4 = num3;
										num = 4;
										continue;
									}
									goto IL_02a7;
									continue;
									end_IL_01b9:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (ExprUtility.Add((((Rect*)((nint)(&rect)))->xMax), (num2)) > ((Rect*)((nint)(&rect4)))->xMax)
								{
									return;
								}
								num = 0;
								continue;
							case 3:
								if (!(((Rect*)((nint)(&rect)))->xMin + num2 < ((Rect*)((nint)(&rect4)))->xMin))
								{
									num = 2;
									continue;
								}
								return;
							case 0:
								((Transform)(rectTransform)).position = ((((Transform)(rectTransform)).position) + (((Transform)(m_CanvasRectTransform)).TransformVector(((Vector3.right) * (num2)))));
								return;
							}
							rect4 = ((RectTransform)(m_CanvasRectTransform)).rect;
							if (flag2)
							{
								num = 3;
								continue;
							}
							return;
						}
					}
					IL_0043:
					num = 7;
					break;
				}
			}
		}

		private unsafe Rect CanvasRect(RectTransform item)
		{
			Rect rect = ((RectTransform)(item)).rect;
			Vector3 vector = ((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(item)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->min)))));
			Vector3 vector2 = ((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(item)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->max)))));
			return Rect.MinMaxRect((vector.x), (vector.y), (vector2.x), (vector2.y));
		}

		private void Update()
		{
			int num = 2;
			ChessHoldInfo chessHoldInfo = default;
			Scene scene = default;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				case 9:
					num = 15;
					break;
				case 15:
					_pressed = (byte)(0) != 0;
					return;
				case 13:
					if (!((ChessPiece)(this)).board.allowCharacterCardDrag)
					{
						return;
					}
					num = 7;
					break;
				default:
					if (!_pressed)
					{
						return;
					}
					num = 16;
					break;
				case 14:
					if (!((SkillBoard)(((ChessPiece)(this)).board)).bCanEdite)
					{
						return;
					}
					num = 13;
					break;
				case 16:
					if (bInDrag)
					{
						return;
					}
					num = 5;
					break;
				case 10:
					chessHoldInfo = holdInfo;
					((ChessPiece)(this)).StartDrag((lastPos), (((byte)(1))) != 0);
					if (chessHoldInfo.type == (EChessHoldType)(1))
					{
						num = 6;
						break;
					}
					goto IL_026c;
				case 4:
					if (!((ChessPiece)(this)).board.allowCharacterCardDrag)
					{
						num = 8;
						break;
					}
					goto IL_011e;
				case 11:
					((SkillBoard)(((ChessPiece)(this)).board)).TryGetHoldResult((ChessPiece)(this), (chessHoldInfo.pos));
					((ChessPiece)(this)).UpdateDragTips();
					goto IL_026c;
				case 0:
				{
					NewbieGuideComponent newbieGuideComponent2 = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 9;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 1;
					}
					break;
				}
				case 8:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto case 3;
					}
					goto IL_011e;
				case 1:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("LongPressItem"));
					goto case 3;
				case 12:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 7:
					if (Time.realtimeSinceStartup - _pressedTime >= LongPressDuration)
					{
						num = 10;
						break;
					}
					return;
				case 6:
					if (((ChessPiece)(this)).CellType == cfg.Board.ECellType.Feature)
					{
						num = 11;
						break;
					}
					goto IL_026c;
				case 5:
					{
						if (bStartDrag)
						{
							return;
						}
						num = 14;
						break;
					}
					IL_026c:
					num = 4;
					break;
					IL_011e:
					num = 12;
					break;
				}
			}
		}

		public unsafe void OnPointerDown(PointerEventData eventData)
		{
			int num = 0;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					bLockNoDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_pressed = (byte)(1) != 0;
					_pressedTime = Time.realtimeSinceStartup;
					if (ClientSceneManagerComponent.Instance != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((SkillBoard)(((ChessPiece)(this)).board)).OnChessPointerDown((ChessPiece)(this));
					break;
				case 3:
				{
					RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(m_CanvasRectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector);
					vector = ((ChessPiece)(this)).ClampToCanvas((vector));
					Vector3 vector2 = ((Transform)(m_CanvasRectTransform)).TransformPoint(((Vector3)(vector)));
					lastPos = vector2;
					return;
				}
				default:
					if (((SkillBoard)(((ChessPiece)(this)).board)).bCanEdite)
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 1;
			}
		}

		public void SetLinkState(bool bLink)
		{
			((GameObject)(((UnityEngine.Component)(linkCover)).gameObject)).SetActive(((bLink ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe void FreshColor()
		{
			int num = 3;
			cfg.Board.ERarityType eRarityType = default;
			cfg.Board.CChess cChess = default;
			CRarityColor cRarityColor = default;
			Color color3 = default;
			Sprite sprite = default;
			object obj = default;
			cfg.Board.ECellBuff eCellBuff = default;
			(string, Color, int) tuple = default;
			object obj3 = default;
			Image current2 = default;
			Color color = default;
			Color color2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					((ChessPiece)(this)).ResetRegionBadgeState();
					return;
				case 11:
					eRarityType = ((cfg.Board.CChess)(cChess)).Rarity;
					goto IL_0299;
				case 6:
					((GameObject)(showRoot)).SetActive((((byte)(0))) != 0);
					goto IL_015c;
				case 8:
					cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)eRarityType));
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(cRarityColor)).Color), out color3);
					((Graphic)(RarityBar)).color = (color3);
					if ((UnityEngine.Object)(RarityStateBinder) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0138;
				case 9:
					((GameObject)(showRoot)).SetActive((((byte)(1))) != 0);
					goto IL_015c;
				case 7:
					((UIStateBinder)(characterColor)).ApplyState((((ChessPiece)(this)).GetCharacterColorState((((ChessPiece)(this)).GetChessCharacterConfigID()))));
					goto IL_010f;
				case 0:
					num = ((holdInfo.type == (EChessHoldType)2) ? 6 : 9);
					continue;
				case 2:
					if ((UnityEngine.Object)(characterColor) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_010f;
				case 10:
					((GameObject)(bCommodityGo)).SetActive(((((ChessPiece)(this)).confInfo.bCommodity ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0144;
				case 1:
					((UIStateBinder)(RarityStateBinder)).ApplyState(((int)(eRarityType - ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_0138;
				case 5:
					if ((UnityEngine.Object)(bCommodityGo) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_0144;
				case 13:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
					{
						num = 15;
						continue;
					}
					num = 4;
					while (true)
					{
						string text;
						object obj2;
						List<Image>.Enumerator enumerator;
						switch (num)
						{
						case 12:
							((Graphic)(BuffCellIcon)).color = (originalBuffCellIconColor.Value);
							originalBuffCellIconColor = null;
							goto IL_057e;
						case 7:
							if ((UnityEngine.Object)(onBuffCellLabel) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							goto IL_0722;
						case 20:
							if (!((SkillBoard)(((ChessPiece)(this)).board)).UseMutedBuffIcon)
							{
								goto IL_0838;
							}
							num = 14;
							continue;
						case 5:
							if (((IEnumerable<int>)(((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[((ChessPiece)(this)).confInfo.level - (1)])).BaseInfo)).FeatureIds)).Count() > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 19;
								continue;
							}
							goto IL_098b;
						case 18:
							sprite = (Sprite)obj;
							num = ((UnityEngine.Object)(sprite) ? 6 : 8);
							continue;
						case 16:
							text = ((cfg.Board.CCellBuff)(((cfg.Board.TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).GetOrDefault((cfg.Board.ECellBuff)((int)eCellBuff)))).Icon;
							goto IL_086d;
						case 1:
							((GameObject)(onBuffCellLabel)).SetActive((((byte)(1))) != 0);
							if ((UnityEngine.Object)(BuffCellIcon) != (UnityEngine.Object)(null))
							{
								num = 17;
								continue;
							}
							goto IL_0722;
						case 10:
						{
							Color valueOrDefault = ((Graphic)(BuffCellIcon)).color;
							originalBuffCellIconColor = valueOrDefault;
							goto IL_048d;
						}
						case 14:
							obj2 = BoardRegionIconHelper.LoadIcon((string)(tuple.Item1));
							goto IL_085f;
						case 3:
						{
							string text2 = (string)obj3;
							((Image)(BuffCellIcon)).SetImageSpriteByIconStr((string)(text2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
							goto IL_0722;
						}
						case 11:
							if (((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[ExprUtility.Subtract((((ChessPiece)(this)).confInfo.level), (ExprUtility.Xor((-2097817526), (-2097817525))))])).BaseInfo)).FeatureIds != null)
							{
								num = 5;
								continue;
							}
							goto IL_098b;
						case 13:
							text = ((cfg.Board.CBoard)(((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((((ChessPiece)(this)).board.boardData.BoardID)))).BoardIcon;
							goto IL_086d;
						case 6:
						{
							Color valueOrDefault = originalBuffCellIconColor.GetValueOrDefault();
							if (!originalBuffCellIconColor.HasValue)
							{
								num = 10;
								continue;
							}
							goto IL_048d;
						}
						case 9:
							if ((UnityEngine.Object)(onBuffCellLabel) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_0722;
						case 8:
							if (originalBuffCellIconColor.HasValue)
							{
								num = 12;
								continue;
							}
							goto IL_057e;
						case 0:
							num = ((eCellBuff == (cfg.Board.ECellBuff)(1)) ? 13 : 16);
							continue;
						case 2:
							((GameObject)(onBuffCellLabel)).SetActive((((byte)(0))) != 0);
							goto IL_0722;
						case 15:
							((Image)(BuffCellIcon)).sprite = (Sprite)(sprite);
							((Graphic)(BuffCellIcon)).color = (tuple.Item2);
							goto IL_0722;
						default:
							eCellBuff = ((SkillBoard)(((ChessPiece)(this)).board)).GetChessOnBuffCell((ChessPiece)(this));
							num = ((eCellBuff != cfg.Board.ECellBuff.Nan) ? 7 : 9);
							continue;
						case 17:
							if (((SkillBoard)(((ChessPiece)(this)).board)).TryGetRegionIcon((_Pos), out *((string IconName, Color Color, int FeatureId)*)((UIntPtr)(&tuple))))
							{
								num = 20;
								continue;
							}
							goto IL_0838;
						case 19:
							{
								enumerator = icons.GetEnumerator();
								try
								{
									while (true)
									{
										IL_08f5:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0891;
												}
												num = 0;
												continue;
											default:
												current2 = enumerator.Current;
												if ((UnityEngine.Object)(((SkillBoard)(((ChessPiece)(this)).board)).BuffMaterial) != (UnityEngine.Object)(null))
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												((Graphic)(current2)).material = (Material)(((SkillBoard)(((ChessPiece)(this)).board)).BuffMaterial);
												UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(cRarityColor)).BuffColor), out color);
												((Graphic)(current2)).color = (color);
												break;
											}
											goto IL_08f5;
											continue;
											end_IL_0891:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							IL_057e:
							num = 0;
							continue;
							IL_0722:
							if (eCellBuff != cfg.Board.ECellBuff.Nan)
							{
								num = 11;
								continue;
							}
							goto IL_098b;
							IL_0838:
							obj2 = null;
							goto IL_085f;
							IL_085f:
							obj = obj2;
							num = 18;
							continue;
							IL_098b:
							switch (0)
							{
							}
							enumerator = icons.GetEnumerator();
							try
							{
								while (true)
								{
									IL_09bb:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_09aa;
										}
										Image current3 = enumerator.Current;
										((Graphic)(current3)).material = (Material)(null);
										UnityEngine.ColorUtility.TryParseHtmlString((string)("#383838"), out color2);
										((Graphic)(current3)).color = (color2);
										goto IL_09bb;
										continue;
										end_IL_09aa:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
							IL_048d:
							num = 15;
							continue;
							IL_086d:
							obj3 = text;
							num = 3;
							continue;
						}
						break;
					}
					break;
				case 15:
					if (!((ChessPiece)(this)).bCustom)
					{
						num = 2;
						continue;
					}
					goto IL_010f;
				case 12:
					if (!((ChessPiece)(this)).bCustom)
					{
						num = 11;
						continue;
					}
					goto IL_0299;
				default:
					eRarityType = (cfg.Board.ERarityType)(0);
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(this)).confID));
					num = ((cChess == null) ? 14 : 12);
					continue;
				case 4:
					{
						List<Image>.Enumerator enumerator = icons.GetEnumerator();
						try
						{
							while (true)
							{
								IL_034b:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0338;
										}
										num = 0;
										continue;
									}
									Image current = enumerator.Current;
									((Graphic)(current)).material = (Material)(null);
									((Graphic)(current)).color = (Color.white);
									goto IL_034b;
									continue;
									end_IL_0338:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_0299:
					num = 5;
					continue;
					IL_010f:
					num = 4;
					continue;
					IL_0138:
					num = 0;
					continue;
					IL_0144:
					num = 8;
					continue;
					IL_015c:
					num = 13;
					continue;
				}
				break;
			}
			num = 0;
			int num3 = default;
			FP fP = default;
			TeamAttrBuildReult teamAttrBuildReult2 = default;
			int key = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if ((UnityEngine.Object)(MoreStarRoot) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0c31;
				case 33:
					if ((UnityEngine.Object)(LessStarRoot) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_118a;
				case 3:
					((GameObject)(((GameObject)(MoreStarRoot)).gameObject)).SetActive((((byte)(1))) != 0);
					if ((UnityEngine.Object)(MaxStarRoot) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0e4d;
				case 20:
					((GameObject)(((UnityEngine.Component)(((Transform)(((GameObject)(LessStarRoot)).transform)).GetChild((num3)))).gameObject)).SetActive((((num3 < star) ? ((byte)1) : ((byte)0))) != 0);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0bb7;
				case 26:
					((GameObject)(((GameObject)(NoStarRoot)).gameObject)).SetActive((((star == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0bab;
				case 6:
					if ((UnityEngine.Object)(TapLvRoot) != (UnityEngine.Object)(null))
					{
						num = 34;
						break;
					}
					goto IL_0de7;
				case 25:
					attr = fP;
					((TMP_Text)(attrText)).SetText((fP));
					goto IL_10a2;
				case 1:
					((GameObject)(againstAttrDisplayRoot)).SetActive((((byte)(0))) != 0);
					((TMP_Text)(againstAttrText)).SetText((string)(""), (((byte)(1))) != 0);
					goto IL_0de7;
				case 30:
				{
					int num2 = Math.Clamp(((ChessPiece)(this)).confInfo.level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					((TMP_Text)(TapLvText)).SetText((string)(ZString.Format((string)("等级.{0}"), (num2))), (((byte)(1))) != 0);
					goto IL_0de7;
				}
				case 10:
					if (!((ChessPiece)(this)).HasAgainstAttrPreview)
					{
						goto IL_0d8d;
					}
					goto IL_0de7;
				case 16:
					if (((SkillBoard)(((ChessPiece)(this)).board)).RegionIcons != null)
					{
						num = 10;
						break;
					}
					goto IL_0d8d;
				case 28:
					if ((UnityEngine.Object)(MoreStarText) != (UnityEngine.Object)(null))
					{
						num = 24;
						break;
					}
					goto IL_0c31;
				case 7:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1)) ? 4 : 6);
					break;
				case 21:
					if ((UnityEngine.Object)(LessStarRoot) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0cb4;
				case 17:
					((GameObject)(((GameObject)(NoStarRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0cc0;
				case 9:
					((GameObject)(((GameObject)(MaxStarRoot)).gameObject)).SetActive((((star == ((CRarityColor)(cRarityColor)).MaxStar) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0e4d;
				case 4:
					if (((ChessPiece)(this)).board.curBattleConf != null)
					{
						num = 13;
						break;
					}
					goto IL_10a2;
				case 35:
					fP = teamAttrBuildReult2.AttrTotalScore[key];
					goto IL_0c68;
				case 13:
				{
					key = ((ChessPiece)(this)).GetChessCharacterConfigID();
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					BattleBuildConf curBattleConf = ((ChessPiece)(this)).board.curBattleConf;
					TraceRt.ViewEnter((189763592));
					TeamAttrBuildReult teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(curBattleConf));
					TraceRt.ViewExit();
					teamAttrBuildReult2 = teamAttrBuildReult;
					fP = (FP)(0);
					if (teamAttrBuildReult2.AttrTotalScore.ContainsKey(key))
					{
						num = 35;
						break;
					}
					goto IL_0c68;
				}
				case 34:
					((GameObject)(((UnityEngine.Component)(TapLvRoot)).gameObject)).SetActive((((((ChessPiece)(this)).board.EditeMode == (EBoardEditeMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(TapLvText) != (UnityEngine.Object)(null))
					{
						num = 30;
						break;
					}
					goto IL_0de7;
				case 23:
					if ((UnityEngine.Object)(againstAttrRoot) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0de7;
				case 22:
					if ((UnityEngine.Object)(idxImage) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_1028;
				case 2:
					if (num3 < ((Transform)(((GameObject)(LessStarRoot)).transform)).childCount)
					{
						num = 20;
						break;
					}
					goto IL_0cb4;
				case 8:
					((GameObject)(((GameObject)(LessStarRoot)).gameObject)).SetActive(((((uint)star > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					num3 = 0;
					goto IL_0bb7;
				default:
					num = ((star > 5) ? 19 : 31);
					break;
				case 12:
					((GameObject)(((GameObject)(MoreStarRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0c31;
				case 15:
					if ((UnityEngine.Object)(MoreStarRoot) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0c31;
				case 31:
					if ((UnityEngine.Object)(NoStarRoot) != (UnityEngine.Object)(null))
					{
						num = 26;
						break;
					}
					goto IL_0bab;
				case 18:
					((GameObject)(((UnityEngine.Component)(idxImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (((ChessPiece)(this)).bShowIdx)
					{
						num = 27;
						break;
					}
					goto IL_1028;
				case 19:
					if ((UnityEngine.Object)(NoStarRoot) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0cc0;
				case 14:
					((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).SetActive((((((ChessPiece)(this)).board.EditeMode == (EBoardEditeMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
					if (((ChessPiece)(this)).board.EditeMode == (EBoardEditeMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_0de7;
				case 24:
					((TMP_Text)(MoreStarText)).SetText((string)(star.ToString()), (((byte)(1))) != 0);
					goto IL_0c31;
				case 27:
					((GameObject)(((UnityEngine.Component)(idxImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(idxText)).SetText((string)(ZString.Format((string)("{0:D2}"), (((ChessPiece)(this)).idx))), (((byte)(1))) != 0);
					goto IL_1028;
				case 11:
					((GameObject)(((GameObject)(LessStarRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_118a;
				case 5:
					if (!((ChessPiece)(this)).bCustom)
					{
						num = 7;
						break;
					}
					goto IL_0de7;
				case 29:
					{
						((ChessPiece)(this)).RefreshRegionBadges();
						return;
					}
					IL_0c31:
					num = 22;
					break;
					IL_0d8d:
					num = 14;
					break;
					IL_10a2:
					num = 23;
					break;
					IL_118a:
					num = 32;
					break;
					IL_0de7:
					num = 29;
					break;
					IL_1028:
					num = 5;
					break;
					IL_0bab:
					num = 21;
					break;
					IL_0c68:
					num = 25;
					break;
					IL_0bb7:
					num = 2;
					break;
					IL_0cc0:
					num = 33;
					break;
					IL_0cb4:
					num = 15;
					break;
					IL_0e4d:
					num = 28;
					break;
				}
			}
		}

		internal void RefreshRegionBadges()
		{
			int num = 10;
			ChessPiece chessPiece3 = default;
			ChessPiece chessPiece = default;
			int num2 = default;
			while (true)
			{
				ChessPiece chessPiece2;
				ChessPiece chessPiece4;
				int num3;
				switch (num)
				{
				case 0:
					chessPiece2 = chessPiece3;
					if (holdInfo.type == (EChessHoldType)(1))
					{
						chessPiece3 = chessPiece2;
						num = 4;
						break;
					}
					goto IL_01bf;
				case 9:
					chessPiece4 = chessPiece3;
					num3 = 0;
					goto IL_01cb;
				case 3:
					chessPiece2 = chessPiece3;
					if (((SkillBoard)(((ChessPiece)(this)).board)).RegionIcons != null)
					{
						chessPiece3 = chessPiece2;
						num = 6;
						break;
					}
					goto IL_01bf;
				case 8:
					chessPiece2 = chessPiece3;
					if (_Pos.y >= 0)
					{
						chessPiece3 = chessPiece2;
						num = 5;
						break;
					}
					goto IL_01bf;
				case 2:
					chessPiece2 = chessPiece3;
					if (!bInDrag)
					{
						chessPiece3 = chessPiece2;
						num = 7;
						break;
					}
					goto IL_01bf;
				case 4:
					chessPiece2 = chessPiece3;
					if (_Pos.x >= 0)
					{
						chessPiece3 = chessPiece2;
						num = 8;
						break;
					}
					goto IL_01bf;
				case 7:
					chessPiece2 = chessPiece3;
					if (!((ChessPiece)(this)).HasAgainstAttrPreview)
					{
						chessPiece3 = chessPiece2;
						num = 0;
						break;
					}
					goto IL_01bf;
				case 6:
					chessPiece2 = chessPiece3;
					if (!((ChessPiece)(this)).bCustom)
					{
						chessPiece3 = chessPiece2;
						num = 2;
						break;
					}
					goto IL_01bf;
				case 5:
					chessPiece4 = chessPiece3;
					num3 = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_01cb;
				default:
					chessPiece2 = this;
					if ((UnityEngine.Object)(((ChessPiece)(this)).board) != (UnityEngine.Object)(null))
					{
						chessPiece3 = chessPiece2;
						num = 3;
						break;
					}
					goto IL_01bf;
				case 1:
					{
						((ChessPiece)(chessPiece)).SetRegionBadges((((byte)num2)) != 0);
						return;
					}
					IL_01bf:
					chessPiece3 = chessPiece2;
					num = 9;
					break;
					IL_01cb:
					num2 = num3;
					chessPiece = chessPiece4;
					num = 1;
					break;
				}
			}
		}

		private void ResetRegionBadgeState()
		{
			int num = 6;
			SkillBoard skillBoard2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					if (((ChessPiece)(this)).HasAgainstAttrPreview)
					{
						num = 7;
						break;
					}
					goto IL_0072;
				default:
					if ((UnityEngine.Object)(RegionBadgeRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					obj2 = ((SkillBoard)(skillBoard2)).RegionIcons;
					goto IL_00f0;
				case 7:
					((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0072;
				case 4:
					obj2 = null;
					goto IL_00f0;
				case 3:
					if (obj != null)
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 2:
				{
					SkillBoard skillBoard = ((ChessPiece)(this)).board;
					if ((object)skillBoard == null)
					{
						skillBoard2 = skillBoard;
						num = 4;
					}
					else
					{
						skillBoard2 = skillBoard;
						num = 1;
					}
					break;
				}
				case 5:
					{
						((ChessPiece)(this)).SetRegionBadges((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0072:
					num = 5;
					break;
					IL_00f0:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private unsafe void SetRegionBadges(bool showRegions)
		{
			int num = 0;
			int num2 = default;
			List<(string, Color, int)> list = default;
			(string, Color, int) current = default;
			Sprite sprite = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(RegionBadgeRoot) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					num2 = 0;
					if (showRegions)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					VGame.Core.Pool.PooledObject<List<(string, Color, int)>> pooledObject = VGame.Core.Pool.ListPool<(string, Color, int)>.Get(out *(List<(string, Color, int)>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((SkillBoard)(((ChessPiece)(this)).board)).CollectRegionIcons((_Pos), (_Size), (RegionBadgeIcons.Length), (List<(string IconName, Color Color, int FeatureId)>)(list));
							List<(string, Color, int)>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00dc:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00c5;
											}
											num = 2;
											continue;
										default:
											current = enumerator.Current;
											sprite = BoardRegionIconHelper.LoadIcon((string)(current.Item1));
											if ((UnityEngine.Object)(sprite))
											{
												num = 1;
												continue;
											}
											break;
										case 1:
										{
											Image obj = RegionBadgeIcons[num2];
											((Image)(obj)).sprite = (Sprite)(sprite);
											((Graphic)(obj)).color = (current.Item2);
											((Graphic)(RegionBadgeBackgrounds[num2])).color = (RegionBadgeOccupiedColor);
											num2 = ExprUtility.Add((num2), (1));
											break;
										}
										}
										goto IL_00dc;
										continue;
										end_IL_00c5:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			num = 5;
			Image image = default;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Behaviour)(image)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(RegionBadgeBackgrounds[num3])).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0280;
				case 2:
					flag = num3 < num2;
					image = RegionBadgeIcons[num3];
					if (!flag)
					{
						num = 1;
						break;
					}
					goto IL_0298;
				case 1:
					((Image)(image)).sprite = (Sprite)(null);
					goto IL_0298;
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0280;
				case 3:
					num = ((num3 >= RegionBadgeIcons.Length) ? 0 : 2);
					break;
				case 0:
					{
						((GameObject)(RegionBadgeRoot)).SetActive((((num2 > 0) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0298:
					num = 4;
					break;
					IL_0280:
					num = 3;
					break;
				}
			}
		}

		public int GetChessCharacterConfigID()
		{
			int num = 0;
			cfg.Board.CChess cChess = default;
			int result = default;
			cfg.Board.CMercenary cMercenary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[0])).BaseInfo)).CharacterID;
					result = ((TeamSaveData)(((ChessPiece)(this)).board.boardData.parent)).GetCharacterCurVtype((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (((ChessPiece)(this)).board.boardData.BoardIdx), (((ChessPiece)(this)).idx));
					break;
				}
				case 2:
					result = ((cfg.Board.CMercenary)(cMercenary)).VTypeID;
					break;
				case 3:
					cMercenary = ((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).GetOrDefault((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[0])).BaseInfo)).CharacterID));
					if (cMercenary != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(this)).confID));
					result = ExprUtility.Multiply((-1691519837), (0));
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num = ((((cfg.Board.CChess)(cChess)).Type != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
					continue;
				}
				break;
			}
			return result;
		}

		public int GetCharacterColorState(int configID)
		{
			int num = 1;
			cfg.Board.CChess cChess = default;
			EStyleTag eStyleTag = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					num4 = ((TeamSaveData)(((ChessPiece)(this)).board.boardData.parent)).GetCharacterBoardStyle((configID), (((ChessPiece)(this)).board.boardData.BoardIdx), (VGame.Battle.Model.TeamExtraBuildData)(((ChessPiece)(this)).board.extraBuildData));
					break;
				case 4:
					return 1;
				default:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(this)).confID));
					num = ((((cfg.Board.CChess)(cChess)).Type != (cfg.Board.ECellType)(1)) ? 0 : 6);
					continue;
				case 0:
					num4 = TeamBuildUtil.GetMercenaryBuildData((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[ExprUtility.Multiply((-1691519837), (0))])).BaseInfo)).CharacterID)).StyleID;
					break;
				case 2:
					if (eStyleTag == (EStyleTag)2)
					{
						num = 3;
						continue;
					}
					return 2;
				case 5:
				{
					int num2 = num3;
					eStyleTag = ((CCharacterStyle)(((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((configID), (num2)))).Tag;
					num = ((eStyleTag == EStyleTag.Tank) ? 4 : 2);
					continue;
				}
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				num3 = num4;
				num = 5;
			}
		}

		public unsafe void ShowAgainstAttr(bool bOn, ChessPiece chess)
		{
			TeamAttrBuildReult teamAttrBuildReult = default;
			((ChessPiece)(this)).ShowAgainstAttr(((bOn ? ((byte)1) : ((byte)0))) != 0, (ChessPiece)(chess), ref teamAttrBuildReult);
		}

		internal unsafe void ShowAgainstAttr(bool bOn, ChessPiece chess, ref TeamAttrBuildReult result)
		{
			int num = 9;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj8 = default;
			object obj9 = default;
			object obj10 = default;
			int num5 = default;
			object obj11 = default;
			int item = default;
			int key = default;
			cfg.numeric.ENumericId eNumericId = default;
			int num7 = default;
			cfg.Cultivation.EAttributeType? eAttributeType = default;
			(int, bool, EChessCheckRange)? tuple = default;
			(int, bool, EChessCheckRange)? tuple2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj3 = default;
			object obj2 = default;
			object obj = default;
			int num3 = default;
			FP fP = default;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			cfg.Board.CChess cChess = default;
			int? num2 = default;
			object obj7 = default;
			CCharacterAttrShowConf current = default;
			while (true)
			{
				(int, bool, EChessCheckRange)? tuple3;
				TextMeshProUGUI textMeshProUGUI3;
				object obj4;
				object obj5;
				object obj6;
				int num4;
				string text6;
				object obj12;
				int num6;
				string text5;
				cfg.numeric.Numeric numeric;
				switch (num)
				{
				case 22:
					((TMP_Text)(textMeshProUGUI4)).SetText((string)(ZString.Format((string)(obj8), (string)(obj9), (string)(obj10), (num5), (string)(obj11), (item))), (((byte)(1))) != 0);
					goto IL_0193;
				case 2:
					((ChessPiece)(this)).RefreshRegionBadges();
					return;
				case 11:
					if (!result.result[key].ContainsKey(eNumericId))
					{
						goto IL_00d6;
					}
					num = 21;
					continue;
				case 6:
					eNumericId = (cfg.numeric.ENumericId)num7;
					bOn = (uint)eNumericId > (uint)(0);
					((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(againstAttrDisplayRoot)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					if (bOn)
					{
						num = 24;
						continue;
					}
					goto IL_0798;
				case 24:
					eAttributeType = ChessPiece.GetPlacementAttribute((cfg.numeric.ENumericId)((int)eNumericId));
					if (!chess.bInDrag)
					{
						num = 14;
						continue;
					}
					tuple3 = chess.dragRequirement;
					goto IL_05c2;
				case 5:
					tuple = tuple2;
					num = ((!tuple.HasValue) ? 4 : 0);
					continue;
				case 12:
					textMeshProUGUI3 = textMeshProUGUI2;
					obj4 = obj3;
					obj5 = obj2;
					obj6 = obj;
					num4 = num3;
					text6 = "/ ";
					break;
				case 3:
					textMeshProUGUI3 = textMeshProUGUI2;
					obj4 = obj3;
					obj5 = obj2;
					obj6 = obj;
					num4 = num3;
					text6 = "每";
					break;
				case 21:
					fP = result.result[key][eNumericId];
					num = ((!eAttributeType.HasValue) ? 23 : 10);
					continue;
				case 1:
					obj12 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(chess)).confID));
					goto IL_05a6;
				case 19:
					if ((UnityEngine.Object)(againstAttrText) == (UnityEngine.Object)(null))
					{
						return;
					}
					if (!bOn)
					{
						obj12 = null;
						goto IL_05a6;
					}
					num = 1;
					continue;
				case 10:
				{
					CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)eAttributeType.Value), (((FP*)((nint)(&fP)))->AsInt()), out attributeGrade);
					string text7 = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)eNumericId), (fP));
					string text8 = UnityEngine.ColorUtility.ToHtmlStringRGBA((CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType))));
					cfg.numeric.Numeric numeric2 = ((cfg.numeric.TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((cfg.numeric.ENumericId)((int)eNumericId));
					((TMP_Text)(againstAttrText)).SetText((string)(ZString.Format((string)("{0} <color=#{1}>{2}</color>（{3}）"), (string)(((cfg.numeric.Numeric)(numeric2)).Name), (string)(text8), (string)(((cfg.Cultivation.AttributeGrade)(attributeGrade)).Name), (string)(text7))), (((byte)(1))) != 0);
					goto IL_0798;
				}
				case 8:
				{
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					BattleBuildConf curBattleConf = ((ChessPiece)(this)).board.curBattleConf;
					TraceRt.ViewEnter((397840688));
					TeamAttrBuildReult teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(curBattleConf));
					TraceRt.ViewExit();
					result = teamAttrBuildReult;
					goto IL_00be;
				}
				case 13:
					if (result.result.ContainsKey(key))
					{
						num = 11;
						continue;
					}
					goto IL_00d6;
				case 15:
					num6 = (int)((cfg.Board.CChess)(cChess)).KeyNumeric;
					goto IL_05b4;
				case 18:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05b4;
				case 14:
					tuple3 = null;
					goto IL_05c2;
				case 16:
					((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0193;
				default:
					if ((UnityEngine.Object)(againstAttrRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 19;
					continue;
				case 4:
					key = ((ChessPiece)(this)).GetChessCharacterConfigID();
					if (result.result == null)
					{
						num = 8;
						continue;
					}
					goto IL_00be;
				case 0:
				{
					cfg.Board.CChess cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).Get((((ChessPiece)(this)).confID));
					num2 = ((ChessPiece)(this)).GetPlacementRoleAttribute((cfg.Board.CChess)(cChess2), (cfg.Cultivation.EAttributeType)((int)eAttributeType.Value));
					num = (num2.HasValue ? 7 : 16);
					continue;
				}
				case 20:
					cChess = (cfg.Board.CChess)obj7;
					num = ((!bOn) ? 18 : 15);
					continue;
				case 7:
				{
					int valueOrDefault = num2.GetValueOrDefault();
					(int, bool, EChessCheckRange) value = tuple.Value;
					item = value.Item1;
					bool item2 = value.Item2;
					string text3 = ((cfg.numeric.Numeric)(((cfg.numeric.TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).Get((cfg.numeric.ENumericId)((int)eNumericId)))).Name;
					TextMeshProUGUI textMeshProUGUI = againstAttrText;
					string text4 = ChessPiece.PlacementColor((((((valueOrDefault < item) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (!item2)
					{
						num3 = valueOrDefault;
						obj = text3;
						obj2 = text4;
						obj3 = "<color={0}>{1} <size=135%>{2}</size></color> <size=82%><color=#C6DBF2>{3}{4}</color></size>";
						textMeshProUGUI2 = textMeshProUGUI;
						num = 12;
					}
					else
					{
						num3 = valueOrDefault;
						obj = text3;
						obj2 = text4;
						obj3 = "<color={0}>{1} <size=135%>{2}</size></color> <size=82%><color=#C6DBF2>{3}{4}</color></size>";
						textMeshProUGUI2 = textMeshProUGUI;
						num = 3;
					}
					continue;
				}
				case 17:
					((GameObject)(((UnityEngine.Component)(againstAttrRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0798;
				case 23:
					{
						bool flag = (byte)(0) != 0;
						List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0702:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
									{
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										cfg.Cultivation.EAttributeGradeType eAttributeGradeType = ((CCharacterAttrShowConf)(current)).GetRankLevel((fP));
										string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)eNumericId), (fP));
										string text2 = UnityEngine.ColorUtility.ToHtmlStringRGBA((CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)eAttributeGradeType))));
										((TMP_Text)(againstAttrText)).SetText((string)(ZString.Format((string)("{0} <color=#{1}>{2}</color>（{3}）"), (string)(((CCharacterAttrShowConf)(current)).Name), (string)(text2), (string)(((CCharacterAttrShowConf)(current)).GetRankName((fP))), (string)(text))), (((byte)(1))) != 0);
										goto end_IL_0652;
									}
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0652;
									}
									current = enumerator.Current;
									if (((CCharacterAttrShowConf)(current)).Numeric == eNumericId)
									{
										num = 0;
										continue;
									}
									goto IL_0702;
									continue;
									end_IL_0652:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						if (!flag)
						{
							num = 1;
							goto IL_0781;
						}
						goto IL_0798;
					}
					IL_0798:
					num = 0;
					goto IL_0781;
					IL_0781:
					switch (num)
					{
					case 0:
						((ChessPiece)(this)).RefreshRegionBadges();
						return;
					}
					text5 = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)eNumericId), (fP));
					numeric = ((cfg.numeric.TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((cfg.numeric.ENumericId)((int)eNumericId));
					((TMP_Text)(againstAttrText)).SetText((string)(ZString.Format((string)("{0} {1} "), (string)(((cfg.numeric.Numeric)(numeric)).Name), (string)(text5))), (((byte)(1))) != 0);
					goto IL_0798;
					IL_00d6:
					num = 17;
					continue;
					IL_05b4:
					num7 = num6;
					num = 6;
					continue;
					IL_0193:
					num = 2;
					continue;
					IL_00be:
					num = 13;
					continue;
					IL_05c2:
					tuple2 = tuple3;
					num = 5;
					continue;
					IL_05a6:
					obj7 = obj12;
					num = 20;
					continue;
				}
				obj11 = text6;
				num5 = num4;
				obj10 = obj6;
				obj9 = obj5;
				obj8 = obj4;
				textMeshProUGUI4 = textMeshProUGUI3;
				num = 22;
			}
		}

		internal static string PlacementColor(bool met)
		{
			if (!met)
			{
				return "#79CEFF";
			}
			return "#95FF80";
		}

		private int? GetPlacementRoleAttribute(cfg.Board.CChess role, cfg.Cultivation.EAttributeType attribute)
		{
			int num = 5;
			cfg.Board.CMercenary cMercenary = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return null;
				case 2:
					return ((cfg.Board.CMercenary)(cMercenary)).Logic;
				case 1:
					return ((VGame.Battle.Model.TeamExtraBuildData)(((ChessPiece)(this)).board.extraBuildData)).GetCharacterAttr((num2), (cfg.Cultivation.EAttributeType)((int)attribute));
				case 6:
					cMercenary = ((cfg.Board.TbMercenary)(((Tables)(CfgManager.tables)).TbMercenary)).Get((num2));
					num = attribute switch
					{
						cfg.Cultivation.EAttributeType.Willpower => 8, 
						cfg.Cultivation.EAttributeType.Perception => 0, 
						cfg.Cultivation.EAttributeType.Logic => 2, 
						_ => 4, 
					};
					break;
				case 7:
					num = ((((cfg.Board.CChess)(role)).Type == (cfg.Board.ECellType)6) ? 6 : 3);
					break;
				case 0:
					return ((cfg.Board.CMercenary)(cMercenary)).Perception;
				default:
					num2 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(role)).DefaultLevel)).BaseInfo)).CharacterID;
					num = ((((cfg.Board.CChess)(role)).Type == (cfg.Board.ECellType)(1)) ? 1 : 7);
					break;
				case 8:
					return ((cfg.Board.CMercenary)(cMercenary)).Willpower;
				case 4:
					return null;
				}
			}
		}

		private static cfg.Cultivation.EAttributeType? GetPlacementAttribute(cfg.numeric.ENumericId key)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (cfg.Cultivation.EAttributeType)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (cfg.Cultivation.EAttributeType)(1);
				case 3:
					return (cfg.Cultivation.EAttributeType)2;
				case 1:
					return null;
				}
				num = (key - 123) switch
				{
					cfg.numeric.ENumericId.RealTeamHp => 3, 
					cfg.numeric.ENumericId.None => 2, 
					cfg.numeric.ENumericId.RealGuard => 0, 
					_ => 1, 
				};
			}
		}

		private unsafe static (int target, bool perStep, EChessCheckRange range)? GetPlacementRequirement(cfg.Board.CChess card, cfg.Cultivation.EAttributeType attribute)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				FP fP = (FP)(0);
				EChessCheckRange item = (EChessCheckRange)3;
				List<cfg.Board.CChessBuffEffect>.Enumerator enumerator = ((cfg.Board.CChess)(card)).BuffEffectList.GetEnumerator();
				int num2;
				try
				{
					cfg.Board.CChessBuffEffect current = default;
					CT_CheckLinkCharacterAttr cT_CheckLinkCharacterAttr = default;
					while (true)
					{
						IL_0265:
						num2 = 6;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return null;
							case 0:
								if ((fP) != ((FP)(0)))
								{
									num2 = 4;
									continue;
								}
								goto IL_02b5;
							case 6:
							{
								if (!enumerator.MoveNext())
								{
									goto end_IL_01d6;
								}
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										goto end_IL_005f;
									}
									current = enumerator.Current;
									if (((cfg.Board.CChessBuffEffect)(current)).PowerStar == 0)
									{
										goto end_IL_01d8;
									}
									num2 = 1;
									continue;
									end_IL_005f:
									break;
								}
								List<CConditionTask>.Enumerator enumerator2 = ((cfg.Board.CChessBuffEffect)(current)).BuffConditionList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0153:
										num2 = 3;
										while (true)
										{
											switch (num2)
											{
											case 0:
												num = cT_CheckLinkCharacterAttr.Threshold;
												break;
											case 1:
												return null;
											case 3:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_00c2;
												}
												num2 = 2;
												continue;
											case 6:
												if (num != cT_CheckLinkCharacterAttr.Threshold)
												{
													num2 = 1;
													continue;
												}
												goto IL_00f8;
											case 4:
												if (!cT_CheckLinkCharacterAttr.Invert)
												{
													num2 = 5;
													continue;
												}
												break;
											case 5:
												if (cT_CheckLinkCharacterAttr.Attribute != attribute)
												{
													break;
												}
												if (num != 0)
												{
													num2 = 6;
													continue;
												}
												goto IL_00f8;
											default:
												{
													cT_CheckLinkCharacterAttr = enumerator2.Current as CT_CheckLinkCharacterAttr;
													if (cT_CheckLinkCharacterAttr != null)
													{
														num2 = 4;
														continue;
													}
													break;
												}
												IL_00f8:
												num2 = 0;
												continue;
											}
											goto IL_0153;
											continue;
											end_IL_00c2:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								num2 = 3;
								continue;
							}
							default:
								if ((((cfg.Board.CChessBuffEffect)(current)).IntervalBuffValue) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
								{
									num2 = 5;
									continue;
								}
								break;
							case 2:
								fP = ((cfg.Board.CChessBuffEffect)(current)).IntervalBuffValue;
								item = ((cfg.Board.CChessBuffEffect)(current)).IntervalBuffCheckRange;
								break;
							case 5:
								if (((cfg.Board.CChessBuffEffect)(current)).IntervalBuffNumeric == attribute)
								{
									num2 = 0;
									continue;
								}
								break;
							case 4:
								{
									if ((fP) != (((cfg.Board.CChessBuffEffect)(current)).IntervalBuffValue))
									{
										num2 = 1;
										continue;
									}
									goto IL_02b5;
								}
								IL_02b5:
								num2 = 2;
								continue;
								end_IL_01d8:
								break;
							}
							goto IL_0265;
							continue;
							end_IL_01d6:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 3:
						return null;
					case 1:
						if ((fP) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							num2 = 2;
							break;
						}
						goto IL_0443;
					default:
						if (num > ExprUtility.Multiply((-1691519837), (0)))
						{
							num2 = 1;
							break;
						}
						goto IL_0443;
					case 5:
						return (((FP*)((nint)(&fP)))->AsInt(), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, item);
					case 4:
						num2 = (((fP) > ((FP)(0)) && num == 0) ? 5 : 3);
						break;
					case 2:
						{
							return (num, (byte)(0) != 0, item);
						}
						IL_0443:
						num2 = 4;
						break;
					}
				}
			}
			}
		}

		public void MsgCallBack(CommonPopupCallbackData messageBoxCallbackData, Vector2_Int pos, ChessHoldInfo oldHoldInfo)
		{
						goto __obf_state_53_default;
			__obf_state_53_9:
				if (((SkillBoard)(((ChessPiece)(this)).board)).TryHoldChess((ChessPiece)(this), (pos)))
				{
					goto __obf_state_53_0;
				}
				goto IL_016b;
			__obf_state_53_0:
				((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(this));
				((ChessPiece)(this)).PlayPutSuccessSound();
				goto IL_0041;
			__obf_state_53_3:
				((ChessSlot)(oldHoldInfo.slot)).OnSlotFreshed();
				goto IL_0197;
			__obf_state_53_7:
				if (!((ChessPiece)(this)).bCustom)
				{
					goto __obf_state_53_1;
				}
				goto IL_018c;
			__obf_state_53_6:
				if ((UnityEngine.Object)(oldHoldInfo.slot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_53_8;
				}
				goto IL_0197;
			__obf_state_53_8:
				if ((UnityEngine.Object)(oldHoldInfo.slot.chess) == (UnityEngine.Object)(null))
				{
					goto __obf_state_53_3;
				}
				goto IL_0197;
			__obf_state_53_11:
				if (((SkillBoard)(((ChessPiece)(this)).board)).IsOutOfBoard((ChessPiece)(this), (RectTransform)(m_CanvasRectTransform)))
				{
					goto __obf_state_53_4;
				}
				goto IL_018c;
			__obf_state_53_2:
				((ChessPiece)(this)).ResetHold();
				((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(this));
				goto IL_0041;
			__obf_state_53_4:
				((ChessPiece)(this)).SetInBackUp((((byte)(0))) != 0);
				((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(null));
				goto IL_0041;
			__obf_state_53_1:
				if ((UnityEngine.Object)(holdInfo.slot) == (UnityEngine.Object)(null))
				{
					goto __obf_state_53_11;
				}
				goto IL_018c;
			__obf_state_53_default:
				if (messageBoxCallbackData.style == (MessageBoxStyle)(1))
				{
					goto __obf_state_53_9;
				}
				goto IL_016b;
			__obf_state_53_10:
				{
					((ChessPiece)(this)).FreshChessSize();
					((SkillBoard)(((ChessPiece)(this)).board)).FreshAllCharacterIdx();
					((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
					((SkillBoard)(((ChessPiece)(this)).board)).SetFreshBackUpLock((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0197:
				goto __obf_state_53_10;
			IL_0041:
				goto __obf_state_53_6;
			IL_016b:
				goto __obf_state_53_7;
			IL_018c:
				goto __obf_state_53_2;


		}

		public void SellMsgCallBack(CommonPopupCallbackData messageBoxCallbackData, ChessHoldInfo oldHoldInfo)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 6:
					((ChessPiece)(this)).ResetHold();
					goto IL_007b;
				case 5:
					((ChessPiece)(this)).SetInBuyList();
					goto IL_007b;
				case 4:
					num = ((!((ChessPiece)(this)).confInfo.bCommodity) ? 8 : 5);
					break;
				case 7:
					((ChessSlot)(oldHoldInfo.slot)).OnSlotFreshed();
					goto IL_0052;
				case 2:
					if ((UnityEngine.Object)(oldHoldInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0052;
				default:
					num = ((messageBoxCallbackData.style != (MessageBoxStyle)(1)) ? 6 : 4);
					break;
				case 8:
					((ChessPiece)(this)).SetInSellList();
					goto IL_007b;
				case 1:
					if ((UnityEngine.Object)(oldHoldInfo.slot.chess) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0052;
				case 0:
					{
						((ChessPiece)(this)).FreshChessSize();
						((SkillBoard)(((ChessPiece)(this)).board)).FreshAllCharacterIdx();
						((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
						((SkillBoard)(((ChessPiece)(this)).board)).SetFreshBackUpLock((((byte)(0))) != 0);
						return;
					}
					IL_007b:
					num = 2;
					break;
					IL_0052:
					num = 0;
					break;
				}
			}
		}

		public bool OnClick()
		{
						goto __obf_state_54_default;
			__obf_state_54_4:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30060), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				((SkillBoard)(((ChessPiece)(this)).board)).SwitchCharacterDetail();
				if (holdInfo.type == (EChessHoldType)2)
				{
					goto __obf_state_54_0;
				}
				goto IL_0039;
			__obf_state_54_0:
				if ((UnityEngine.Object)(holdInfo.slot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_54_2;
				}
				goto IL_0039;
			__obf_state_54_6:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_54_1:
				((ChessSlot)(holdInfo.slot)).FreshViewBtnTxt();
				goto IL_0039;
			__obf_state_54_3:
				if ((((ChessPiece)(this)).board.CurSelectedChess) == (((ChessPiece)(this)).confInfo))
				{
					goto __obf_state_54_4;
				}
				goto IL_00f1;
			__obf_state_54_default:
				if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != cfg.Board.ECellType.Feature)
				{
					goto __obf_state_54_3;
				}
				goto IL_00f1;
			__obf_state_54_2:
				if ((UnityEngine.Object)(holdInfo.slot.chess) == (UnityEngine.Object)(this))
				{
					goto __obf_state_54_1;
				}
				goto IL_0039;
			__obf_state_54_5:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0039:
				goto __obf_state_54_6;
			IL_00f1:
				goto __obf_state_54_5;


		}

		public unsafe void OnPointerUp(PointerEventData eventData)
		{
			int num = 0;
			<>c__DisplayClass156_0 obj = default;
			Scene scene3 = default;
			bool flag2 = default;
			bool flag4 = default;
			bool flag = default;
			NewbieGuideComponent newbieGuideComponent = default;
			bool flag3 = default;
			Scene scene4 = default;
			Scene scene2 = default;
			NewbieGuideComponent newbieGuideComponent3 = default;
			Scene scene5 = default;
			NewbieGuideComponent newbieGuideComponent7 = default;
			NewbieGuideComponent newbieGuideComponent5 = default;
			NewbieGuideComponent newbieGuideComponent8 = default;
			Scene scene = default;
			while (true)
			{
				bool flag5;
				switch (num)
				{
				case 52:
					if (obj.oldHoldInfo.slot.type == (EChessSlotType)2)
					{
						goto IL_098a;
					}
					goto IL_09d3;
				case 13:
				{
					Scene clientScene2 = YIUIComponent.ClientScene;
					if (clientScene2 == null)
					{
						scene3 = clientScene2;
						num = 9;
					}
					else
					{
						scene3 = clientScene2;
						num = 21;
					}
					break;
				}
				case 75:
					if (holdInfo.type == (EChessHoldType)(1))
					{
						num = 58;
						break;
					}
					goto IL_0f4e;
				case 14:
					bLockNoDrag = (byte)(0) != 0;
					if (((ChessPiece)(this)).board.EditeMode != EBoardEditeMode.OnlyView)
					{
						num = 82;
						break;
					}
					return;
				case 48:
					((ChessPiece)(this)).SetInSellList();
					goto IL_0d3b;
				case 29:
					return;
				case 8:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (flag4)
					{
						num = 26;
						break;
					}
					goto IL_0f6a;
				case 51:
					((GameObject)(((GameObject)(FeatureTipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0ebe;
				case 16:
				case 80:
					if (flag)
					{
						num = 56;
						break;
					}
					goto IL_0f4e;
				case 26:
					flag2 = ((ChessPiece)(this)).OnClick();
					goto IL_0f6a;
				case 40:
					((ChessPiece)(this)).SetPos();
					goto IL_054a;
				case 1:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("DragItemCompleted"));
					return;
				case 76:
					if ((UnityEngine.Object)(obj.oldHoldInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 53;
						break;
					}
					goto IL_09d3;
				case 6:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_05c3;
				case 37:
					((ChessPiece)(this)).ResetHold();
					goto IL_0d3b;
				case 3:
					if (holdInfo.type == (EChessHoldType)(1))
					{
						num = 40;
						break;
					}
					goto IL_054a;
				case 32:
					return;
				case 28:
					((SkillBoard)(((ChessPiece)(this)).board)).SetFreshBackUpLock((((byte)(1))) != 0);
					((SkillBoard)(((ChessPiece)(this)).board)).TriggerCover((((byte)(0))) != 0, (cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType), (ChessPiece)(this));
					obj.oldHoldInfo = holdInfo;
					flag3 = (byte)(0) != 0;
					if ((UnityEngine.Object)(((ChessPiece)(this)).board.ShopArea) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0a60;
				case 77:
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(null));
					if ((UnityEngine.Object)(obj.oldHoldInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 61;
						break;
					}
					goto IL_0f90;
				case 23:
				{
					NewbieGuideComponent newbieGuideComponent6 = ((Entity)(scene4)).NewbieGuideComp();
					if (newbieGuideComponent6 == null)
					{
						newbieGuideComponent = newbieGuideComponent6;
						num = 32;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent6;
						num = 1;
					}
					break;
				}
				case 61:
					if (obj.oldHoldInfo.slot.type == EChessSlotType.BackUp)
					{
						num = 31;
						break;
					}
					goto IL_0f90;
				case 69:
					return;
				case 57:
					((ChessPiece)(this)).SetInBuyList();
					goto IL_0d3b;
				case 10:
				{
					Action<CommonPopupCallbackData> action2 = obj.<OnPointerUp>b__0;
					int num5 = 3;
					int num6 = 0;
					int num7 = 0;
					TraceRt.ViewEnter((404270293));
					UIHelper.ShowMessagePopup((string)("当前心得卡已装备再其他芯盒中，是否确认出售？"), (Action<CommonPopupCallbackData>)(action2), (MessageBoxStyle)(num5), (string)("提示"), (string)("确定"), (string)("取消"), (((byte)num6)) != 0, (null), (CommonPopupState)(num7));
					TraceRt.ViewExit();
					return;
				}
				case 60:
					((ChessPiece)(this)).ResetHold();
					goto IL_0d3b;
				case 67:
					if (holdInfo.type == (EChessHoldType)2)
					{
						num = 55;
						break;
					}
					goto case 16;
				case 78:
				{
					Scene clientScene3 = YIUIComponent.ClientScene;
					if (clientScene3 == null)
					{
						scene4 = clientScene3;
						num = 22;
					}
					else
					{
						scene4 = clientScene3;
						num = 23;
					}
					break;
				}
				case 83:
					if (holdInfo.type == (EChessHoldType)(1))
					{
						num = 63;
						break;
					}
					return;
				case 11:
					return;
				case 33:
					((ChessSlot)(obj.oldHoldInfo.slot)).OnSlotFreshed();
					goto IL_0b79;
				case 19:
				{
					NewbieGuideComponent newbieGuideComponent2 = ((Entity)(scene2)).NewbieGuideComp();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent3 = newbieGuideComponent2;
						num = 70;
					}
					else
					{
						newbieGuideComponent3 = newbieGuideComponent2;
						num = 41;
					}
					break;
				}
				case 50:
					num = ((!((ChessPiece)(this)).confInfo.bCommodity) ? 48 : 57);
					break;
				case 9:
					return;
				case 74:
					if (((ChessPiece)(this)).board.EditeMode != (EBoardEditeMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_08be;
				case 68:
					((ChessPiece)(this)).ResetHold();
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(this));
					goto IL_0d3b;
				case 81:
				{
					Action<CommonPopupCallbackData> action = obj.<OnPointerUp>b__1;
					int num2 = 3;
					int num3 = 0;
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((1377733525), (-1209173011))));
					UIHelper.ShowMessagePopup((string)("本次操作会使已装备心得卡被卸下，是否确认？"), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num2), (string)("提示"), (string)("确定"), (string)("取消"), (((byte)num3)) != 0, (null), (CommonPopupState)(num4));
					TraceRt.ViewExit();
					return;
				}
				case 20:
				{
					NewbieGuideComponent newbieGuideComponent10 = ((Entity)(scene5)).NewbieGuideComp();
					if (newbieGuideComponent10 == null)
					{
						newbieGuideComponent7 = newbieGuideComponent10;
						num = 29;
					}
					else
					{
						newbieGuideComponent7 = newbieGuideComponent10;
						num = 15;
					}
					break;
				}
				case 12:
					((NewbieGuideComponent)(newbieGuideComponent5)).FireWait((string)("ClickSlotCharacter"));
					goto case 16;
				case 46:
					((ChessPiece)(this)).PlayPutSuccessSound();
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(this));
					flag3 = (byte)(1) != 0;
					goto IL_0d3b;
				case 82:
					if (((ChessPiece)(this)).board.EditeMode == (EBoardEditeMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0d0c;
				case 24:
					flag4 = (byte)(1) != 0;
					goto IL_05cf;
				case 21:
				{
					NewbieGuideComponent newbieGuideComponent9 = ((Entity)(scene3)).NewbieGuideComp();
					if (newbieGuideComponent9 == null)
					{
						newbieGuideComponent8 = newbieGuideComponent9;
						num = 69;
					}
					else
					{
						newbieGuideComponent8 = newbieGuideComponent9;
						num = 44;
					}
					break;
				}
				case 4:
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((SkillBoard)(((ChessPiece)(this)).board)).CheckCanOnStage((ChessPiece)(this), (obj.newPos.x), (obj.newPos.y)))
					{
						num = 35;
						break;
					}
					goto IL_0bb9;
				case 45:
					if (!bInDrag)
					{
						num = 24;
						break;
					}
					goto IL_05cf;
				case 44:
					((NewbieGuideComponent)(newbieGuideComponent8)).FireFailure((string)("拖拽未放入格子"));
					return;
				case 65:
				{
					int num8 = ExprUtility.Xor((-440005752), (-439997305));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((num8), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					if (ClientSceneManagerComponent.Instance != null)
					{
						num = 59;
						break;
					}
					goto IL_0ea2;
				}
				case 58:
				{
					Scene clientScene5 = YIUIComponent.ClientScene;
					if (clientScene5 == null)
					{
						scene2 = clientScene5;
						num = 66;
					}
					else
					{
						scene2 = clientScene5;
						num = 19;
					}
					break;
				}
				case 59:
					if (holdInfo.type == EChessHoldType.ENan)
					{
						num = 27;
						break;
					}
					goto IL_0ea2;
				case 25:
					if ((UnityEngine.Object)(FeatureTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 51;
						break;
					}
					goto IL_0ebe;
				case 36:
					((GameObject)(((GameObject)(CharacterTipsRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_03e3;
				case 15:
					((NewbieGuideComponent)(newbieGuideComponent7)).FireWait((string)("ClickBoardCharacterRepeat"));
					return;
				case 27:
					((ChessPiece)(this)).board.bInEdite = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(((ChessPiece)(this)).board) != (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					return;
				case 79:
					bInDrag = (byte)(0) != 0;
					_pressed = (byte)(0) != 0;
					if ((UnityEngine.Object)(CharacterTipsRoot) != (UnityEngine.Object)(null))
					{
						num = 36;
						break;
					}
					goto IL_03e3;
				case 70:
					return;
				case 43:
					((ChessPiece)(this)).SetInBackUp((((byte)(0))) != 0);
					goto IL_0d3b;
				case 17:
					if ((UnityEngine.Object)(obj.oldHoldInfo.slot.chess) == (UnityEngine.Object)(null))
					{
						num = 33;
						break;
					}
					goto IL_0b79;
				case 39:
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(this));
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_08be;
				case 72:
					if (!((SkillBoard)(((ChessPiece)(this)).board)).TryHoldChess((ChessPiece)(this), (obj.newPos)))
					{
						goto IL_08ca;
					}
					num = 46;
					break;
				case 2:
					flag5 = (byte)(1) != 0;
					goto IL_0bb9;
				case 35:
					num = (((SkillBoard)(((ChessPiece)(this)).board)).CheckChessHoldNeedMSG((ChessPiece)(this), (obj.newPos.x), (obj.newPos.y)) ? 81 : 2);
					break;
				case 73:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1))
					{
						num = 67;
						break;
					}
					goto case 16;
				case 31:
					((ChessPiece)(this)).ResetHold();
					goto IL_0d3b;
				case 63:
				{
					Scene clientScene4 = YIUIComponent.ClientScene;
					if (clientScene4 == null)
					{
						scene5 = clientScene4;
						num = 11;
					}
					else
					{
						scene5 = clientScene4;
						num = 20;
					}
					break;
				}
				case 47:
					flag = (byte)(0) != 0;
					if (!flag2)
					{
						num = 71;
						break;
					}
					goto IL_08be;
				case 7:
					((GameObject)(((UnityEngine.Component)(((ChessPiece)(this)).board.ShopArea)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0a60;
				case 38:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != cfg.Board.ECellType.Feature)
					{
						return;
					}
					goto IL_0d0c;
				default:
					obj = new <>c__DisplayClass156_0();
					obj.<>4__this = this;
					((ChessPiece)(this)).SetStarDelta((((byte)(0))) != 0, (0));
					((SkillBoard)(((ChessPiece)(this)).board)).OnChessPointerUp();
					flag4 = (byte)(0) != 0;
					if (_pressed)
					{
						num = 45;
						break;
					}
					goto IL_05cf;
				case 5:
					num = ((!((SkillBoard)(((ChessPiece)(this)).board)).IsOutOfBoard((ChessPiece)(this), (RectTransform)(m_CanvasRectTransform), out obj.newPos)) ? 4 : 64);
					break;
				case 66:
					return;
				case 18:
					if ((UnityEngine.Object)(obj.oldHoldInfo.slot) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0b79;
				case 54:
					((SkillBoard)(((ChessPiece)(this)).board)).SetSelectedChess((ChessPiece)(null));
					goto IL_08be;
				case 53:
					if (obj.oldHoldInfo.slot.type != (EChessSlotType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_098a;
				case 30:
				{
					NewbieGuideComponent newbieGuideComponent4 = ((Entity)(scene)).NewbieGuideComp();
					if (newbieGuideComponent4 == null)
					{
						newbieGuideComponent5 = newbieGuideComponent4;
						num = 80;
					}
					else
					{
						newbieGuideComponent5 = newbieGuideComponent4;
						num = 12;
					}
					break;
				}
				case 34:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)(1))
					{
						num = 83;
						break;
					}
					return;
				case 49:
					((ChessPiece)(this)).FreshChessSize();
					((SkillBoard)(((ChessPiece)(this)).board)).FreshAllCharacterIdx();
					((SkillBoard)(((ChessPiece)(this)).board)).FreshChessData();
					((SkillBoard)(((ChessPiece)(this)).board)).SetFreshBackUpLock((((byte)(0))) != 0);
					num = ((!flag3) ? 13 : 78);
					break;
				case 41:
					((NewbieGuideComponent)(newbieGuideComponent3)).FireWait((string)("ClickBoardCharacter"));
					return;
				case 42:
					if (((SkillBoard)(((ChessPiece)(this)).board)).IsInShopArea((ChessPiece)(this), (RectTransform)(m_CanvasRectTransform)))
					{
						num = 76;
						break;
					}
					goto IL_05c3;
				case 55:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 16;
					}
					else
					{
						scene = clientScene;
						num = 30;
					}
					break;
				}
				case 71:
					num = ((!(((ChessPiece)(this)).board.CurSelectedChess) == (((ChessPiece)(this)).confInfo)) ? 39 : 74);
					break;
				case 62:
					num = ((!((TeamSaveData)(((ChessPiece)(this)).board.boardData.parent)).CheckChessOnOtherBoard((((ChessPiece)(this)).confInfo), (((ChessPiece)(this)).board.boardData.BoardIdx))) ? 50 : 10);
					break;
				case 22:
					return;
				case 64:
					num = ((!((ChessPiece)(this)).board.bForceSet) ? 6 : 37);
					break;
				case 56:
					{
						if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 75;
							break;
						}
						goto IL_0f4e;
					}
					IL_08be:
					if (flag)
					{
						num = 73;
						break;
					}
					goto case 16;
					IL_054a:
					num = 8;
					break;
					IL_0b79:
					num = 49;
					break;
					IL_0ebe:
					num = 14;
					break;
					IL_098a:
					num = 60;
					break;
					IL_0f6a:
					num = 47;
					break;
					IL_0d3b:
					num = 18;
					break;
					IL_03e3:
					num = 25;
					break;
					IL_0f90:
					num = 43;
					break;
					IL_09d3:
					num = 62;
					break;
					IL_0a60:
					num = 5;
					break;
					IL_0ea2:
					num = 3;
					break;
					IL_0bb9:
					if (flag5)
					{
						num = 72;
						break;
					}
					goto IL_08ca;
					IL_08ca:
					num = 68;
					break;
					IL_05cf:
					num = 79;
					break;
					IL_05c3:
					num = 77;
					break;
					IL_0d0c:
					num = 65;
					break;
					IL_0f4e:
					num = 34;
					break;
				}
			}
		}

		public void ClearPos()
		{
			_Pos = new Vector2_Int(-1, -1);
			((ChessPiece)(this)).ResetRegionBadgeState();
		}

		public void SetInBackUp(bool bFirst = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					((ChessPiece)(this)).ResetState();
					((ChessPiece)(this)).idx = (0);
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					num = ((ClientSceneManagerComponent.Instance != null) ? 0 : 1);
					break;
				case 0:
					((SkillBoard)(((ChessPiece)(this)).board)).SetChessInBackUp((_confInfo), ((bFirst ? ((byte)1) : ((byte)0))) != 0);
					((SkillBoard)(((ChessPiece)(this)).board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				}
			}
		}

		public void SetInBuyList()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SkillBoard)(((ChessPiece)(this)).board)).SetChessInBuy((_confInfo));
					((SkillBoard)(((ChessPiece)(this)).board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(this)).gameObject));
					return;
				default:
					((ChessPiece)(this)).ResetState();
					((ChessPiece)(this)).idx = (ExprUtility.Multiply((-1691519837), (0)));
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					num = ((ClientSceneManagerComponent.Instance == null) ? 1 : 0);
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				}
			}
		}

		public void SetInSellList()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SkillBoard)(((ChessPiece)(this)).board)).SetChessInSell((_confInfo));
					((SkillBoard)(((ChessPiece)(this)).board)).ReleaseChessToPool((GameObject)(((UnityEngine.Component)(this)).gameObject));
					return;
				default:
					((ChessPiece)(this)).ResetState();
					((ChessPiece)(this)).idx = (0);
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					num = ((ClientSceneManagerComponent.Instance == null) ? 1 : 0);
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				}
			}
		}

		private void PlayDragSound()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)(1)) ? 0 : 2);
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30066), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30068), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}

		private void PlayPutSuccessSound()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30067), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					return;
				default:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(this)).CellType)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30069), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}
	}
}
