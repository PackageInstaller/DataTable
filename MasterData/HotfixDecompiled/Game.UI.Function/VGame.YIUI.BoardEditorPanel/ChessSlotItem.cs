namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class ChessSlotItem : ChessSlotItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayChessSlotShowAnime>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChessSlotItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChessSlotItem chessSlotItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((Behaviour)(((ChessSlotItemBase)(chessSlotItem)).u_ComChessSlotItemAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((ChessSlotItemBase)(chessSlotItem)).u_ComChessSlotItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0125;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((ChessSlotItemBase)(chessSlotItem)).u_ComChessSlotItemAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_0125:
							num2 = 1;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private int idx = -1;

		private HashSet<cfg.Board.EChessTag> curFliter;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void ClearData()
		{
			((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).ClearChess();
			((UnityEventBase)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnHoldCheseChange)).RemoveAllListeners();
			((UnityEvent<ChessPiece>)(((SkillBoard)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board)).OnSelectChessChange)).RemoveListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChessChange)));
			((UnityEventBase)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnFreshViewBtnTxtEvt)).RemoveAllListeners();
			idx = -1;
			((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void UpdateData(int _idx, SkillBoard board, HashSet<cfg.Board.EChessTag> FilterSet)
		{
			curFliter = FilterSet;
			((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
			((UnityEventBase)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnHoldCheseChange)).RemoveAllListeners();
			((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board = board;
			((UnityEvent<ChessPiece>)(((SkillBoard)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board)).OnSelectChessChange)).RemoveListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChessChange)));
			((UnityEvent<ChessPiece>)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnHoldCheseChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnChessChanged)));
			((UnityEvent<ChessPiece>)(((SkillBoard)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board)).OnSelectChessChange)).AddListener((UnityAction<ChessPiece>)(new UnityAction<ChessPiece>(OnBoardSelectChessChange)));
			((UnityEngine.Events.UnityEvent)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnFreshViewBtnTxtEvt)).RemoveListener((UnityAction)(new UnityAction(FreshViewBtnTxt)));
			((UnityEngine.Events.UnityEvent)(((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).OnFreshViewBtnTxtEvt)).AddListener((UnityAction)(new UnityAction(FreshViewBtnTxt)));
			((Behaviour)(((ChessSlotItemBase)(this)).u_ComChessSlotItemAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			idx = _idx;
			ChessSaveInfo chessSaveInfo = ((SkillBoard)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board)).GetBackUpChess((idx));
			((ChessSlot)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot)).SetChess((idx), (chessSaveInfo), (((byte)(1))) != 0);
			((ChessSlotItem)(this)).FreshSelected();
		}

		public void OnClickShowSkill()
		{
			((SkillBoard)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board)).SwitchCharacterDetail();
			((ChessSlotItem)(this)).FreshViewBtnTxt();
		}

		public void FreshViewBtnTxt()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board.BShowCharacterDetail ? 0 : 1);
					break;
				case 0:
					((TMP_Text)(((ChessSlotItemBase)(this)).u_ComViewBtnTxtTextMeshProUGUI)).SetText((string)("查看特性"), (((byte)(1))) != 0);
					return;
				case 1:
					((TMP_Text)(((ChessSlotItemBase)(this)).u_ComViewBtnTxtTextMeshProUGUI)).SetText((string)("查看技能"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayChessSlotShowAnime>d__11))]
		public unsafe ETTask PlayChessSlotShowAnime()
		{
			<PlayChessSlotShowAnime>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnBoardSelectChessChange(ChessPiece chess)
		{
			((ChessSlotItem)(this)).FreshSelected();
		}

		public void FreshSelected()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.chess) != (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 2:
				{
					bool flag = TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.chess)).confID)))).Type)) == (cfg.Board.ECellType)(1);
					bool flag2 = (((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.board.CurSelectedChess) == (((ChessPiece)(((ChessSlotItemBase)(this)).u_ComChessSlotItemChessSlot.chess)).confInfo);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComSelectedImgRectTransform)).gameObject)).SetActive((((flag & flag2) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComViewBtnRectTransform)).gameObject)).SetActive((((flag & flag2) ? ((byte)1) : ((byte)0))) != 0);
					if (flag & flag2)
					{
						num = 3;
						break;
					}
					return;
				}
				case 0:
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComSelectedImgRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComViewBtnRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					((ChessSlotItem)(this)).FreshViewBtnTxt();
					return;
				}
			}
		}

		public unsafe void OnChessChanged(ChessPiece chess)
		{
			int num = 7;
			cfg.Board.CChess cChess = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((ChessPiece)(chess)).confID));
					if (cChess != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num = ((TeamSaveData.GetBackUpSlotType((cfg.Board.ECellType)((int)((cfg.Board.CChess)(cChess)).Type)) != (cfg.Board.ECellType)(1)) ? 1 : 3);
					break;
				case 3:
				{
					((GameObject)(OwnerGameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComFeatureRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComCharacterRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					int num2 = ((ChessPiece)(chess)).GetChessCharacterConfigID();
					CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((num2));
					((UIStateBinder)(((ChessSlotItemBase)(this)).u_ComCharacterColorUIStateBinder)).ApplyState((((ChessPiece)(chess)).GetCharacterColorState((num2))));
					((TMP_Text)(((ChessSlotItemBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.ip_character.CIPCharacter)(((CCharacter)(cCharacter)).IpId_Ref)).Name), (((byte)(1))) != 0);
					((Image)(((ChessSlotItemBase)(this)).u_ComImg_CharaterImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
				case 0:
				{
					((GameObject)(((ChessSlotItemBase)(this)).u_UIItem_RefCardIcon.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cfg.Board.CChessTag cChessTag = ((cfg.Board.CChess)(cChess)).Tags[0];
					((Item_RefCardIcon_1)(((ChessSlotItemBase)(this)).u_UIItem_RefCardIcon)).SetTag((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					((GameObject)(OwnerGameObject)).SetActive(((((HashSet<cfg.Board.EChessTag>)(curFliter)).Contains((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_035d;
				}
				case 5:
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(cChess)).Rarity)))).Color), out color);
					((Graphic)(((ChessSlotItemBase)(this)).u_ComImg_ItemRankImage)).color = (color);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComTapAlreadyRectTransform)).gameObject)).SetActive(((((ChessPiece)(chess)).confInfo.bCommodity ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 6:
					((GameObject)(((ChessSlotItemBase)(this)).u_UIItem_RefCardIcon.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_035d;
				case 1:
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComFeatureRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((ChessSlotItemBase)(this)).u_ComCharacterRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((Image)(((ChessSlotItemBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(cChess)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((ChessSlotItemBase)(this)).u_ComNameTextTextMeshProUGUI)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((((cfg.Board.CChess)(cChess)).Tags.Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 6);
					break;
				default:
					{
						if ((UnityEngine.Object)(chess) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					}
					IL_035d:
					num = 5;
					break;
				}
			}
		}
	}
}
