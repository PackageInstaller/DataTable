namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[AddComponentMenu("VGame UI/Skill Board")]
	public class SkillBoard : UIBehaviour
	{
		[Serializable]
		public class ChessFreshedEvent : UnityEngine.Events.UnityEvent
		{
		}

		public class ChessFreshedEventWithBool : UnityEvent<bool>
		{
		}

		public class ChessFreshedEventWithInt : UnityEvent<int>
		{
		}

		public class SelectCheseChange : UnityEvent<ChessPiece>
		{
		}

		public class EdModeChangeEvent : UnityEngine.Events.UnityEvent
		{
		}

		public class CellUnlockEvent : UnityEvent<Vector2_Int>
		{
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<GameObject> <>9__151_2;

			public static Action<GameObject> <>9__151_3;

			public static Action<GameObject> <>9__151_5;

			public static Action<GameObject> <>9__151_6;

			public static Action<GameObject> <>9__151_7;

			public static Func<cfg.Board.ChessNumGroup, bool> <>9__174_1;

			public static Comparison<Vector2_Int> <>9__208_0;

			internal void <Awake>b__151_2(GameObject obj)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((GameObject)(obj)).SetActive((((byte)(0))) != 0);
						return;
					}
					num = 0;
				}
			}

			internal void <Awake>b__151_3(GameObject obj)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
						return;
					}
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			internal void <Awake>b__151_5(GameObject obj)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((GameObject)(obj)).SetActive((((byte)(1))) != 0);
						return;
					}
					num = 1;
				}
			}

			internal void <Awake>b__151_6(GameObject obj)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 0:
						((GameObject)(obj)).SetActive((((byte)(0))) != 0);
						return;
					}
					num = 0;
				}
			}

			internal void <Awake>b__151_7(GameObject obj)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
						return;
					}
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			internal bool <FreshLinkCore>b__174_1(cfg.Board.ChessNumGroup num)
			{
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 0:
						return (uint)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(num)).Type_Ref)).NumericId > (uint)(0);
					case 2:
						return (byte)(0) != 0;
					}
					num2 = ((((cfg.Board.ChessNumGroup)(num)).Type_Ref != null) ? 0 : 2);
				}
			}

			internal int <FreshAllCharacterIdx>b__208_0(Vector2_Int a, Vector2_Int b)
			{
				return a.x.CompareTo(b.x);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass228_0
		{
			public (string IconName, Color Color, int FeatureId) icon;

			internal bool <CollectRegionIcons>b__0((string IconName, Color Color, int FeatureId) existing)
			{
				return existing.FeatureId == icon.FeatureId;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadData>d__214 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkillBoard <>4__this;

			public BoardData data;

			public VGame.Battle.Model.TeamExtraBuildData extraData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SkillBoard skillBoard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							skillBoard.extraBuildData = extraData;
							goto IL_04aa;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 5:
						{
							skillBoard.ChessData = data.ChessData;
							TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
							BattleBuildConf curBattleConf = skillBoard.curBattleConf;
							BoardData boardData = skillBoard.boardData;
							VGame.Battle.Model.TeamExtraBuildData extraBuildData = skillBoard.extraBuildData;
							List<ChessBuildResult> chessBuildResults = skillBoard.chessBuildResults;
							TraceRt.ViewEnter((479775862));
							BattleAPI.BuildBoardData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(curBattleConf), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(extraBuildData), (List<ChessBuildResult>)(chessBuildResults));
							TraceRt.ViewExit();
							((UnityEvent<bool>)(((SkillBoard)(skillBoard)).OnChessFreshed)).Invoke((((byte)(0))) != 0);
							if (data != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_00c2;
						}
						case 13:
							((GameObject)(skillBoard.CharacterChessRoot)).SetActive((((byte)(1))) != 0);
							((GameObject)(skillBoard.FeatureChessRoot)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							skillBoard.bNotFreshChess = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((SkillBoard)(skillBoard)).FreshLinkCore((((byte)(1))) != 0);
							((SkillBoard)(skillBoard)).FreshChessState((List<ChessBuildResult>)(skillBoard.chessBuildResults), (((byte)(0))) != 0);
							if (((SkillBoard)(skillBoard)).SetFreshBackUpLock((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
							{
								num2 = 2;
								continue;
							}
							break;
						case 0:
							((SkillBoard)(skillBoard)).SetSelectedChess((ChessPiece)(null));
							((SkillBoard)(skillBoard)).FreshSlot();
							((SkillBoard)(skillBoard)).CreateAllChess();
							if (!((GameObject)(((UnityEngine.Component)(skillBoard)).gameObject)).activeSelf)
							{
								num2 = 10;
								continue;
							}
							goto IL_010d;
						default:
						{
							_ = DateTime.Now;
							((SkillBoard)(skillBoard)).SetFreshBackUpLock((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((GameObject)(skillBoard.CharacterChessRoot)).SetActive((((byte)(0))) != 0);
							((GameObject)(skillBoard.FeatureChessRoot)).SetActive((((byte)(0))) != 0);
							skillBoard.bNotFreshChess = (byte)(1) != 0;
							skillBoard.backUpChessList = data.backUpChessList;
							skillBoard.ReleaseList = data.ReleaseList;
							skillBoard.boardData = data;
							cfg.Board.CBoard cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((skillBoard.boardData.BoardID));
							skillBoard.characterMaxNum = ((cfg.Board.CBoard)(cBoard)).MaxMember;
							num2 = ((extraData != null) ? 3 : 1);
							continue;
						}
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ad;
						case 10:
							((GameObject)(((UnityEngine.Component)(skillBoard)).gameObject)).SetActive((((byte)(1))) != 0);
							goto IL_010d;
						case 12:
							if ((((SkillBoard)(skillBoard)).Size) != (data.size))
							{
								num2 = 6;
								continue;
							}
							goto IL_04cf;
						case 7:
							skillBoard.Data = data.data;
							goto IL_00c2;
						case 11:
							((ETTask)(eTTask)).GetResult();
							((SkillBoard)(skillBoard)).Size = (data.size);
							((GameObject)(((UnityEngine.Component)(skillBoard)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_04cf;
						case 1:
							skillBoard.extraBuildData = new VGame.Battle.Model.TeamExtraBuildData();
							goto IL_04aa;
						case 2:
							{
								((SkillBoard)(skillBoard)).TryFreshBackUp();
								break;
							}
							IL_04cf:
							num2 = 7;
							continue;
							IL_00c2:
							num2 = 0;
							continue;
							IL_00ad:
							num2 = 11;
							continue;
							IL_010d:
							num2 = 13;
							continue;
							IL_04aa:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrewarmChessAsync>d__187 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SkillBoard <>4__this;

			public int count;

			public int size;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SkillBoard skillBoard = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 13 : 2);
					ETTask<GameObject[]> eTTask = default;
					int num3 = default;
					GameObject[] array = default;
					GameObject[] array2 = default;
					GameObject[] array3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask<GameObject[]>)(ResManager.InstantiatePrefabsAsync((GameObject)(skillBoard._ChessTemplate), (Math.Min(ExprUtility.Add((2018297415), (-2018297411)), count - skillBoard._chessPrewarmed)), (Transform)(((GameObject)(skillBoard.FeatureChessRoot)).transform), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject[]>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0326;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							if (skillBoard.ChessPool == null)
							{
								goto end_IL_0037;
							}
							num2 = 8;
							continue;
						case 4:
							if (count <= skillBoard._chessPrewarmed)
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						case 23:
							if (size <= skillBoard._slotPrewarmed)
							{
								goto end_IL_0037;
							}
							goto IL_0517;
						case 15:
							if (num3 >= array.Length)
							{
								goto IL_04c7;
							}
							num2 = 12;
							continue;
						case 13:
							eTTask = (ETTask<GameObject[]>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0326;
						case 19:
							if (skillBoard.UnlockCoverGoPool != null)
							{
								num2 = 21;
								continue;
							}
							goto end_IL_0037;
						case 20:
							eTTask = (ETTask<GameObject[]>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 22:
							array = array2;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0167;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
							if ((UnityEngine.Object)(skillBoard.UnlockCoverGo) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 23;
							continue;
						case 3:
							if (skillBoard._slotPrewarmed >= size)
							{
								goto end_IL_0037;
							}
							num2 = 18;
							continue;
						case 25:
							num2 = ((skillBoard._chessPrewarmed < count) ? 1 : 19);
							continue;
						case 6:
							((SkillBoard)(skillBoard)).CheckAndFreshRootGo();
							if ((UnityEngine.Object)(skillBoard.FeatureChessRoot) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							goto IL_04c7;
						case 24:
							array = array3;
							num3 = 0;
							goto IL_0380;
						case 12:
						{
							GameObject gameObject2 = array[num3];
							skillBoard._chessPrewarmed += 1;
							((VGame.Core.Pool.ObjectPool<GameObject>)(skillBoard.ChessPool)).Release((GameObject)(gameObject2));
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0380;
						}
						case 9:
							array3 = ((ETTask<GameObject[]>)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(skillBoard) == (UnityEngine.Object)(null))
							{
								num2 = 11;
								continue;
							}
							goto end_IL_0037;
						default:
							num2 = ((num == (1)) ? 20 : 17);
							continue;
						case 8:
							if ((UnityEngine.Object)(skillBoard._ChessTemplate) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 18:
							eTTask = ((ETTask<GameObject[]>)(ResManager.InstantiatePrefabsAsync((GameObject)(skillBoard.UnlockCoverGo), (Math.Min(ExprUtility.Add((2018297415), (-2018297411)), ExprUtility.Subtract((size), (skillBoard._slotPrewarmed)))), (Transform)(((GameObject)(skillBoard.FeatureChessRoot)).transform), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject[]>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							break;
						case 7:
							if (skillBoard.UnlockCoverGoPool == null || array2 == null)
							{
								goto end_IL_0037;
							}
							num2 = 22;
							continue;
						case 11:
							if (skillBoard.ChessPool != null && array3 != null)
							{
								num2 = 24;
								continue;
							}
							goto end_IL_0037;
						case 14:
							if (num3 < array.Length)
							{
								num2 = 0;
								continue;
							}
							goto IL_0517;
						case 5:
							array2 = ((ETTask<GameObject[]>)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(skillBoard) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 0:
							{
								GameObject gameObject = array[num3];
								skillBoard._slotPrewarmed = ExprUtility.Add((skillBoard._slotPrewarmed), (1));
								((VGame.Core.Pool.ObjectPool<GameObject>)(skillBoard.UnlockCoverGoPool)).Release((GameObject)(gameObject));
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0167;
							}
							IL_0167:
							num2 = 14;
							continue;
							IL_0326:
							num2 = 9;
							continue;
							IL_04c7:
							num2 = 25;
							continue;
							IL_0380:
							num2 = 15;
							continue;
							IL_0517:
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		public bool bShowTips;

		[SerializeField]
		public ChessSaveInfo curCharacterChessInfo = new ChessSaveInfo
		{
			id = 0,
			level = 0
		};

		[SerializeField]
		public EBoardEditeMode EditeMode;

		[SerializeField]
		public cfg.Board.ECellType EditeChessType;

		[NonSerialized]
		[PoolManualRelease("由 SkillBoard 自行 Get/Release 维护")]
		public VGame.Core.Pool.ObjectPool<GameObject> ChessPool;

		[NonSerialized]
		[PoolManualRelease("由 SkillBoard 自行 Get/Release 维护")]
		public VGame.Core.Pool.ObjectPool<GameObject> UnlockCoverGoPool;

		[NonSerialized]
		public bool BShowCharacterDetail;

		[NonSerialized]
		public ChessSaveInfo CurSelectedChess;

		[SerializeField]
		[HideInInspector]
		protected Vector2_Int _Size = Vector2_Int.zero;

		[SerializeField]
		[HideInInspector]
		public List<RowData> Data = new List<RowData>();

		[SerializeField]
		[HideInInspector]
		public List<Vector2_Int> ReleaseList = new List<Vector2_Int>();

		[SerializeField]
		[HideInInspector]
		public List<ChessBoardData> ChessData = new List<ChessBoardData>();

		[SerializeField]
		[HideInInspector]
		public List<SlotCell> Cells = new List<SlotCell>();

		[SerializeField]
		[HideInInspector]
		public List<Image> Covers = new List<Image>();

		[SerializeField]
		[HideInInspector]
		public List<Image> LinkCore_X = new List<Image>();

		[SerializeField]
		[HideInInspector]
		public List<Image> LinkCore_Y = new List<Image>();

		[SerializeField]
		[HideInInspector]
		public List<GameObject> LinkCoreValue_X = new List<GameObject>();

		[SerializeField]
		[HideInInspector]
		public List<GameObject> LinkCoreValue_Y = new List<GameObject>();

		[SerializeField]
		public GameObject UnlockCoverGo;

		public int characterMaxNum = 3;

		public const int CharacterLimitTextId = 201039;

		[CompilerGenerated]
		private System.Action m_CharacterLimitReached;

		[CompilerGenerated]
		private Action<bool> m_CharacterLimitPreviewChanged;

		[SerializeField]
		public Vector2 CellSize = new Vector2(479382049, 479382049);

		[SerializeField]
		public Vector2 BackUpSize = new Vector2(328886786, 328886786);

		[SerializeField]
		public Vector2 BackUpMaxSize = new Vector2(-1500933281, -1500933281);

		[SerializeField]
		[HideInInspector]
		public GameObject BoardCellRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject FeatureChessRoot;

		[HideInInspector]
		public GameObject CharacterChessRoot;

		[HideInInspector]
		public GameObject FeatureCoverRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject LinkCoreRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject SelectRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject DragCoverRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject MoveAreaRoot;

		[SerializeField]
		[HideInInspector]
		public GameObject SelectImgGo;

		[SerializeField]
		[HideInInspector]
		public ChessArea MoveArea;

		private BoardData boardData_BackUp = new BoardData();

		[SerializeField]
		public List<ChessPiece> ChessList = new List<ChessPiece>();

		[SerializeField]
		public GameObject ChessSlotRoot;

		private bool bNotFreshChess;

		private bool bWaitInitInGame;

		private HashSet<int> idxList = new HashSet<int>();

		private bool bInHolding;

		[SerializeField]
		[HideInInspector]
		public float Space = -2146324607;

		[SerializeField]
		[HideInInspector]
		public float LinkLineWidth = 479382049;

		protected List<ChessBuildResult> chessBuildResults = new List<ChessBuildResult>();

		[SerializeField]
		private ChessFreshedEventWithBool m_OnChessFreshed = new ChessFreshedEventWithBool();

		[SerializeField]
		private ChessFreshedEventWithInt m_OnStarChanged = new ChessFreshedEventWithInt();

		public int bLockFreshBackUp;

		public bool bDelayFreshBackUp;

		[SerializeField]
		private SelectCheseChange m_OnChessPointerDown = new SelectCheseChange();

		[SerializeField]
		private ChessFreshedEvent m_OnChessPointerUp = new ChessFreshedEvent();

		[SerializeField]
		private ChessFreshedEvent mOnSwitchCharacterDetail = new ChessFreshedEvent();

		[SerializeField]
		private ChessFreshedEvent m_OnBackUpChessFreshed = new ChessFreshedEvent();

		[SerializeField]
		private ChessFreshedEvent m_OnBuyChessFreshed = new ChessFreshedEvent();

		[SerializeField]
		private ChessFreshedEventWithBool m_OnSellChessFreshed = new ChessFreshedEventWithBool();

		[SerializeField]
		private SelectCheseChange m_OnSelectChessChange = new SelectCheseChange();

		[SerializeField]
		private EdModeChangeEvent m_OnModeChange = new EdModeChangeEvent();

		[SerializeField]
		[HideInInspector]
		public GameObject _LinkCoverValueItem;

		[SerializeField]
		[HideInInspector]
		public Material _BuffMaterial;

		[SerializeField]
		[HideInInspector]
		public Sprite _LinkCoreImg;

		[SerializeField]
		[HideInInspector]
		public TMP_FontAsset _TextFont;

		[SerializeField]
		[HideInInspector]
		public GameObject _ChessTemplate;

		[SerializeField]
		[HideInInspector]
		public GameObject _MoveAreaGo;

		[SerializeField]
		[HideInInspector]
		public Sprite _selectedImg;

		private bool bExiting;

		public CellUnlockEvent onClickLockCell = new CellUnlockEvent();

		public Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> backUpChessList;

		public List<ChessSaveInfo> buyList = new List<ChessSaveInfo>();

		public List<ChessSaveInfo> sellList = new List<ChessSaveInfo>();

		public BoardData boardData;

		public VGame.Battle.Model.TeamExtraBuildData extraBuildData = new VGame.Battle.Model.TeamExtraBuildData();

		public BattleBuildConf curBattleConf;

		public BattleBuildConf curBattleConf_BackUp = new BattleBuildConf();

		public RectTransform ShopArea;

		private static List<Vector2_Int> nextDelta = new List<Vector2_Int>
		{
			new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), 1),
			new Vector2_Int(0, -1),
			new Vector2_Int(-1, 0),
			new Vector2_Int(1, ExprUtility.Multiply((-1691519837), (0)))
		};

		private ChessPiece selectedCoreLinkChess;

		private int _chessPrewarmed;

		private int _slotPrewarmed;

		public bool bForceSet;

		public Vector2_Int ForceSetPos;

		public bool bInEdite;

		[NonSerialized]
		public bool allowCharacterCardDrag = (byte)(1) != 0;

		public Vector2_Int Size
		{
			get
			{
				return _Size;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((SkillBoard)(this)).Resize((value));
						return;
					}
					if ((value) != (_Size))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		public bool bCanEdite
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((EditeChessType == (cfg.Board.ECellType)(4)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((EditeMode != (EBoardEditeMode)2) ? 0 : 2);
				}
			}
		}

		internal bool UseMutedBuffIcon { get; set; }

		internal IReadOnlyDictionary<Vector2_Int, (string IconName, Color Color, int FeatureId)> RegionIcons { get; set; }

		public ChessFreshedEventWithBool OnChessFreshed
		{
			get
			{
				return m_OnChessFreshed;
			}
			set
			{
				m_OnChessFreshed = value;
			}
		}

		public ChessFreshedEventWithInt OnStarChanged
		{
			get
			{
				return m_OnStarChanged;
			}
			set
			{
				m_OnStarChanged = value;
			}
		}

		public SelectCheseChange OnChessPointerDownEvt
		{
			get
			{
				return m_OnChessPointerDown;
			}
			set
			{
				m_OnChessPointerDown = value;
			}
		}

		public ChessFreshedEvent OnChessPointerUpEvt
		{
			get
			{
				return m_OnChessPointerUp;
			}
			set
			{
				m_OnChessPointerUp = value;
			}
		}

		public ChessFreshedEvent OnSwitchCharacterDetailEvt
		{
			get
			{
				return mOnSwitchCharacterDetail;
			}
			set
			{
				mOnSwitchCharacterDetail = value;
			}
		}

		public ChessFreshedEvent OnBackUpChessFreshed
		{
			get
			{
				return m_OnBackUpChessFreshed;
			}
			set
			{
				m_OnBackUpChessFreshed = value;
			}
		}

		public ChessFreshedEvent OnBuyChessFreshed
		{
			get
			{
				return m_OnBuyChessFreshed;
			}
			set
			{
				m_OnBuyChessFreshed = value;
			}
		}

		public ChessFreshedEventWithBool OnSellChessFreshed
		{
			get
			{
				return m_OnSellChessFreshed;
			}
			set
			{
				m_OnSellChessFreshed = value;
			}
		}

		public SelectCheseChange OnSelectChessChange
		{
			get
			{
				return m_OnSelectChessChange;
			}
			set
			{
				m_OnSelectChessChange = value;
			}
		}

		public EdModeChangeEvent EditeChessTypeChange
		{
			get
			{
				return m_OnModeChange;
			}
			set
			{
				m_OnModeChange = value;
			}
		}

		public GameObject LinkCoverValueItem
		{
			get
			{
				return _LinkCoverValueItem;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_LinkCoverValueItem))
						{
							break;
						}
						return;
					case 1:
						_LinkCoverValueItem = value;
						return;
					}
					num = 1;
				}
			}
		}

		public Material BuffMaterial
		{
			get
			{
				return _BuffMaterial;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_BuffMaterial))
						{
							break;
						}
						return;
					case 0:
						_BuffMaterial = value;
						return;
					}
					num = 0;
				}
			}
		}

		public Sprite LinkCoreImg
		{
			get
			{
				return _LinkCoreImg;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						_LinkCoreImg = value;
						((SkillBoard)(this)).FreshLinkImg();
						return;
					}
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_LinkCoreImg))
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		public TMP_FontAsset TextFont
		{
			get
			{
				return _TextFont;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_TextFont))
						{
							break;
						}
						return;
					case 1:
						_TextFont = value;
						return;
					}
					num = 1;
				}
			}
		}

		public GameObject ChessTemplate
		{
			get
			{
				return _ChessTemplate;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_ChessTemplate))
						{
							break;
						}
						return;
					case 0:
						_ChessTemplate = value;
						return;
					}
					num = 0;
				}
			}
		}

		public GameObject MoveAreaGo
		{
			get
			{
				return _MoveAreaGo;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_MoveAreaGo))
						{
							break;
						}
						return;
					case 0:
						_MoveAreaGo = value;
						return;
					}
					num = 0;
				}
			}
		}

		public Sprite SelectedImg
		{
			get
			{
				return _selectedImg;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(value) != (UnityEngine.Object)(_selectedImg))
						{
							break;
						}
						return;
					case 0:
						_selectedImg = value;
						((SkillBoard)(this)).FreshAllChess();
						return;
					}
					num = 0;
				}
			}
		}

		public bool ShowCoreLinksForSelection { get; set; }

		public bool HasAvailableCellUnlock { get; private set; } = (byte)(1) != 0;

		public event System.Action CharacterLimitReached
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						System.Action action2 = action;
						System.Action value2 = (System.Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_CharacterLimitReached, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_CharacterLimitReached;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_CharacterLimitReached;
						break;
					case 0:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_CharacterLimitReached, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event Action<bool> CharacterLimitPreviewChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<bool> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_CharacterLimitPreviewChanged;
						break;
					case 0:
					{
						Action<bool> action = action2;
						Action<bool> value2 = (Action<bool>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_CharacterLimitPreviewChanged, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<bool> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_CharacterLimitPreviewChanged;
						break;
					case 1:
					{
						Action<bool> action = action2;
						Action<bool> value2 = (Action<bool>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_CharacterLimitPreviewChanged, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
		}

		public void SetEditeMode(EBoardEditeMode mode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((SkillBoard)(this)).SetEditeChessType((cfg.Board.ECellType)(ExprUtility.Add((2018297415), (-2018297411))));
					return;
				case 1:
					((SkillBoard)(this)).TriggerCover((((byte)(1))) != 0, (cfg.Board.ECellType)(0), (ChessPiece)(null));
					((SkillBoard)(this)).SetEditeChessType((cfg.Board.ECellType)(4));
					return;
				case 3:
					((SkillBoard)(this)).SetEditeChessType((cfg.Board.ECellType)(0));
					return;
				}
				EditeMode = mode;
				switch (EditeMode)
				{
				case EBoardEditeMode.EditeChess:
					num = 3;
					break;
				default:
					return;
				case EBoardEditeMode.Upgrade:
					num = 1;
					break;
				case EBoardEditeMode.OnlyView:
					num = 2;
					break;
				}
			}
		}

		protected SkillBoard()
		{
		}

		protected override void Awake()
		{
			int num = 14;
			SkillBoard skillBoard7 = default;
			Func<GameObject> func7 = default;
			Action<GameObject> action16 = default;
			Action<GameObject> action15 = default;
			Action<GameObject> actionOnDestroy2 = default;
			Action<GameObject> action11 = default;
			Action<GameObject> action9 = default;
			Func<GameObject> func5 = default;
			SkillBoard skillBoard5 = default;
			SkillBoard skillBoard9 = default;
			Func<GameObject> func9 = default;
			Action<GameObject> action20 = default;
			Action<GameObject> action6 = default;
			Action<GameObject> action4 = default;
			Func<GameObject> func3 = default;
			SkillBoard skillBoard3 = default;
			SkillBoard skillBoard = default;
			Func<GameObject> func = default;
			Action<GameObject> action = default;
			Action<GameObject> action2 = default;
			Action<GameObject> actionOnDestroy = default;
			while (true)
			{
				SkillBoard skillBoard4;
				Func<GameObject> func4;
				Action<GameObject> action8;
				Action<GameObject> action10;
				Action<GameObject> action12;
				SkillBoard skillBoard10;
				Func<GameObject> func10;
				Action<GameObject> action18;
				Action<GameObject> action19;
				SkillBoard skillBoard8;
				Func<GameObject> func8;
				Action<GameObject> action17;
				SkillBoard skillBoard6;
				Func<GameObject> func6;
				Action<GameObject> action13;
				Action<GameObject> action14;
				SkillBoard skillBoard2;
				Func<GameObject> func2;
				Action<GameObject> action3;
				Action<GameObject> action5;
				Action<GameObject> action7;
				switch (num)
				{
				case 0:
					skillBoard4 = skillBoard7;
					func4 = func7;
					action8 = action16;
					action10 = action15;
					action12 = <>c.<>9__151_3;
					if (action12 == null)
					{
						actionOnDestroy2 = action12;
						action11 = action10;
						action9 = action8;
						func5 = func4;
						skillBoard5 = skillBoard4;
						num = 10;
						break;
					}
					goto IL_02c2;
				case 8:
					((GameObject)(MoveAreaRoot)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0155;
				case 10:
					skillBoard4 = skillBoard5;
					func4 = func5;
					action8 = action9;
					action10 = action11;
					action12 = (<>c.<>9__151_3 = (GameObject obj) =>
					{
												goto __obf_state_60_default;
						__obf_state_60_1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
							return;
						__obf_state_60_default:
							if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
							{
								return;
							}
							goto __obf_state_60_1;


					});
					goto IL_02c2;
				case 13:
					skillBoard10 = skillBoard9;
					func10 = func9;
					action18 = action20;
					action19 = <>c.<>9__151_6;
					if (action19 == null)
					{
						action6 = action19;
						action4 = action18;
						func3 = func10;
						skillBoard3 = skillBoard10;
						num = 7;
						break;
					}
					goto IL_030c;
				case 3:
					skillBoard5.ChessPool = new VGame.Core.Pool.ObjectPool<GameObject>(func5, action9, action11, actionOnDestroy2);
					skillBoard8 = this;
					func8 = () =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if ((UnityEngine.Object)(UnlockCoverGo) == (UnityEngine.Object)(null))
								{
									return new GameObject();
								}
								break;
							case 1:
								return UnityEngine.Object.Instantiate((GameObject)(UnlockCoverGo), (Transform)(((GameObject)(BoardCellRoot)).transform));
							}
							num2 = 1;
						}
					};
					action17 = <>c.<>9__151_5;
					if (action17 == null)
					{
						action20 = action17;
						func9 = func8;
						skillBoard9 = skillBoard8;
						num = 1;
						break;
					}
					goto IL_02e8;
				case 4:
					if ((UnityEngine.Object)(MoveAreaRoot))
					{
						num = 8;
						break;
					}
					goto IL_0155;
				case 7:
					skillBoard10 = skillBoard3;
					func10 = func3;
					action18 = action4;
					action19 = (<>c.<>9__151_6 = (GameObject obj) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									return;
								}
								break;
							case 0:
								((GameObject)(obj)).SetActive((((byte)(0))) != 0);
								return;
							}
							num2 = 0;
						}
					});
					goto IL_030c;
				case 1:
					skillBoard8 = skillBoard9;
					func8 = func9;
					action17 = (<>c.<>9__151_5 = (GameObject obj) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									return;
								}
								break;
							case 1:
								((GameObject)(obj)).SetActive((((byte)(1))) != 0);
								return;
							}
							num2 = 1;
						}
					});
					goto IL_02e8;
				default:
					if ((UnityEngine.Object)(DragCoverRoot))
					{
						num = 9;
						break;
					}
					goto IL_0258;
				case 6:
					skillBoard6 = skillBoard7;
					func6 = func7;
					action13 = action16;
					action14 = (<>c.<>9__151_2 = (GameObject obj) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									return;
								}
								break;
							case 0:
								((GameObject)(obj)).SetActive((((byte)(0))) != 0);
								return;
							}
							num2 = 0;
						}
					});
					goto IL_029d;
				case 12:
					skillBoard2 = skillBoard;
					func2 = func;
					action3 = action;
					action5 = action2;
					action7 = (<>c.<>9__151_7 = (GameObject obj) =>
					{
												goto __obf_state_61_default;
						__obf_state_61_1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
							return;
						__obf_state_61_default:
							if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
							{
								return;
							}
							goto __obf_state_61_1;


					});
					goto IL_0334;
				case 9:
					((GameObject)(DragCoverRoot)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0258;
				case 2:
					skillBoard6 = this;
					func6 = () =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if ((UnityEngine.Object)(_ChessTemplate) == (UnityEngine.Object)(null))
								{
									return new GameObject();
								}
								break;
							case 1:
								return UnityEngine.Object.Instantiate((GameObject)(_ChessTemplate), (Transform)(((GameObject)(FeatureChessRoot)).transform));
							}
							num2 = 1;
						}
					};
					action13 = (GameObject obj) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
								{
									return;
								}
								break;
							case 1:
								((Transform)(((GameObject)(obj)).transform)).SetParent((Transform)(((GameObject)(FeatureChessRoot)).transform));
								((Transform)(((GameObject)(obj)).transform)).localScale = (Vector3.one);
								((Transform)(((GameObject)(obj)).transform)).localPosition = (Vector3.zero);
								((ChessPiece)(Slate.UnityObjectUtility.GetAddComponent<ChessPiece>((GameObject)(obj)))).Init((SkillBoard)(this));
								((GameObject)(obj)).SetActive((((byte)(1))) != 0);
								return;
							}
							num2 = 1;
						}
					};
					action14 = <>c.<>9__151_2;
					if (action14 == null)
					{
						action15 = action14;
						action16 = action13;
						func7 = func6;
						skillBoard7 = skillBoard6;
						num = 6;
						break;
					}
					goto IL_029d;
				case 11:
					skillBoard2 = skillBoard3;
					func2 = func3;
					action3 = action4;
					action5 = action6;
					action7 = <>c.<>9__151_7;
					if (action7 == null)
					{
						actionOnDestroy = action7;
						action2 = action5;
						action = action3;
						func = func2;
						skillBoard = skillBoard2;
						num = 12;
						break;
					}
					goto IL_0334;
				case 5:
					skillBoard.UnlockCoverGoPool = new VGame.Core.Pool.ObjectPool<GameObject>(func, action, action2, actionOnDestroy);
					bWaitInitInGame = (byte)(1) != 0;
					goto IL_018b;
				case 15:
					{
						((SkillBoard)(this)).CreateAllChess();
						return;
					}
					IL_0334:
					actionOnDestroy = action7;
					action2 = action5;
					action = action3;
					func = func2;
					skillBoard = skillBoard2;
					num = 5;
					break;
					IL_029d:
					action15 = action14;
					action16 = action13;
					func7 = func6;
					skillBoard7 = skillBoard6;
					num = 0;
					break;
					IL_0155:
					if (ClientSceneManagerComponent.Instance != null)
					{
						num = 2;
						break;
					}
					goto IL_018b;
					IL_0258:
					num = 4;
					break;
					IL_02c2:
					actionOnDestroy2 = action12;
					action11 = action10;
					action9 = action8;
					func5 = func4;
					skillBoard5 = skillBoard4;
					num = 3;
					break;
					IL_018b:
					num = 15;
					break;
					IL_02e8:
					action20 = action17;
					func9 = func8;
					skillBoard9 = skillBoard8;
					num = 13;
					break;
					IL_030c:
					action6 = action19;
					action4 = action18;
					func3 = func10;
					skillBoard3 = skillBoard10;
					num = 11;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			((UIBehaviour)(this)).OnDestroy();
		}

		protected void Resize(Vector2_Int value)
		{
			int num = 55;
			int num12 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num10 = default;
			int num3 = default;
			int num13 = default;
			int num6 = default;
			int num7 = default;
			int num11 = default;
			int num14 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					num12 += 1;
					goto IL_04d6;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_068f;
				case 42:
					num5 = Mathf.Max((0), (_Size.x * ExprUtility.Subtract((_Size.y), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					if (LinkCore_X.Count > num5)
					{
						num = 40;
						break;
					}
					goto IL_0180;
				case 21:
					num4 = 0;
					goto IL_0b69;
				case 20:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0b69;
				case 8:
					num12 = 0;
					goto IL_04d6;
				case 2:
					value.x = 0;
					goto IL_0d12;
				case 45:
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013b;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07a5;
				case 12:
					Cells.RemoveRange(num13, Cells.Count - num13);
					goto IL_0ea4;
				case 58:
					num6 = num13;
					goto IL_0b4b;
				case 57:
					if ((UnityEngine.Object)(LinkCore_Y[num2]) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_08f6;
				case 17:
					if ((UnityEngine.Object)(Covers[num6]) != (UnityEngine.Object)(null))
					{
						num = 23;
						break;
					}
					goto IL_066b;
				case 6:
					if (!(UnityEngine.Object)(LinkCore_X[num4]) == (UnityEngine.Object)(null))
					{
						goto IL_06e5;
					}
					goto IL_0ba0;
				case 38:
				{
					GameObject gameObject5 = new GameObject();
					((Transform)(((GameObject)(gameObject5)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject5)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject5)).transform)).localPosition = (Vector3.zero);
					Image item2 = ((GameObject)(gameObject5)).AddComponent<Image>();
					LinkCore_Y.Insert(num7, item2);
					goto IL_063c;
				}
				case 67:
					LinkCore_Y.RemoveRange(num11, LinkCore_Y.Count - num11);
					goto IL_0ca7;
				case 31:
					num = ((num6 < Covers.Count) ? 17 : 70);
					break;
				case 65:
				{
					GameObject gameObject2 = new GameObject();
					((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
					Image item = ((GameObject)(gameObject2)).AddComponent<Image>();
					LinkCore_X.Insert(num4, item);
					goto IL_06e5;
				}
				case 10:
					num14 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0bac;
				case 15:
					_Size = value;
					num13 = _Size.x * _Size.y;
					if (Covers.Count > num13)
					{
						num = 58;
						break;
					}
					goto IL_0e83;
				case 64:
					LinkCore_X.RemoveRange(num5, ExprUtility.Subtract((LinkCore_X.Count), (num5)));
					goto IL_0180;
				case 5:
					if (num14 >= Data[num10].elements.Count)
					{
						num = 24;
						break;
					}
					goto IL_0aab;
				default:
					if (value.x < 0)
					{
						num = 2;
						break;
					}
					goto IL_0d12;
				case 59:
					num = ((num3 >= num13) ? 42 : 52);
					break;
				case 34:
					if (Cells.Count > num13)
					{
						num = 49;
						break;
					}
					goto IL_0ea4;
				case 44:
				{
					RowData rowData = new RowData();
					rowData.elements.Clear();
					Data.Add(rowData);
					goto IL_0431;
				}
				case 36:
					value.y = 0;
					goto IL_0962;
				case 26:
					num = ((num10 >= _Size.x) ? 22 : 53);
					break;
				case 70:
					Covers.RemoveRange(num13, ExprUtility.Subtract((Covers.Count), (num13)));
					goto IL_0e83;
				case 51:
					num2 = num11;
					goto IL_068f;
				case 25:
				{
					GameObject gameObject8 = new GameObject();
					((Transform)(((GameObject)(gameObject8)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject8)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject8)).transform)).localPosition = (Vector3.zero);
					Image item4 = ((GameObject)(gameObject8)).AddComponent<Image>();
					Covers.Insert(num12, item4);
					goto IL_0cb3;
				}
				case 40:
					num8 = num5;
					goto IL_0318;
				case 52:
					if (num3 < Cells.Count)
					{
						num = 32;
						break;
					}
					goto IL_09b4;
				case 19:
				{
					GameObject gameObject7 = ((UnityEngine.Component)(Cells[num9])).gameObject;
					Cells[num9] = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(gameObject7));
					goto IL_05d3;
				}
				case 18:
					if (num7 < LinkCore_Y.Count)
					{
						num = 33;
						break;
					}
					goto IL_0265;
				case 54:
					if (Data.Count > _Size.x)
					{
						num = 13;
						break;
					}
					goto IL_02e2;
				case 53:
					if (num10 >= Data.Count)
					{
						num = 44;
						break;
					}
					goto IL_0431;
				case 69:
					if (num12 < Covers.Count)
					{
						num = 50;
						break;
					}
					goto IL_0a9f;
				case 47:
					if ((UnityEngine.Object)(LinkCore_X[num8]) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_0c18;
				case 28:
					num11 = Mathf.Max((0), ((_Size.x - (1)) * _Size.y));
					if (LinkCore_Y.Count > num11)
					{
						num = 51;
						break;
					}
					goto IL_0ca7;
				case 33:
					if ((UnityEngine.Object)(LinkCore_Y[num7]) == (UnityEngine.Object)(null))
					{
						goto IL_0265;
					}
					goto IL_063c;
				case 61:
					num = ((num8 < LinkCore_X.Count) ? 47 : 64);
					break;
				case 49:
					num9 = num13;
					goto IL_0147;
				case 37:
					num6 += 1;
					goto IL_0b4b;
				case 1:
					if ((UnityEngine.Object)(Cells[num9]) != (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_05d3;
				case 24:
				{
					CellData cellData = new CellData();
					int num15 = 0;
					TraceRt.ViewEnter((297048985));
					((CellData)(cellData)).SetType((num15));
					TraceRt.ViewExit();
					int num16 = 0;
					TraceRt.ViewEnter((197323567));
					((CellData)(cellData)).SetGroup((num16));
					TraceRt.ViewExit();
					int num17 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((137537345));
					((CellData)(cellData)).SetBuff((cfg.Board.ECellBuff)(num17));
					TraceRt.ViewExit();
					Data[num10].elements.Add(cellData);
					goto IL_0aab;
				}
				case 63:
					num8 += 1;
					goto IL_0318;
				case 13:
					Data.RemoveRange(_Size.x, Data.Count - _Size.x);
					goto IL_02e2;
				case 4:
					if (Data[num10].elements.Count > _Size.y)
					{
						num = 30;
						break;
					}
					goto IL_0ad8;
				case 35:
					num14 += 1;
					goto IL_0bac;
				case 7:
					num = ((num2 >= LinkCore_Y.Count) ? 67 : 57);
					break;
				case 27:
					if (num4 < LinkCore_X.Count)
					{
						num = 6;
						break;
					}
					goto IL_0ba0;
				case 48:
					if (value.y < 0)
					{
						num = 36;
						break;
					}
					goto IL_0962;
				case 50:
					if ((UnityEngine.Object)(Covers[num12]) == (UnityEngine.Object)(null))
					{
						goto IL_0a9f;
					}
					goto IL_0cb3;
				case 9:
					num = ((num14 >= _Size.y) ? 39 : 5);
					break;
				case 62:
				{
					GameObject gameObject6 = new GameObject();
					((Transform)(((GameObject)(gameObject6)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject6)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject6)).transform)).localPosition = (Vector3.zero);
					SlotCell item3 = ((GameObject)(gameObject6)).AddComponent<SlotCell>();
					Cells.Insert(num3, item3);
					goto IL_0a93;
				}
				case 30:
					Data[num10].elements.RemoveRange(_Size.y, ExprUtility.Subtract((Data[num10].elements.Count), (_Size.y)));
					goto IL_0ad8;
				case 68:
					num = ((num12 >= num13) ? 34 : 69);
					break;
				case 46:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0174;
				case 11:
					num = ((num9 < Cells.Count) ? 1 : 12);
					break;
				case 66:
					num = ((num7 >= num11) ? 54 : 18);
					break;
				case 39:
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013b;
				case 41:
					num9 += 1;
					goto IL_0147;
				case 14:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(LinkCore_X[num8])).gameObject;
					LinkCore_X[num8] = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(gameObject4));
					goto IL_0c18;
				}
				case 23:
				{
					GameObject gameObject3 = ((UnityEngine.Component)(Covers[num6])).gameObject;
					Covers[num6] = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(gameObject3));
					goto IL_066b;
				}
				case 29:
					num7 = 0;
					goto IL_0174;
				case 32:
					if ((UnityEngine.Object)(Cells[num3]) == (UnityEngine.Object)(null))
					{
						goto IL_09b4;
					}
					goto IL_0a93;
				case 60:
					num = ((num4 >= num5) ? 28 : 27);
					break;
				case 56:
					num3 += 1;
					goto IL_07a5;
				case 16:
				{
					GameObject gameObject = ((UnityEngine.Component)(LinkCore_Y[num2])).gameObject;
					LinkCore_Y[num2] = null;
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(gameObject));
					goto IL_08f6;
				}
				case 22:
					{
						((SkillBoard)(this)).FreshSlot();
						return;
					}
					IL_0180:
					num = 21;
					break;
					IL_0ca7:
					num = 29;
					break;
					IL_0174:
					num = 66;
					break;
					IL_063c:
					num = 46;
					break;
					IL_0a93:
					num = 56;
					break;
					IL_0ba0:
					num = 65;
					break;
					IL_06e5:
					num = 20;
					break;
					IL_068f:
					num = 7;
					break;
					IL_066b:
					num = 37;
					break;
					IL_0ad8:
					num = 10;
					break;
					IL_0147:
					num = 11;
					break;
					IL_08f6:
					num = 0;
					break;
					IL_0b4b:
					num = 31;
					break;
					IL_0c18:
					num = 63;
					break;
					IL_0ea4:
					num = 3;
					break;
					IL_0a9f:
					num = 25;
					break;
					IL_07a5:
					num = 59;
					break;
					IL_02e2:
					num = 45;
					break;
					IL_0265:
					num = 38;
					break;
					IL_05d3:
					num = 41;
					break;
					IL_013b:
					num = 26;
					break;
					IL_09b4:
					num = 62;
					break;
					IL_0318:
					num = 61;
					break;
					IL_0cb3:
					num = 43;
					break;
					IL_0d12:
					num = 48;
					break;
					IL_0962:
					num = 15;
					break;
					IL_0431:
					num = 4;
					break;
					IL_0b69:
					num = 60;
					break;
					IL_0aab:
					num = 35;
					break;
					IL_04d6:
					num = 68;
					break;
					IL_0e83:
					num = 8;
					break;
					IL_0bac:
					num = 9;
					break;
				}
			}
		}

		public GameObject CreateUnlockCoverGo(Transform trans)
		{
			GameObject gameObject = ((VGame.Core.Pool.ObjectPool<GameObject>)(UnlockCoverGoPool)).Get();
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(trans), (((byte)(0))) != 0);
			return gameObject;
		}

		public void CreateChess()
		{
			((SkillBoard)(this)).CheckAndFreshRootGo();
			bNotFreshChess = (byte)(1) != 0;
			GameObject gameObject = new GameObject();
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(FeatureChessRoot)).transform));
			((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
			((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
			ChessPiece chessPiece = ((GameObject)(gameObject)).AddComponent<ChessPiece>();
			chessPiece.holdInfo.type = (EChessHoldType)(1);
			((ChessPiece)(chessPiece)).board = (SkillBoard)(this);
			((ChessPiece)(chessPiece)).bCustom = (((byte)(1))) != 0;
			((ChessPiece)(chessPiece)).FreshColor();
			((ChessPiece)(chessPiece)).Pos = (new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), ((SkillBoard)(this)).Size.y));
			ChessList.Add(chessPiece);
			bNotFreshChess = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((SkillBoard)(this)).FreshAllChess();
		}

		public void FreshAllChess()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Transform)(((UnityEngine.Component)(ChessList[num2])).transform)).SetParent((Transform)(((GameObject)(FeatureChessRoot)).transform));
					((ChessPiece)(ChessList[num2])).FreshCore();
					goto IL_00fc;
				case 2:
					if (num2 >= 0)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					ChessList.RemoveAt(num2);
					goto IL_00fc;
				case 3:
					num = ((!(UnityEngine.Object)(ChessList[num2]) == (UnityEngine.Object)(null)) ? 4 : 5);
					break;
				default:
					num2 = ChessList.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0074;
				case 1:
					{
						num2 -= 1;
						goto IL_0074;
					}
					IL_0074:
					num = 2;
					break;
					IL_00fc:
					num = 1;
					break;
				}
			}
		}

		public void CheckAndFreshRootGo()
		{
			int num = 11;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((Transform)(((GameObject)(SelectRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(SelectRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(SelectRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(SelectRoot)).transform)).name = (string)("SelectRoot");
					((Transform)(((GameObject)(SelectRoot)).transform)).SetSiblingIndex((5));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(SelectRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(SelectImgGo) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0e5a;
				case 20:
					CharacterChessRoot = new GameObject();
					goto IL_068e;
				case 13:
					MoveAreaRoot = new GameObject();
					((GameObject)(MoveAreaRoot)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_053f;
				case 8:
					FeatureChessRoot = new GameObject();
					goto IL_0cf8;
				case 3:
					((Transform)(((GameObject)(CharacterChessRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(CharacterChessRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(CharacterChessRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(CharacterChessRoot)).transform)).name = (string)("CharacterChessRoot");
					((Transform)(((GameObject)(CharacterChessRoot)).transform)).SetSiblingIndex((ExprUtility.Add((2018297415), (-2018297411))));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(CharacterChessRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(SelectRoot) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0699;
				default:
					if ((UnityEngine.Object)(LinkCoreRoot) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0529;
				case 19:
					((Transform)(((GameObject)(LinkCoreRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(LinkCoreRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(LinkCoreRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(LinkCoreRoot)).transform)).name = (string)("LinkCoreRoot");
					((Transform)(((GameObject)(LinkCoreRoot)).transform)).SetSiblingIndex((0));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(LinkCoreRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(BoardCellRoot) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0cbd;
				case 16:
					BoardCellRoot = new GameObject();
					goto IL_0cbd;
				case 2:
					((Transform)(((GameObject)(FeatureChessRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(FeatureChessRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(FeatureChessRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(FeatureChessRoot)).transform)).name = (string)("FeatureChessRoot");
					((Transform)(((GameObject)(FeatureChessRoot)).transform)).SetSiblingIndex((2));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(FeatureChessRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(FeatureCoverRoot) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_08e5;
				case 6:
					((Transform)(((GameObject)(DragCoverRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(DragCoverRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(DragCoverRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(DragCoverRoot)).transform)).name = (string)("DragCoverRoot");
					((Transform)(((GameObject)(DragCoverRoot)).transform)).SetSiblingIndex((6));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(DragCoverRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(MoveAreaRoot) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_053f;
				case 12:
					SelectImgGo = new GameObject();
					((UnityEngine.Object)(SelectImgGo)).name = (string)("SelectImgGo");
					((Transform)(((GameObject)(SelectImgGo)).transform)).SetParent((Transform)(((GameObject)(SelectRoot)).transform));
					((GameObject)(SelectImgGo)).SetActive((((byte)(0))) != 0);
					((Transform)(((GameObject)(SelectImgGo)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(SelectImgGo)).transform)).localPosition = (Vector3.zero);
					goto IL_0e5a;
				case 17:
					MoveArea = ((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((SkillBoard)(this)).MoveAreaGo), (Transform)(((UnityEngine.Component)(rectTransform)).transform)))).GetComponent<ChessArea>();
					if ((UnityEngine.Object)(MoveArea) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 10:
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(BoardCellRoot)).transform));
					((Transform)(((GameObject)(BoardCellRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(BoardCellRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(BoardCellRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(BoardCellRoot)).transform)).name = (string)("BoardCellRoot");
					((Transform)(((GameObject)(BoardCellRoot)).transform)).SetSiblingIndex((1));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(FeatureChessRoot) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0cf8;
				case 7:
				{
					((Transform)(((GameObject)(FeatureCoverRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(FeatureCoverRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(FeatureCoverRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(FeatureCoverRoot)).transform)).name = (string)("FeatureCoverRoot");
					((Transform)(((GameObject)(FeatureCoverRoot)).transform)).SetSiblingIndex((3));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(FeatureCoverRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					Image image2 = ((UnityEngine.Component)(rectTransform)).GetOrAddComponent<Image>();
					((Graphic)(image2)).color = (new Color(1913848805, 1913848805, 1913848805, -1889653745));
					((Graphic)(image2)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					UIButton uIButton = ((UnityEngine.Component)(rectTransform)).GetOrAddComponent<UIButton>();
					((UnityEventBase)(((Button)(uIButton)).onClick)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((Button)(uIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (EditeMode == (EBoardEditeMode)(1))
								{
									return;
								}
								break;
							case 0:
								((SkillBoard)(this)).SetSelectedChess((ChessPiece)(null));
								return;
							}
							num2 = 0;
						}
					})));
					((GameObject)(((GameObject)(FeatureCoverRoot)).gameObject)).SetActive(((BShowCharacterDetail ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(CharacterChessRoot) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_068e;
				}
				case 5:
				{
					Image image = GameObjectExt.GetOrAddComponent<Image>((GameObject)(SelectImgGo));
					((Image)(image)).sprite = (Sprite)(_selectedImg);
					((Image)(image)).type = (Image.Type)(1);
					((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
					if ((UnityEngine.Object)(DragCoverRoot) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_03a6;
				}
				case 21:
					if ((UnityEngine.Object)(((SkillBoard)(this)).MoveAreaGo) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 9:
					FeatureCoverRoot = new GameObject();
					goto IL_08e5;
				case 0:
					((ChessArea)(MoveArea)).board = (SkillBoard)(this);
					return;
				case 4:
					((Transform)(((GameObject)(MoveAreaRoot)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(MoveAreaRoot)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(MoveAreaRoot)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(MoveAreaRoot)).transform)).name = (string)("MoveAreaRoot");
					((Transform)(((GameObject)(MoveAreaRoot)).transform)).SetSiblingIndex((7));
					rectTransform = Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((GameObject)(MoveAreaRoot)).transform));
					((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
					if ((UnityEngine.Object)(MoveArea) == (UnityEngine.Object)(null))
					{
						num = 21;
						break;
					}
					return;
				case 1:
					LinkCoreRoot = new GameObject();
					goto IL_0529;
				case 18:
					SelectRoot = new GameObject();
					goto IL_0699;
				case 14:
					{
						DragCoverRoot = new GameObject();
						((GameObject)(DragCoverRoot)).SetActive((((byte)(0))) != 0);
						goto IL_03a6;
					}
					IL_0e5a:
					num = 5;
					break;
					IL_0699:
					num = 15;
					break;
					IL_03a6:
					num = 6;
					break;
					IL_0cf8:
					num = 2;
					break;
					IL_053f:
					num = 4;
					break;
					IL_08e5:
					num = 7;
					break;
					IL_068e:
					num = 3;
					break;
					IL_0cbd:
					num = 10;
					break;
					IL_0529:
					num = 19;
					break;
				}
			}
		}

		public void FreshLinkCoverValueItem()
		{
		}

		public void FreshLinkImg()
		{
			switch (0)
			{
			default:
			{
				List<Image>.Enumerator enumerator = LinkCore_X.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0048:
						int num = 1;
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
								goto end_IL_002e;
							}
							((Image)(enumerator.Current)).sprite = (Sprite)(_LinkCoreImg);
							goto IL_0048;
							continue;
							end_IL_002e:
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
				switch (0)
				{
				default:
					enumerator = LinkCore_Y.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							((Image)(enumerator.Current)).sprite = (Sprite)(_LinkCoreImg);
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
				}
			}
			}
		}

		public void FreshSlot()
		{
			int num = 15;
			SlotCell slotCell4 = default;
			Vector2_Int vector2_Int = default;
			VGame.Battle.Model.CellBuff value = default;
			int num10 = default;
			int num11 = default;
			CellData cellData = default;
			SlotCell slotCell2 = default;
			SlotCell slotCell3 = default;
			cfg.Board.ECellBuff eCellBuff2 = default;
			int num8 = default;
			bool flag = default;
			cfg.Board.CBoard cBoard = default;
			cfg.Board.ECellBuff eCellBuff = default;
			int num12 = default;
			object obj = default;
			int num5 = default;
			int num6 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				SlotCell slotCell5;
				int num9;
				SlotCell slotCell;
				int num7;
				object obj2;
				switch (num)
				{
				case 13:
					slotCell5 = slotCell4;
					if (extraBuildData.CellsData.TryGetValue(vector2_Int, out value))
					{
						slotCell4 = slotCell5;
						num = 2;
						break;
					}
					goto IL_05f4;
				case 5:
				{
					SlotCell slotCell6 = Cells[num10 * _Size.y + num11];
					GameObject gameObject4 = ((UnityEngine.Component)(slotCell6)).gameObject;
					((Transform)(((GameObject)(gameObject4)).transform)).SetParent((Transform)(((GameObject)(BoardCellRoot)).transform), (((byte)(0))) != 0);
					((UnityEngine.Object)(((GameObject)(gameObject4)).transform)).name = (string)("BoardCell" + num10 + "_" + num11);
					((Transform)(((GameObject)(gameObject4)).transform)).SetSiblingIndex((ExprUtility.Add((num10 * _Size.y), (num11))));
					vector2_Int = new Vector2_Int(num10, num11);
					slotCell6.board = this;
					((SlotCell)(slotCell6)).SetSize((CellSize.x - Space * -1492999995), (CellSize.y - Space * -1492999995));
					((SlotCell)(slotCell6)).SetPos((num10), (num11), (CellSize.x), (CellSize.y), (Space));
					cellData = Data[num10].elements[num11];
					if (!((CellData)(cellData)).bBuff)
					{
						slotCell2 = slotCell6;
						num = 11;
					}
					else
					{
						slotCell2 = slotCell6;
						num = 10;
					}
					break;
				}
				case 6:
					num10 += 1;
					goto IL_02a6;
				case 17:
					slotCell5 = slotCell3;
					eCellBuff2 = (cfg.Board.ECellBuff)num8;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (extraBuildData != null)
					{
						slotCell4 = slotCell5;
						num = 13;
						break;
					}
					goto IL_05f4;
				case 0:
					num9 = (int)((cfg.Board.CBoard)(cBoard)).CellBuffType;
					goto IL_059e;
				case 10:
					slotCell = slotCell2;
					num7 = (int)eCellBuff;
					goto IL_05c8;
				case 2:
					slotCell5 = slotCell4;
					eCellBuff2 = value.buff;
					flag = (byte)(1) != 0;
					goto IL_05f4;
				case 12:
					num = ((num11 < _Size.y) ? 5 : 6);
					break;
				case 9:
					num11 = 0;
					goto IL_020a;
				default:
					((SkillBoard)(this)).CheckAndFreshRootGo();
					if (boardData != null)
					{
						num = 16;
						break;
					}
					obj2 = null;
					goto IL_0590;
				case 11:
					slotCell = slotCell2;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05c8;
				case 16:
					obj2 = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardData.BoardID));
					goto IL_0590;
				case 8:
					eCellBuff = (cfg.Board.ECellBuff)num12;
					num10 = 0;
					goto IL_02a6;
				case 14:
					num = ((num10 >= _Size.x) ? 3 : 9);
					break;
				case 4:
					cBoard = (cfg.Board.CBoard)obj;
					num = ((cBoard != null) ? 0 : 7);
					break;
				case 1:
				{
					((SlotCell)(slotCell4)).SetData((CellData)(cellData), (cfg.Board.ECellBuff)((int)eCellBuff2), ((ReleaseList.Contains(vector2_Int) ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					Image image3 = Covers[num10 * _Size.y + num11];
					GameObject gameObject3 = ((UnityEngine.Component)(image3)).gameObject;
					((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(((GameObject)(DragCoverRoot)).transform));
					((UnityEngine.Object)(((GameObject)(gameObject3)).transform)).name = (string)("Cover" + num10 + "_" + num11);
					((Transform)(((GameObject)(gameObject3)).transform)).SetSiblingIndex((num10 * _Size.y + num11));
					((RectTransform)(((Graphic)(image3)).rectTransform)).sizeDelta = (new Vector2(CellSize.x, CellSize.y));
					((RectTransform)(((Graphic)(image3)).rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
					((RectTransform)(((Graphic)(image3)).rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
					((RectTransform)(((Graphic)(image3)).rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
					((RectTransform)(((Graphic)(image3)).rectTransform)).anchoredPosition = (new Vector2(ExprUtility.Multiply((num11), (CellSize.x)), (float)ExprUtility.Multiply((-1), (num10)) * CellSize.y));
					((Graphic)(image3)).color = (new Color(1913848805, 1913848805, 1913848805, -1889653745));
					((Graphic)(image3)).raycastTarget = (((byte)(0))) != 0;
					num11 = ExprUtility.Add((num11), (1));
					goto IL_020a;
				}
				case 7:
					num9 = 0;
					goto IL_059e;
				case 3:
					{
						List<SlotCell>.Enumerator enumerator = Cells.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0629:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0618;
										}
										num = 0;
										continue;
									}
									((SlotCell)(enumerator.Current)).FreshImg((((byte)(0))) != 0);
									goto IL_0629;
									continue;
									end_IL_0618:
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
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 10:
								num5 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_070a;
							case 8:
								num = ((num6 >= _Size.y - (1)) ? 10 : 12);
								break;
							case 4:
							{
								Image image = LinkCore_Y[ExprUtility.Multiply((num2), (_Size.y)) + num3];
								GameObject gameObject = ((UnityEngine.Component)(image)).gameObject;
								((Transform)(((UnityEngine.Component)(image)).transform)).SetParent((Transform)(((GameObject)(LinkCoreRoot)).transform));
								((UnityEngine.Object)(((GameObject)(gameObject)).transform)).name = (string)("LinkCoreY" + num2 + "_" + num3);
								((Transform)(((GameObject)(gameObject)).transform)).SetSiblingIndex((num4));
								((RectTransform)(((Graphic)(image)).rectTransform)).sizeDelta = (new Vector2(LinkLineWidth, CellSize.y));
								((RectTransform)(((Graphic)(image)).rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
								((RectTransform)(((Graphic)(image)).rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
								((RectTransform)(((Graphic)(image)).rectTransform)).pivot = (new Vector2(1671585825, 1908845755));
								((RectTransform)(((Graphic)(image)).rectTransform)).anchoredPosition = (new Vector2(ExprUtility.Add(((float)num3 * CellSize.x), (ExprUtility.Divide((CellSize.x), (-1492999995)))), ExprUtility.Subtract(((float)(-1 * num2) * CellSize.y), (CellSize.y / -1492999995))));
								((Graphic)(image)).color = (Color.white);
								((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
								((Image)(image)).sprite = (Sprite)(((SkillBoard)(this)).LinkCoreImg);
								((Image)(image)).type = (Image.Type)(1);
								num4 += ExprUtility.Xor((-2097817526), (-2097817525));
								num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0d13;
							}
							case 11:
								num2 += 1;
								goto IL_0d07;
							case 3:
								num6 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0ca0;
							case 2:
								num2 = 0;
								goto IL_0d07;
							case 12:
							{
								Image image2 = LinkCore_X[ExprUtility.Add((ExprUtility.Multiply((num5), (_Size.y - ExprUtility.Xor((-2097817526), (-2097817525))))), (num6))];
								GameObject gameObject2 = ((UnityEngine.Component)(image2)).gameObject;
								((Transform)(((UnityEngine.Component)(image2)).transform)).SetParent((Transform)(((GameObject)(LinkCoreRoot)).transform));
								((UnityEngine.Object)(((GameObject)(gameObject2)).transform)).name = (string)("LinkCoreX" + num5 + "_" + num6);
								((Transform)(((GameObject)(gameObject2)).transform)).SetSiblingIndex((num4));
								((RectTransform)(((Graphic)(image2)).rectTransform)).sizeDelta = (new Vector2(LinkLineWidth, CellSize.y));
								((RectTransform)(((Graphic)(image2)).rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
								((RectTransform)(((Graphic)(image2)).rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
								((RectTransform)(((Graphic)(image2)).rectTransform)).pivot = (new Vector2(1671585825, 1908845755));
								((RectTransform)(((Graphic)(image2)).rectTransform)).anchoredPosition = (new Vector2((float)num6 * CellSize.x + CellSize.x / -1492999995, (float)(-1 * num5) * CellSize.y - CellSize.y / -1492999995));
								((Graphic)(image2)).color = (Color.white);
								((Transform)(((Graphic)(image2)).rectTransform)).rotation = (Quaternion.Euler((1913848805), (1913848805), (-1884000426)));
								((Graphic)(image2)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((Image)(image2)).sprite = (Sprite)(((SkillBoard)(this)).LinkCoreImg);
								((Image)(image2)).type = (Image.Type)(1);
								num4 += 1;
								num6 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0ca0;
							}
							case 1:
								num3 = 0;
								goto IL_0d13;
							case 7:
								num = ((num3 >= _Size.y) ? 11 : 4);
								break;
							default:
								num4 = 0;
								num5 = 0;
								goto IL_070a;
							case 6:
								num = ((num5 < _Size.x) ? 3 : 2);
								break;
							case 0:
								num = ((num2 >= _Size.x - (1)) ? 9 : 1);
								break;
							case 9:
								{
									((RectTransform)(Slate.UnityObjectUtility.GetAddComponent<RectTransform>((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)))).sizeDelta = (new Vector2((float)((SkillBoard)(this)).Size.y * CellSize.x, (float)((SkillBoard)(this)).Size.x * CellSize.y));
									return;
								}
								IL_0d07:
								num = 0;
								break;
								IL_0d13:
								num = 7;
								break;
								IL_070a:
								num = 6;
								break;
								IL_0ca0:
								num = 8;
								break;
							}
						}
					}
					IL_05c8:
					num8 = num7;
					slotCell3 = slotCell;
					num = 17;
					break;
					IL_059e:
					num12 = num9;
					num = 8;
					break;
					IL_05f4:
					slotCell4 = slotCell5;
					num = 1;
					break;
					IL_0590:
					obj = obj2;
					num = 4;
					break;
					IL_02a6:
					num = 14;
					break;
					IL_020a:
					num = 12;
					break;
				}
			}
		}

		public bool IsInRange(ChessPiece chess, Vector2_Int pos)
		{
						goto __obf_state_62_default;
			__obf_state_62_1:
				if (pos.x < ((ChessPiece)(chess)).Pos.x + ((ChessPiece)(chess)).Size.x)
				{
					goto __obf_state_62_4;
				}
				goto IL_0092;
			__obf_state_62_2:
				return pos.y < ((ChessPiece)(chess)).Pos.y + ((ChessPiece)(chess)).Size.y;
			__obf_state_62_4:
				if (pos.y >= ((ChessPiece)(chess)).Pos.y)
				{
					goto __obf_state_62_2;
				}
				goto IL_0092;
			__obf_state_62_default:
				if (pos.x >= ((ChessPiece)(chess)).Pos.x)
				{
					goto __obf_state_62_1;
				}
				goto IL_0092;
			__obf_state_62_3:
				{
					return (byte)(0) != 0;
				}
			IL_0092:
				goto __obf_state_62_3;


		}

		public (bool, int, int) GetLinkMaxWillpowerAndLogic(ChessPiece chess)
		{
			switch (0)
			{
			default:
			{
				bool item = (byte)(0) != 0;
				int num = 0;
				int num2 = 0;
				bool flag = (byte)(0) != 0;
				List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0078:
						int num3 = 1;
						while (true)
						{
							switch (num3)
							{
							default:
								if ((UnityEngine.Object)(enumerator.Current) == (UnityEngine.Object)(chess))
								{
									num3 = 0;
									continue;
								}
								break;
							case 0:
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num3 = 2;
									continue;
								}
								goto end_IL_0063;
							}
							goto IL_0078;
							continue;
							end_IL_0063:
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
				if (flag)
				{
					switch (0)
					{
					}
					enumerator = ChessList.GetEnumerator();
					try
					{
						ChessPiece current = default;
						int num5 = default;
						cfg.Board.CChess cChess = default;
						while (true)
						{
							IL_029a:
							int num3 = 3;
							while (true)
							{
								switch (num3)
								{
								case 4:
									if (((SkillBoard)(this)).IsChessNextTo((ChessPiece)(chess), (ChessPiece)(current)))
									{
										num3 = 2;
										continue;
									}
									break;
								case 2:
								{
									item = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									num5 = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).DefaultLevel)).BaseInfo)).CharacterID;
									int num6 = ((VGame.Battle.Model.TeamExtraBuildData)(extraBuildData)).GetCharacterAttr((num5), (cfg.Cultivation.EAttributeType)(ExprUtility.Multiply((-1691519837), (0))));
									if (num6 > num)
									{
										num = num6;
									}
									num3 = 1;
									continue;
								}
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_013a;
									}
									num3 = 0;
									continue;
								case 1:
								{
									int num4 = ((VGame.Battle.Model.TeamExtraBuildData)(extraBuildData)).GetCharacterAttr((num5), (cfg.Cultivation.EAttributeType)(ExprUtility.Xor((-2097817526), (-2097817525))));
									if (num4 > num2)
									{
										num2 = num4;
									}
									break;
								}
								default:
									current = enumerator.Current;
									cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(current)).confID));
									if (((cfg.Board.CChess)(cChess)).Type == (cfg.Board.ECellType)(1))
									{
										num3 = 4;
										continue;
									}
									break;
								}
								goto IL_029a;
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
				}
				return 0 switch
				{
					_ => (item, num, num2), 
				};
			}
			}
		}

		public ChessPiece ForceShowTips(Vector2_Int pos, bool bOn)
		{
			switch (0)
			{
			default:
			{
				List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
				try
				{
					ChessPiece current = default;
					while (true)
					{
						IL_006e:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((ChessPiece)(current)).SwitchShowTips(((bOn ? ((byte)1) : ((byte)0))) != 0);
								return current;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_002e;
							}
							current = enumerator.Current;
							if ((((ChessPiece)(current)).Pos) == (pos))
							{
								num = 0;
								continue;
							}
							goto IL_006e;
							continue;
							end_IL_002e:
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
				return null;
			}
			}
		}

		public bool CanLink(ChessPiece chessA, ChessPiece chessB)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chessA)).CellType)) != cfg.Board.ECellType.Feature) ? 1 : 0);
					break;
				case 1:
					return TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chessB)).CellType)) == (cfg.Board.ECellType)(0);
				default:
					if (((ChessPiece)(chessA)).CellType != (cfg.Board.ECellType)(1))
					{
						num = 5;
						break;
					}
					goto IL_00c9;
				case 5:
					if (((ChessPiece)(chessB)).CellType != (cfg.Board.ECellType)(1))
					{
						num = 3;
						break;
					}
					goto IL_00c9;
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00c9:
					num = 4;
					break;
				}
			}
		}

		public bool IsLinkToReleaseCell(Vector2_Int idx)
		{
			switch (0)
			{
			default:
			{
				List<Vector2_Int>.Enumerator enumerator = nextDelta.GetEnumerator();
				try
				{
					Vector2_Int vector2_Int = default;
					SlotCell slotCell = default;
					while (true)
					{
						IL_00db:
						int num = 7;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (vector2_Int.y < ((SkillBoard)(this)).Size.y)
								{
									num = 3;
									continue;
								}
								break;
							case 7:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0031;
								}
								num = 5;
								continue;
							default:
							{
								Vector2_Int current = enumerator.Current;
								vector2_Int = (idx) + (current);
								if (vector2_Int.x >= 0)
								{
									num = 4;
									continue;
								}
								break;
							}
							case 2:
								if (!slotCell.bReleaseLock)
								{
									break;
								}
								goto IL_009c;
							case 6:
								if (vector2_Int.y >= 0)
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 3:
								slotCell = Cells[ExprUtility.Add((vector2_Int.x * _Size.y), (vector2_Int.y))];
								if (slotCell.bHasLock)
								{
									num = 2;
									continue;
								}
								goto IL_009c;
							case 4:
								{
									if (vector2_Int.x < ((SkillBoard)(this)).Size.x)
									{
										num = 6;
										continue;
									}
									break;
								}
								IL_009c:
								num = 1;
								continue;
							}
							goto IL_00db;
							continue;
							end_IL_0031:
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public bool IsChessNextTo(ChessPiece testChess, ChessPiece centerChess)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			Vector2_Int vector2_Int4 = default;
			Vector2_Int vector2_Int2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num3 >= ((ChessPiece)(centerChess)).Pos.x + ((ChessPiece)(centerChess)).Size.x) ? 14 : 13);
					break;
				case 7:
					if (num2 >= ExprUtility.Add((((ChessPiece)(centerChess)).Pos.y), (((ChessPiece)(centerChess)).Size.y)))
					{
						goto IL_01a1;
					}
					num = 12;
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num3 += 1;
					goto IL_0176;
				case 12:
				{
					Vector2_Int vector2_Int3 = new Vector2_Int(((ChessPiece)(centerChess)).Pos.x - ExprUtility.Xor((-2097817526), (-2097817525)), num2);
					vector2_Int4 = new Vector2_Int(((ChessPiece)(centerChess)).Pos.x + ((ChessPiece)(centerChess)).Size.y, num2);
					num = ((!((SkillBoard)(this)).IsInRange((ChessPiece)(testChess), (vector2_Int3))) ? 9 : 11);
					break;
				}
				case 10:
					num = ((!((SkillBoard)(this)).IsInRange((ChessPiece)(testChess), (vector2_Int2))) ? 0 : 6);
					break;
				case 14:
					num2 = ((ChessPiece)(centerChess)).Pos.y;
					goto IL_01cb;
				case 9:
					num = (((SkillBoard)(this)).IsInRange((ChessPiece)(testChess), (vector2_Int4)) ? 8 : 1);
					break;
				case 8:
					return (byte)(1) != 0;
				case 15:
					num3 = ((ChessPiece)(centerChess)).Pos.x;
					goto IL_0176;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					if ((UnityEngine.Object)(centerChess) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_01a1;
				case 5:
					return (byte)(1) != 0;
				case 13:
				{
					Vector2_Int vector2_Int = new Vector2_Int(num3, ((ChessPiece)(centerChess)).Pos.y - (1));
					vector2_Int2 = new Vector2_Int(num3, ((ChessPiece)(centerChess)).Pos.y + ((ChessPiece)(centerChess)).Size.y);
					num = ((!((SkillBoard)(this)).IsInRange((ChessPiece)(testChess), (vector2_Int))) ? 10 : 5);
					break;
				}
				case 1:
					num2 += 1;
					goto IL_01cb;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_01a1:
					num = 4;
					break;
					IL_0176:
					num = 3;
					break;
					IL_01cb:
					num = 7;
					break;
				}
			}
		}

		private void ClearCoreLinks()
		{
			switch (0)
			{
			default:
			{
				List<Image>.Enumerator enumerator = LinkCore_X.GetEnumerator();
				try
				{
					while (true)
					{
						IL_007b:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 0;
								continue;
							}
							((GameObject)(((UnityEngine.Component)(enumerator.Current)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_007b;
							continue;
							end_IL_002e:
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
				switch (0)
				{
				default:
					enumerator = LinkCore_Y.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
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
									return;
								}
								break;
							}
							((GameObject)(((UnityEngine.Component)(enumerator.Current)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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
				}
			}
			}
		}

		public unsafe void FreshLinkCore(bool refreshCardBorders = true)
		{
			int num = 1;
			<>c__DisplayClass174_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj.refreshCardBorders = refreshCardBorders;
					obj.<>4__this = this;
					((SkillBoard)(this)).ClearCoreLinks();
					if (obj.refreshCardBorders)
					{
						goto IL_0018;
					}
					break;
				case 0:
				{
					List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b5:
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
									goto end_IL_0067;
								}
								((ChessPiece)(enumerator.Current)).SetLinkState((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								goto IL_00b5;
								continue;
								end_IL_0067:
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
				break;
				IL_0018:
				num = 0;
			}
			switch (0)
			{
			default:
			{
				List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
				try
				{
					ChessPiece current = default;
					int num2 = default;
					int num3 = default;
					ChessPiece current2 = default;
					ChessPiece current3 = default;
					while (true)
					{
						num = 3;
						while (true)
						{
							Vector2_Int vector2_Int;
							Vector2_Int vector2_Int2;
							Vector2_Int vector2_Int3;
							Vector2_Int vector2_Int4;
							List<ChessPiece>.Enumerator enumerator2;
							switch (num)
							{
							case 1:
								((Transform)(((UnityEngine.Component)(current)).transform)).SetParent((Transform)(((GameObject)(CharacterChessRoot)).transform));
								break;
							case 5:
								num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1)) ? 1 : 2);
								continue;
							case 2:
								((Transform)(((UnityEngine.Component)(current)).transform)).SetParent((Transform)(((GameObject)(FeatureChessRoot)).transform));
								break;
							default:
								num2 += 1;
								goto IL_071d;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 3;
									goto IL_011d;
								}
								return;
							case 0:
								{
									if (num2 < ((ChessPiece)(current)).Pos.y + ((ChessPiece)(current)).Size.y)
									{
										num = 0;
										goto IL_040a;
									}
									goto IL_0762;
								}
								IL_0762:
								num = 5;
								continue;
								IL_011d:
								while (true)
								{
									switch (num)
									{
									case 2:
										((ChessPiece)(current)).SetLinkState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
										goto IL_0169;
									case 0:
										goto end_IL_011d;
									case 1:
										if (obj.refreshCardBorders)
										{
											num = 2;
											continue;
										}
										goto IL_0169;
									case 4:
										goto IL_01e2;
										IL_0169:
										num = 0;
										continue;
									}
									current = enumerator.Current;
									if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1))
									{
										num = 1;
										continue;
									}
									goto IL_0762;
									continue;
									end_IL_011d:
									break;
								}
								num3 = ((ChessPiece)(current)).Pos.x;
								goto IL_042c;
								IL_01e2:
								vector2_Int = new Vector2_Int(num3, ((ChessPiece)(current)).Pos.y - (1));
								vector2_Int2 = new Vector2_Int(num3, ((ChessPiece)(current)).Pos.y + ((ChessPiece)(current)).Size.y);
								enumerator2 = ChessList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0355:
										num = 4;
										while (true)
										{
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current2)).CellType)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
												{
													num = 5;
													continue;
												}
												break;
											case 4:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0248;
												}
												num = 1;
												continue;
											case 5:
												if (((SkillBoard)(this)).IsInRange((ChessPiece)(current2), (vector2_Int)))
												{
													num = 2;
													continue;
												}
												goto IL_02f0;
											case 2:
												ShowLink((Image)(LinkCore_X[ExprUtility.Add((ExprUtility.Multiply((num3), (_Size.y - ExprUtility.Xor((-2097817526), (-2097817525))))), (vector2_Int.y))]), (ChessPiece)(current), (ChessPiece)(current2), ref obj);
												goto IL_02f0;
											case 0:
												ShowLink((Image)(LinkCore_X[ExprUtility.Add((num3 * (_Size.y - ExprUtility.Xor((-2097817526), (-2097817525)))), (vector2_Int2.y)) - (1)]), (ChessPiece)(current), (ChessPiece)(current2), ref obj);
												break;
											case 3:
												{
													if (((SkillBoard)(this)).IsInRange((ChessPiece)(current2), (vector2_Int2)))
													{
														num = 0;
														continue;
													}
													break;
												}
												IL_02f0:
												num = 3;
												continue;
											}
											goto IL_0355;
											continue;
											end_IL_0248:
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
								num = 3;
								goto IL_040a;
								IL_071d:
								num = 0;
								continue;
								IL_042c:
								num = 2;
								goto IL_040a;
								IL_040a:
								while (true)
								{
									switch (num)
									{
									case 2:
										goto IL_0445;
									case 1:
										goto IL_0480;
									case 0:
										goto IL_0497;
									}
									break;
									IL_0445:
									if (num3 >= ((ChessPiece)(current)).Pos.x + ((ChessPiece)(current)).Size.x)
									{
										num = 1;
										continue;
									}
									goto IL_0172;
								}
								num3 += 1;
								goto IL_042c;
								IL_0497:
								vector2_Int3 = new Vector2_Int(((ChessPiece)(current)).Pos.x - (1), num2);
								vector2_Int4 = new Vector2_Int(((ChessPiece)(current)).Pos.x + ((ChessPiece)(current)).Size.y, num2);
								enumerator2 = ChessList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_05d9:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 5:
												if (((SkillBoard)(this)).IsInRange((ChessPiece)(current3), (vector2_Int4)))
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												ShowLink((Image)(LinkCore_Y[(vector2_Int4.x - ExprUtility.Xor((-2097817526), (-2097817525))) * _Size.y + num2]), (ChessPiece)(current), (ChessPiece)(current3), ref obj);
												break;
											default:
												current3 = enumerator2.Current;
												if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current3)).CellType)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
												{
													num = 1;
													continue;
												}
												break;
											case 1:
												if (((SkillBoard)(this)).IsInRange((ChessPiece)(current3), (vector2_Int3)))
												{
													num = 4;
													continue;
												}
												goto IL_058a;
											case 2:
												if (enumerator2.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_04ff;
											case 4:
												{
													ShowLink((Image)(LinkCore_Y[vector2_Int3.x * _Size.y + num2]), (ChessPiece)(current), (ChessPiece)(current3), ref obj);
													goto IL_058a;
												}
												IL_058a:
												num = 5;
												continue;
											}
											goto IL_05d9;
											continue;
											end_IL_04ff:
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
								num = 4;
								continue;
								IL_0480:
								num2 = ((ChessPiece)(current)).Pos.y;
								goto IL_071d;
								IL_0172:
								num = 4;
								goto IL_011d;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void SetSelectedChess(ChessPiece chess)
		{
			while (true)
			{
				switch (num)
				{
				case 10:
					((SkillBoard)(this)).SwitchCharacterDetail();
					goto IL_01ae;
				case 5:
					((SkillBoard)(this)).SwitchCharacterDetail();
					goto IL_01ae;
				case 11:
					CurSelectedChess = ((ChessPiece)(chess)).confInfo;
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) != (cfg.Board.ECellType)(1))
					{
						num = 9;
						break;
					}
					goto IL_01ae;
				case 2:
					if (chess.holdInfo.type != (EChessHoldType)(1))
					{
						goto IL_0148;
					}
					num = 8;
					break;
				case 6:
					((ChessSlot)(chess.holdInfo.slot)).InvokeOnChessSelected((ChessPiece)(chess));
					goto IL_022d;
				case 1:
					if (chess.holdInfo.type == (EChessHoldType)2)
					{
						num = 6;
						break;
					}
					goto IL_022d;
				case 12:
					((GameObject)(SelectImgGo)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00f1;
				case 14:
					CurSelectedChess.id = -1;
					if (BShowCharacterDetail)
					{
						num = 10;
						break;
					}
					goto IL_01ae;
				case 9:
					if (BShowCharacterDetail)
					{
						num = 5;
						break;
					}
					goto IL_01ae;
				case 0:
					if ((CurSelectedChess) != (((ChessPiece)(chess)).confInfo))
					{
						num = 11;
						break;
					}
					goto IL_01ae;
				case 13:
					if (!(UnityEngine.Object)(chess) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0148;
				default:
					num = ((!(UnityEngine.Object)(chess) == (UnityEngine.Object)(null)) ? 0 : 14);
					break;
				case 7:
					if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_022d;
				case 8:
				{
					((GameObject)(SelectImgGo)).SetActive(((((chess.bInDrag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					float num2 = 1270270880;
					float num3 = 1270270880;
					((Transform)(((GameObject)(SelectImgGo)).transform)).SetParent((Transform)(((UnityEngine.Component)(chess)).transform));
					Image image = ((GameObject)(SelectImgGo)).GetComponent<Image>();
					((Graphic)(image)).color = (Color.white);
					((Image)(image)).type = (Image.Type)(1);
					((RectTransform)(((Graphic)(image)).rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(((Graphic)(image)).rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(((Graphic)(image)).rectTransform)).pivot = (new Vector2(1671585825, 1671585825));
					((RectTransform)(((Graphic)(image)).rectTransform)).offsetMax = (new Vector2(num2, num3));
					((RectTransform)(((Graphic)(image)).rectTransform)).offsetMin = (new Vector2(943836882 * num2, ExprUtility.Multiply((943836882), (num3))));
					((Transform)(((GameObject)(SelectImgGo)).transform)).SetParent((Transform)(((GameObject)(SelectRoot)).transform));
					goto IL_00f1;
				}
				case 4:
					{
						List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03fe:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_03c2;
										}
										num = 0;
										continue;
									}
									ChessPiece current = enumerator.Current;
									((ChessPiece)(current)).FreshSelected((((UnityEngine.Object)(current) == (UnityEngine.Object)(chess) ? ((byte)1) : ((byte)0))) != 0);
									goto IL_03fe;
									continue;
									end_IL_03c2:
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
						num = 2;
												goto __obf_state_63_3;
						__obf_state_63_default:
							if (((SkillBoard)(this)).ShowCoreLinksForSelection)
							{
								goto __obf_state_63_0;
							}
							goto IL_04f2;
						__obf_state_63_5:
							((SkillBoard)(this)).FreshLinkCore((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_04f2;
						__obf_state_63_0:
							selectedCoreLinkChess = chess;
							if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
							{
								goto __obf_state_63_1;
							}
							goto IL_04e7;
						__obf_state_63_3:
							((SkillBoard)(this)).ClearCoreLinks();
							goto IL_04f2;
						__obf_state_63_1:
							if (chess.holdInfo.type == (EChessHoldType)(1))
							{
								goto __obf_state_63_5;
							}
							goto IL_04e7;
						__obf_state_63_4:
							{
								((UnityEvent<ChessPiece>)(((SkillBoard)(this)).OnSelectChessChange)).Invoke((ChessPiece)(chess));
								return;
							}
						IL_04f2:
							goto __obf_state_63_4;
						IL_04e7:
							goto __obf_state_63_3;


					}
					IL_022d:
					num = 12;
					break;
					IL_0148:
					num = 7;
					break;
					IL_01ae:
					num = 13;
					break;
					IL_00f1:
					num = 4;
					break;
				}
			}
		}

		public void ChangeData(Vector2_Int index, CellData data)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (Data[index.x].elements[index.y].type == data.type)
					{
						num = 6;
						break;
					}
					goto IL_002a;
				default:
					if (Data.Count > index.x)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					if (((CellData)(Data[index.x].elements[index.y])).bBuff == ((CellData)(data)).bBuff)
					{
						num = 4;
						break;
					}
					goto IL_002a;
				case 1:
					if (Data[index.x].elements.Count > index.y)
					{
						num = 3;
						break;
					}
					return;
				case 6:
					if (Data[index.x].elements[index.y].group == data.group)
					{
						num = 0;
						break;
					}
					goto IL_002a;
				case 0:
					if (Data[index.x].elements[index.y].bHasLock != data.bHasLock)
					{
						goto IL_002a;
					}
					return;
				case 2:
					{
						Data[index.x].elements[index.y] = data;
						((SlotCell)(Cells[ExprUtility.Add((index.x * _Size.y), (index.y))])).SetData((CellData)(Data[index.x].elements[index.y]), (cfg.Board.ECellBuff)((int)data.buffState), (((byte)(0))) != 0, (((byte)(0))) != 0);
						List<SlotCell>.Enumerator enumerator = Cells.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								((SlotCell)(enumerator.Current)).FreshImg((((byte)(0))) != 0);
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
					}
					IL_002a:
					num = 2;
					break;
				}
			}
		}

		public void SetCellUnlockAvailability(bool hasAvailableCellUnlock)
		{
			int num = 1;
			SlotCell current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SkillBoard)(this)).HasAvailableCellUnlock == hasAvailableCellUnlock)
					{
						return;
					}
					break;
				case 0:
				{
					((SkillBoard)(this)).HasAvailableCellUnlock = ((hasAvailableCellUnlock ? ((byte)1) : ((byte)0))) != 0;
					List<SlotCell>.Enumerator enumerator = Cells.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									((SlotCell)(current)).FreshImg((((byte)(0))) != 0);
									break;
								default:
									current = enumerator.Current;
									if (current.bHasLock)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (!current.bReleaseLock)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void UnLockCell(Vector2_Int index)
		{
			int num = 4;
			SlotCell slotCell = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					slotCell = Cells[index.x * _Size.y + index.y];
					((SlotCell)(slotCell)).SetLockState((((byte)(1))) != 0);
					TeamSaveData parent = boardData.parent;
					int boardIdx = boardData.BoardIdx;
					Vector2_Int vector2_Int = index;
					TraceRt.ViewEnter((424656754));
					((TeamSaveData)(parent)).FreshReleaseList((boardIdx), (vector2_Int));
					TraceRt.ViewExit();
					if (!ReleaseList.Contains(index))
					{
						num = 0;
						break;
					}
					goto IL_00e6;
				}
				case 3:
					((SkillBoard)(this)).RebuildBoard((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_002a;
				case 2:
					if (!bInEdite)
					{
						num = 3;
						break;
					}
					goto IL_002a;
				case 0:
					ReleaseList.Add(index);
					goto IL_00e6;
				case 1:
					{
						List<SlotCell>.Enumerator enumerator = Cells.GetEnumerator();
						try
						{
							while (true)
							{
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
										return;
									}
									break;
								}
								SlotCell current = enumerator.Current;
								((SlotCell)(current)).FreshImg((((UnityEngine.Object)(current) == (UnityEngine.Object)(slotCell) ? ((byte)1) : ((byte)0))) != 0);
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
					}
					IL_00e6:
					num = 2;
					break;
					IL_002a:
					num = 1;
					break;
				}
			}
		}

		public void RebuildBoard(bool bShowChangeAnime)
		{
			if (ClientSceneManagerComponent.Instance != null)
			{
				switch (0)
				{
				}
				TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
				BattleBuildConf battleBuildConf = curBattleConf;
				BoardData boardData = this.boardData;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraBuildData;
				List<ChessBuildResult> list = chessBuildResults;
				TraceRt.ViewEnter((52821693));
				BattleAPI.BuildBoardData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (List<ChessBuildResult>)(list));
				TraceRt.ViewExit();
				((SkillBoard)(this)).FreshChessState((List<ChessBuildResult>)(chessBuildResults), ((bShowChangeAnime ? ((byte)1) : ((byte)0))) != 0);
				((UnityEvent<bool>)(((SkillBoard)(this)).OnChessFreshed)).Invoke(((bShowChangeAnime ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>> GetBackUpData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (backUpChessList != null)
					{
						break;
					}
					return new Dictionary<cfg.Board.ECellType, List<ChessSaveInfo>>();
				case 1:
					return backUpChessList;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PrewarmChessAsync>d__187))]
		public unsafe ETTask PrewarmChessAsync(int count, int size)
		{
			<PrewarmChessAsync>d__187 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.count = count;
			obj.size = size;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CreateAllChess()
		{
			int num = 22;
			int num7 = default;
			int num8 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					if ((UnityEngine.Object)(ChessList[num7]) != (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_04a2;
				case 32:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(ChessList[num7])).gameObject));
					goto IL_04a2;
				case 29:
					if (ChessList.Count > ChessData.Count)
					{
						num = 31;
						break;
					}
					goto IL_0473;
				case 14:
					num = ((num8 >= ChessList.Count) ? 0 : 11);
					break;
				case 9:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0741;
				case 11:
				{
					GameObject gameObject2 = ((UnityEngine.Component)(ChessList[num8])).gameObject;
					((VGame.Core.Pool.ObjectPool<GameObject>)(ChessPool)).Release((GameObject)(gameObject2));
					num8 += 1;
					goto IL_019b;
				}
				case 15:
					num3 = ChessList.Count;
					goto IL_02d7;
				case 8:
					ChessList[num4].holdInfo.type = (EChessHoldType)(1);
					((ChessPiece)(ChessList[num4])).confInfo = (ChessData[num4].info);
					ChessList[num4]._idx = ChessData[num4].idx;
					((ChessPiece)(ChessList[num4])).bCustom = (((byte)(0))) != 0;
					((ChessPiece)(ChessList[num4])).Pos = (ChessData[num4].pos);
					((ChessPiece)(ChessList[num4])).ResetState();
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0620;
				case 18:
					if ((UnityEngine.Object)(ChessList[num2]) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_056a;
				case 21:
					num7 = ExprUtility.Subtract((ChessList.Count), (1));
					goto IL_0765;
				case 0:
					ChessList.RemoveRange(ChessData.Count, ChessList.Count - ChessData.Count);
					goto IL_0473;
				case 4:
					ChessList.Clear();
					bWaitInitInGame = (byte)(0) != 0;
					goto IL_01c4;
				default:
					((SkillBoard)(this)).CheckAndFreshRootGo();
					bNotFreshChess = (byte)(1) != 0;
					num = ((ClientSceneManagerComponent.Instance != null) ? 16 : 6);
					break;
				case 5:
					num = ((num4 < ChessData.Count) ? 8 : 20);
					break;
				case 1:
				{
					GameObject gameObject3 = ((VGame.Core.Pool.ObjectPool<GameObject>)(ChessPool)).Get();
					ChessList.Add(((GameObject)(gameObject3)).GetComponent<ChessPiece>());
					num3 += 1;
					goto IL_02d7;
				}
				case 24:
					num = ((num5 >= ChessData.Count) ? 28 : 19);
					break;
				case 16:
					if (bWaitInitInGame)
					{
						num = 21;
						break;
					}
					goto IL_01c4;
				case 27:
					num = ((num7 >= 0) ? 25 : 4);
					break;
				case 26:
					num5 = ChessList.Count;
					goto IL_0759;
				case 31:
					num8 = ChessData.Count;
					goto IL_019b;
				case 2:
					ChessList.RemoveAt(num2);
					goto IL_056a;
				case 23:
					ChessList.RemoveRange(ChessData.Count, ExprUtility.Subtract((ChessList.Count), (ChessData.Count)));
					goto IL_0473;
				case 6:
					num2 = ChessList.Count - (1);
					goto IL_0741;
				case 28:
					if (ChessList.Count > ChessData.Count)
					{
						num = 12;
						break;
					}
					goto IL_0473;
				case 30:
					num = ((num6 >= ChessList.Count) ? 23 : 3);
					break;
				case 7:
					num7 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0765;
				case 3:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(ChessList[num6])).gameObject));
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e3;
				case 12:
					num6 = ChessData.Count;
					goto IL_02e3;
				case 10:
					num4 = 0;
					goto IL_0620;
				case 19:
				{
					GameObject gameObject = new GameObject();
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(FeatureChessRoot)).transform));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
					ChessPiece chessPiece = ((GameObject)(gameObject)).AddComponent<ChessPiece>();
					((ChessPiece)(chessPiece)).board = (SkillBoard)(this);
					((UnityEngine.Object)(((UnityEngine.Component)(chessPiece)).transform)).name = (string)("Chess");
					((ChessPiece)(chessPiece)).bCustom = (((byte)(1))) != 0;
					ChessList.Add(chessPiece);
					num5 += 1;
					goto IL_0759;
				}
				case 13:
					num = ((num3 >= ChessData.Count) ? 29 : 1);
					break;
				case 17:
					num = ((num2 < 0) ? 26 : 18);
					break;
				case 20:
					{
						bNotFreshChess = (byte)(0) != 0;
						return;
					}
					IL_0473:
					num = 10;
					break;
					IL_056a:
					num = 9;
					break;
					IL_02e3:
					num = 30;
					break;
					IL_0620:
					num = 5;
					break;
					IL_02d7:
					num = 13;
					break;
					IL_0759:
					num = 24;
					break;
					IL_019b:
					num = 14;
					break;
					IL_0741:
					num = 17;
					break;
					IL_04a2:
					num = 7;
					break;
					IL_01c4:
					num = 15;
					break;
					IL_0765:
					num = 27;
					break;
				}
			}
		}

		public bool TryHoldChessOnGroup(ChessPiece chess, int groupID)
		{
			int num = 7;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num3 += 1;
					goto IL_0133;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ec;
				case 1:
					num3 = 0;
					goto IL_0133;
				case 0:
					if (BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num2), (num3), (cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType), (groupID)))
					{
						num = 9;
						break;
					}
					goto IL_00ab;
				case 3:
					num = ((num2 < ((SkillBoard)(this)).Size.x) ? 1 : 5);
					break;
				default:
					num2 = 0;
					goto IL_00ec;
				case 8:
					num = ((num3 >= ((SkillBoard)(this)).Size.y) ? 2 : 0);
					break;
				case 9:
					if (((SkillBoard)(this)).TryHoldChessOnPos((ChessPiece)(chess), (num2), (num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						num = 4;
						break;
					}
					goto IL_00ab;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00ec:
					num = 3;
					break;
					IL_0133:
					num = 8;
					break;
					IL_00ab:
					num = 6;
					break;
				}
			}
		}

		public void SetForceSetPos(bool bForce, Vector2_Int pos = default(Vector2_Int))
		{
			bForceSet = bForce;
			ForceSetPos = pos;
		}

		public bool CheckCanOnStage(ChessPiece chess, int x, int y)
		{
			int num = 13;
			int num6 = default;
			int num7 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			ChessPiece current = default;
			int num4 = default;
			CellData cellData = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num6 = ExprUtility.Add((num6), (1));
					goto IL_01cb;
				case 9:
					num = ((num7 >= y + ((ChessPiece)(chess)).Size.y) ? 11 : 18);
					continue;
				case 3:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_005f;
				case 18:
					num = ((!BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num6), (num7), (cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType), (num5))) ? 12 : 3);
					continue;
				case 15:
					if (y != ForceSetPos.y)
					{
						goto IL_00b3;
					}
					goto IL_01d7;
				case 14:
					if (x == ForceSetPos.x)
					{
						num = 15;
						continue;
					}
					goto IL_00b3;
				default:
					if (((ChessPiece)(chess)).CanOnStage)
					{
						num = 10;
						continue;
					}
					goto IL_00b3;
				case 17:
					if (y >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 16;
						continue;
					}
					goto IL_0692;
				case 8:
					if (((ChessPiece)(chess)).CellType == (cfg.Board.ECellType)(1))
					{
						num = 4;
						continue;
					}
					num = 3;
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					if (bForceSet)
					{
						num = 14;
						continue;
					}
					goto IL_01d7;
				case 16:
					if (x + ((ChessPiece)(chess)).Size.x - (1) < ((SkillBoard)(this)).Size.x)
					{
						num = 6;
						continue;
					}
					goto IL_0692;
				case 6:
					if (ExprUtility.Add((y), (((ChessPiece)(chess)).Size.y)) - (1) < ((SkillBoard)(this)).Size.y)
					{
						num = 1;
						continue;
					}
					goto IL_0692;
				case 1:
					num5 = Data[x].elements[y].group;
					num6 = x;
					goto IL_01cb;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num7 = y;
					goto IL_005f;
				case 4:
					if (x >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						continue;
					}
					goto IL_0692;
				case 0:
					num = ((num6 < ExprUtility.Add((x), (((ChessPiece)(chess)).Size.x))) ? 5 : 7);
					continue;
				case 7:
					{
						num2 = 0;
						List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03db:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 8:
										num3 = x;
										goto IL_0477;
									case 3:
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 5:
										num = ((!((ChessPiece)(current)).IsHoldOnCell((num3), (num4))) ? 10 : 9);
										continue;
									case 12:
										if (cellData.type == Data[x].elements[y].type)
										{
											num = 11;
											continue;
										}
										goto IL_0517;
									case 6:
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (num5 == cellData.group)
										{
											num = 12;
											continue;
										}
										goto IL_0517;
									case 7:
										if (num3 < x + ((ChessPiece)(chess)).Size.x)
										{
											num = 14;
											continue;
										}
										goto IL_046b;
									case 9:
										flag = (byte)(1) != 0;
										goto IL_03b8;
									case 13:
										if (num4 < y + ((ChessPiece)(chess)).Size.y)
										{
											num = 5;
											continue;
										}
										goto IL_03b8;
									default:
										current = enumerator.Current;
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										cellData = Data[((ChessPiece)(current)).Pos.x].elements[((ChessPiece)(current)).Pos.y];
										if (num5 != 0)
										{
											num = 0;
											continue;
										}
										goto IL_0517;
									case 10:
										num4 += 1;
										goto IL_0535;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0370;
									case 14:
										num4 = y;
										goto IL_0535;
									case 11:
										flag = (byte)(1) != 0;
										goto IL_0517;
									case 1:
										{
											num3 += 1;
											goto IL_0477;
										}
										IL_0535:
										num = 13;
										continue;
										IL_0517:
										if (!flag)
										{
											num = 8;
											continue;
										}
										goto IL_046b;
										IL_03b8:
										if (!flag)
										{
											num = 1;
											continue;
										}
										goto IL_046b;
										IL_0477:
										num = 7;
										continue;
										IL_046b:
										if (!flag)
										{
											num = 6;
											continue;
										}
										break;
									}
									goto IL_03db;
									continue;
									end_IL_0370:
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
						num = 0;
						break;
					}
					IL_005f:
					num = 9;
					continue;
					IL_00b3:
					num = 2;
					continue;
					IL_01d7:
					num = 8;
					continue;
					IL_01cb:
					num = 0;
					continue;
					IL_0692:
					num = 1;
					break;
				}
				break;
			}
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = 6;
					break;
				default:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == (cfg.Board.ECellType)(1))
					{
						num = 8;
						break;
					}
					goto IL_06a4;
				case 5:
				{
					string text = Lang.GetText((201039), (((byte)(0))) != 0);
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					int num9 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((516743167));
					UIHelper.ShowTips((string)(text), (TipsMode)(num8), (num9));
					TraceRt.ViewExit();
					System.Action action2 = this.m_CharacterLimitReached;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 7;
					}
					break;
				}
				case 7:
					action();
					goto case 2;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					if (num2 >= characterMaxNum)
					{
						num = 5;
						break;
					}
					goto IL_06a4;
				case 3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_06a4:
					num = 4;
					break;
				}
			}
		}

		public unsafe bool TrySetChessOnPos(ChessPiece chess, Vector2_Int pos, List<(ChessPiece, Vector2_Int)> chessList_Tmp, ref int characterChessCnt)
		{
			int num = 7;
			int x = default;
			int y = default;
			List<(ChessPiece, Vector2_Int, int)> list = default;
			int num6 = default;
			int num5 = default;
			int num4 = default;
			CellData cellData = default;
			Vector2_Int item = default;
			int num3 = default;
			ChessPiece item2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					characterChessCnt = ExprUtility.Add((characterChessCnt), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01a0;
				case 0:
					if (x + ((ChessPiece)(chess)).Size.x - (1) < ((SkillBoard)(this)).Size.x)
					{
						num = 2;
						continue;
					}
					break;
				default:
					x = pos.x;
					y = pos.y;
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == (cfg.Board.ECellType)(1))
					{
						num = 5;
						continue;
					}
					goto IL_01a0;
				case 8:
					if (x >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					if (ExprUtility.Add((y), (((ChessPiece)(chess)).Size.y)) - ExprUtility.Xor((-2097817526), (-2097817525)) < ((SkillBoard)(this)).Size.y)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					if (y >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num = ((characterChessCnt >= characterMaxNum) ? 1 : 3);
					continue;
				case 4:
					{
						int num2 = Data[x].elements[y].group;
						VGame.Core.Pool.PooledObject<List<(ChessPiece, Vector2_Int, int)>> pooledObject = VGame.Core.Pool.ListPool<(ChessPiece, Vector2_Int, int)>.Get(out *(List<(ChessPiece, Vector2_Int, int)>*)((UIntPtr)(&list)));
						try
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 0:
									num6 = ExprUtility.Add((num6), (1));
									goto IL_0235;
								case 3:
									num = ((!BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num5), (num6), (cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType), (num2))) ? 8 : 0);
									break;
								case 8:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								default:
									num5 = x;
									goto IL_02aa;
								case 6:
									num5 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_02aa;
								case 5:
									num6 = y;
									goto IL_0235;
								case 1:
									num = ((num6 >= y + ((ChessPiece)(chess)).Size.y) ? 6 : 3);
									break;
								case 7:
									num = ((num5 < x + ((ChessPiece)(chess)).Size.x) ? 5 : 2);
									break;
								case 2:
									{
										List<(ChessPiece, Vector2_Int)>.Enumerator enumerator = chessList_Tmp.GetEnumerator();
										try
										{
											while (true)
											{
												IL_05c0:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 7:
														num4 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_0428;
													case 3:
														if (cellData.type == Data[x].elements[y].type)
														{
															num = 0;
															continue;
														}
														goto IL_0404;
													case 9:
														if (num4 >= item.x)
														{
															num = 2;
															continue;
														}
														goto IL_05b4;
													case 12:
														num4 = x;
														goto IL_0428;
													case 13:
														num = ((num3 >= ExprUtility.Add((y), (((ChessPiece)(chess)).Size.y))) ? 7 : 9);
														continue;
													case 14:
														if (num4 < item.x + ((ChessPiece)(item2)).Size.x)
														{
															num = 11;
															continue;
														}
														goto IL_05b4;
													case 11:
														if (num3 < item.y + ((ChessPiece)(item2)).Size.y)
														{
															num = 6;
															continue;
														}
														goto IL_05b4;
													case 6:
														return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
													case 0:
														return (byte)(0) != 0;
													case 8:
														if (num2 == cellData.group)
														{
															num = 3;
															continue;
														}
														goto IL_0404;
													default:
													{
														(ChessPiece, Vector2_Int) current = enumerator.Current;
														item2 = current.Item1;
														item = current.Item2;
														cellData = Data[item.x].elements[item.y];
														if (num2 != 0)
														{
															num = 8;
															continue;
														}
														goto IL_0404;
													}
													case 1:
														if (enumerator.MoveNext())
														{
															num = 5;
															continue;
														}
														goto end_IL_036a;
													case 2:
														if (num3 >= item.y)
														{
															num = 14;
															continue;
														}
														goto IL_05b4;
													case 4:
														num3 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_0458;
													case 15:
														num3 = y;
														goto IL_0458;
													case 10:
														break;
														IL_0458:
														num = 13;
														continue;
														IL_0404:
														num = 12;
														continue;
														IL_05b4:
														num = 4;
														continue;
														IL_0428:
														num = 10;
														continue;
													}
													if (num4 < x + ((ChessPiece)(chess)).Size.x)
													{
														num = 15;
														continue;
													}
													goto IL_05c0;
													continue;
													end_IL_036a:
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
										switch (0)
										{
										default:
											chessList_Tmp.Add((chess, pos));
											return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										}
									}
									IL_02aa:
									num = 7;
									break;
									IL_0235:
									num = 1;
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
					}
					IL_01a0:
					num = 8;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		public unsafe bool CheckChessHoldNeedMSG(ChessPiece chess, int x, int y)
		{
			int num = 6;
			List<(ChessPiece, Vector2_Int, int)> list = default;
			int num9 = default;
			int num8 = default;
			List<(ChessPiece, Vector2_Int)> list2 = default;
			ChessPiece current = default;
			bool flag = default;
			CellData cellData = default;
			int num5 = default;
			int num4 = default;
			List<Vector2_Int> list3 = default;
			int num7 = default;
			ChessPiece chessPiece = default;
			(ChessPiece, Vector2_Int, int) tuple = default;
			int num6 = default;
			Vector2_Int vector2_Int = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (x >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					break;
				default:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) != (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 0);
					continue;
				case 4:
					if (y >= 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (x + ((ChessPiece)(chess)).Size.x - (1) < ((SkillBoard)(this)).Size.x)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					if (ExprUtility.Add((y), (((ChessPiece)(chess)).Size.y)) - (1) < ((SkillBoard)(this)).Size.y)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = Data[x].elements[y].group;
					VGame.Core.Pool.PooledObject<List<(ChessPiece, Vector2_Int, int)>> pooledObject = VGame.Core.Pool.ListPool<(ChessPiece, Vector2_Int, int)>.Get(out *(List<(ChessPiece, Vector2_Int, int)>*)((UIntPtr)(&list)));
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 1:
								num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0213;
							default:
								num9 = x;
								goto IL_0213;
							case 3:
								num8 += 1;
								goto IL_0201;
							case 8:
								num8 = y;
								goto IL_0201;
							case 6:
								num = ((num9 < x + ((ChessPiece)(chess)).Size.x) ? 8 : 2);
								continue;
							case 7:
								return (byte)(0) != 0;
							case 4:
								num = (BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num9), (num8), (cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType), (num3)) ? 3 : 7);
								continue;
							case 0:
								num = ((num8 < ExprUtility.Add((y), (((ChessPiece)(chess)).Size.y))) ? 4 : 1);
								continue;
							case 2:
								{
									VGame.Core.Pool.PooledObject<List<(ChessPiece, Vector2_Int)>> pooledObject2 = VGame.Core.Pool.ListPool<(ChessPiece, Vector2_Int)>.Get(out *(List<(ChessPiece, Vector2_Int)>*)((UIntPtr)(&list2)));
									try
									{
										switch (0)
										{
										default:
										{
											List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0521:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 10:
															list.Add((current, ((ChessPiece)(current)).Pos, ((ChessPiece)(current)).idx));
															flag = (byte)(1) != 0;
															goto IL_0469;
														default:
															current = enumerator.Current;
															flag = (byte)(0) != 0;
															cellData = Data[((ChessPiece)(current)).Pos.x].elements[((ChessPiece)(current)).Pos.y];
															if (num3 != 0)
															{
																num = 14;
																continue;
															}
															goto IL_0469;
														case 5:
															if (num5 >= y + ((ChessPiece)(chess)).Size.y)
															{
																goto IL_0439;
															}
															num = 4;
															continue;
														case 9:
															num4 = ExprUtility.Add((num4), (1));
															goto IL_042d;
														case 11:
															num2 += ExprUtility.Xor((-2097817526), (-2097817525));
															break;
														case 0:
															if (enumerator.MoveNext())
															{
																num = 7;
																continue;
															}
															goto end_IL_0333;
														case 13:
															list.Add((current, ((ChessPiece)(current)).Pos, ((ChessPiece)(current)).idx));
															flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
															goto IL_0439;
														case 8:
															if (cellData.type == Data[x].elements[y].type)
															{
																num = 10;
																continue;
															}
															goto IL_0469;
														case 1:
															if (num4 >= x + ((ChessPiece)(chess)).Size.x)
															{
																goto IL_0608;
															}
															num = 12;
															continue;
														case 2:
															list2.Add((current, ((ChessPiece)(current)).Pos));
															if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1))
															{
																num = 11;
																continue;
															}
															break;
														case 3:
															num5 += 1;
															goto IL_05e4;
														case 6:
															num4 = x;
															goto IL_042d;
														case 14:
															if (num3 == cellData.group)
															{
																num = 8;
																continue;
															}
															goto IL_0469;
														case 12:
															num5 = y;
															goto IL_05e4;
														case 4:
															{
																num = (((ChessPiece)(current)).IsHoldOnCell((num4), (num5)) ? 13 : 3);
																continue;
															}
															IL_042d:
															num = 1;
															continue;
															IL_0439:
															if (!flag)
															{
																num = 9;
																continue;
															}
															goto IL_0608;
															IL_05e4:
															num = 5;
															continue;
															IL_0469:
															if (!flag)
															{
																num = 6;
																continue;
															}
															goto IL_0608;
															IL_0608:
															if (!flag)
															{
																num = 2;
																continue;
															}
															break;
														}
														goto IL_0521;
														continue;
														end_IL_0333:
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
											switch (0)
											{
											default:
											{
												ChessHoldInfo holdInfo = chess.holdInfo;
												list2.Add((chess, new Vector2_Int(x, y)));
												num2 = ExprUtility.Add((num2), (1));
												VGame.Core.Pool.PooledObject<List<Vector2_Int>> pooledObject3 = VGame.Core.Pool.ListPool<Vector2_Int>.Get(out list3);
												try
												{
													num = 4;
													while (true)
													{
														switch (num)
														{
														case 0:
															num = ((num7 <= Mathf.Max((((ChessPiece)(chessPiece)).Size.x), (((ChessPiece)(chessPiece)).Size.y))) ? 15 : 14);
															break;
														case 1:
															tuple = list[num6];
															(chessPiece, vector2_Int, _) = tuple;
															if ((((ChessPiece)(chessPiece)).Size) == (((ChessPiece)(chess)).Size))
															{
																num = 8;
																break;
															}
															goto IL_0802;
														case 15:
															if (num7 <= ((ChessPiece)(chessPiece)).Size.y)
															{
																num = 12;
																break;
															}
															goto IL_09c3;
														default:
															num6 = 0;
															goto IL_0b43;
														case 10:
															num7 = 1;
															goto IL_0862;
														case 13:
														{
															Vector2_Int item2 = new Vector2_Int(num7, 0);
															list3.Add(item2);
															item2.x = ExprUtility.Multiply((item2.x), (-1));
															list3.Add(item2);
															goto IL_09e7;
														}
														case 9:
															num = ((!(UnityEngine.Object)(holdInfo.slot)) ? 6 : 5);
															break;
														case 7:
															list.RemoveAt(num6);
															goto IL_0b43;
														case 2:
															num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_0862;
														case 12:
														{
															Vector2_Int item = new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), num7);
															list3.Add(item);
															item.y *= -1;
															list3.Add(item);
															goto IL_09c3;
														}
														case 11:
															num6 += 1;
															goto IL_0b43;
														case 5:
															list.RemoveAt(num6);
															goto IL_0b43;
														case 3:
															if (num7 <= ((ChessPiece)(chessPiece)).Size.x)
															{
																num = 13;
																break;
															}
															goto IL_09e7;
														case 6:
															num = ((!((SkillBoard)(this)).TrySetChessOnPos((ChessPiece)(chessPiece), (new Vector2_Int(holdInfo.pos.x, holdInfo.pos.y)), (List<(ChessPiece, Vector2_Int)>)(list2), ref num2)) ? 11 : 7);
															break;
														case 8:
															if ((tuple.Item2) == (((ChessPiece)(chess)).Pos))
															{
																num = 9;
																break;
															}
															goto IL_0802;
														case 14:
															{
																bool flag2 = (byte)(0) != 0;
																List<Vector2_Int>.Enumerator enumerator2 = list3.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_0a42:
																		num = 2;
																		while (true)
																		{
																			switch (num)
																			{
																			case 2:
																				if (!enumerator2.MoveNext())
																				{
																					goto end_IL_0a2d;
																				}
																				num = 1;
																				continue;
																			case 0:
																				list.RemoveAt(num6);
																				flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																				goto end_IL_0a2d;
																			}
																			Vector2_Int current2 = enumerator2.Current;
																			if (((SkillBoard)(this)).TrySetChessOnPos((ChessPiece)(chessPiece), (new Vector2_Int(ExprUtility.Add((vector2_Int.x), (current2.x)), vector2_Int.y + current2.y)), (List<(ChessPiece, Vector2_Int)>)(list2), ref num2))
																			{
																				num = 0;
																				continue;
																			}
																			goto IL_0a42;
																			continue;
																			end_IL_0a2d:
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
																if (!flag2)
																{
																	num = 2;
																	goto IL_0b16;
																}
																goto IL_0b43;
															}
															IL_0b43:
															num = 0;
															goto IL_0b16;
															IL_0b16:
															while (true)
															{
																switch (num)
																{
																case 0:
																	break;
																default:
																	goto end_IL_0b16;
																case 1:
																{
																	List<(ChessPiece, Vector2_Int, int)>.Enumerator enumerator3 = list.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_0b9c:
																			num = 0;
																			while (true)
																			{
																				switch (num)
																				{
																				case 1:
																					return (byte)(1) != 0;
																				case 0:
																					if (!enumerator3.MoveNext())
																					{
																						goto end_IL_0b7e;
																					}
																					num = 2;
																					continue;
																				}
																				if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(enumerator3.Current.Item1)).CellType)) == cfg.Board.ECellType.Feature)
																				{
																					num = 1;
																					continue;
																				}
																				goto IL_0b9c;
																				continue;
																				end_IL_0b7e:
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
																			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																	goto end_IL_06de;
																}
																}
																if (num6 >= list.Count)
																{
																	num = 1;
																	continue;
																}
																goto IL_07f6;
																continue;
																end_IL_0b16:
																break;
															}
															num6 += 1;
															goto IL_0b43;
															IL_07f6:
															num = 1;
															break;
															IL_0802:
															num = 10;
															break;
															IL_09c3:
															num = 3;
															break;
															IL_09e7:
															num = 2;
															break;
															IL_0862:
															num = 0;
															break;
														}
														continue;
														end_IL_06de:
														break;
													}
												}
												finally
												{
													switch (0)
													{
													default:
														((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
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
											((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								IL_0201:
								num = 0;
								continue;
								IL_0213:
								num = 6;
								continue;
							}
							break;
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
			return 0 switch
			{
				_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			};
		}

		public unsafe bool TryHoldChessOnPos(BoardData allData, ChessBoardData chess, int x, int y, ChessHoldInfo holdInfoBackUp = default(ChessHoldInfo), bool CanSwitch = false)
		{
			bool flag = default;
			return ((SkillBoard)(this)).TryHoldChessOnPos((BoardData)(allData), (ChessBoardData)(chess), (x), (y), (holdInfoBackUp), ((CanSwitch ? ((byte)1) : ((byte)0))) != 0, out flag);
		}

		private unsafe bool TryHoldChessOnPos(BoardData allData, ChessBoardData chess, int x, int y, ChessHoldInfo holdInfoBackUp, bool CanSwitch, out bool characterLimitReached)
		{
			int num = 2;
			Vector2_Int vector2_Int2 = default;
			cfg.Board.CChess cChess = default;
			List<(ChessBoardData, Vector2_Int, int)> list = default;
			int num11 = default;
			int num7 = default;
			int num6 = default;
			CellData cellData = default;
			int num10 = default;
			int num8 = default;
			ChessBoardData chessBoardData = default;
			bool flag2 = default;
			cfg.Board.CChess cChess3 = default;
			Vector2_Int vector2_Int3 = default;
			int num9 = default;
			List<Vector2_Int> list2 = default;
			int num3 = default;
			int num4 = default;
			ChessBoardData item2 = default;
			Vector2_Int vector2_Int = default;
			(ChessBoardData, Vector2_Int, int) tuple = default;
			Vector2_Int item4 = default;
			ChessBoardData current2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (ExprUtility.Subtract((ExprUtility.Add((x), (vector2_Int2.x))), (1)) < ((SkillBoard)(this)).Size.x)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (ExprUtility.Subtract((y + vector2_Int2.y), (1)) < ((SkillBoard)(this)).Size.y)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (y >= 0)
					{
						num = 1;
						continue;
					}
					break;
				default:
					characterLimitReached = (byte)(0) != 0;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chess.info.id));
					vector2_Int2 = new Vector2_Int(((cfg.Board.CChess)(cChess)).SizeX, ((cfg.Board.CChess)(cChess)).SizeY);
					if (x >= 0)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
				{
					int num2 = Data[x].elements[y].group;
					VGame.Core.Pool.PooledObject<List<(ChessBoardData, Vector2_Int, int)>> pooledObject = VGame.Core.Pool.ListPool<(ChessBoardData, Vector2_Int, int)>.Get(out *(List<(ChessBoardData, Vector2_Int, int)>*)((UIntPtr)(&list)));
					try
					{
						num = 24;
						while (true)
						{
							switch (num)
							{
							case 25:
								num11 = x;
								goto IL_0575;
							case 12:
								if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 18;
									break;
								}
								goto IL_033c;
							case 14:
								num = ((!BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num7), (num6), (cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type), (num2))) ? 1 : 31);
								break;
							default:
								num7 = x;
								goto IL_03b6;
							case 26:
								if (num2 == cellData.group)
								{
									num = 11;
									break;
								}
								goto IL_02b3;
							case 5:
								num10 -= 1;
								goto IL_0212;
							case 8:
								num = ((num6 < y + vector2_Int2.y) ? 14 : 20);
								break;
							case 28:
								num8 = ExprUtility.Add((num8), (1));
								goto IL_03d6;
							case 4:
								num = ((num7 < ExprUtility.Add((x), (vector2_Int2.x))) ? 22 : 13);
								break;
							case 29:
								if (num11 >= x + vector2_Int2.x)
								{
									goto IL_0642;
								}
								num = 3;
								break;
							case 16:
								if (num8 < y + vector2_Int2.y)
								{
									num = 10;
									break;
								}
								goto IL_0735;
							case 15:
								return (byte)(0) != 0;
							case 27:
								characterLimitReached = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								return (byte)(0) != 0;
							case 22:
								num6 = y;
								goto IL_0486;
							case 20:
								num7 = ExprUtility.Add((num7), (1));
								goto IL_03b6;
							case 19:
								chessBoardData = allData.ChessData[num10];
								flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								cChess3 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessBoardData.info.id));
								vector2_Int3 = new Vector2_Int(((cfg.Board.CChess)(cChess3)).SizeX, ((cfg.Board.CChess)(cChess3)).SizeY);
								cellData = Data[chessBoardData.pos.x].elements[chessBoardData.pos.y];
								if (num2 != 0)
								{
									num = 26;
									break;
								}
								goto IL_02b3;
							case 18:
								if (num9 >= characterMaxNum)
								{
									num = 27;
									break;
								}
								goto IL_033c;
							case 0:
								num9 += 1;
								goto IL_0663;
							case 7:
								num11 += 1;
								goto IL_0575;
							case 23:
								num = ((num10 < 0) ? 12 : 19);
								break;
							case 6:
								list.Add((chessBoardData, chessBoardData.pos, chessBoardData.idx));
								flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_0735;
							case 17:
								if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess3)).Type)) == (cfg.Board.ECellType)(1))
								{
									num = 0;
									break;
								}
								goto IL_0663;
							case 1:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 9:
								list.Add((chessBoardData, chessBoardData.pos, chessBoardData.idx));
								flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								goto IL_02b3;
							case 2:
								allData.ChessData.RemoveAt(num10);
								goto IL_0663;
							case 10:
								if (((ChessBoardData)(chessBoardData)).IsHoldOnCell((num11), (num8), (vector2_Int3)))
								{
									num = ((!CanSwitch) ? 21 : 6);
								}
								else
								{
									num = 28;
								}
								break;
							case 13:
								num9 = ExprUtility.Multiply((-1691519837), (0));
								num10 = ExprUtility.Subtract((allData.ChessData.Count), (1));
								goto IL_0212;
							case 21:
								return (byte)(0) != 0;
							case 3:
								num8 = y;
								goto IL_03d6;
							case 11:
								if (cellData.type == Data[x].elements[y].type)
								{
									num = (CanSwitch ? 9 : 15);
									break;
								}
								goto IL_02b3;
							case 31:
								num6 += 1;
								goto IL_0486;
							case 30:
								{
									allData.ChessData.Add(chess);
									Vector2_Int pos = new Vector2_Int(x, y);
									TraceRt.ViewDirect((51693325));
									chess.pos = pos;
									VGame.Core.Pool.PooledObject<List<Vector2_Int>> pooledObject2 = VGame.Core.Pool.ListPool<Vector2_Int>.Get(out list2);
									try
									{
										if (CanSwitch)
										{
											num = 13;
											goto IL_07dc;
										}
										goto IL_0d50;
										IL_0ad9:
										num3 = 0;
										goto IL_0d16;
										IL_07dc:
										while (true)
										{
											switch (num)
											{
											case 8:
												break;
											case 9:
												goto IL_08b7;
											case 14:
												goto end_IL_07dc;
											case 5:
												goto IL_0929;
											case 12:
												num4 = 1;
												goto IL_0aeb;
											case 1:
											{
												Vector2_Int item3 = new Vector2_Int(0, num4);
												list2.Add(item3);
												item3.y *= -1;
												list2.Add(item3);
												goto IL_0951;
											}
											case 15:
												if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)(1))
												{
													num = 6;
													continue;
												}
												goto IL_0b3f;
											case 6:
											{
												int idx = item2.idx;
												TraceRt.ViewDirect((204258922));
												chess.idx = idx;
												goto IL_0b3f;
											}
											case 10:
												goto IL_09f6;
											case 4:
												num4 += 1;
												goto IL_0aeb;
											case 19:
												goto IL_0a47;
											case 16:
												goto IL_0a61;
											case 0:
												goto IL_0aac;
											default:
												goto IL_0ad9;
											case 3:
												goto IL_0af7;
											case 18:
												goto IL_0b12;
											case 11:
												if (num4 <= vector2_Int.x)
												{
													num = 7;
													continue;
												}
												goto IL_08d8;
											case 7:
											{
												Vector2_Int item = new Vector2_Int(num4, ExprUtility.Multiply((-1691519837), (0)));
												list2.Add(item);
												item.x *= -1;
												list2.Add(item);
												goto IL_08d8;
											}
											case 17:
												if (num4 <= vector2_Int.y)
												{
													num = 1;
													continue;
												}
												goto IL_0951;
											case 2:
												goto IL_0be2;
												IL_0951:
												num = 11;
												continue;
												IL_08d8:
												num = 4;
												continue;
												IL_0aeb:
												num = 10;
												continue;
												IL_0b3f:
												num = 19;
												continue;
											}
											tuple = list[num3];
											item2 = tuple.Item1;
											item4 = tuple.Item2;
											cfg.Board.CChess cChess2 = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((item2.info.id));
											vector2_Int = new Vector2_Int(((cfg.Board.CChess)(cChess2)).SizeX, ((cfg.Board.CChess)(cChess2)).SizeY);
											if ((vector2_Int) == (vector2_Int2))
											{
												num = 9;
												continue;
											}
											goto IL_0ac1;
											IL_0af7:
											num = ((UnityEngine.Object)(holdInfoBackUp.slot) ? 5 : 16);
											continue;
											IL_0ac1:
											num = 12;
											continue;
											IL_0929:
											num = ((holdInfoBackUp.slot.type == EChessSlotType.BackUp) ? 15 : 14);
											continue;
											IL_0a61:
											num = ((!((SkillBoard)(this)).TryHoldChessOnPos((BoardData)(allData), (ChessBoardData)(item2), (holdInfoBackUp.pos.x), (holdInfoBackUp.pos.y), (default), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)) ? 0 : 18);
											continue;
											IL_09f6:
											num = ((num4 <= Mathf.Max((vector2_Int.x), (vector2_Int.y))) ? 17 : 2);
											continue;
											IL_08b7:
											if ((tuple.Item2) == (chess.pos))
											{
												num = 3;
												continue;
											}
											goto IL_0ac1;
											continue;
											end_IL_07dc:
											break;
										}
										num3 += 1;
										goto IL_0d16;
										IL_0aac:
										num3 += 1;
										goto IL_0d16;
										IL_0d2f:
										num3 = ExprUtility.Add((num3), (1));
										goto IL_0d16;
										IL_0be2:
										bool flag = (byte)(0) != 0;
										List<Vector2_Int>.Enumerator enumerator = list2.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0c16:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator.MoveNext())
														{
															goto end_IL_0c01;
														}
														num = 2;
														continue;
													case 0:
														list.RemoveAt(num3);
														flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
														goto end_IL_0c01;
													}
													Vector2_Int current = enumerator.Current;
													if (((SkillBoard)(this)).TryHoldChessOnPos((BoardData)(allData), (ChessBoardData)(item2), (item4.x + current.x), (ExprUtility.Add((item4.y), (current.y))), (default), (((byte)(0))) != 0))
													{
														num = 0;
														continue;
													}
													goto IL_0c16;
													continue;
													end_IL_0c01:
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
											goto IL_0cf8;
										}
										goto IL_0d16;
										IL_0d16:
										num = 2;
										goto IL_0cf8;
										IL_0a47:
										list.RemoveAt(num3);
										goto IL_0d16;
										IL_0b12:
										list.RemoveAt(num3);
										goto IL_0d16;
										IL_0d50:
										num = 0;
										goto IL_0cf8;
										IL_0cf8:
										switch (num)
										{
										case 2:
											break;
										default:
											goto IL_0d2f;
										case 0:
										{
											List<(ChessBoardData, Vector2_Int, int)>.Enumerator enumerator2 = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0d7c:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_0d6b;
														}
														ChessBoardData item5 = enumerator2.Current.Item1;
														cfg.Board.ECellType eCellType = ((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((item5.info.id)))).Type;
														eCellType = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)eCellType));
														allData.backUpChessList[eCellType].Add(item5.info);
														goto IL_0d7c;
														continue;
														end_IL_0d6b:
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
											num = 1;
											while (true)
											{
												int idx2;
												switch (num)
												{
												default:
													if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
													{
														num = 0;
														break;
													}
													goto IL_100b;
												case 0:
													if (chess.idx == 0)
													{
														num = 2;
														break;
													}
													goto IL_100b;
												case 2:
													{
														((HashSet<int>)(idxList)).Clear();
														List<ChessBoardData>.Enumerator enumerator3 = allData.ChessData.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0f0c:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 1:
																		if (current2 != chess)
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	case 0:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_0ed5;
																		}
																		num = 3;
																		continue;
																	case 2:
																		((HashSet<int>)(idxList)).Add((current2.idx));
																		break;
																	default:
																		current2 = enumerator3.Current;
																		if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((current2.info.id)))).Type)) == (cfg.Board.ECellType)(1))
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	}
																	goto IL_0f0c;
																	continue;
																	end_IL_0ed5:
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
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														num = 0;
														goto IL_0fd6;
													}
													IL_0fd6:
													while (true)
													{
														switch (num)
														{
														default:
															num5 = 1;
															goto IL_1014;
														case 2:
															num5 = ExprUtility.Add((num5), (1));
															goto IL_1014;
														case 3:
															break;
														case 4:
															num = ((!((HashSet<int>)(idxList)).Contains((num5))) ? 3 : 2);
															continue;
														case 1:
															{
																return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
															}
															IL_1014:
															num = 4;
															continue;
														}
														break;
													}
													idx2 = num5;
													TraceRt.ViewDirect((281339002));
													chess.idx = idx2;
													goto IL_100b;
													IL_100b:
													num = 1;
													goto IL_0fd6;
												}
											}
										}
										}
										if (num3 < list.Count)
										{
											num = 8;
											goto IL_07dc;
										}
										goto IL_0d50;
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								IL_0575:
								num = 29;
								break;
								IL_03d6:
								num = 16;
								break;
								IL_03b6:
								num = 4;
								break;
								IL_0212:
								num = 23;
								break;
								IL_0663:
								num = 5;
								break;
								IL_033c:
								num = 30;
								break;
								IL_02b3:
								if (!flag2)
								{
									num = 25;
									break;
								}
								goto IL_0642;
								IL_0486:
								num = 8;
								break;
								IL_0735:
								if (!flag2)
								{
									num = 7;
									break;
								}
								goto IL_0642;
								IL_0642:
								num = (flag2 ? 2 : 17);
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
				}
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		public unsafe bool TryHoldChessOnPos(ChessPiece chess, int x, int y, bool CanSwitch = true)
		{
			int num = 0;
			List<(ChessPiece, Vector2_Int, int)> list = default;
			int num10 = default;
			int num9 = default;
			int num4 = default;
			int num5 = default;
			ChessPiece current = default;
			bool flag = default;
			CellData cellData = default;
			List<Vector2_Int> list2 = default;
			ChessPiece current2 = default;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			ChessPiece chessPiece = default;
			(ChessPiece, Vector2_Int, int) tuple = default;
			Vector2_Int vector2_Int = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (x >= 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (y >= 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (ExprUtility.Subtract((ExprUtility.Add((x), (((ChessPiece)(chess)).Size.x))), (1)) < ((SkillBoard)(this)).Size.x)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (y + ((ChessPiece)(chess)).Size.y - ExprUtility.Xor((-2097817526), (-2097817525)) < ((SkillBoard)(this)).Size.y)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
				{
					bNotFreshChess = (byte)(1) != 0;
					int num2 = Data[x].elements[y].group;
					VGame.Core.Pool.PooledObject<List<(ChessPiece, Vector2_Int, int)>> pooledObject = VGame.Core.Pool.ListPool<(ChessPiece, Vector2_Int, int)>.Get(out *(List<(ChessPiece, Vector2_Int, int)>*)((UIntPtr)(&list)));
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 8:
								num = ((num10 < x + ((ChessPiece)(chess)).Size.x) ? 0 : 3);
								break;
							case 6:
								num = (BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num10), (num9), (cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType), (num2)) ? 7 : 5);
								break;
							case 5:
								bNotFreshChess = (byte)(0) != 0;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							default:
								num10 = x;
								goto IL_0282;
							case 1:
								num = ((num9 >= y + ((ChessPiece)(chess)).Size.y) ? 2 : 6);
								break;
							case 2:
								num10 += 1;
								goto IL_0282;
							case 0:
								num9 = y;
								goto IL_0247;
							case 7:
								num9 += 1;
								goto IL_0247;
							case 3:
								{
									int num3 = ExprUtility.Multiply((-1691519837), (0));
									List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0441:
											num = 8;
											while (true)
											{
												switch (num)
												{
												case 3:
													num4 = x;
													goto IL_0608;
												case 7:
													if (num5 >= y + ((ChessPiece)(chess)).Size.y)
													{
														goto IL_04fa;
													}
													num = 4;
													continue;
												default:
													current = enumerator.Current;
													flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
													cellData = Data[((ChessPiece)(current)).Pos.x].elements[((ChessPiece)(current)).Pos.y];
													if (num2 != 0)
													{
														num = 5;
														continue;
													}
													goto IL_0494;
												case 14:
													num5 = y;
													goto IL_05ba;
												case 13:
													num4 += 1;
													goto IL_0608;
												case 12:
													if (num4 < x + ((ChessPiece)(chess)).Size.x)
													{
														num = 14;
														continue;
													}
													goto IL_033b;
												case 2:
													num5 = ExprUtility.Add((num5), (1));
													goto IL_05ba;
												case 9:
													return (byte)(0) != 0;
												case 8:
													if (!enumerator.MoveNext())
													{
														goto end_IL_02c8;
													}
													num = 10;
													continue;
												case 1:
													return (byte)(0) != 0;
												case 0:
													if (cellData.type == Data[x].elements[y].type)
													{
														num = (CanSwitch ? 15 : 9);
														continue;
													}
													goto IL_0494;
												case 15:
													list.Add((current, ((ChessPiece)(current)).Pos, ((ChessPiece)(current)).idx));
													flag = (byte)(1) != 0;
													goto IL_0494;
												case 11:
													num3 = ExprUtility.Add((num3), (1));
													break;
												case 5:
													if (num2 == cellData.group)
													{
														num = 0;
														continue;
													}
													goto IL_0494;
												case 6:
													list.Add((current, ((ChessPiece)(current)).Pos, ((ChessPiece)(current)).idx));
													flag = (byte)(1) != 0;
													goto IL_04fa;
												case 16:
													if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)(1))
													{
														num = 11;
														continue;
													}
													break;
												case 4:
													{
														if (((ChessPiece)(current)).IsHoldOnCell((num4), (num5)))
														{
															num = ((!CanSwitch) ? 1 : 6);
														}
														else
														{
															num = 2;
														}
														continue;
													}
													IL_05ba:
													num = 7;
													continue;
													IL_033b:
													if (!flag)
													{
														num = 16;
														continue;
													}
													break;
													IL_0494:
													if (!flag)
													{
														num = 3;
														continue;
													}
													goto IL_033b;
													IL_0608:
													num = 12;
													continue;
													IL_04fa:
													if (!flag)
													{
														num = 13;
														continue;
													}
													goto IL_033b;
												}
												goto IL_0441;
												continue;
												end_IL_02c8:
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
										case 0:
											bNotFreshChess = (byte)(0) != 0;
											return (byte)(0) != 0;
										case 3:
											if (num3 >= characterMaxNum)
											{
												num = 0;
												break;
											}
											goto IL_06a0;
										default:
											if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == (cfg.Board.ECellType)(1))
											{
												num = 3;
												break;
											}
											goto IL_06a0;
										case 2:
											{
												List<(ChessPiece, Vector2_Int, int)>.Enumerator enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_071f:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_070c;
																}
																num = 0;
																continue;
															}
															((SkillBoard)(this)).RemoveChess((ChessPiece)(enumerator2.Current.Item1));
															goto IL_071f;
															continue;
															end_IL_070c:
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
												switch (0)
												{
												default:
												{
													ChessHoldInfo holdInfo = chess.holdInfo;
													ChessList.Add(chess);
													chess.holdInfo.type = (EChessHoldType)(1);
													((ChessPiece)(chess)).Pos = (new Vector2_Int(x, y));
													VGame.Core.Pool.PooledObject<List<Vector2_Int>> pooledObject2 = VGame.Core.Pool.ListPool<Vector2_Int>.Get(out list2);
													try
													{
														if (CanSwitch)
														{
															num = 13;
															goto IL_07f9;
														}
														goto IL_0d6a;
														IL_0d3a:
														switch (num)
														{
														case 2:
															goto IL_0d73;
														case 1:
															enumerator2 = list.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_0dec:
																	num = 1;
																	while (true)
																	{
																		switch (num)
																		{
																		case 1:
																			if (!enumerator2.MoveNext())
																			{
																				goto end_IL_0dab;
																			}
																			num = 0;
																			continue;
																		}
																		((ChessPiece)(enumerator2.Current.Item1)).SetInBackUp((((byte)(0))) != 0);
																		goto IL_0dec;
																		continue;
																		end_IL_0dab:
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
															num = 0;
															while (true)
															{
																switch (num)
																{
																default:
																	if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == (cfg.Board.ECellType)(1))
																	{
																		num = 1;
																		break;
																	}
																	goto IL_1036;
																case 1:
																	if (((ChessPiece)(chess)).idx == 0)
																	{
																		num = 2;
																		break;
																	}
																	goto IL_1036;
																case 2:
																	{
																		((HashSet<int>)(idxList)).Clear();
																		enumerator = ChessList.GetEnumerator();
																		try
																		{
																			while (true)
																			{
																				IL_0f5e:
																				num = 0;
																				while (true)
																				{
																					switch (num)
																					{
																					default:
																						current2 = enumerator.Current;
																						if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current2)).CellType)) == (cfg.Board.ECellType)(1))
																						{
																							num = 2;
																							continue;
																						}
																						break;
																					case 2:
																						if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(chess))
																						{
																							num = 1;
																							continue;
																						}
																						break;
																					case 1:
																						((HashSet<int>)(idxList)).Add((((ChessPiece)(current2)).idx));
																						break;
																					case 0:
																						if (enumerator.MoveNext())
																						{
																							num = 3;
																							continue;
																						}
																						goto end_IL_0ec4;
																					}
																					goto IL_0f5e;
																					continue;
																					end_IL_0ec4:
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
																		num = 4;
																		goto IL_0fac;
																	}
																	IL_0fac:
																	while (true)
																	{
																		switch (num)
																		{
																		default:
																			num6 = 1;
																			goto IL_1000;
																		case 3:
																			num6 += 1;
																			goto IL_1000;
																		case 0:
																			num = (((HashSet<int>)(idxList)).Contains((num6)) ? 3 : 2);
																			continue;
																		case 2:
																			break;
																		case 1:
																			{
																				bNotFreshChess = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																				((SkillBoard)(this)).FreshChessData();
																				return (byte)(1) != 0;
																			}
																			IL_1000:
																			num = 0;
																			continue;
																		}
																		break;
																	}
																	((ChessPiece)(chess)).idx = (num6);
																	goto IL_1036;
																	IL_1036:
																	num = 1;
																	goto IL_0fac;
																}
															}
														}
														num7 = ExprUtility.Add((num7), (1));
														goto IL_0d88;
														IL_07f9:
														while (true)
														{
															switch (num)
															{
															case 11:
																break;
															case 19:
																goto IL_08c4;
															case 17:
																goto IL_0905;
															case 6:
																goto end_IL_07f9;
															case 10:
																goto IL_0945;
															case 18:
																goto IL_0952;
															case 20:
															{
																Vector2_Int item2 = new Vector2_Int(0, num8);
																list2.Add(item2);
																item2.y *= -1;
																list2.Add(item2);
																goto IL_09a7;
															}
															case 4:
																goto IL_09ef;
															default:
																goto IL_0a12;
															case 12:
																num8 = ExprUtility.Xor((-2097817526), (-2097817525));
																goto IL_0ab0;
															case 0:
																((ChessPiece)(chess)).idx = (((ChessPiece)(chessPiece)).idx);
																goto IL_09e3;
															case 9:
																goto IL_0a76;
															case 16:
																num8 += 1;
																goto IL_0ab0;
															case 8:
																if (num8 <= ((ChessPiece)(chessPiece)).Size.x)
																{
																	num = 15;
																	continue;
																}
																goto IL_08ac;
															case 7:
																chessPiece.star = 0;
																((ChessSlot)(holdInfo.slot)).AddChess((ChessPiece)(chessPiece), (((byte)(0))) != 0);
																if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) != (cfg.Board.ECellType)(1))
																{
																	num = 3;
																	continue;
																}
																goto IL_09d7;
															case 15:
															{
																Vector2_Int item = new Vector2_Int(num8, 0);
																list2.Add(item);
																item.x = ExprUtility.Multiply((item.x), (-1));
																list2.Add(item);
																goto IL_08ac;
															}
															case 5:
																goto IL_0bbd;
															case 3:
																if (((ChessPiece)(chess)).CellType == (cfg.Board.ECellType)2)
																{
																	goto IL_09d7;
																}
																goto IL_09e3;
															case 14:
																goto IL_0bf2;
															case 2:
																if (num8 <= ((ChessPiece)(chessPiece)).Size.y)
																{
																	num = 20;
																	continue;
																}
																goto IL_09a7;
															case 1:
																goto IL_0c30;
																IL_0ab0:
																num = 19;
																continue;
																IL_09d7:
																num = 0;
																continue;
																IL_09a7:
																num = 8;
																continue;
																IL_08ac:
																num = 16;
																continue;
																IL_09e3:
																num = 10;
																continue;
															}
															tuple = list[num7];
															(chessPiece, vector2_Int, _) = tuple;
															if ((((ChessPiece)(chessPiece)).Size) == (((ChessPiece)(chess)).Size))
															{
																num = 4;
																continue;
															}
															goto IL_0bb1;
															IL_0bbd:
															num = ((UnityEngine.Object)(holdInfo.slot) ? 17 : 9);
															continue;
															IL_0905:
															num = ((holdInfo.slot.type != EChessSlotType.BackUp) ? 6 : 7);
															continue;
															IL_0bb1:
															num = 12;
															continue;
															IL_0a76:
															num = (((SkillBoard)(this)).TryHoldChessOnPos((ChessPiece)(chessPiece), (holdInfo.pos.x), (holdInfo.pos.y), (((byte)(0))) != 0) ? 18 : 14);
															continue;
															IL_09ef:
															if ((tuple.Item2) == (((ChessPiece)(chess)).Pos))
															{
																num = 5;
																continue;
															}
															goto IL_0bb1;
															IL_08c4:
															num = ((num8 <= Mathf.Max((((ChessPiece)(chessPiece)).Size.x), (((ChessPiece)(chessPiece)).Size.y))) ? 2 : 1);
															continue;
															end_IL_07f9:
															break;
														}
														num7 += 1;
														goto IL_0d88;
														IL_0a12:
														num7 = 0;
														goto IL_0d88;
														IL_0c30:
														bool flag2 = (byte)(0) != 0;
														List<Vector2_Int>.Enumerator enumerator3 = list2.GetEnumerator();
														try
														{
															while (true)
															{
																IL_0cf8:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_0c4f;
																		}
																		num = 2;
																		continue;
																	case 1:
																		list.RemoveAt(num7);
																		flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																		goto end_IL_0c4f;
																	}
																	Vector2_Int current3 = enumerator3.Current;
																	if (((SkillBoard)(this)).TryHoldChessOnPos((ChessPiece)(chessPiece), (ExprUtility.Add((vector2_Int.x), (current3.x))), (vector2_Int.y + current3.y), (((byte)(0))) != 0))
																	{
																		num = 1;
																		continue;
																	}
																	goto IL_0cf8;
																	continue;
																	end_IL_0c4f:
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
																((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														if (!flag2)
														{
															num = 0;
															goto IL_0d3a;
														}
														goto IL_0d88;
														IL_0945:
														list.RemoveAt(num7);
														goto IL_0d88;
														IL_0952:
														list.RemoveAt(num7);
														goto IL_0d88;
														IL_0d88:
														num = 2;
														goto IL_0d3a;
														IL_0d6a:
														num = 1;
														goto IL_0d3a;
														IL_0bf2:
														num7 += 1;
														goto IL_0d88;
														IL_0d73:
														if (num7 < list.Count)
														{
															num = 11;
															goto IL_07f9;
														}
														goto IL_0d6a;
													}
													finally
													{
														switch (0)
														{
														default:
															((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
												}
												}
											}
											IL_06a0:
											num = 2;
											break;
										}
									}
								}
								IL_0282:
								num = 8;
								break;
								IL_0247:
								num = 1;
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
				}
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		public unsafe bool IsInShopArea(ChessPiece chess, RectTransform m_CanvasRectTransform)
		{
			int num = 2;
			Vector2 vector5 = default;
			Vector2 vector = default;
			Vector2 vector4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(ShopArea) != (UnityEngine.Object)(null) ? 0 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return ((!(vector5.y >= vector.y)) ? 1 : 0) == 0;
				case 6:
					if (vector5.x >= vector.x)
					{
						num = 4;
						break;
					}
					goto IL_01e1;
				case 1:
					if (vector4.y <= vector.y)
					{
						num = 6;
						break;
					}
					goto IL_01e1;
				case 0:
				{
					vector = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((Graphic)(chess)).rectTransform)).position)));
					Vector2 vector2 = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(ShopArea)).position)));
					Rect rect = ((RectTransform)(ShopArea)).rect;
					Vector2 vector3 = ((Rect*)((nint)(&rect)))->size;
					vector4 = (vector2) - (new Vector2(ExprUtility.Multiply((vector3.x), (((RectTransform)(ShopArea)).pivot.x)), vector3.y * ((RectTransform)(ShopArea)).pivot.y));
					vector5 = (vector2) + (new Vector2(ExprUtility.Multiply((vector3.x), (1908845755 - ((RectTransform)(ShopArea)).pivot.x)), vector3.y * (1908845755 - ((RectTransform)(ShopArea)).pivot.y)));
					if (vector4.x <= vector.x)
					{
						num = 1;
						break;
					}
					goto IL_01e1;
				}
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01e1:
					num = 5;
					break;
				}
			}
		}

		public unsafe bool IsOutOfBoard(ChessPiece chess, RectTransform m_CanvasRectTransform)
		{
			Vector2_Int vector2_Int = default;
			return ((SkillBoard)(this)).IsOutOfBoard((ChessPiece)(chess), (RectTransform)(m_CanvasRectTransform), out vector2_Int);
		}

		internal bool IsOutOfBoard(ChessPiece chess, RectTransform m_CanvasRectTransform, out Vector2_Int pos)
		{
						goto __obf_state_64_default;
			__obf_state_64_1:
				if (ExprUtility.Add((pos.x), (((ChessPiece)(chess)).Size.x)) - (1) < ((SkillBoard)(this)).Size.x)
				{
					goto __obf_state_64_0;
				}
				goto IL_0115;
			__obf_state_64_0:
				return ((ExprUtility.Add((pos.y), (((ChessPiece)(chess)).Size.y)) - (1) < ((SkillBoard)(this)).Size.y) ? 1 : 0) == 0;
			__obf_state_64_4:
				if (pos.y >= 0)
				{
					goto __obf_state_64_1;
				}
				goto IL_0115;
			__obf_state_64_default:
				pos = ((SkillBoard)(this)).GetHoldChessPos((ChessPiece)(chess), (RectTransform)(m_CanvasRectTransform));
				if (pos.x >= 0)
				{
					goto __obf_state_64_4;
				}
				goto IL_0115;
			__obf_state_64_3:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0115:
				goto __obf_state_64_3;


		}

		public Vector2_Int GetHoldChessPos(ChessPiece chess, RectTransform m_CanvasRectTransform)
		{
			Vector2 vector = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((Graphic)(chess)).rectTransform)).position)));
			Vector2 vector2 = ((RectTransform)(((Graphic)(chess)).rectTransform)).sizeDelta;
			Vector2 vector3 = (vector) - (new Vector2(vector2.x * ((RectTransform)(((Graphic)(chess)).rectTransform)).pivot.x, 943836882 * vector2.y * (1908845755 - ((RectTransform)(((Graphic)(chess)).rectTransform)).pivot.y)));
			Vector2 vector4 = (Vector2)(((Transform)(m_CanvasRectTransform)).InverseTransformPoint((((Transform)(((GameObject)(FeatureChessRoot)).transform)).position)));
			(vector4) + (new Vector2(CellSize.x * (float)((SkillBoard)(this)).Size.x, ExprUtility.Multiply((CellSize.y), (((SkillBoard)(this)).Size.y))));
			Vector2 vector5 = (vector3) - (vector4);
			return new Vector2_Int(y: Mathf.RoundToInt((vector5.x / CellSize.x)), x: Mathf.RoundToInt((vector5.y * 943836882 / CellSize.y)));
		}

		public bool TryHoldChess(ChessPiece chess, Vector2_Int pos)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 3:
					num3 = num2;
					((SkillBoard)(this)).SetForceSetPos((((byte)(0))) != 0, (default));
					goto IL_0161;
				case 6:
					bInHolding = (byte)(1) != 0;
					num3 = (((SkillBoard)(this)).TryHoldChessOnPos((ChessPiece)(chess), (pos.x), (pos.y), (((byte)(1))) != 0) ? 1 : 0);
					bInHolding = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (num3 != 0)
					{
						num2 = num3;
						num = 5;
						break;
					}
					goto IL_0161;
				case 5:
				{
					num3 = num2;
					TeamSaveData parent = boardData.parent;
					ChessSaveInfo chessSaveInfo = ((ChessPiece)(chess)).confInfo;
					TraceRt.ViewEnter((170746785));
					((TeamSaveData)(parent)).AddChess((chessSaveInfo));
					TraceRt.ViewExit();
					if (bForceSet)
					{
						num2 = num3;
						num = 3;
						break;
					}
					goto IL_0161;
				}
				case 0:
					if ((pos) != (ForceSetPos))
					{
						num = 2;
						break;
					}
					goto IL_00b7;
				default:
					if (bForceSet)
					{
						num = 0;
						break;
					}
					goto IL_00b7;
				case 1:
					{
						return (byte)num2 != 0;
					}
					IL_00b7:
					num = 6;
					break;
					IL_0161:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public unsafe void TryGetHoldResult(ChessPiece chess, Vector2_Int pos)
		{
			int num = 0;
			TeamPresetComponent teamPresetComponent = default;
			bool flag;
			bool flag2 = default;
			bool obj = default;
			Action<bool> action = default;
			List<cfg.Board.ECellBuff> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					TeamPresetComponent teamPresetComponent2 = teamPresetComponent;
					BattleBuildConf battleBuildConf = curBattleConf_BackUp;
					BoardData boardData = boardData_BackUp;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = extraBuildData;
					List<ChessBuildResult> list3 = chessBuildResults;
					TraceRt.ViewEnter((63278827));
					BattleAPI.BuildBoardData((TeamPresetComponent)(teamPresetComponent2), (BattleBuildConf)(battleBuildConf), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (List<ChessBuildResult>)(list3));
					TraceRt.ViewExit();
					flag = (byte)(0) != 0;
					if (flag2)
					{
						num = 5;
						continue;
					}
					break;
				}
				case 4:
				{
					bInHolding = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					BoardData boardData2 = boardData_BackUp;
					BoardData boardData3 = this.boardData;
					TraceRt.ViewEnter((ExprUtility.Multiply((1029135479), (1040631419))));
					((BoardData)(boardData2)).DeepCopy((BoardData)(boardData3));
					TraceRt.ViewExit();
					ChessBoardData chessBoardData = new ChessBoardData(((ChessPiece)(chess)).confInfo, pos, ((ChessPiece)(chess)).idx);
					flag2 = ((SkillBoard)(this)).TryHoldChessOnPos((BoardData)(boardData_BackUp), (ChessBoardData)(chessBoardData), (pos.x), (pos.y), (chess.holdInfo), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, out obj);
					Action<bool> action2 = this.m_CharacterLimitPreviewChanged;
					if (action2 == null)
					{
						action = action2;
						num = 3;
					}
					else
					{
						action = action2;
						num = 1;
					}
					continue;
				}
				case 3:
					num = 2;
					continue;
				case 1:
					action(obj);
					goto case 3;
				default:
					if (!((ChessPiece)(chess)).CanOnStage)
					{
						return;
					}
					num = 4;
					continue;
				case 5:
				{
					VGame.Core.Pool.PooledObject<List<cfg.Board.ECellBuff>> pooledObject = VGame.Core.Pool.ListPool<cfg.Board.ECellBuff>.Get(out list);
					try
					{
						switch (0)
						{
						default:
						{
							DetailBoard boardEntity = teamPresetComponent.boardEntity;
							List<cfg.Board.ECellBuff> list2 = list;
							Vector2_Int vector2_Int = pos;
							Vector2_Int vector2_Int2 = ((ChessPiece)(chess)).Size;
							TraceRt.ViewEnter((325350261));
							BattleAPI.GetCellBuffInRange((DetailBoard)(boardEntity), (List<cfg.Board.ECellBuff>)(list2), (vector2_Int), (vector2_Int2));
							TraceRt.ViewExit();
							flag = list.Count > ExprUtility.Multiply((-1691519837), (0));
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
			if (flag2)
			{
				num = 31;
				goto IL_027b;
			}
			goto IL_0529;
			IL_0529:
			num = 25;
			goto IL_027b;
			IL_027b:
			int num4 = default;
			int num3 = default;
			int num10 = default;
			int num11 = default;
			ChessPiece chessPiece2 = default;
			bool flag6 = default;
			int num8 = default;
			int num14 = default;
			int num5 = default;
			int num9 = default;
			int num15 = default;
			bool flag3 = default;
			ChessPiece chessPiece = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				int num12;
				int num6;
				int num7;
				int num16;
				ChessPiece chessPiece3;
				int num13;
				object obj3;
				switch (num)
				{
				case 33:
					num12 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_096f;
				case 7:
					chessBuildResults.RemoveAt(num4);
					goto IL_06e1;
				case 17:
					num6 = chess.star;
					goto IL_0953;
				case 5:
					num7 = ChessList[num3].star;
					goto IL_0961;
				case 20:
					((GameObject)(((GameObject)(MoveAreaRoot)).gameObject)).SetActive((((byte)(1))) != 0);
					((ChessArea)(MoveArea)).FreshCore((pos), (((ChessPiece)(chess)).Size), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_04da;
				case 30:
					if ((((ChessPiece)(ChessList[num3])).Pos) == (pos))
					{
						num = 23;
						continue;
					}
					goto IL_048a;
				case 28:
					num = ((pos.x < ExprUtility.Multiply((-1691519837), (0))) ? 19 : 20);
					continue;
				case 22:
					num = ((chessBuildResults[num4].chess) == (((ChessPiece)(ChessList[num3])).confInfo) ? 15 : 10);
					continue;
				case 29:
				{
					bool flag4 = (byte)num10 != 0;
					bool flag5 = flag;
					if (!flag4)
					{
						num11 = (flag5 ? 1 : 0);
						chessPiece2 = chess;
						num = 1;
					}
					else
					{
						num11 = (flag5 ? 1 : 0);
						chessPiece2 = chess;
						num = 8;
					}
					continue;
				}
				case 21:
					if (num4 >= chessBuildResults.Count)
					{
						goto IL_06e1;
					}
					num = 22;
					continue;
				case 35:
					num16 = ((((ChessPiece)(chess)).CellType == (cfg.Board.ECellType)(0)) ? 1 : 0);
					goto IL_0945;
				case 8:
					chessPiece3 = chessPiece2;
					num13 = num11;
					obj3 = teamPresetComponent.boardEntity;
					goto IL_099d;
				case 26:
					bInHolding = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = (flag2 ? 11 : 33);
					continue;
				case 23:
					if (((ChessPiece)(ChessList[num3])).CellType == cfg.Board.ECellType.Feature)
					{
						num = 36;
						continue;
					}
					goto IL_048a;
				case 27:
					num3 += 1;
					goto IL_066e;
				case 25:
					num16 = 0;
					goto IL_0945;
				case 11:
					num = ((!bForceSet) ? 0 : 16);
					continue;
				case 18:
					if (num3 < ChessList.Count)
					{
						if (flag6)
						{
							num = 24;
							continue;
						}
						goto IL_048a;
					}
					num = 2;
					continue;
				case 12:
					num8 = num14;
					ChessList.Add(chess);
					num3 = 0;
					goto IL_066e;
				case 6:
					num5 = num9;
					if (num5 != chessBuildResults[num4].star)
					{
						num = 4;
						continue;
					}
					goto IL_05b8;
				case 10:
					num4 += 1;
					goto IL_05f8;
				case 9:
					num8 = ChessList[num3].star;
					((ChessPiece)(ChessList[num3])).SetStarDelta((((byte)(0))) != 0, (0));
					goto IL_0756;
				case 19:
					((GameObject)(((GameObject)(MoveAreaRoot)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_04da;
				case 36:
					if ((((ChessPiece)(ChessList[num3])).Size) == (((ChessPiece)(chess)).Size))
					{
						num = 9;
						continue;
					}
					goto IL_048a;
				case 3:
					flag6 = (byte)num15 != 0;
					num = ((!flag6) ? 17 : 14);
					continue;
				case 24:
					if ((UnityEngine.Object)(ChessList[num3]) != (UnityEngine.Object)(chess))
					{
						num = 30;
						continue;
					}
					goto IL_048a;
				case 1:
					chessPiece3 = chessPiece2;
					num13 = num11;
					obj3 = null;
					goto IL_099d;
				case 2:
					ChessList.Remove(chess);
					((UnityEvent<int>)(((SkillBoard)(this)).OnStarChanged)).Invoke((curBattleConf_BackUp.TotalStar - curBattleConf.TotalStar));
					if ((UnityEngine.Object)(MoveArea))
					{
						num = 28;
						continue;
					}
					goto IL_04da;
				case 13:
					flag3 = (byte)(0) != 0;
					num4 = 0;
					goto IL_05f8;
				case 0:
					num12 = 1;
					goto IL_096f;
				case 16:
					num12 = ((pos) == (ForceSetPos) ? 1 : 0);
					goto IL_096f;
				case 34:
					((ChessPiece)(ChessList[num3])).SetStarDelta((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0));
					goto IL_0756;
				case 15:
					if (!(UnityEngine.Object)(ChessList[num3]) == (UnityEngine.Object)(chess))
					{
						num = 5;
						continue;
					}
					num7 = num8;
					goto IL_0961;
				case 14:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0953;
				case 4:
					((ChessPiece)(ChessList[num3])).SetStarDelta((((byte)(1))) != 0, (chessBuildResults[num4].star), (num5));
					flag3 = (byte)(1) != 0;
					goto IL_05b8;
				case 32:
					{
						((ChessPiece)(chessPiece)).RefreshDragFeatureTips((((byte)num2)) != 0, (DetailBoard)(obj2), (pos));
						return;
					}
					IL_0961:
					num9 = num7;
					num = 6;
					continue;
					IL_0953:
					num14 = num6;
					num = 12;
					continue;
					IL_06e1:
					if (!flag3)
					{
						num = 34;
						continue;
					}
					goto IL_0756;
					IL_05f8:
					num = 21;
					continue;
					IL_05b8:
					num = 7;
					continue;
					IL_096f:
					num10 = num12;
					num = 29;
					continue;
					IL_0756:
					num = 27;
					continue;
					IL_048a:
					num = 13;
					continue;
					IL_066e:
					num = 18;
					continue;
					IL_04da:
					num = 26;
					continue;
					IL_099d:
					obj2 = obj3;
					num2 = num13;
					chessPiece = chessPiece3;
					num = 32;
					continue;
					IL_0945:
					num15 = num16;
					num = 3;
					continue;
				}
				if (!(UnityEngine.Object)(chess.holdInfo.slot))
				{
					break;
				}
				num = 35;
			}
			goto IL_0529;
		}

		public void RemoveChess(ChessPiece chess)
		{
			int num2 = default;
						goto __obf_state_65_default;
			__obf_state_65_default:
				num2 = ChessList.Count - (1);
				goto IL_01b8;
			__obf_state_65_10:
				ChessList.RemoveAt(num2);
				chess.holdInfo.type = (EChessHoldType)ExprUtility.Multiply((-1691519837), (0));
				if (!bInEdite)
				{
					goto __obf_state_65_0;
				}
				goto IL_0166;
			__obf_state_65_0:
				if (!bNotFreshChess)
				{
					goto __obf_state_65_4;
				}
				goto IL_0166;
			__obf_state_65_1:
				if (!bExiting)
				{
					goto __obf_state_65_9;
				}
				return;
			__obf_state_65_3:
				if ((UnityEngine.Object)(ChessList[num2]) == (UnityEngine.Object)(chess))
				{
					goto IL_012a;
				}
				goto __obf_state_65_2;
			__obf_state_65_6:
				if (!(UnityEngine.Object)(ChessList[num2]) == (UnityEngine.Object)(null))
				{
					goto __obf_state_65_3;
				}
				goto IL_012a;
			__obf_state_65_9:
				((SkillBoard)(this)).FreshChessData();
				return;
			__obf_state_65_7:
				if (num2 < ExprUtility.Multiply((-1691519837), (0)))
				{
					goto IL_0166;
				}
				goto __obf_state_65_6;
			__obf_state_65_4:
				((ChessPiece)(chess)).ResetState();
				goto IL_0166;
			__obf_state_65_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_01b8;
			__obf_state_65_8:
				{
					((ChessPiece)(chess)).ClearPos();
					if (bNotFreshChess)
					{
						return;
					}
					goto __obf_state_65_1;
				}
			IL_012a:
				goto __obf_state_65_10;
			IL_01b8:
				goto __obf_state_65_7;
			IL_0166:
				goto __obf_state_65_8;


		}

		public void FreshCharacterChessIdx(Dictionary<int, int> idxDic)
		{
			int key = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					key = ((ChessPiece)(ChessList[num2])).confID;
					if (idxDic.ContainsKey(key))
					{
						num = 5;
						break;
					}
					goto IL_00bc;
				case 4:
					num = ((num2 >= ChessList.Count) ? 6 : 2);
					break;
				case 2:
					if (!((ChessPiece)(ChessList[num2])).bCustom)
					{
						num = 0;
						break;
					}
					goto IL_00bc;
				case 5:
					ChessList[num2]._idx = idxDic[key];
					((ChessPiece)(ChessList[num2])).FreshColor();
					goto IL_00bc;
				default:
					num2 = 0;
					goto IL_006a;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				case 6:
					{
						((SkillBoard)(this)).FreshChessData();
						return;
					}
					IL_006a:
					num = 4;
					break;
					IL_00bc:
					num = 3;
					break;
				}
			}
		}

		public void SetChessIdx(ChessPiece chess, int newIdx, int oldIdx)
		{
			int num = ((newIdx != 0) ? 9 : 6);
			int num2 = default;
			cfg.Board.CChess cChess = default;
						goto __obf_state_66_1;
			__obf_state_66_default:
				chess._idx = 0;
				goto IL_0216;
			__obf_state_66_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_005d;
			__obf_state_66_3:
				if (((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(ChessList[num2])).confInfo.id)))).Type == ((cfg.Board.CChess)(cChess)).Type)
				{
					goto __obf_state_66_7;
				}
				goto IL_00d8;
			__obf_state_66_5:
				if (num2 < ChessList.Count)
				{
					goto __obf_state_66_1;
				}
				goto IL_0216;
			__obf_state_66_9:
				cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(chess)).confInfo.id));
				if (cChess != null)
				{
					goto __obf_state_66_10;
				}
				goto IL_0216;
			__obf_state_66_4:
				if ((UnityEngine.Object)(ChessList[num2]) != (UnityEngine.Object)(chess))
				{
					goto __obf_state_66_8;
				}
				goto IL_00d8;
			__obf_state_66_1:
				if (!((ChessPiece)(ChessList[num2])).bCustom)
				{
					goto __obf_state_66_4;
				}
				goto IL_00d8;
			__obf_state_66_7:
				ChessList[num2]._idx = oldIdx;
				((ChessPiece)(ChessList[num2])).FreshColor();
				goto IL_00d8;
			__obf_state_66_8:
				if (ChessList[num2]._idx == newIdx)
				{
					goto __obf_state_66_3;
				}
				goto IL_00d8;
			__obf_state_66_10:
				chess._idx = newIdx;
				num2 = 0;
				goto IL_005d;
			__obf_state_66_2:
				{
					((ChessPiece)(chess)).FreshColor();
					return;
				}
			IL_0216:
				goto __obf_state_66_2;
			IL_00d8:
				goto __obf_state_66_0;
			IL_005d:
				goto __obf_state_66_5;


		}

		public unsafe void FreshAllCharacterIdx()
		{
			switch (0)
			{
			default:
			{
				List<Vector2_Int> list = default;
				VGame.Core.Pool.PooledObject<List<Vector2_Int>> pooledObject = VGame.Core.Pool.ListPool<Vector2_Int>.Get(out list);
				try
				{
					int num = 8;
					int num2 = default;
					List<Vector2_Int> list3 = default;
					int num3 = default;
					Comparison<Vector2_Int> comparison2 = default;
					int num4 = default;
					while (true)
					{
						List<Vector2_Int> list2;
						Comparison<Vector2_Int> comparison;
						switch (num)
						{
						case 4:
							list.Add(new Vector2_Int(((ChessPiece)(ChessList[num2])).idx, num2));
							goto IL_014a;
						case 1:
							list2 = list3;
							comparison = (<>c.<>9__208_0 = (Vector2_Int a, Vector2_Int b) => a.x.CompareTo(b.x));
							break;
						default:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0156;
						case 2:
							if (!((ChessPiece)(ChessList[num2])).bCustom)
							{
								num = 5;
								continue;
							}
							goto IL_014a;
						case 7:
							if (num3 < list.Count)
							{
								num = 6;
								continue;
							}
							return;
						case 0:
							list3.Sort(comparison2);
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							num3 = 0;
							goto IL_0078;
						case 6:
							((ChessPiece)(ChessList[list[num3].y])).idx = (num4);
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							num3 += 1;
							goto IL_0078;
						case 5:
							if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(ChessList[num2])).CellType)) == (cfg.Board.ECellType)(1))
							{
								num = 4;
								continue;
							}
							goto IL_014a;
						case 10:
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_0156;
						case 3:
							list2 = list;
							comparison = <>c.<>9__208_0;
							if (comparison == null)
							{
								comparison2 = comparison;
								list3 = list2;
								num = 1;
								continue;
							}
							break;
						case 9:
							{
								num = ((num2 >= ChessList.Count) ? 3 : 2);
								continue;
							}
							IL_014a:
							num = 10;
							continue;
							IL_0156:
							num = 9;
							continue;
							IL_0078:
							num = 7;
							continue;
						}
						comparison2 = comparison;
						list3 = list2;
						num = 0;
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
			}
			}
		}

		public void FreshChessData()
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!((ChessPiece)(ChessList[num2])).bCustom)
					{
						num = 5;
						break;
					}
					goto IL_0286;
				case 0:
					ChessList.RemoveAt(num3);
					goto IL_0291;
				case 5:
				{
					ChessBoardData chessBoardData = new ChessBoardData();
					chessBoardData.pos = ((ChessPiece)(ChessList[num2])).Pos;
					chessBoardData.info = ((ChessPiece)(ChessList[num2])).confInfo;
					chessBoardData.idx = ((ChessPiece)(ChessList[num2])).idx;
					ChessData.Add(chessBoardData);
					goto IL_0286;
				}
				case 6:
					((SkillBoard)(this)).FreshLinkCore((((byte)(1))) != 0);
					if (!bInEdite)
					{
						num = 11;
						break;
					}
					return;
				case 9:
					if ((UnityEngine.Object)(ChessList[num3]) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0291;
				case 11:
					((SkillBoard)(this)).RebuildBoard((((byte)(1))) != 0);
					return;
				case 13:
					ChessData.Clear();
					num3 = ExprUtility.Subtract((ChessList.Count), (1));
					goto IL_0071;
				case 10:
					num = ((num3 >= ExprUtility.Multiply((-1691519837), (0))) ? 9 : 2);
					break;
				case 2:
					num2 = 0;
					goto IL_0049;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0049;
				case 3:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_0071;
				case 12:
					num = ((num2 < ChessList.Count) ? 4 : 6);
					break;
				default:
					if (!bNotFreshChess)
					{
						num = 7;
						break;
					}
					return;
				case 7:
					{
						if (!bInHolding)
						{
							num = 13;
							break;
						}
						return;
					}
					IL_0286:
					num = 8;
					break;
					IL_0049:
					num = 12;
					break;
					IL_0291:
					num = 3;
					break;
					IL_0071:
					num = 10;
					break;
				}
			}
		}

		public unsafe void FreshChessState(List<ChessBuildResult> chessBuildResults, bool bShowChangeAnime)
		{
			switch (0)
			{
			default:
			{
				List<ChessBuildResult> list = default;
				VGame.Core.Pool.PooledObject<List<ChessBuildResult>> pooledObject = VGame.Core.Pool.ListPool<ChessBuildResult>.Get(out list);
				try
				{
					int num = 17;
					int num4 = default;
					int num2 = default;
					int num5 = default;
					int num3 = default;
					while (true)
					{
						int num6;
						switch (num)
						{
						default:
							list.AddRange(chessBuildResults);
							num4 = 0;
							((UnityEvent<int>)(((SkillBoard)(this)).OnStarChanged)).Invoke((0));
							((GameObject)(((GameObject)(MoveAreaRoot)).gameObject)).SetActive((((byte)(0))) != 0);
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0103;
						case 10:
							if (num5 == (1))
							{
								num = 11;
								break;
							}
							goto IL_02a1;
						case 12:
							num6 = num5;
							if (num4 == 0)
							{
								num5 = num6;
								num = 13;
								break;
							}
							goto IL_0409;
						case 5:
							if (num2 >= ChessList.Count)
							{
								if (!bShowChangeAnime)
								{
									return;
								}
								num = 8;
							}
							else
							{
								num = 4;
							}
							break;
						case 15:
							num = ((list[num3].chess) == (((ChessPiece)(ChessList[num2])).confInfo) ? 6 : 16);
							break;
						case 13:
							num6 = num5;
							num4 = -1;
							goto IL_0409;
						case 9:
							if (num4 == -1)
							{
								num = 3;
								break;
							}
							return;
						case 6:
							((ChessPiece)(ChessList[num2])).RecordOldState();
							num6 = ((ChessPiece)(ChessList[num2])).SetState((list[num3].star), ((list[num3].bBuff ? ((byte)1) : ((byte)0))) != 0, ((bShowChangeAnime ? ((byte)1) : ((byte)0))) != 0);
							if (num6 == -1)
							{
								num5 = num6;
								num = 12;
								break;
							}
							goto IL_0409;
						case 16:
							num3 += 1;
							goto IL_02ad;
						case 7:
							num2 += 1;
							goto IL_0103;
						case 2:
							num4 = 1;
							goto IL_02a1;
						case 1:
							if (num3 >= list.Count)
							{
								goto IL_014b;
							}
							num = 15;
							break;
						case 11:
							if (num4 != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num = 2;
								break;
							}
							goto IL_02a1;
						case 14:
							list.RemoveAt(num3);
							goto IL_014b;
						case 8:
							num = ((num4 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 0);
							break;
						case 0:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30124), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							return;
						case 3:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((1723685366), (-1723655241))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							return;
						case 4:
							{
								((ChessPiece)(ChessList[num2])).SetStarDelta((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0));
								num3 = 0;
								goto IL_02ad;
							}
							IL_0409:
							num5 = num6;
							num = 10;
							break;
							IL_014b:
							num = 7;
							break;
							IL_02a1:
							num = 14;
							break;
							IL_02ad:
							num = 1;
							break;
							IL_0103:
							num = 5;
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
			}
			}
		}

		public void LoadData(string fileName)
		{
			int num = 0;
			BoardData boardData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((SkillBoard)(this)).LoadData((BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(null));
					return;
				case 1:
				{
					TraceRt.ViewEnter((419628791));
					BoardData boardData2 = BoardData.LoadData((string)(fileName));
					TraceRt.ViewExit();
					boardData = boardData2;
					break;
				}
				default:
					boardData = null;
					if (!string.IsNullOrEmpty(fileName) && boardData == null)
					{
						num = 1;
						continue;
					}
					break;
				}
				if (boardData != null)
				{
					num = 2;
					continue;
				}
				break;
			}
		}

		[AsyncStateMachine(typeof(<LoadData>d__214))]
		public unsafe ETTask LoadData(BoardData data, VGame.Battle.Model.TeamExtraBuildData extraData)
		{
			<LoadData>d__214 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.extraData = extraData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ChessSaveInfo GetBackUpChess(int idx)
		{
						goto __obf_state_67_default;
			__obf_state_67_default:
				if (backUpChessList.ContainsKey(EditeChessType))
				{
					goto __obf_state_67_1;
				}
				goto IL_0066;
			__obf_state_67_1:
				if (backUpChessList[EditeChessType].Count > idx)
				{
					goto __obf_state_67_2;
				}
				goto IL_0066;
			__obf_state_67_2:
				return backUpChessList[EditeChessType][idx];
			__obf_state_67_0:
				{
					return new ChessSaveInfo
					{
						id = -1,
						level = 0
					};
				}
			IL_0066:
				goto __obf_state_67_0;


		}

		public bool SetFreshBackUpLock(bool bValue)
		{
			int num = ((!bValue) ? 3 : 2);
						goto __obf_state_68_3;
			__obf_state_68_4:
				bLockFreshBackUp = 0;
				if (bDelayFreshBackUp)
				{
					goto __obf_state_68_1;
				}
				goto IL_0037;
			__obf_state_68_1:
				((SkillBoard)(this)).TryFreshBackUp();
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_68_default:
				bLockFreshBackUp += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0037;
			__obf_state_68_3:
				bLockFreshBackUp = ExprUtility.Subtract((bLockFreshBackUp), (1));
				if (bLockFreshBackUp <= 0)
				{
					goto __obf_state_68_4;
				}
				goto IL_0037;
			__obf_state_68_0:
				{
					return (byte)(1) != 0;
				}
			IL_0037:
				goto __obf_state_68_0;


		}

		public void TryFreshBackUp()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((bLockFreshBackUp > 0) ? 0 : 1);
					break;
				case 1:
					((UnityEngine.Events.UnityEvent)(m_OnBackUpChessFreshed)).Invoke();
					bDelayFreshBackUp = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 0:
					bDelayFreshBackUp = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			}
		}

		public void OnChessPointerDown(ChessPiece chess)
		{
			((UnityEvent<ChessPiece>)(((SkillBoard)(this)).OnChessPointerDownEvt)).Invoke((ChessPiece)(chess));
		}

		public void OnChessPointerUp()
		{
			((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).OnChessPointerUpEvt)).Invoke();
		}

		public void SwitchCharacterDetail()
		{
			switch (0)
			{
			}
			BShowCharacterDetail = (BShowCharacterDetail ? 1 : 0) == 0;
			((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).OnSwitchCharacterDetailEvt)).Invoke();
			List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0081:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_005c;
							}
							num = 1;
							continue;
						}
						((ChessPiece)(enumerator.Current)).FreshViewBtnTxt();
						goto IL_0081;
						continue;
						end_IL_005c:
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
			switch (0)
			{
			}
			((GameObject)(((GameObject)(FeatureCoverRoot)).gameObject)).SetActive(((BShowCharacterDetail ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetChessInBackUp(ChessSaveInfo chessInfo, bool bFirst)
		{
			int num = 3;
			cfg.Board.ECellType eCellType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					backUpChessList[eCellType].Insert(ExprUtility.Multiply((-1691519837), (0)), chessInfo);
					goto IL_0056;
				case 0:
					backUpChessList[eCellType].Add(chessInfo);
					goto IL_0056;
				default:
					eCellType = ((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id)))).Type;
					eCellType = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)eCellType));
					num = (bFirst ? 1 : 0);
					break;
				case 2:
					{
						TeamSaveData parent = boardData.parent;
						ChessSaveInfo chessSaveInfo = chessInfo;
						TraceRt.ViewEnter((201805270));
						((TeamSaveData)(parent)).AddChess((chessSaveInfo));
						TraceRt.ViewExit();
						((SkillBoard)(this)).TryFreshBackUp();
						return;
					}
					IL_0056:
					num = 2;
					break;
				}
			}
		}

		public bool HasChessNeedBuyOrSell()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((sellList.Count > 0) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
				{
					List<ChessSaveInfo>.Enumerator enumerator = boardData.parent.allChess.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ad:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0076;
									}
									num = 0;
									continue;
								case 1:
									return (byte)(1) != 0;
								}
								if (enumerator.Current.bCommodity)
								{
									num = 1;
									continue;
								}
								goto IL_00ad;
								continue;
								end_IL_0076:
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
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public void SetChessInBuy(ChessSaveInfo chessInfo)
		{
			buyList.Add(chessInfo);
			TeamSaveData parent = boardData.parent;
			TraceRt.ViewEnter((21607096));
			((TeamSaveData)(parent)).RemoveChess((chessInfo));
			TraceRt.ViewExit();
			((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).OnBuyChessFreshed)).Invoke();
		}

		public void SetChessInSell(ChessSaveInfo chessInfo)
		{
			sellList.Add(chessInfo);
			TeamSaveData parent = boardData.parent;
			TraceRt.ViewEnter((269352699));
			((TeamSaveData)(parent)).RemoveChess((chessInfo));
			TraceRt.ViewExit();
			((UnityEvent<bool>)(((SkillBoard)(this)).OnSellChessFreshed)).Invoke((((byte)(1))) != 0);
		}

		public int GetBackUpCnt()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return backUpChessList[EditeChessType].Count;
				case 1:
					return 0;
				}
				num = ((!backUpChessList.ContainsKey(EditeChessType)) ? 1 : 2);
			}
		}

		public void SetBackUpChessAtIdx(EChessSlotType slotType, int idx, ChessSaveInfo info)
		{
			int num = 12;
			cfg.Board.ECellType eCellType = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((buyList.Count <= idx) ? 7 : 11);
					break;
				case 5:
					num = ((sellList.Count > idx) ? 3 : 4);
					break;
				case 10:
					if (slotType == (EChessSlotType)2)
					{
						num = 5;
						break;
					}
					return;
				case 8:
					num = ((backUpChessList[EditeChessType].Count > idx) ? 0 : 1);
					break;
				case 3:
					sellList[idx] = info;
					return;
				case 4:
					sellList.Add(info);
					((UnityEvent<bool>)(((SkillBoard)(this)).OnSellChessFreshed)).Invoke((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 7:
					buyList.Add(info);
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).OnBuyChessFreshed)).Invoke();
					return;
				case 9:
					eCellType = ((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((info.id)))).Type;
					eCellType = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)eCellType));
					num = ((eCellType != EditeChessType) ? 6 : 8);
					break;
				case 6:
					((SkillBoard)(this)).RemoveBackUpChessAtIdx((EChessSlotType)((int)slotType), (idx), (((byte)(0))) != 0);
					backUpChessList[eCellType].Add(info);
					((SkillBoard)(this)).TryFreshBackUp();
					return;
				case 11:
					buyList[idx] = info;
					return;
				default:
					if (!((SkillBoard)(this)).bCanEdite)
					{
						return;
					}
					num = ((slotType != EChessSlotType.BackUp) ? 2 : 9);
					break;
				case 2:
					num = ((slotType != (EChessSlotType)(1)) ? 10 : 13);
					break;
				case 0:
					backUpChessList[EditeChessType][idx] = info;
					return;
				case 1:
					backUpChessList[EditeChessType].Add(info);
					((SkillBoard)(this)).TryFreshBackUp();
					return;
				}
			}
		}

		public void RemoveBackUpChessAtIdx(EChessSlotType slotType, int idx, bool triggerEvent = true)
		{
			int num = ((slotType == EChessSlotType.BackUp) ? 0 : 11);
			while (true)
			{
				switch (num)
				{
				case 5:
					if (slotType == (EChessSlotType)2)
					{
						num = 8;
						break;
					}
					return;
				case 8:
					if (sellList.Count > idx)
					{
						num = 2;
						break;
					}
					goto IL_0056;
				case 6:
					((SkillBoard)(this)).TryFreshBackUp();
					return;
				case 7:
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).OnBuyChessFreshed)).Invoke();
					return;
				case 1:
					if (backUpChessList[EditeChessType].Count > idx)
					{
						num = 9;
						break;
					}
					goto IL_00cc;
				case 4:
					if (buyList.Count > idx)
					{
						num = 10;
						break;
					}
					goto IL_013b;
				default:
					if (backUpChessList.ContainsKey(EditeChessType))
					{
						num = 1;
						break;
					}
					goto IL_00cc;
				case 2:
					sellList.RemoveAt(idx);
					goto IL_0056;
				case 10:
					buyList.RemoveAt(idx);
					goto IL_013b;
				case 11:
					num = ((slotType == (EChessSlotType)(1)) ? 4 : 5);
					break;
				case 3:
					((UnityEvent<bool>)(((SkillBoard)(this)).OnSellChessFreshed)).Invoke((((byte)(0))) != 0);
					return;
				case 9:
					{
						backUpChessList[EditeChessType].RemoveAt(idx);
						goto IL_00cc;
					}
					IL_00cc:
					if (triggerEvent)
					{
						num = 6;
						break;
					}
					return;
					IL_0056:
					if (triggerEvent)
					{
						num = 3;
						break;
					}
					return;
					IL_013b:
					if (triggerEvent)
					{
						num = 7;
						break;
					}
					return;
				}
			}
		}

		internal unsafe void CollectRegionIcons(Vector2_Int pos, Vector2_Int size, int limit, List<(string IconName, Color Color, int FeatureId)> icons)
		{
			<>c__DisplayClass228_0 obj = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_69_default;
			__obf_state_69_6:
				if (!icons.Exists(obj.<CollectRegionIcons>b__0))
				{
					goto __obf_state_69_9;
				}
				goto IL_0100;
			__obf_state_69_0:
				if (icons.Count >= limit)
				{
					return;
				}
				goto __obf_state_69_3;
			__obf_state_69_10:
				if (num2 < pos.x + size.x)
				{
					goto __obf_state_69_0;
				}
				return;
			__obf_state_69_2:
				if (num3 < pos.y + size.y)
				{
					goto __obf_state_69_1;
				}
				goto IL_008e;
			__obf_state_69_4:
				num2 += 1;
				goto IL_00ea;
			__obf_state_69_8:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_0157;
			__obf_state_69_3:
				num3 = pos.y;
				goto IL_0157;
			__obf_state_69_7:
				obj = new <>c__DisplayClass228_0();
				if (((SkillBoard)(this)).TryGetRegionIcon((new Vector2_Int(num2, num3)), out *((string IconName, Color Color, int FeatureId)*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref obj.icon))))
				{
					goto __obf_state_69_6;
				}
				goto IL_0100;
			__obf_state_69_9:
				icons.Add(obj.icon);
				goto IL_0100;
			__obf_state_69_1:
				if (icons.Count >= limit)
				{
					goto IL_008e;
				}
				goto __obf_state_69_7;
			__obf_state_69_default:
				{
					icons.Clear();
					num2 = pos.x;
					goto IL_00ea;
				}
			IL_0157:
				goto __obf_state_69_2;
			IL_00ea:
				goto __obf_state_69_10;
			IL_0100:
				goto __obf_state_69_8;
			IL_008e:
				goto __obf_state_69_4;


		}

		internal bool TryGetRegionIcon(Vector2_Int point, out (string IconName, Color Color, int FeatureId) icon)
		{
			VGame.Battle.Model.CellBuff value = default;
						goto __obf_state_70_default;
			__obf_state_70_4:
				if (point.y >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_70_8;
				}
				goto IL_007f;
			__obf_state_70_0:
				if (value.buff != cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_70_3;
				}
				goto IL_007f;
			__obf_state_70_3:
				return ((SkillBoard)(this)).RegionIcons.TryGetValue(point, out icon);
			__obf_state_70_5:
				if (point.x >= 0)
				{
					goto __obf_state_70_4;
				}
				goto IL_007f;
			__obf_state_70_2:
				if (extraBuildData.CellsData.TryGetValue(point, out value))
				{
					goto __obf_state_70_0;
				}
				goto IL_007f;
			__obf_state_70_1:
				if (point.y < ((SkillBoard)(this)).Size.y)
				{
					goto __obf_state_70_9;
				}
				goto IL_007f;
			__obf_state_70_9:
				if (extraBuildData != null)
				{
					goto __obf_state_70_2;
				}
				goto IL_007f;
			__obf_state_70_default:
				icon = default;
				if (((SkillBoard)(this)).RegionIcons != null)
				{
					goto __obf_state_70_5;
				}
				goto IL_007f;
			__obf_state_70_8:
				if (point.x < ((SkillBoard)(this)).Size.x)
				{
					goto __obf_state_70_1;
				}
				goto IL_007f;
			__obf_state_70_6:
				{
					return (byte)(0) != 0;
				}
			IL_007f:
				goto __obf_state_70_6;


		}

		public cfg.Board.ECellBuff GetChessOnBuffCell(ChessPiece chess)
		{
			int num = 2;
			int num2 = default;
			Vector2_Int key = default;
			int num3 = default;
			int y = default;
			int x = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((chess.holdInfo.type == (EChessHoldType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
					break;
				case 1:
					return (cfg.Board.ECellBuff)(0);
				case 0:
				{
					cfg.Board.ECellBuff result = ((cfg.Board.CBoard)(((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardData.BoardID)))).CellBuffType;
					List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0288:
							num = 8;
							while (true)
							{
								switch (num)
								{
								case 4:
									num2 += 1;
									goto IL_031b;
								case 10:
									key = new Vector2_Int(num3, num2);
									num = (extraBuildData.CellsData.ContainsKey(key) ? 3 : 16);
									continue;
								case 9:
									return extraBuildData.CellsData[key].buff;
								case 16:
									if (((CellData)(Data[num3].elements[num2])).bBuff)
									{
										num = 12;
										continue;
									}
									goto IL_02df;
								case 14:
									if (num3 < ((SkillBoard)(this)).Size.x)
									{
										num = 2;
										continue;
									}
									goto IL_02df;
								default:
									if ((UnityEngine.Object)(enumerator.Current) == (UnityEngine.Object)(chess))
									{
										num = 6;
										continue;
									}
									break;
								case 3:
									if (extraBuildData.CellsData[key].buff != cfg.Board.ECellBuff.Nan)
									{
										num = 9;
										continue;
									}
									goto IL_02df;
								case 13:
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_019e;
								case 11:
									num2 = y;
									goto IL_031b;
								case 12:
									return result;
								case 6:
									x = ((ChessPiece)(chess)).Pos.x;
									y = ((ChessPiece)(chess)).Pos.y;
									num3 = x;
									goto IL_019e;
								case 2:
									if (num2 < ((SkillBoard)(this)).Size.y)
									{
										num = 10;
										continue;
									}
									goto IL_02df;
								case 0:
									if (num3 >= ExprUtility.Add((x), (((ChessPiece)(chess)).Size.x)))
									{
										break;
									}
									num = 11;
									continue;
								case 15:
									if (num3 >= 0)
									{
										num = 1;
										continue;
									}
									goto IL_02df;
								case 1:
									if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 14;
										continue;
									}
									goto IL_02df;
								case 5:
									num = ((num2 >= y + ((ChessPiece)(chess)).Size.y) ? 13 : 15);
									continue;
								case 8:
									{
										if (enumerator.MoveNext())
										{
											num = 7;
											continue;
										}
										goto end_IL_00b2;
									}
									IL_031b:
									num = 5;
									continue;
									IL_02df:
									num = 4;
									continue;
									IL_019e:
									num = 0;
									continue;
								}
								goto IL_0288;
								continue;
								end_IL_00b2:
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
					return 0 switch
					{
						_ => (cfg.Board.ECellBuff)ExprUtility.Multiply((-1691519837), (0)), 
					};
				}
				}
			}
		}

		public unsafe void TriggerCover(bool bOn, cfg.Board.ECellType type, ChessPiece chess)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			ChessPiece current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0058;
				case 6:
					if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
					((GameObject)(DragCoverRoot)).SetActive(((bOn ? ((byte)1) : ((byte)0))) != 0);
					if (bOn)
					{
						num = 3;
						break;
					}
					goto IL_00a6;
				case 1:
					if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(chess)).CellType)) == cfg.Board.ECellType.Feature)
					{
						num = 5;
						break;
					}
					return;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0196;
				case 0:
					num = ((num3 >= _Size.y) ? 9 : 8);
					break;
				case 8:
					((GameObject)(((UnityEngine.Component)(Covers[ExprUtility.Add((num2 * _Size.y), (num3))])).gameObject)).SetActive(((((BoardUtil.CanSetChess((List<RowData>)(Data), (List<Vector2_Int>)(ReleaseList), (num2), (num3), (cfg.Board.ECellType)((int)type), (-1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					num3 += 1;
					goto IL_0196;
				case 4:
					if (num2 < _Size.x)
					{
						num = 7;
						break;
					}
					goto IL_00a6;
				case 9:
					num2 += 1;
					goto IL_0058;
				case 5:
					{
						TeamAttrBuildReult teamAttrBuildReult = default;
						List<ChessPiece>.Enumerator enumerator = ChessList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((ChessPiece)(current)).CellType)) == (cfg.Board.ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										((ChessPiece)(current)).ShowAgainstAttr(((bOn ? ((byte)1) : ((byte)0))) != 0, (ChessPiece)(chess), ref teamAttrBuildReult);
										break;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00a6:
					num = 6;
					break;
					IL_0196:
					num = 0;
					break;
					IL_0058:
					num = 4;
					break;
				}
			}
		}

		public GameObject GetChessFromPool()
		{
			return ((VGame.Core.Pool.ObjectPool<GameObject>)(ChessPool)).Get();
		}

		public void ReleaseChessToPool(GameObject go)
		{
			((VGame.Core.Pool.ObjectPool<GameObject>)(ChessPool)).Release((GameObject)(go));
		}

		public void SetEditeChessType(cfg.Board.ECellType _type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (EditeChessType != _type)
					{
						break;
					}
					return;
				case 0:
					EditeChessType = _type;
					((SkillBoard)(this)).OnChangeEditeChessType();
					return;
				}
				num = 0;
			}
		}

		public void OnChangeEditeChessType()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SkillBoard)(this)).EditeChessTypeChange != null)
					{
						break;
					}
					return;
				case 1:
					((UnityEngine.Events.UnityEvent)(((SkillBoard)(this)).EditeChessTypeChange)).Invoke();
					return;
				}
				num = 1;
			}
		}
	}
}
