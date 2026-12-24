namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_Dungeon_Difficulty : Item_Dungeon_DifficultyBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnimation>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Dungeon_Difficulty <>4__this;

			private RectTransform <inactiveStateTransform>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Dungeon_Difficulty item_Dungeon_Difficulty = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 3;
						ref <PlayShowAnimation>d__17 reference = default;
						RectTransform rectTransform2 = default;
						ref <PlayShowAnimation>d__17 reference3 = default;
						while (true)
						{
							ref <PlayShowAnimation>d__17 reference2;
							RectTransform rectTransform;
							switch (num2)
							{
							case 2:
								break;
							case 1:
								reference2 = ref reference;
								rectTransform = ((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).u_ComNormalRectTransform;
								goto IL_00ff;
							case 0:
								reference2 = ref reference;
								rectTransform = ((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).u_ComSelectRectTransform;
								goto IL_00ff;
							default:
								{
									if (!item_Dungeon_Difficulty._selected)
									{
										reference = ref this;
										num2 = 0;
									}
									else
									{
										reference = ref this;
										num2 = 1;
									}
									continue;
								}
								IL_00ff:
								rectTransform2 = rectTransform;
								reference3 = ref reference2;
								num2 = 2;
								continue;
							}
							break;
						}
						reference3.<inactiveStateTransform>5__2 = rectTransform2;
						((GameObject)(((UnityEngine.Component)(<inactiveStateTransform>5__2)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((Behaviour)(((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).u_ComClickNodeAnimator)).enabled = (((byte)(0))) != 0;
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_016e;
							default:
								eTTask = ((ETTask)(((UIAnimationAdapter)(((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).u_ComItem_Dungeon_DifficultyUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_016e;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_016e:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((GameObject)(((UnityEngine.Component)(<inactiveStateTransform>5__2)).gameObject)).SetActive((((byte)(1))) != 0);
								((Behaviour)(((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).u_ComClickNodeAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								((Item_Dungeon_Difficulty)(item_Dungeon_Difficulty)).ApplySelectAnim((((byte)(0))) != 0);
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<inactiveStateTransform>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<inactiveStateTransform>5__2 = null;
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

		private cfg.Cultivation.ScriptDifficultyItem _cfg;

		private int _totalRating;

		private Action<Item_Dungeon_Difficulty> _clickAction;

		private const string SelectedAnimState = "UI_Item_Dungeon_Difficulty_Selected";

		private const string CancelAnimState = "UI_Item_Dungeon_Difficulty_Cancel";

		private const int TipsTitleTextID = 300873;

		private bool _selected;

		public bool IsLocked
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((cfg.Cultivation.ScriptDifficultyItem)(_cfg)).MemoryCardPointThreshold > _totalRating;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((_cfg == null) ? 2 : 1);
				}
			}
		}

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnDifficultyClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_DifficultyBase)(this)).u_ComBtn_TipsUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnTipsClick)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_Dungeon_Difficulty)(this)).ApplySelectAnim((((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			_clickAction = null;
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnDifficultyClick)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Dungeon_DifficultyBase)(this)).u_ComBtn_TipsUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnTipsClick)));
		}

		private void OnDifficultyClick()
		{
			int num = 2;
			Action<Item_Dungeon_Difficulty> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(this);
					return;
				}
				Action<Item_Dungeon_Difficulty> clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 1;
				}
				else
				{
					action = clickAction;
					num = 0;
				}
			}
		}

		private void OnTipsClick()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_cfg == null)
					{
						return;
					}
					break;
				case 0:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
					{
						target = ((UnityEngine.Component)(((Item_Dungeon_DifficultyBase)(this)).u_ComBtn_TipsUIButton)).GetComponent<RectTransform>(),
						title = YIUIL10N.GetText((300873)),
						desc = ((Item_Dungeon_Difficulty)(this)).GetPopupTipsText(),
						corner = (TipsAlignCorner)ExprUtility.Xor((-2097817526), (-2097817525)),
						dir = (TipsAlignDir)(0)
					}), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		public void SetClickAction(Action<Item_Dungeon_Difficulty> action)
		{
			_clickAction = action;
		}

		public void SetData(global::cfg.Cultivation.ScriptDifficultyItem cfg, int totalRating, bool selected)
		{
			int num = 2;
			Item_Dungeon_Difficulty item_Dungeon_Difficulty3 = default;
			Item_Dungeon_Difficulty item_Dungeon_Difficulty = default;
			int num2 = default;
			while (true)
			{
				Item_Dungeon_Difficulty item_Dungeon_Difficulty2;
				int num3;
				switch (num)
				{
				case 0:
					if (!((Item_Dungeon_Difficulty)(this)).IsLocked)
					{
						item_Dungeon_Difficulty3 = this;
						num = 3;
					}
					else
					{
						item_Dungeon_Difficulty3 = this;
						num = 1;
					}
					break;
				default:
				{
					_cfg = cfg;
					_totalRating = totalRating;
					bool flag = CommissionPrepUtil.IsRunning();
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_DifficultyBase)(this)).u_ComImg_MaskRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Dungeon_DifficultyBase)(this)).u_ComImg_MaskRectTransform_1)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (cfg != null)
					{
						num = 0;
						break;
					}
					return;
				}
				case 3:
					item_Dungeon_Difficulty2 = item_Dungeon_Difficulty3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ed;
				case 1:
					item_Dungeon_Difficulty2 = item_Dungeon_Difficulty3;
					num3 = 1;
					goto IL_00ed;
				case 4:
					{
						((Item_Dungeon_DifficultyBase)(item_Dungeon_Difficulty)).ApplyStateRaidStates((Item_Dungeon_DifficultyBase.ERaidStates)(num2));
						((Item_Dungeon_Difficulty)(this)).SetSelected(((selected ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_LevelTextMeshProUGUI_Selected)).text = (string)(ZString.Format((string)("LV{0}"), (((cfg.Cultivation.ScriptDifficultyItem)(cfg)).Difficulty)));
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_Level_NormalTextMeshProUGUI_Normal)).text = (string)(ZString.Format((string)("Lv{0}"), (((cfg.Cultivation.ScriptDifficultyItem)(cfg)).Difficulty)));
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_Level_LockTextMeshProUGUI_Normal_Lock)).text = (string)(ZString.Format((string)("Lv{0}"), (((cfg.Cultivation.ScriptDifficultyItem)(cfg)).Difficulty)));
						string text = ZString.Format((string)("( {0} )"), (((cfg.Cultivation.ScriptDifficultyItem)(cfg)).MemoryCardPointThreshold));
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Selected)).text = (string)(text);
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Selected_Lock)).text = (string)(text);
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Normal)).text = (string)(text);
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Normal_Lock)).text = (string)(text);
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_ContentTextMeshProUGUI_Selected)).text = (string)(Item_Dungeon_Difficulty.GetTextOrTodo((((cfg.Cultivation.ScriptDifficultyItem)(cfg)).TxtContent)));
						((TMP_Text)(((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RewardTextMeshProUGUI_Selected)).text = (string)(Item_Dungeon_Difficulty.GetTextOrTodo((((cfg.Cultivation.ScriptDifficultyItem)(cfg)).TxtTips)));
						return;
					}
					IL_00ed:
					num2 = num3;
					item_Dungeon_Difficulty = item_Dungeon_Difficulty2;
					num = 4;
					break;
				}
			}
		}

		public void SetSelected(bool selected, bool playAnim)
		{
			bool flag = ((_selected == selected) ? 1 : 0) == 0;
			_selected = selected;
			((Item_Dungeon_Difficulty)(this)).ApplySelectAnim((((playAnim & flag) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimation>d__17))]
		public unsafe ETTask PlayShowAnimation()
		{
			<PlayShowAnimation>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplySelectAnim(bool fromStart)
		{
			int num = 0;
			Animator animator3 = default;
			object obj3 = default;
			int num5 = default;
			object obj2 = default;
			Animator animator = default;
			object obj = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Animator animator4;
				object obj4;
				int num7;
				float num6;
				switch (num)
				{
				case 7:
					((Animator)(((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeAnimator)).Update((1913848805));
					return;
				case 4:
					animator4 = animator3;
					obj4 = obj3;
					num7 = num5;
					num6 = 1913848805;
					goto IL_015c;
				case 5:
				{
					string text = (string)obj2;
					Animator animator2 = ((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeAnimator;
					int num4 = 0;
					if (!fromStart)
					{
						num5 = num4;
						obj3 = text;
						animator3 = animator2;
						num = 6;
					}
					else
					{
						num5 = num4;
						obj3 = text;
						animator3 = animator2;
						num = 4;
					}
					break;
				}
				case 2:
					((Animator)(animator)).Play((string)(obj), (num2), (num3));
					if (!fromStart)
					{
						num = 7;
						break;
					}
					return;
				case 6:
					animator4 = animator3;
					obj4 = obj3;
					num7 = num5;
					num6 = 1908845755;
					goto IL_015c;
				default:
					if ((UnityEngine.Object)(((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					obj2 = (_selected ? "UI_Item_Dungeon_Difficulty_Selected" : "UI_Item_Dungeon_Difficulty_Cancel");
					num = 5;
					break;
				case 1:
					{
						if (((Behaviour)(((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeAnimator)).isActiveAndEnabled)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_015c:
					num3 = num6;
					num2 = num7;
					obj = obj4;
					animator = animator4;
					num = 2;
					break;
				}
			}
		}

		private static string GetTextOrTodo(int textID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (textID <= 0)
					{
						return "TODO";
					}
					break;
				case 1:
					return YIUIL10N.GetText((textID));
				}
				num = 1;
			}
		}

		private string GetPopupTipsText()
		{
						goto __obf_state_660_default;
			__obf_state_660_2:
				if (((cfg.Cultivation.ScriptDifficultyItem)(_cfg)).TxtPopupTips <= 0)
				{
					goto IL_0051;
				}
				goto __obf_state_660_0;
			__obf_state_660_default:
				if (_cfg != null)
				{
					goto __obf_state_660_2;
				}
				goto IL_0051;
			__obf_state_660_0:
				{
					return YIUIL10N.GetText((((cfg.Cultivation.ScriptDifficultyItem)(_cfg)).TxtPopupTips));
				}
			IL_0051:
				return "TODO";


		}
	}
}
