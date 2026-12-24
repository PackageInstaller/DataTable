namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_Record : Item_ExpCard_RecordBase, IReflectionInheritCardView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadLatestIcon>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ExpCard_Record <>4__this;

			private int <version>5__2;

			private string <icon>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ExpCard_Record item_ExpCard_Record = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						item_ExpCard_Record._iconLoading = (byte)(1) != 0;
					}
					try
					{
						if (num == 0)
						{
							goto IL_00b2;
						}
						goto IL_0273;
						IL_0273:
						int num2 = 1;
						goto IL_020b;
						IL_020b:
						while (true)
						{
							switch (num2)
							{
							case 5:
								((Behaviour)(((Item_ExpCard_RecordBase)(item_ExpCard_Record)).u_ComPic_IconImage)).enabled = (((UnityEngine.Object)(((Image)(((Item_ExpCard_RecordBase)(item_ExpCard_Record)).u_ComPic_IconImage)).sprite) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0;
								goto end_IL_0063;
							default:
								if (!item_ExpCard_Record._destroyed)
								{
									num2 = 3;
									continue;
								}
								goto end_IL_0063;
							case 4:
								break;
							case 3:
								if (!(UnityEngine.Object)(((Item_ExpCard_RecordBase)(item_ExpCard_Record)).u_ComPic_IconImage) == (UnityEngine.Object)(null))
								{
									num2 = 6;
									continue;
								}
								goto end_IL_0063;
							case 0:
								goto IL_02c8;
							case 6:
								goto IL_02e6;
							case 1:
								if (!item_ExpCard_Record._destroyed)
								{
									num2 = 0;
									continue;
								}
								goto end_IL_0063;
							}
							break;
							IL_02e6:
							num2 = ((<version>5__2 == item_ExpCard_Record._iconVersion) ? 5 : 4);
						}
						((Item_ExpCard_Record)(item_ExpCard_Record)).ClearIcon();
						goto IL_0273;
						IL_02c8:
						if (!string.IsNullOrWhiteSpace(item_ExpCard_Record._requestedIcon))
						{
							switch (0)
							{
							}
							<version>5__2 = item_ExpCard_Record._iconVersion;
							<icon>5__3 = item_ExpCard_Record._requestedIcon;
							((Item_ExpCard_Record)(item_ExpCard_Record)).ClearIcon();
							goto IL_00b2;
						}
						goto end_IL_0063;
						IL_00b2:
						try
						{
							num2 = ((num == 0) ? 2 : 3);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0114;
								default:
									eTTask = ((ETTask)(((Image)(((Item_ExpCard_RecordBase)(item_ExpCard_Record)).u_ComPic_IconImage)).SetImageSpriteByIconStr((string)(<icon>5__3), (((byte)(0))) != 0, (((byte)(0))) != 0))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0114;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0114:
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
							default:
							{
								Exception ex2 = ex;
								Log.Error((string)(ZString.Format((string)("[CultivationInherit][CardIcon] 图标加载异常 EntryID={0} Icon={1} Version={2} Exception={3}"), (string)(item_ExpCard_Record._entryID), (string)(<icon>5__3), (<version>5__2), (Exception)(ex2))));
								break;
							}
							}
						}
						num2 = 2;
						goto IL_020b;
						end_IL_0063:;
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								item_ExpCard_Record._iconLoading = (byte)(0) != 0;
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		private const float DragThreshold = 10f;

		private const float DirectionThreshold = 0.94f;

		private const int DirectionConfirmFrames = 2;

		private const float LongPressTime = 0.5f;

		private CanvasGroup _canvasGroup;

		private Empty4Raycast _hitArea;

		private EIconStyle _defaultIconStyle;

		private ReflectionInheritController _controller;

		private UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect _scroll;

		private string _entryID;

		private bool _hasCard;

		private bool _locked;

		private bool _inputEnabled;

		private bool _destroyed;

		private bool _pointerDown;

		private bool _longPressTriggered;

		private bool _dragging;

		private bool _routingToScroll;

		private bool _directionChecking;

		private int _directionFrames;

		private int _lastDirectionFrame;

		private float _pointerDownTime;

		private Vector2 _pressPosition;

		private Camera _pressCamera;

		private string _requestedIcon;

		private int _iconVersion;

		private bool _iconLoading;

		public string EntryID => _entryID;

		private bool CanInteract
		{
			get
			{
								goto __obf_state_1250_default;
				__obf_state_1250_2:
					if (_controller != null)
					{
						goto __obf_state_1250_0;
					}
					goto IL_0093;
				__obf_state_1250_3:
					if (!_locked)
					{
						goto __obf_state_1250_2;
					}
					goto IL_0093;
				__obf_state_1250_default:
					if (_inputEnabled)
					{
						goto __obf_state_1250_4;
					}
					goto IL_0093;
				__obf_state_1250_0:
					return (((ReflectionInheritController)(_controller)).IsBusy ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_1250_4:
					if (_hasCard)
					{
						goto __obf_state_1250_3;
					}
					goto IL_0093;
				__obf_state_1250_1:
					{
						return (byte)(0) != 0;
					}
				IL_0093:
					goto __obf_state_1250_1;


			}
		}

		protected override void Initialize()
		{
			int num = 1;
			CanvasGroup canvasGroup = default;
			Item_ExpCard_Record item_ExpCard_Record = default;
			while (true)
			{
				Item_ExpCard_Record item_ExpCard_Record2;
				CanvasGroup canvasGroup2;
				switch (num)
				{
				default:
					((UIBase)(this)).Initialize();
					item_ExpCard_Record2 = this;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>();
					if ((object)canvasGroup2 == null)
					{
						canvasGroup = canvasGroup2;
						item_ExpCard_Record = item_ExpCard_Record2;
						num = 0;
						break;
					}
					goto IL_0062;
				case 0:
					item_ExpCard_Record2 = item_ExpCard_Record;
					canvasGroup2 = ((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
					goto IL_0062;
				case 2:
					{
						item_ExpCard_Record._canvasGroup = canvasGroup;
						_hitArea = ((UnityEngine.Component)(((Item_ExpCard_RecordBase)(this)).u_ComCEdgeDetectRectTransform)).GetOrAddComponent<Empty4Raycast>();
						_defaultIconStyle = (EIconStyle)((UIStateBinder)(((Item_ExpCard_RecordBase)(this)).u_ComIconStyle)).CurrentState;
						((Item_ExpCard_Record)(this)).BindPointerEvents();
						((Item_ExpCard_Record)(this)).SetInputEnabled((((byte)(0))) != 0);
						return;
					}
					IL_0062:
					canvasGroup = canvasGroup2;
					item_ExpCard_Record = item_ExpCard_Record2;
					num = 2;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((Item_ExpCard_Record)(this)).ResetGesture();
		}

		protected override void OnDestroy()
		{
			_destroyed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((Item_ExpCard_Record)(this)).Release();
			((UIBase)(this)).OnDestroy();
		}

		public void Render(ReflectionInheritEntryData entry, ReflectionInheritCardTag tag, ReflectionInheritController controller, UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll)
		{
			int num = 12;
			Item_ExpCard_Record item_ExpCard_Record6 = default;
			object obj4 = default;
			Item_ExpCard_Record item_ExpCard_Record14 = default;
			Item_ExpCard_Record item_ExpCard_Record8 = default;
			Item_ExpCard_Record item_ExpCard_Record11 = default;
			object entryID = default;
			Item_ExpCard_Record item_ExpCard_Record5 = default;
			Item_ExpCard_Record item_ExpCard_Record12 = default;
			Item_ExpCard_Record item_ExpCard_Record3 = default;
			Item_ExpCard_Record item_ExpCard_Record9 = default;
			int locked = default;
			Item_ExpCard_Record item_ExpCard_Record7 = default;
			int inputEnabled = default;
			Item_ExpCard_Record item_ExpCard_Record = default;
			object obj = default;
			while (true)
			{
				Item_ExpCard_Record item_ExpCard_Record13;
				object obj5;
				Item_ExpCard_Record item_ExpCard_Record10;
				int num2;
				Item_ExpCard_Record item_ExpCard_Record15;
				int num3;
				Item_ExpCard_Record item_ExpCard_Record2;
				object obj2;
				Item_ExpCard_Record item_ExpCard_Record4;
				object obj3;
				switch (num)
				{
				case 11:
					item_ExpCard_Record6._hasCard = obj4 != null;
					if (entry != null)
					{
						item_ExpCard_Record14 = this;
						num = 8;
					}
					else
					{
						item_ExpCard_Record14 = this;
						num = 1;
					}
					break;
				case 15:
					item_ExpCard_Record13 = item_ExpCard_Record8;
					obj5 = entry.Card;
					goto IL_0221;
				case 4:
					item_ExpCard_Record13 = item_ExpCard_Record8;
					obj5 = null;
					goto IL_0221;
				case 7:
					item_ExpCard_Record11._entryID = (string)entryID;
					if (entry == null)
					{
						item_ExpCard_Record5 = this;
						num = 3;
					}
					else
					{
						item_ExpCard_Record5 = this;
						num = 5;
					}
					break;
				case 1:
					item_ExpCard_Record10 = item_ExpCard_Record14;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01cf;
				case 8:
					item_ExpCard_Record10 = item_ExpCard_Record14;
					num2 = (entry.Locked ? 1 : 0);
					goto IL_01cf;
				case 13:
					item_ExpCard_Record15 = item_ExpCard_Record12;
					num3 = 0;
					goto IL_01f8;
				default:
					((Item_ExpCard_Record)(this)).ResetGesture();
					if (entry == null)
					{
						item_ExpCard_Record3 = this;
						num = 0;
					}
					else
					{
						item_ExpCard_Record3 = this;
						num = 6;
					}
					break;
				case 2:
					item_ExpCard_Record15 = item_ExpCard_Record12;
					num3 = (((_locked ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_01f8;
				case 10:
					item_ExpCard_Record9._locked = (byte)locked != 0;
					_controller = controller;
					_scroll = scroll;
					if (_hasCard)
					{
						item_ExpCard_Record12 = this;
						num = 2;
					}
					else
					{
						item_ExpCard_Record12 = this;
						num = 13;
					}
					break;
				case 0:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					obj2 = null;
					goto IL_017f;
				case 14:
					item_ExpCard_Record7._inputEnabled = (byte)inputEnabled != 0;
					if (entry == null)
					{
						item_ExpCard_Record8 = this;
						num = 4;
					}
					else
					{
						item_ExpCard_Record8 = this;
						num = 15;
					}
					break;
				case 3:
					item_ExpCard_Record4 = item_ExpCard_Record5;
					obj3 = null;
					goto IL_01a6;
				case 5:
					item_ExpCard_Record4 = item_ExpCard_Record5;
					obj3 = entry.Card;
					goto IL_01a6;
				case 6:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					obj2 = entry.EntryID;
					goto IL_017f;
				case 9:
					{
						((Item_ExpCard_Record)(item_ExpCard_Record)).RenderVisual((ReflectionInheritCardData)(obj), (ReflectionInheritCardTag)((int)tag));
						return;
					}
					IL_01a6:
					obj4 = obj3;
					item_ExpCard_Record6 = item_ExpCard_Record4;
					num = 11;
					break;
					IL_01cf:
					locked = num2;
					item_ExpCard_Record9 = item_ExpCard_Record10;
					num = 10;
					break;
					IL_017f:
					entryID = obj2;
					item_ExpCard_Record11 = item_ExpCard_Record2;
					num = 7;
					break;
					IL_0221:
					obj = obj5;
					item_ExpCard_Record = item_ExpCard_Record13;
					num = 9;
					break;
					IL_01f8:
					inputEnabled = num3;
					item_ExpCard_Record7 = item_ExpCard_Record15;
					num = 14;
					break;
				}
			}
		}

		public void Render(ReflectionInheritEntryData entry, ReflectionInheritCardTag tag)
		{
			int num = 6;
			Item_ExpCard_Record item_ExpCard_Record9 = default;
			Item_ExpCard_Record item_ExpCard_Record12 = default;
			int locked = default;
			Item_ExpCard_Record item_ExpCard_Record8 = default;
			Item_ExpCard_Record item_ExpCard_Record6 = default;
			object entryID = default;
			Item_ExpCard_Record item_ExpCard_Record5 = default;
			Item_ExpCard_Record item_ExpCard_Record11 = default;
			object obj5 = default;
			Item_ExpCard_Record item_ExpCard_Record3 = default;
			Item_ExpCard_Record item_ExpCard_Record = default;
			object obj = default;
			while (true)
			{
				Item_ExpCard_Record item_ExpCard_Record10;
				object obj4;
				Item_ExpCard_Record item_ExpCard_Record7;
				object obj3;
				Item_ExpCard_Record item_ExpCard_Record4;
				int num2;
				Item_ExpCard_Record item_ExpCard_Record2;
				object obj2;
				switch (num)
				{
				case 3:
					item_ExpCard_Record10 = item_ExpCard_Record9;
					obj4 = entry.Card;
					goto IL_015b;
				case 5:
					item_ExpCard_Record12._locked = (byte)locked != 0;
					_controller = null;
					_scroll = null;
					_inputEnabled = (byte)(0) != 0;
					if (entry == null)
					{
						item_ExpCard_Record8 = this;
						num = 7;
					}
					else
					{
						item_ExpCard_Record8 = this;
						num = 11;
					}
					break;
				case 0:
					item_ExpCard_Record6._entryID = (string)entryID;
					if (entry == null)
					{
						item_ExpCard_Record9 = this;
						num = 1;
					}
					else
					{
						item_ExpCard_Record9 = this;
						num = 3;
					}
					break;
				case 11:
					item_ExpCard_Record7 = item_ExpCard_Record8;
					obj3 = entry.Card;
					goto IL_01ad;
				case 8:
					item_ExpCard_Record4 = item_ExpCard_Record5;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0184;
				case 1:
					item_ExpCard_Record10 = item_ExpCard_Record9;
					obj4 = null;
					goto IL_015b;
				case 2:
					item_ExpCard_Record11._hasCard = obj5 != null;
					if (entry != null)
					{
						item_ExpCard_Record5 = this;
						num = 4;
					}
					else
					{
						item_ExpCard_Record5 = this;
						num = 8;
					}
					break;
				default:
					((Item_ExpCard_Record)(this)).ResetGesture();
					if (entry == null)
					{
						item_ExpCard_Record3 = this;
						num = 12;
					}
					else
					{
						item_ExpCard_Record3 = this;
						num = 10;
					}
					break;
				case 7:
					item_ExpCard_Record7 = item_ExpCard_Record8;
					obj3 = null;
					goto IL_01ad;
				case 12:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					obj2 = null;
					goto IL_0134;
				case 4:
					item_ExpCard_Record4 = item_ExpCard_Record5;
					num2 = (entry.Locked ? 1 : 0);
					goto IL_0184;
				case 10:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					obj2 = entry.EntryID;
					goto IL_0134;
				case 9:
					{
						((Item_ExpCard_Record)(item_ExpCard_Record)).RenderVisual((ReflectionInheritCardData)(obj), (ReflectionInheritCardTag)((int)tag));
						((Item_ExpCard_Record)(this)).SetInputEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0134:
					entryID = obj2;
					item_ExpCard_Record6 = item_ExpCard_Record2;
					num = 0;
					break;
					IL_015b:
					obj5 = obj4;
					item_ExpCard_Record11 = item_ExpCard_Record10;
					num = 2;
					break;
					IL_0184:
					locked = num2;
					item_ExpCard_Record12 = item_ExpCard_Record4;
					num = 5;
					break;
					IL_01ad:
					obj = obj3;
					item_ExpCard_Record = item_ExpCard_Record7;
					num = 9;
					break;
				}
			}
		}

		private void RenderVisual(ReflectionInheritCardData card, ReflectionInheritCardTag tag)
		{
			int num = 22;
			TextMeshProUGUI textMeshProUGUI3 = default;
			Item_ExpCard_Record item_ExpCard_Record7 = default;
			Item_ExpCard_Record item_ExpCard_Record4 = default;
			TextMeshProUGUI textMeshProUGUI9 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			Item_ExpCard_Record item_ExpCard_Record3 = default;
			Item_ExpCard_Record item_ExpCard_Record9 = default;
			Item_ExpCard_Record item_ExpCard_Record14 = default;
			int num7 = default;
			object obj7 = default;
			TextMeshProUGUI textMeshProUGUI5 = default;
			object obj6 = default;
			Item_ExpCard_Record item_ExpCard_Record13 = default;
			int num6 = default;
			Item_ExpCard_Record item_ExpCard_Record11 = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj2 = default;
			Item_ExpCard_Record item_ExpCard_Record = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				object obj4;
				Item_ExpCard_Record item_ExpCard_Record6;
				int num2;
				Item_ExpCard_Record item_ExpCard_Record10;
				int num3;
				TextMeshProUGUI textMeshProUGUI8;
				string text;
				TextMeshProUGUI textMeshProUGUI4;
				object obj5;
				Item_ExpCard_Record item_ExpCard_Record2;
				Item_ExpCard_Record item_ExpCard_Record5;
				Item_ExpCard_Record item_ExpCard_Record8;
				object obj3;
				Item_ExpCard_Record item_ExpCard_Record12;
				int num5;
				switch (num)
				{
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj4 = card.Name;
					goto IL_0292;
				case 7:
					item_ExpCard_Record6 = item_ExpCard_Record7;
					num2 = 4;
					goto IL_0386;
				case 23:
					item_ExpCard_Record10 = item_ExpCard_Record4;
					num3 = card.IconStyle;
					goto IL_035d;
				case 6:
					textMeshProUGUI8 = textMeshProUGUI9;
					text = string.Empty;
					goto IL_02d7;
				case 12:
					textMeshProUGUI4 = textMeshProUGUI6;
					obj5 = string.Empty;
					goto IL_02ae;
				case 5:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					if (card.Rarity > ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto IL_0300;
					}
					item_ExpCard_Record3 = item_ExpCard_Record2;
					num = 24;
					break;
				case 0:
					item_ExpCard_Record5 = item_ExpCard_Record4;
					if (card.IconStyle > 3)
					{
						goto IL_0343;
					}
					item_ExpCard_Record4 = item_ExpCard_Record5;
					num = 23;
					break;
				case 14:
					item_ExpCard_Record8 = item_ExpCard_Record9;
					obj3 = null;
					goto IL_03af;
				case 8:
					((Item_ExpCard_RecordBase)(item_ExpCard_Record14)).ApplyStateTagType((Item_ExpCard_RecordBase.ETagType)(num7));
					if (card == null)
					{
						item_ExpCard_Record9 = this;
						num = 14;
					}
					else
					{
						item_ExpCard_Record9 = this;
						num = 1;
					}
					break;
				case 13:
					textMeshProUGUI8 = textMeshProUGUI9;
					text = ZString.Concat((string)("等级"), (card.Level));
					goto IL_02d7;
				case 18:
				{
					((TMP_Text)(textMeshProUGUI6)).text = (string)(obj7);
					TextMeshProUGUI textMeshProUGUI10 = ((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardLevelTextMeshProUGUI;
					if (card != null)
					{
						textMeshProUGUI9 = textMeshProUGUI10;
						num = 13;
					}
					else
					{
						textMeshProUGUI9 = textMeshProUGUI10;
						num = 6;
					}
					break;
				}
				case 20:
					textMeshProUGUI2 = textMeshProUGUI3;
					obj4 = null;
					goto IL_0292;
				default:
				{
					((Item_ExpCard_Record)(this)).SetDragPresentation((((byte)(0))) != 0);
					TextMeshProUGUI textMeshProUGUI7 = ((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardNameTextMeshProUGUI;
					if (card == null)
					{
						textMeshProUGUI3 = textMeshProUGUI7;
						num = 20;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI7;
						num = 4;
					}
					break;
				}
				case 21:
					item_ExpCard_Record5 = item_ExpCard_Record4;
					if (card.IconStyle >= 0)
					{
						item_ExpCard_Record4 = item_ExpCard_Record5;
						num = 0;
						break;
					}
					goto IL_0343;
				case 3:
					item_ExpCard_Record2 = item_ExpCard_Record3;
					if (card.Rarity >= 0)
					{
						item_ExpCard_Record3 = item_ExpCard_Record2;
						num = 5;
						break;
					}
					goto IL_0300;
				case 2:
					textMeshProUGUI4 = textMeshProUGUI5;
					obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						textMeshProUGUI6 = textMeshProUGUI4;
						num = 12;
						break;
					}
					goto IL_02ae;
				case 10:
					((Item_ExpCard_RecordBase)(item_ExpCard_Record13)).ApplyStateTypeColor((Item_ExpCard_RecordBase.ETypeColor)(num6));
					item_ExpCard_Record5 = this;
					if (card != null)
					{
						item_ExpCard_Record4 = item_ExpCard_Record5;
						num = 21;
						break;
					}
					goto IL_0343;
				case 24:
					item_ExpCard_Record12 = item_ExpCard_Record3;
					num5 = card.Rarity;
					goto IL_031a;
				case 11:
					item_ExpCard_Record12 = item_ExpCard_Record3;
					num5 = 0;
					goto IL_031a;
				case 17:
					((Item_ExpCard_RecordBase)(item_ExpCard_Record11)).ApplyStateIconStyle((Item_ExpCard_RecordBase.EIconStyle)(num4));
					if (!_hasCard)
					{
						item_ExpCard_Record7 = this;
						num = 7;
					}
					else
					{
						item_ExpCard_Record7 = this;
						num = 9;
					}
					break;
				case 19:
					item_ExpCard_Record10 = item_ExpCard_Record4;
					num3 = (int)_defaultIconStyle;
					goto IL_035d;
				case 1:
					item_ExpCard_Record8 = item_ExpCard_Record9;
					obj3 = card.Icon;
					goto IL_03af;
				case 9:
					item_ExpCard_Record6 = item_ExpCard_Record7;
					num2 = (int)Item_ExpCard_Record.ToTagState((ReflectionInheritCardTag)((int)tag));
					goto IL_0386;
				case 16:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj2);
					item_ExpCard_Record2 = this;
					if (card != null)
					{
						item_ExpCard_Record3 = item_ExpCard_Record2;
						num = 3;
						break;
					}
					goto IL_0300;
				case 15:
					{
						((Item_ExpCard_Record)(item_ExpCard_Record)).RequestIcon((string)(obj));
						((Item_ExpCard_Record)(this)).SetInputEnabled(((_inputEnabled ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0343:
					item_ExpCard_Record4 = item_ExpCard_Record5;
					num = 19;
					break;
					IL_031a:
					num6 = num5;
					item_ExpCard_Record13 = item_ExpCard_Record12;
					num = 10;
					break;
					IL_0300:
					item_ExpCard_Record3 = item_ExpCard_Record2;
					num = 11;
					break;
					IL_0292:
					obj6 = obj4;
					textMeshProUGUI5 = textMeshProUGUI2;
					num = 2;
					break;
					IL_02ae:
					obj7 = obj5;
					textMeshProUGUI6 = textMeshProUGUI4;
					num = 18;
					break;
					IL_02d7:
					obj2 = text;
					textMeshProUGUI = textMeshProUGUI8;
					num = 16;
					break;
					IL_035d:
					num4 = num3;
					item_ExpCard_Record11 = item_ExpCard_Record10;
					num = 17;
					break;
					IL_0386:
					num7 = num2;
					item_ExpCard_Record14 = item_ExpCard_Record6;
					num = 8;
					break;
					IL_03af:
					obj = obj3;
					item_ExpCard_Record = item_ExpCard_Record8;
					num = 15;
					break;
				}
			}
		}

		public void Release()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardNameTextMeshProUGUI)).text = (string)(string.Empty);
					((TMP_Text)(((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardLevelTextMeshProUGUI)).text = (string)(string.Empty);
					((Item_ExpCard_RecordBase)(this)).ApplyStateTypeColor((Item_ExpCard_RecordBase.ETypeColor)(0));
					((Item_ExpCard_RecordBase)(this)).ApplyStateIconStyle((Item_ExpCard_RecordBase.EIconStyle)((int)_defaultIconStyle));
					((Item_ExpCard_RecordBase)(this)).ApplyStateTagType((Item_ExpCard_RecordBase.ETagType)(4));
					return;
				}
				((Item_ExpCard_Record)(this)).ResetGesture();
				_controller = null;
				_scroll = null;
				_entryID = null;
				_hasCard = (byte)(0) != 0;
				_locked = (byte)(0) != 0;
				((Item_ExpCard_Record)(this)).SetInputEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Item_ExpCard_Record)(this)).SetDragPresentation((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Item_ExpCard_Record)(this)).RequestIcon((string)(null));
				if (!_destroyed)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetDragPresentation(bool dragging)
		{
			int num = 0;
			CanvasGroup canvasGroup = default;
			float num2 = default;
			CanvasGroup canvasGroup3 = default;
			while (true)
			{
				CanvasGroup canvasGroup2;
				float num3;
				switch (num)
				{
				case 3:
					((CanvasGroup)(canvasGroup)).alpha = (num2);
					return;
				case 4:
				{
					CanvasGroup canvasGroup4 = _canvasGroup;
					if (!dragging)
					{
						canvasGroup3 = canvasGroup4;
						num = 1;
					}
					else
					{
						canvasGroup3 = canvasGroup4;
						num = 2;
					}
					break;
				}
				case 2:
					canvasGroup2 = canvasGroup3;
					num3 = 1671585825;
					goto IL_0082;
				case 1:
					canvasGroup2 = canvasGroup3;
					num3 = 1908845755;
					goto IL_0082;
				default:
					{
						if ((UnityEngine.Object)(_canvasGroup) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						return;
					}
					IL_0082:
					num2 = num3;
					canvasGroup = canvasGroup2;
					num = 3;
					break;
				}
			}
		}

		public void SetInputEnabled(bool enabled)
		{
			int num = 4;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(_canvasGroup) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					return;
				default:
					_inputEnabled = enabled;
					if (enabled)
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 1:
					num2 = ((_controller != null) ? 1 : 0);
					break;
				case 3:
					if (!_locked)
					{
						num = 1;
						continue;
					}
					goto IL_00c1;
				case 6:
					((CanvasGroup)(_canvasGroup)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					((CanvasGroup)(_canvasGroup)).blocksRaycasts = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 7:
					flag = (byte)num3 != 0;
					if ((UnityEngine.Object)(_hitArea) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_00cc;
				case 5:
					((Graphic)(_hitArea)).raycastTarget = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00cc;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					{
						if (_hasCard)
						{
							num = 3;
							continue;
						}
						goto IL_00c1;
					}
					IL_00cc:
					num = 0;
					continue;
					IL_00c1:
					num = 8;
					continue;
				}
				num3 = num2;
				num = 7;
			}
		}

		private void BindPointerEvents()
		{
			int num = 2;
			EventTrigger eventTrigger2 = default;
			while (true)
			{
				EventTrigger eventTrigger3;
				switch (num)
				{
				default:
					eventTrigger3 = ((GameObject)(OwnerGameObject)).GetComponent<EventTrigger>();
					if ((object)eventTrigger3 == null)
					{
						eventTrigger2 = eventTrigger3;
						num = 1;
						break;
					}
					goto IL_0054;
				case 1:
					eventTrigger3 = ((GameObject)(OwnerGameObject)).AddComponent<EventTrigger>();
					goto IL_0054;
				case 0:
					{
						EventTrigger eventTrigger = eventTrigger2;
						((EventTrigger)(eventTrigger)).triggers.Clear();
						Item_ExpCard_Record.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(2), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record)(this)).OnPointerDown((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(3), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record)(this)).OnPointerUp((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(13), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record)(this)).OnBeginDrag((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(5), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record)(this)).OnDrag((PointerEventData)((PointerEventData)e));
						})));
						Item_ExpCard_Record.AddTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(14), (Action<BaseEventData>)((Action<BaseEventData>)((BaseEventData e) =>
						{
							((Item_ExpCard_Record)(this)).OnEndDrag((PointerEventData)((PointerEventData)e));
						})));
						return;
					}
					IL_0054:
					eventTrigger2 = eventTrigger3;
					num = 0;
					break;
				}
			}
		}

		private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action<BaseEventData> callback)
		{
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = type
			};
			((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(callback.Invoke)));
			((EventTrigger)(trigger)).triggers.Add(entry);
		}

		private void OnPointerDown(PointerEventData pointer)
		{
						goto __obf_state_1251_default;
			__obf_state_1251_1:
				if (((ReflectionInheritController)(_controller)).IsDragging)
				{
					return;
				}
				goto __obf_state_1251_2;
			__obf_state_1251_3:
				if (((PointerEventData)(pointer)).button != PointerEventData.InputButton.Left)
				{
					return;
				}
				goto __obf_state_1251_1;
			__obf_state_1251_default:
				if (((Item_ExpCard_Record)(this)).CanInteract)
				{
					goto __obf_state_1251_3;
				}
				return;
			__obf_state_1251_2:
				_pointerDown = (byte)(1) != 0;
				_longPressTriggered = (byte)(0) != 0;
				_pointerDownTime = Time.unscaledTime;
				_pressPosition = ((PointerEventData)(pointer)).position;
				_pressCamera = ((PointerEventData)(pointer)).pressEventCamera;
				YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Tick)));
				return;


		}

		private unsafe void OnPointerUp(PointerEventData pointer)
		{
			int num = 3;
			ReflectionInheritController reflectionInheritController2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 1;
					break;
				case 0:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController2 = controller;
						num = 4;
					}
					else
					{
						reflectionInheritController2 = controller;
						num = 2;
					}
					break;
				}
				case 2:
				{
					ReflectionInheritController reflectionInheritController = reflectionInheritController2;
					RaycastResult raycastResult = ((PointerEventData)(pointer)).pointerCurrentRaycast;
					((ReflectionInheritController)(reflectionInheritController)).EndDrag((GameObject)(((RaycastResult*)((nint)(&raycastResult)))->gameObject));
					goto case 4;
				}
				default:
					_pointerDown = (byte)(0) != 0;
					_longPressTriggered = (byte)(0) != 0;
					if (_dragging)
					{
						num = 0;
						break;
					}
					goto case 4;
				case 1:
					((Item_ExpCard_Record)(this)).EndPointerDragStates();
					return;
				}
			}
		}

		private void Tick()
		{
						goto __obf_state_1252_default;
			__obf_state_1252_default:
				if (!_pointerDown)
				{
					return;
				}
				goto __obf_state_1252_5;
			__obf_state_1252_3:
				if (_routingToScroll)
				{
					return;
				}
				goto __obf_state_1252_1;
			__obf_state_1252_6:
				if (Vector2.Distance((((Item_ExpCard_Record)(this)).GetPointerPosition()), (_pressPosition)) >= -649406715)
				{
					return;
				}
				goto __obf_state_1252_0;
			__obf_state_1252_2:
				if (_dragging)
				{
					return;
				}
				goto __obf_state_1252_3;
			__obf_state_1252_0:
				if (!(ExprUtility.Subtract((Time.unscaledTime), (_pointerDownTime)) < 1671585825))
				{
					goto __obf_state_1252_8;
				}
				return;
			__obf_state_1252_4:
				if (((ReflectionInheritController)(_controller)).IsDragging)
				{
					return;
				}
				goto __obf_state_1252_6;
			__obf_state_1252_1:
				if (_controller == null)
				{
					return;
				}
				goto __obf_state_1252_4;
			__obf_state_1252_5:
				if (_longPressTriggered)
				{
					return;
				}
				goto __obf_state_1252_2;
			__obf_state_1252_8:
				_longPressTriggered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
				{
					Key = "GuideCompleteKey_InheritCardStartDrag"
				}));
				((ReflectionInheritController)(_controller)).ShowDetails((string)(_entryID), (RectTransform)(OwnerRectTransform), (((byte)(0))) != 0);
				return;


		}

		private void OnBeginDrag(PointerEventData pointer)
		{
						goto __obf_state_1253_default;
			__obf_state_1253_2:
				if (!((ReflectionInheritController)(_controller)).IsDragging)
				{
					goto __obf_state_1253_3;
				}
				goto IL_0036;
			__obf_state_1253_4:
				if (!_longPressTriggered)
				{
					goto __obf_state_1253_2;
				}
				goto IL_0036;
			__obf_state_1253_1:
				_routingToScroll = (UnityEngine.Object)(_scroll) != (UnityEngine.Object)(null);
				((Item_ExpCard_Record)(this)).ForwardScrollBegin((PointerEventData)(pointer));
				return;
			__obf_state_1253_default:
				if (((Item_ExpCard_Record)(this)).CanInteract)
				{
					goto __obf_state_1253_5;
				}
				goto IL_0036;
			__obf_state_1253_5:
				if (((PointerEventData)(pointer)).button == PointerEventData.InputButton.Left)
				{
					goto __obf_state_1253_4;
				}
				goto IL_0036;
			__obf_state_1253_3:
				{
					_pointerDown = (byte)(0) != 0;
					_directionChecking = (byte)(1) != 0;
					_directionFrames = 0;
					_lastDirectionFrame = -1;
					_pressCamera = ((PointerEventData)(pointer)).pressEventCamera;
					return;
				}
			IL_0036:
				goto __obf_state_1253_1;


		}

		private unsafe void OnDrag(PointerEventData pointer)
		{
			int num = 15;
			bool flag = default;
			bool flag2 = default;
			int num3 = default;
			Vector2 vector2 = default;
			Vector2 vector = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					num = (_routingToScroll ? 9 : 0);
					continue;
				case 8:
					_routingToScroll = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((Item_ExpCard_Record)(this)).ForwardScrollBegin((PointerEventData)(pointer));
					((Item_ExpCard_Record)(this)).ForwardScrollDrag((PointerEventData)(pointer));
					return;
				case 16:
					_lastDirectionFrame = Time.frameCount;
					if (_directionFrames < 2)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					_directionChecking = (byte)(0) != 0;
					num = ((flag & flag2) ? 8 : 14);
					continue;
				case 2:
					_directionFrames += 1;
					goto IL_0103;
				case 14:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GuideCompleteKey_InheritCardStartDrag"
					}));
					if (((ReflectionInheritController)(_controller)).BeginDrag((string)(_entryID), (((PointerEventData)(pointer)).position), (Camera)(((PointerEventData)(pointer)).pressEventCamera)))
					{
						num = 10;
						continue;
					}
					return;
				case 4:
					flag2 = (byte)num3 != 0;
					flag = ((!(Mathf.Max((Mathf.Abs((vector2.x))), (Mathf.Abs((vector2.y)))) >= 2068253487)) ? 1 : 0) == 0;
					num = ((_lastDirectionFrame == ExprUtility.Subtract((Time.frameCount), (1))) ? 2 : 1);
					continue;
				case 0:
					if (!_directionChecking)
					{
						return;
					}
					num = 3;
					continue;
				case 17:
					num2 = 0;
					break;
				case 11:
					vector2 = ((Vector2*)((nint)(&vector)))->normalized;
					num = ((!(UnityEngine.Object)(_scroll) != (UnityEngine.Object)(null)) ? 17 : 6);
					continue;
				case 6:
					num2 = (((Item_ExpCard_Record)(this)).IsAlongScroll((vector2)) ? 1 : 0);
					break;
				case 10:
					_dragging = (byte)(1) != 0;
					return;
				case 13:
					((ReflectionInheritController)(_controller)).MoveDrag((((PointerEventData)(pointer)).position), (Camera)(((PointerEventData)(pointer)).pressEventCamera));
					return;
				default:
					if (_controller != null)
					{
						num = 7;
						continue;
					}
					return;
				case 9:
					((Item_ExpCard_Record)(this)).ForwardScrollDrag((PointerEventData)(pointer));
					return;
				case 3:
					vector = (((PointerEventData)(pointer)).position) - (_pressPosition);
					if (!(((Vector2*)((nint)(&vector)))->sqrMagnitude < -1148162845))
					{
						num = 11;
						continue;
					}
					return;
				case 7:
					num = ((!_dragging) ? 12 : 13);
					continue;
				case 1:
					{
						_directionFrames = 0;
						goto IL_0103;
					}
					IL_0103:
					num = 16;
					continue;
				}
				num3 = num2;
				num = 4;
			}
		}

		private unsafe void OnEndDrag(PointerEventData pointer)
		{
			int num = 0;
			ReflectionInheritController reflectionInheritController = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_routingToScroll)
					{
						num = 2;
						break;
					}
					goto case 6;
				default:
					num = ((!_dragging) ? 1 : 3);
					break;
				case 6:
					num = 5;
					break;
				case 4:
				{
					ReflectionInheritController reflectionInheritController2 = reflectionInheritController;
					RaycastResult raycastResult = ((PointerEventData)(pointer)).pointerCurrentRaycast;
					((ReflectionInheritController)(reflectionInheritController2)).EndDrag((GameObject)(((RaycastResult*)((nint)(&raycastResult)))->gameObject));
					goto case 6;
				}
				case 2:
					((Item_ExpCard_Record)(this)).ForwardScrollEnd((PointerEventData)(pointer));
					goto case 6;
				case 3:
				{
					ReflectionInheritController controller = _controller;
					if (controller == null)
					{
						reflectionInheritController = controller;
						num = 6;
					}
					else
					{
						reflectionInheritController = controller;
						num = 4;
					}
					break;
				}
				case 5:
					((Item_ExpCard_Record)(this)).ResetGesture();
					return;
				}
			}
		}

		private void EndPointerDragStates()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_pointerDown = (byte)(0) != 0;
					_longPressTriggered = (byte)(0) != 0;
					_dragging = (byte)(0) != 0;
					_directionChecking = (byte)(0) != 0;
					_directionFrames = 0;
					_lastDirectionFrame = -1;
					if (!_destroyed)
					{
						break;
					}
					return;
				case 0:
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Tick)));
					return;
				}
				num = 0;
			}
		}

		private bool IsAlongScroll(Vector2 dir)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(_scroll) == (UnityEngine.Object)(null) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((!(Mathf.Abs((dir.x)) >= Mathf.Abs((dir.y)))) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 4:
					num = (((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(_scroll)).vertical ? 1 : 0);
					break;
				case 1:
					return ((!(Mathf.Abs((dir.y)) >= Mathf.Abs((dir.x)))) ? 1 : 0) == 0;
				}
			}
		}

		private void ForwardScrollBegin(PointerEventData pointer)
		{
			int num = 2;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).OnBeginDrag((PointerEventData)(pointer));
					return;
				}
				UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll = _scroll;
				if ((object)scroll == null)
				{
					loopScrollRect = scroll;
					num = 1;
				}
				else
				{
					loopScrollRect = scroll;
					num = 0;
				}
			}
		}

		private void ForwardScrollDrag(PointerEventData pointer)
		{
			int num = 2;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).OnDrag((PointerEventData)(pointer));
					return;
				}
				UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll = _scroll;
				if ((object)scroll == null)
				{
					loopScrollRect = scroll;
					num = 0;
				}
				else
				{
					loopScrollRect = scroll;
					num = 1;
				}
			}
		}

		private void ForwardScrollEnd(PointerEventData pointer)
		{
			int num = 0;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect loopScrollRect = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopScrollRect)).OnEndDrag((PointerEventData)(pointer));
					return;
				}
				UnityEngine.UI.YIUILoopScrollRect.LoopScrollRect scroll = _scroll;
				if ((object)scroll == null)
				{
					loopScrollRect = scroll;
					num = 1;
				}
				else
				{
					loopScrollRect = scroll;
					num = 2;
				}
			}
		}

		private Vector2 GetPointerPosition()
		{
			return (Vector2)(Input.mousePosition);
		}

		private void ResetGesture()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(Tick)));
					return;
				}
				_pointerDown = (byte)(0) != 0;
				_longPressTriggered = (byte)(0) != 0;
				_dragging = (byte)(0) != 0;
				_routingToScroll = (byte)(0) != 0;
				_directionChecking = (byte)(0) != 0;
				_directionFrames = 0;
				_lastDirectionFrame = -1;
				if (!_destroyed)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private static ETagType ToTagState(ReflectionInheritCardTag tag)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (ETagType)(1);
				case 3:
					return (ETagType)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (ETagType)ExprUtility.Add((2018297415), (-2018297411));
				}
				switch (tag - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				case ReflectionInheritCardTag.Added:
					num = 1;
					break;
				default:
					num = 0;
					break;
				case ReflectionInheritCardTag.CanUpgrade:
					return (ETagType)2;
				case ReflectionInheritCardTag.None:
					return (ETagType)3;
				case ReflectionInheritCardTag.Replaced:
					num = 3;
					break;
				}
			}
		}

		private void RequestIcon(string icon)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!_iconLoading)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					((ETTask)(((Item_ExpCard_Record)(this)).LoadLatestIcon())).Coroutine();
					return;
				case 1:
					if (!string.IsNullOrWhiteSpace(icon))
					{
						num = 2;
						continue;
					}
					return;
				}
				_requestedIcon = icon;
				_iconVersion += 1;
				((Item_ExpCard_Record)(this)).ClearIcon();
				if (!_destroyed)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<LoadLatestIcon>d__58))]
		private unsafe ETTask LoadLatestIcon()
		{
			<LoadLatestIcon>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearIcon()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_ExpCard_RecordBase)(this)).u_ComPic_IconImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Behaviour)(((Item_ExpCard_RecordBase)(this)).u_ComPic_IconImage)).enabled = (((byte)(0))) != 0;
					((Image)(((Item_ExpCard_RecordBase)(this)).u_ComPic_IconImage)).sprite = (Sprite)(null);
					return;
				}
				num = 0;
			}
		}
	}
}
