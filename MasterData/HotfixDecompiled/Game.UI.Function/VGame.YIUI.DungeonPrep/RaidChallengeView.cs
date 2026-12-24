namespace VGame.YIUI.DungeonPrep
{
	public sealed class RaidChallengeView : RaidChallengeViewBase, IYIUIOpen<RaidChallengeViewOpenArgs>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public RaidChallengeViewOpenArgs args;

			public RaidChallengeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				RaidChallengeView raidChallengeView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 23 : 14);
					ETTask eTTask = default;
					Action<int> action = default;
					ScenarioComponent scenarioComponent = default;
					RaidChallengeView raidChallengeView3 = default;
					int num4 = default;
					object obj2 = default;
					RaidChallengeView raidChallengeView4 = default;
					int autoMaxDifficulty = default;
					cfg.Cultivation.CCultivationScriptDifficulty cCultivationScriptDifficulty = default;
					while (true)
					{
						object obj;
						RaidChallengeView raidChallengeView2;
						int num3;
						switch (num2)
						{
						case 7:
							((ETTask)(eTTask)).GetResult();
							num2 = ((args != null) ? 5 : 19);
							continue;
						case 10:
							action(raidChallengeView._selectedDifficulty);
							goto case 4;
						case 13:
							((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(raidChallengeView)).u_ComLineRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_0136;
						case 8:
						{
							Action<int> onDifficultyChanged = raidChallengeView._onDifficultyChanged;
							if (onDifficultyChanged == null)
							{
								action = onDifficultyChanged;
								num2 = 4;
							}
							else
							{
								action = onDifficultyChanged;
								num2 = 10;
							}
							continue;
						}
						case 20:
							((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(raidChallengeView._raidListLoop)).CanDrag = ((raidChallengeView._editable ? ((byte)1) : ((byte)0))) != 0;
							scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
							if (scenarioComponent != null)
							{
								raidChallengeView3 = raidChallengeView;
								num2 = 0;
							}
							else
							{
								raidChallengeView3 = raidChallengeView;
								num2 = 2;
							}
							continue;
						case 19:
							flag = (byte)(0) != 0;
							break;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d9;
						case 9:
							((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(raidChallengeView._raidListLoop)).SetDataRefresh((IList<cfg.Cultivation.ScriptDifficultyItem>)(raidChallengeView._difficulties), (num4), (((byte)(1))) != 0);
							((RaidChallengeView)(raidChallengeView)).RefreshSelectStates((((byte)(0))) != 0);
							((RaidChallengeView)(raidChallengeView)).PlayItemShowAnimations();
							raidChallengeView._lineLastCenterX = -1957450635;
							raidChallengeView._lineLastWidth = -1957450635;
							((RaidChallengeView)(raidChallengeView)).UpdateLine();
							goto IL_0136;
						case 21:
							if (obj2 != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_00bc;
						case 4:
							num2 = 9;
							continue;
						case 15:
							raidChallengeView4._autoMaxDifficulty = (byte)autoMaxDifficulty != 0;
							((Item_CommonSwitch)(((RaidChallengeViewBase)(raidChallengeView)).u_UIItem_CommonSwitch)).SetSwitchState(((raidChallengeView._autoMaxDifficulty ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
							((TMP_Text)(((RaidChallengeViewBase)(raidChallengeView)).u_ComTxt_RatingTextMeshProUGUI)).text = (string)(ZString.Format((string)("( {0} )"), (raidChallengeView._totalRating)));
							num2 = ((raidChallengeView._difficulties.Count > 0) ? 22 : 17);
							continue;
						case 22:
							num4 = ((RaidChallengeView)(raidChallengeView)).ResolveInitialIndex((args.InitialDifficulty));
							raidChallengeView._selectedDifficulty = ((cfg.Cultivation.ScriptDifficultyItem)(raidChallengeView._difficulties[num4])).Difficulty;
							if (raidChallengeView._editable)
							{
								num2 = 11;
								continue;
							}
							goto case 4;
						case 16:
							raidChallengeView._difficulties.AddRange(((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList);
							goto IL_00bc;
						case 1:
							((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(raidChallengeView)).u_ComPanel_RightTopRectTransform)).gameObject)).SetActive(((raidChallengeView._editable ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0509;
						case 5:
							raidChallengeView._difficulties.Clear();
							cCultivationScriptDifficulty = ((cfg.Cultivation.TbCultivationScriptDifficulty)(((Tables)(CfgManager.tables)).TbCultivationScriptDifficulty)).GetOrDefault((args.ScriptID));
							if (cCultivationScriptDifficulty == null)
							{
								obj = null;
								goto IL_0530;
							}
							num2 = 6;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d9;
						case 6:
							obj = ((cfg.Cultivation.CCultivationScriptDifficulty)(cCultivationScriptDifficulty)).ScriptDifficultyItemList;
							goto IL_0530;
						case 18:
							raidChallengeView._totalRating = args.TotalRating;
							raidChallengeView._onDifficultyChanged = args.OnDifficultyChanged;
							raidChallengeView._editable = args.Editable;
							if ((UnityEngine.Object)(((RaidChallengeViewBase)(raidChallengeView)).u_ComPanel_RightTopRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_0509;
						case 2:
							raidChallengeView2 = raidChallengeView3;
							num3 = 0;
							goto IL_055a;
						case 0:
							raidChallengeView2 = raidChallengeView3;
							num3 = (((ScenarioComponent)(scenarioComponent)).GetAutoMaxDifficulty() ? 1 : 0);
							goto IL_055a;
						case 17:
							if ((UnityEngine.Object)(((RaidChallengeViewBase)(raidChallengeView)).u_ComLineRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 13;
								continue;
							}
							goto IL_0136;
						case 11:
							if (raidChallengeView._selectedDifficulty != args.InitialDifficulty)
							{
								num2 = 8;
								continue;
							}
							goto case 4;
						case 12:
							{
								((RaidChallengeView)(raidChallengeView)).RefreshCommissionRunningTips();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01d9:
							num2 = 7;
							continue;
							IL_055a:
							autoMaxDifficulty = num3;
							raidChallengeView4 = raidChallengeView2;
							num2 = 15;
							continue;
							IL_0136:
							num2 = 12;
							continue;
							IL_0530:
							obj2 = obj;
							num2 = 21;
							continue;
							IL_0509:
							num2 = 20;
							continue;
							IL_00bc:
							num2 = 18;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float LineInset = 100f;

		private const int LockedDifficultyTipsTextID = 300761;

		private const int AutoMaxLockedTipsTextID = 300762;

		private YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty> _raidListLoop;

		private readonly List<cfg.Cultivation.ScriptDifficultyItem> _difficulties = new List<cfg.Cultivation.ScriptDifficultyItem>();

		private int _totalRating;

		private int _selectedDifficulty;

		private Action<int> _onDifficultyChanged;

		private bool _autoMaxDifficulty;

		private bool _editable = (byte)(1) != 0;

		private float _lineLastCenterX = -1957450635;

		private float _lineLastWidth = -1957450635;

		public bool IsAutoMaxDifficultyOn => _autoMaxDifficulty;

		public RectTransform GuideSwitchAreaRect
		{
			get
			{
								goto __obf_state_664_default;
				__obf_state_664_default:
					if (_editable)
					{
						goto __obf_state_664_0;
					}
					goto IL_0040;
				__obf_state_664_0:
					if ((UnityEngine.Object)(((RaidChallengeViewBase)(this)).u_ComPanel_RightTopRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_664_3;
					}
					goto IL_0040;
				__obf_state_664_3:
					if (((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(this)).u_ComPanel_RightTopRectTransform)).gameObject)).activeInHierarchy)
					{
						goto __obf_state_664_2;
					}
					goto IL_0040;
				__obf_state_664_2:
					{
						return ((RaidChallengeViewBase)(this)).u_ComPanel_RightTopRectTransform;
					}
				IL_0040:
					return null;


			}
		}

		public RectTransform GuideSelectedDifficultyItemRect
		{
			get
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = ((RaidChallengeView)(this)).FindIndexByDifficulty((_selectedDifficulty));
						if (num2 >= 0)
						{
							break;
						}
						return null;
					case 1:
						return ((RaidChallengeView)(this)).GetGuideDifficultyItemRect((ExprUtility.Add((num2), (1))));
					}
					num = 1;
				}
			}
		}

		protected override void Initialize()
		{
			_raidListLoop = ((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(new YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect, RenderItem))).SetOnFocusChanged((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>.FocusChanged)(new YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>.FocusChanged(OnItemFocusChanged))))).SetOnSnap((System.Action)(null), (System.Action)(new System.Action(OnSnapEnd)));
			((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).onValueChanged)).AddListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnScrollValueChanged)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnListBeginDrag)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(new Action<PointerEventData>(OnListEndDrag)));
			YIUIUpdateHelper.ListenUpdate((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).gameObject), (System.Action)(new System.Action(UpdateLine)));
			((Item_CommonSwitch)(((RaidChallengeViewBase)(this)).u_UIItem_CommonSwitch)).SetClickAction((System.Action)(new System.Action(OnSwitchClick)));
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
			_onDifficultyChanged = null;
			((UnityEvent<Vector2>)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).onValueChanged)).RemoveListener((UnityAction<Vector2>)(new UnityAction<Vector2>(OnScrollValueChanged)));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).SetOnBeginDragCB((Action<PointerEventData>)(null));
			((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).SetOnEndDragCB((Action<PointerEventData>)(null));
			YIUIUpdateHelper.UnListenUpdate((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).gameObject), (System.Action)(new System.Action(UpdateLine)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(RaidChallengeViewOpenArgs args)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RefreshCommissionRunningTips()
		{
			CommissionPrepUtil.ApplyCountDown((RectTransform)(((RaidChallengeViewBase)(this)).u_ComCountDownTipsRectTransform), (Tips_Commission_CountDown)(((RaidChallengeViewBase)(this)).u_UITips_Commission_CountDown));
			((RaidChallengeView)(this)).ApplyRaidListScroll();
		}

		private void ApplyRaidListScroll()
		{
			int num = 0;
			YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty> yIUISnapLoopScroll3 = default;
			bool flag = default;
			YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty> yIUISnapLoopScroll = default;
			int num2 = default;
			while (true)
			{
				YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty> yIUISnapLoopScroll2;
				int num3;
				switch (num)
				{
				case 2:
					yIUISnapLoopScroll2 = yIUISnapLoopScroll3;
					num3 = (((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00a7;
				case 3:
					yIUISnapLoopScroll2 = yIUISnapLoopScroll3;
					num3 = 0;
					goto IL_00a7;
				case 1:
					{
						((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(yIUISnapLoopScroll)).CanDrag = (((byte)num2)) != 0;
						return;
					}
					IL_00a7:
					num2 = num3;
					yIUISnapLoopScroll = yIUISnapLoopScroll2;
					num = 1;
					continue;
				}
				flag = CommissionPrepUtil.IsRunning();
				((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).horizontal = ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty> raidListLoop = _raidListLoop;
				if (_editable)
				{
					yIUISnapLoopScroll3 = raidListLoop;
					num = 2;
				}
				else
				{
					yIUISnapLoopScroll3 = raidListLoop;
					num = 3;
				}
			}
		}

		private void OnScrollValueChanged(Vector2 _)
		{
			((RaidChallengeView)(this)).UpdateLine();
		}

		private void OnListBeginDrag(PointerEventData _)
		{
						goto __obf_state_665_default;
			__obf_state_665_2:
				if (!_autoMaxDifficulty)
				{
					return;
				}
				goto __obf_state_665_0;
			__obf_state_665_default:
				if (!_editable)
				{
					return;
				}
				goto __obf_state_665_2;
			__obf_state_665_0:
				((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).CanDrag = (((byte)(0))) != 0;
				RaidChallengeView.ShowTips((300762));
				return;


		}

		private void OnListEndDrag(PointerEventData _)
		{
			int num = 5;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((RaidChallengeView)(this)).ApplyRaidListScroll();
					if (!_editable)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					num4 = ((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).FocusIndex;
					if (num4 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 7:
					((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).ScrollToSelectIndex((num3), (((byte)(1))) != 0);
					return;
				case 2:
					if (!((RaidChallengeView)(this)).IsLockedAt((num4)))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					num = (_autoMaxDifficulty ? 0 : 4);
					break;
				case 1:
					num2 = ((RaidChallengeView)(this)).FindNearestUnlockedIndex((num4));
					if (num2 < 0)
					{
						return;
					}
					num = 6;
					break;
				case 0:
					num3 = ((RaidChallengeView)(this)).FindHighestUnlockedIndex();
					if (num3 < 0)
					{
						return;
					}
					num = 7;
					break;
				case 6:
					((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).ScrollToSelectIndexContinuous((num2), (645235676), (System.Action)(null));
					RaidChallengeView.ShowTips((300761));
					return;
				}
			}
		}

		public RectTransform GetGuideDifficultyItemRect(int order)
		{
			Item_Dungeon_Difficulty item_Dungeon_Difficulty = default;
						goto __obf_state_666_default;
			__obf_state_666_1:
				if (order > _difficulties.Count)
				{
					goto IL_0024;
				}
				goto __obf_state_666_0;
			__obf_state_666_default:
				if (order > 0)
				{
					goto __obf_state_666_1;
				}
				goto IL_0024;
			__obf_state_666_0:
				item_Dungeon_Difficulty = ((YIUILoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).List)).GetItemByIndex((ExprUtility.Subtract((order), (1))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				if (item_Dungeon_Difficulty != null)
				{
					goto __obf_state_666_2;
				}
				goto IL_0022;
			__obf_state_666_2:
				if (!((GameObject)(item_Dungeon_Difficulty.OwnerGameObject)).activeInHierarchy)
				{
					goto IL_0022;
				}
				goto __obf_state_666_3;
			__obf_state_666_3:
				{
					return item_Dungeon_Difficulty.OwnerRectTransform;
				}
			IL_0024:
				return null;
			IL_0022:
				return null;


		}

		private void RenderItem(int index, cfg.Cultivation.ScriptDifficultyItem data, Item_Dungeon_Difficulty item, bool select)
		{
			((Item_Dungeon_Difficulty)(item)).SetClickAction((Action<Item_Dungeon_Difficulty>)(new Action<Item_Dungeon_Difficulty>(OnItemClick)));
			((Item_Dungeon_Difficulty)(item)).SetData((cfg.Cultivation.ScriptDifficultyItem)(data), (_totalRating), (((((cfg.Cultivation.ScriptDifficultyItem)(data)).Difficulty == _selectedDifficulty) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnItemFocusChanged(int index, cfg.Cultivation.ScriptDifficultyItem data, Item_Dungeon_Difficulty item)
		{
			int num = 3;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					_selectedDifficulty = ((cfg.Cultivation.ScriptDifficultyItem)(data)).Difficulty;
					((RaidChallengeView)(this)).RefreshSelectStates((((byte)(1))) != 0);
					Action<int> onDifficultyChanged = _onDifficultyChanged;
					if (onDifficultyChanged == null)
					{
						action = onDifficultyChanged;
						num = 5;
					}
					else
					{
						action = onDifficultyChanged;
						num = 0;
					}
					break;
				}
				case 2:
					if (((cfg.Cultivation.ScriptDifficultyItem)(data)).Difficulty != _selectedDifficulty)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					if (((cfg.Cultivation.ScriptDifficultyItem)(data)).MemoryCardPointThreshold > _totalRating)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					return;
				default:
					if (_editable && data != null)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					action(_selectedDifficulty);
					return;
				}
			}
		}

		private void OnSnapEnd()
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_667_default;
			__obf_state_667_6:
				num3 = ((RaidChallengeView)(this)).FindNearestUnlockedIndex((num2));
				if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_667_3;
				}
				goto IL_0054;
			__obf_state_667_3:
				((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).ScrollToSelectIndex((num3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0054;
			__obf_state_667_default:
				if (!_editable)
				{
					return;
				}
				goto __obf_state_667_4;
			__obf_state_667_4:
				num2 = ((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).FocusIndex;
				if (num2 >= 0)
				{
					goto __obf_state_667_0;
				}
				return;
			__obf_state_667_0:
				if (num2 < _difficulties.Count)
				{
					goto __obf_state_667_2;
				}
				return;
			__obf_state_667_2:
				if (!((RaidChallengeView)(this)).IsLockedAt((num2)))
				{
					return;
				}
				goto __obf_state_667_6;
			__obf_state_667_5:
				{
					RaidChallengeView.ShowTips((300761));
					return;
				}
			IL_0054:
				goto __obf_state_667_5;


		}

		private void OnItemClick(Item_Dungeon_Difficulty item)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[num2])).Difficulty == _selectedDifficulty)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					RaidChallengeView.ShowTips((300761));
					return;
				case 6:
					num = ((!_autoMaxDifficulty) ? 0 : 7);
					break;
				case 0:
					num = (((Item_Dungeon_Difficulty)(item)).IsLocked ? 3 : 1);
					break;
				case 5:
					num2 = ((YIUILoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).List)).GetItemIndex((Item_Dungeon_Difficulty)(item));
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					return;
				default:
					if (!_editable || item == null)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					RaidChallengeView.ShowTips((300762));
					return;
				case 1:
					((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).ScrollToSelectIndex((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		private void OnSwitchClick()
		{
			int num = 1;
			int num2 = default;
			ScenarioComponent scenarioComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).ScrollToSelectIndex((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					DungeonNewbieGuide.FireComplete((string)("RaidChallenge_autoMaxSwitch_on"));
					num2 = ((RaidChallengeView)(this)).FindHighestUnlockedIndex();
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 3:
					((ScenarioComponent)(scenarioComponent)).SetAutoMaxDifficulty(((_autoMaxDifficulty ? ((byte)1) : ((byte)0))) != 0);
					goto case 0;
				case 0:
					num = 4;
					break;
				case 4:
					((Item_CommonSwitch)(((RaidChallengeViewBase)(this)).u_UIItem_CommonSwitch)).SetSwitchState(((_autoMaxDifficulty ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					if (!_autoMaxDifficulty)
					{
						return;
					}
					num = 2;
					break;
				case 6:
				{
					_autoMaxDifficulty = (_autoMaxDifficulty ? 1 : 0) == 0;
					ScenarioComponent scenarioComponent2 = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					if (scenarioComponent2 == null)
					{
						scenarioComponent = scenarioComponent2;
						num = 0;
					}
					else
					{
						scenarioComponent = scenarioComponent2;
						num = 3;
					}
					break;
				}
				default:
					if (_editable)
					{
						num = 6;
						break;
					}
					return;
				}
			}
		}

		private void RefreshSelectStates(bool playAnim)
		{
			int num = 3;
			Item_Dungeon_Difficulty item_Dungeon_Difficulty2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Item_Dungeon_Difficulty)(item_Dungeon_Difficulty2)).SetSelected((((((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[num2])).Difficulty == _selectedDifficulty) ? ((byte)1) : ((byte)0))) != 0, ((playAnim ? ((byte)1) : ((byte)0))) != 0);
					goto case 0;
				case 1:
					num2 += 1;
					goto IL_007a;
				case 0:
					num = 1;
					break;
				default:
					num2 = 0;
					goto IL_007a;
				case 4:
					if (num2 < _difficulties.Count)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					{
						Item_Dungeon_Difficulty item_Dungeon_Difficulty = ((YIUILoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).List)).GetItemByIndex((num2), (((byte)(0))) != 0);
						if (item_Dungeon_Difficulty == null)
						{
							item_Dungeon_Difficulty2 = item_Dungeon_Difficulty;
							num = 0;
						}
						else
						{
							item_Dungeon_Difficulty2 = item_Dungeon_Difficulty;
							num = 2;
						}
						break;
					}
					IL_007a:
					num = 4;
					break;
				}
			}
		}

		private void PlayItemShowAnimations()
		{
			int num = 0;
			int num2 = default;
			Item_Dungeon_Difficulty item_Dungeon_Difficulty = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 3:
					if (num2 >= _difficulties.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					break;
				case 1:
					item_Dungeon_Difficulty = ((YIUILoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(((YIUISnapLoopScroll<cfg.Cultivation.ScriptDifficultyItem, Item_Dungeon_Difficulty>)(_raidListLoop)).List)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_Dungeon_Difficulty != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 2:
					{
						((ETTask)(((Item_Dungeon_Difficulty)(item_Dungeon_Difficulty)).PlayShowAnimation())).Coroutine();
						goto IL_0044;
					}
					IL_0044:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		private int ResolveInitialIndex(int initialDifficulty)
		{
			int num2 = default;
						goto __obf_state_668_default;
			__obf_state_668_1:
				if (_editable)
				{
					goto __obf_state_668_3;
				}
				goto IL_00bd;
			__obf_state_668_default:
				num2 = ((RaidChallengeView)(this)).FindIndexByDifficulty((initialDifficulty));
				if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_668_1;
				}
				goto IL_0022;
			__obf_state_668_3:
				if (((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[num2])).MemoryCardPointThreshold > _totalRating)
				{
					goto IL_0022;
				}
				goto IL_00bd;
			__obf_state_668_4:
				num2 = ((RaidChallengeView)(this)).FindHighestUnlockedIndex();
				if (num2 < 0)
				{
					goto __obf_state_668_0;
				}
				return num2;
			__obf_state_668_0:
				{
					return 0;
				}
			IL_0022:
				goto __obf_state_668_4;
			IL_00bd:
				return num2;


		}

		private int FindIndexByDifficulty(int difficulty)
		{
			int num2 = default;
						goto __obf_state_669_default;
			__obf_state_669_2:
				num2 += 1;
				goto IL_001e;
			__obf_state_669_0:
				if (num2 < _difficulties.Count)
				{
					goto __obf_state_669_3;
				}
				return -1;
			__obf_state_669_3:
				if (((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[num2])).Difficulty != difficulty)
				{
					goto __obf_state_669_2;
				}
				return num2;
			__obf_state_669_default:
				{
					num2 = 0;
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_669_0;


		}

		private bool IsLockedAt(int index)
		{
			return ((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[index])).MemoryCardPointThreshold > _totalRating;
		}

		private int FindNearestUnlockedIndex(int from)
		{
			int num = 4;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num4 < _difficulties.Count)
					{
						num = 1;
						continue;
					}
					return -1;
				case 3:
					if (!((RaidChallengeView)(this)).IsLockedAt((num3)))
					{
						return num3;
					}
					goto IL_00b1;
				case 0:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00ec;
				case 1:
					num3 = from - num4;
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 6:
					num2 = ExprUtility.Add((from), (num4));
					if (num2 < _difficulties.Count)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num4 = 1;
					goto IL_00ec;
				case 2:
					{
						if (!((RaidChallengeView)(this)).IsLockedAt((num2)))
						{
							return num2;
						}
						break;
					}
					IL_00b1:
					num = 6;
					continue;
					IL_00ec:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		private static void ShowTips(int textID)
		{
			string text = Lang.GetText((textID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((174289896));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}

		private int FindHighestUnlockedIndex()
		{
			int num2 = default;
						goto __obf_state_670_default;
			__obf_state_670_0:
				if (num2 >= 0)
				{
					goto __obf_state_670_3;
				}
				return -1;
			__obf_state_670_3:
				if (((cfg.Cultivation.ScriptDifficultyItem)(_difficulties[num2])).MemoryCardPointThreshold <= _totalRating)
				{
					return num2;
				}
				goto __obf_state_670_1;
			__obf_state_670_default:
				num2 = _difficulties.Count - (1);
				goto IL_0036;
			__obf_state_670_1:
				{
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0036;
				}
			IL_0036:
				goto __obf_state_670_0;


		}

		private unsafe void UpdateLine()
		{
			int num = 7;
			RectTransform rectTransform3 = default;
			RectTransform rectTransform4 = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			float x = default;
			float num6 = default;
			float num5 = default;
			float num3 = default;
			float num7 = default;
			float num2 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				default:
					rectTransform3 = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((RaidChallengeViewBase)(this)).u_ComRaidListSnapLoopHorizontalScrollRect)).content;
					rectTransform4 = ((Transform)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 0:
				{
					RectTransform rectTransform5 = rectTransform2;
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					Vector3 vector2 = ((Transform)(rectTransform5)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->min)));
					RectTransform rectTransform6 = rectTransform;
					rect = ((RectTransform)(rectTransform)).rect;
					Vector3 vector3 = ((Transform)(rectTransform6)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->max)));
					x = ((Transform)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).lossyScale.x;
					float num8 = -1148162845 * x;
					num6 = vector2.x + num8;
					num5 = vector3.x - num8;
					if (!Mathf.Approximately((x), (1913848805)))
					{
						num = 10;
						break;
					}
					num4 = 1913848805;
					goto IL_0338;
				}
				case 5:
					((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					rectTransform2 = ((Transform)(rectTransform3)).GetChild((0)) as RectTransform;
					rectTransform = ((Transform)(rectTransform3)).GetChild((((Transform)(rectTransform3)).childCount - ExprUtility.Xor((-2097817526), (-2097817525)))) as RectTransform;
					if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					if (Mathf.Abs((ExprUtility.Subtract((num3), (_lineLastWidth)))) < 755033775)
					{
						return;
					}
					goto IL_024d;
				case 8:
					if ((UnityEngine.Object)(rectTransform4) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 9;
					break;
				case 9:
					num = ((((Transform)(rectTransform3)).childCount >= (1)) ? 2 : 5);
					break;
				case 6:
					num3 = num7;
					num2 = ExprUtility.Add((num6), (num5)) * 1671585825;
					if (Mathf.Abs((num2 - _lineLastCenterX)) < 755033775)
					{
						num = 1;
						break;
					}
					goto IL_024d;
				case 3:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 10:
					num4 = Mathf.Max((1913848805), (ExprUtility.Divide((num5 - num6), (x))));
					goto IL_0338;
				case 4:
					{
						_lineLastCenterX = num2;
						_lineLastWidth = num3;
						((RectTransform)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (num3));
						Vector3 vector = ((Transform)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).position;
						vector.x = num2;
						((Transform)(((RaidChallengeViewBase)(this)).u_ComLineRectTransform)).position = (vector);
						return;
					}
					IL_0338:
					num7 = num4;
					num = 6;
					break;
					IL_024d:
					num = 4;
					break;
				}
			}
		}
	}
}
