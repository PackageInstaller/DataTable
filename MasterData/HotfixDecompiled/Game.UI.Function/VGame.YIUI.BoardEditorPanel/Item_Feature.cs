namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Item_Feature : Item_FeatureBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ClearData>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Feature <>4__this;

			public bool bShowAnime;

			private int <version>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Feature item_Feature = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (item_Feature.FeatureID == -1)
							{
								break;
							}
							goto IL_0177;
						case 2:
							eTTask = ((ETTask)(((Item_Feature)(item_Feature)).HideAnime())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01ec;
						case 6:
							if (((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(item_Feature)).u_ComTipsRectTransform)).gameObject)).activeSelf)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b9;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ec;
						default:
							<version>5__2 = (item_Feature.clearVersion += 1);
							if (!((GameObject)(item_Feature.OwnerGameObject)).activeSelf)
							{
								num2 = 4;
								continue;
							}
							goto IL_0177;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((Item_Feature)(item_Feature)).CloseTip();
							goto IL_00b9;
						case 3:
							item_Feature.FeatureID = -1;
							if (bShowAnime)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e8;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (<version>5__2 != item_Feature.clearVersion)
							{
								break;
							}
							goto IL_00e8;
						case 0:
							{
								((GameObject)(item_Feature.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((Transform)(((GameObject)(item_Feature.OwnerGameObject)).transform)).SetAsLastSibling();
								break;
							}
							IL_0177:
							num2 = 6;
							continue;
							IL_00e8:
							num2 = 0;
							continue;
							IL_01ec:
							num2 = 5;
							continue;
							IL_00b9:
							num2 = 3;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideAnime>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Feature <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Feature item_Feature = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_FeatureBase)(item_Feature)).u_ComItem_FeatureAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Item_Feature_Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006f;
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
							IL_006f:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ShowAnime>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Feature <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Feature item_Feature = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_FeatureBase)(item_Feature)).u_ComItem_FeatureAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Item_Feature_Show1"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012c;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012c:
							num2 = 2;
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

		public int FeatureID;

		public FeatureBuildConf curData;

		protected BoardData curBoardData;

		protected BattleBuildConf curBattleConf;

		public FeatureList root;

		protected Transform oldTipsParent;

		private Vector2 oldTipsPosition;

		private Color lockedTipsTitleColor;

		private int clearVersion;

		public int NoLogicID = 300060;

		protected override void Initialize()
		{
			lockedTipsTitleColor = ((Graphic)(((Item_FeatureBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI)).color;
			((TMP_Text)(((UnityEngine.Component)(((Transform)(((Item_FeatureBase)(this)).u_ComActivatedRectTransform)).Find((string)("Txt_Activate")))).GetComponent<TextMeshProUGUI>())).SetText((string)(Lang.GetText((303079), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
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

		public void Init(BoardData dataSource, BattleBuildConf battleConf, FeatureList _root)
		{
			curBoardData = dataSource;
			curBattleConf = battleConf;
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_FeatureBase)(this)).u_ComBtn_SwitchYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(SwitchState)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_FeatureBase)(this)).u_ComBtn_RightLockedYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OpenTip)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_FeatureBase)(this)).u_ComNodeYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OpenTip)));
			root = _root;
			FeatureID = -1;
			oldTipsParent = ((Transform)(((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComTipsRectTransform)).gameObject)).transform)).parent;
			oldTipsPosition = ((RectTransform)(((Item_FeatureBase)(this)).u_ComTipsRectTransform)).anchoredPosition;
		}

		[AsyncStateMachine(typeof(<ClearData>d__16))]
		public unsafe ETTask ClearData(bool bShowAnime = false)
		{
			<ClearData>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.bShowAnime = bShowAnime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowAnime>d__17))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAnime>d__18))]
		public unsafe ETTask HideAnime()
		{
			<HideAnime>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OpenTip()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30060), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			RectTransform rectTransform = ((Item_FeatureBase)(this)).u_ComTipsRectTransform;
			RectTransform rectTransform2 = (RectTransform)((UnityEngine.Component)(root.tipsRoot)).transform;
			((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((Transform)(rectTransform)).SetParent((Transform)(rectTransform2));
			((GameObject)(((UnityEngine.Component)(root.tipsRoot)).gameObject)).SetActive((((byte)(1))) != 0);
			Item_Feature.KeepTipWithinBounds((RectTransform)(rectTransform), (RectTransform)(rectTransform2));
			((UnityEventBase)(((Button)(root.tipsRoot)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(root.tipsRoot)).onClick)).AddListener((UnityAction)(new UnityAction(CloseTip)));
		}

		public void CloseTip()
		{
			RectTransform rectTransform = ((Item_FeatureBase)(this)).u_ComTipsRectTransform;
			((Transform)(rectTransform)).SetParent((Transform)(oldTipsParent));
			((RectTransform)(rectTransform)).anchoredPosition = (oldTipsPosition);
			((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(root.tipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEventBase)(((Button)(root.tipsRoot)).onClick)).RemoveAllListeners();
		}

		private unsafe static void KeepTipWithinBounds(RectTransform tips, RectTransform tipsRoot)
		{
			int num = 4;
			float num7 = default;
			float num8 = default;
			float num4 = default;
			float num5 = default;
			float x = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				float num9;
				float num6;
				switch (num)
				{
				default:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(tips));
					Vector3[] array = new Vector3[4];
					((RectTransform)(tips)).GetWorldCorners((array));
					Vector3 vector = ((Transform)(tipsRoot)).InverseTransformPoint((array[0]));
					Vector3 vector2 = ((Transform)(tipsRoot)).InverseTransformPoint((array[2]));
					Rect rect = ((RectTransform)(tipsRoot)).rect;
					num7 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->xMin), (vector.x));
					num8 = ((Rect*)((nint)(&rect)))->xMax - vector2.x;
					num4 = ((Rect*)((nint)(&rect)))->yMin - vector.y;
					num5 = ((Rect*)((nint)(&rect)))->yMax - vector2.y;
					if (num7 > num8)
					{
						num9 = num7;
						goto IL_0159;
					}
					num = 1;
					break;
				}
				case 2:
					num6 = Mathf.Clamp((1913848805), (num4), (num5));
					goto IL_0167;
				case 1:
					num9 = Mathf.Clamp((1913848805), (num7), (num8));
					goto IL_0159;
				case 0:
					x = num3;
					if (!(num4 > num5))
					{
						num = 2;
						break;
					}
					num6 = num5;
					goto IL_0167;
				case 3:
					{
						float y = num2;
						((RectTransform)(tips)).anchoredPosition = ((((RectTransform)(tips)).anchoredPosition) + (new Vector2(x, y)));
						return;
					}
					IL_0159:
					num3 = num9;
					num = 0;
					break;
					IL_0167:
					num2 = num6;
					num = 3;
					break;
				}
			}
		}

		public void SwitchState()
		{
			int num = 12;
			CFeature cFeature = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_red_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_red_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0216;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_white_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_white_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0216;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_yellow_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_yellow_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0216;
				case 0:
				{
					string text = Lang.GetText((NoLogicID), (((byte)(0))) != 0);
					int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num3 = 0;
					TraceRt.ViewEnter((309406617));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					goto IL_03b1;
				}
				default:
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((FeatureID));
					if (((CFeature)(cFeature)).Cost == 0)
					{
						return;
					}
					num = 8;
					break;
				case 5:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_green_EffectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_green_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0216;
				case 1:
					num = ((((CFeature)(cFeature)).Cost + curBattleConf.Cost > curBattleConf.TotalCost) ? 0 : 10);
					break;
				case 8:
					num = ((!curData.bSelected) ? 1 : 9);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_blue_EffectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComChipBoxLogic_blue_EffectRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0216;
				case 2:
					((UIStateBinder)(((Item_FeatureBase)(this)).u_ComBtn_SwitchUIStateBinder)).ApplyState((0));
					curBoardData.FeatureList.Add(FeatureID);
					goto IL_03b1;
				case 10:
					switch (((CFeature)(cFeature)).Rarity)
					{
					case cfg.Board.ERarityType.Epic:
						num = 11;
						goto end_IL_0007;
					case cfg.Board.ERarityType.Legend:
						num = 6;
						goto end_IL_0007;
					case cfg.Board.ERarityType.Nan:
						num = 3;
						goto end_IL_0007;
					case cfg.Board.ERarityType.Rare:
						num = 4;
						goto end_IL_0007;
					case cfg.Board.ERarityType.Normal:
						num = 5;
						goto end_IL_0007;
					}
					goto IL_0216;
				case 9:
					curBoardData.FeatureList.Remove(FeatureID);
					goto IL_03b1;
				case 7:
					{
						((FeatureList)(root)).RebuildBoard();
						return;
					}
					IL_03b1:
					num = 7;
					break;
					IL_0216:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public unsafe void SetData(FeatureBuildConf data)
		{
			int num = 10;
			TextMeshProUGUI textMeshProUGUI2 = default;
			int num3 = default;
			object obj = default;
			string text6 = default;
			CFeature cFeature = default;
			Color color = default;
			Color color2 = default;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				int num2;
				string text7;
				switch (num)
				{
				case 9:
					((UIStateBinder)(((Item_FeatureBase)(this)).u_ComBtn_SwitchUIStateBinder)).ApplyState((0));
					goto IL_02e7;
				case 2:
					((TMP_Text)(textMeshProUGUI2)).SetTextWithStyle((ETextStyle)(num3), (string)(obj), (((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI)).gameObject)).SetActive(((((string.IsNullOrEmpty(text6) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((item_FeatureIcon)(((Item_FeatureBase)(this)).u_UIItem_FeatureIcon)).SetData((CFeature)(cFeature));
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_CostValueTextMeshProUGUI)).SetText((string)(((CFeature)(cFeature)).Cost.ToString()), (((byte)(1))) != 0);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComLogicTextMeshProUGUI)).SetText((string)(((CFeature)(cFeature)).Cost.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#383838ff"), out color);
					num = (curData.bVaild ? 3 : 7);
					break;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComValueRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComActivatedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					num = (curData.bSelected ? 9 : 0);
					break;
				case 4:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComValueRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComActivatedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_02e7;
				case 5:
					textMeshProUGUI = textMeshProUGUI2;
					num2 = num3;
					text7 = string.Empty;
					goto IL_08b0;
				case 0:
					((UIStateBinder)(((Item_FeatureBase)(this)).u_ComBtn_SwitchUIStateBinder)).ApplyState((1));
					if (((CFeature)(cFeature)).Cost + curBattleConf.Cost > curBattleConf.TotalCost)
					{
						num = 1;
						break;
					}
					goto IL_02e7;
				case 1:
					UnityEngine.ColorUtility.TryParseHtmlString((string)("#ed1c24ff"), out color);
					goto IL_02e7;
				case 7:
					((UIStateBinder)(((Item_FeatureBase)(this)).u_ComItem_FeatureUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComRight_UnlockRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComBg_LockedRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_02e7;
				default:
				{
					clearVersion += 1;
					FeatureID = data.id;
					curData = data;
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((FeatureID));
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((cfg.Board.ERarityType)((int)((CFeature)(cFeature)).Rarity)))).TextColor), out color2);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(((CFeature)(cFeature)).Name), (((byte)(1))) != 0);
					((Graphic)(((Item_FeatureBase)(this)).u_ComTitleTextMeshProUGUI)).color = (color2);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI)).SetText((string)(((CFeature)(cFeature)).Name), (((byte)(1))) != 0);
					((Item_Feature)(this)).RefreshTipsTitleStyle(((data.bVaild ? ((byte)1) : ((byte)0))) != 0);
					string text = TxtEmojiHelper.WhiteToBlackStar((string)(((CFeature)(cFeature)).ShortDesc));
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					string text2 = TxtEmojiHelper.WhiteToBlackStar((string)(((CFeature)(cFeature)).EffectCondiDesc));
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_ConditionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(text2), (((byte)(1))) != 0);
					((Graphic)(((Item_FeatureBase)(this)).u_ComTxt_ConditionTextMeshProUGUI)).color = (color2);
					string text3 = BattleAPI.GetConditionStr((CFeature)(cFeature));
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComUnlockCTTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(text3), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_FeatureBase)(this)).u_ComUnlockCTTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive(((((string.IsNullOrWhiteSpace(text3) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					int totalCost = curBattleConf.TotalCost;
					string text4 = FeatureDescription.GetText((CFeature)(cFeature), (string)(((CFeature)(cFeature)).NormalDesc), ((FP)(totalCost)), out flag);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_DescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text4), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_DescTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive(((((string.IsNullOrWhiteSpace(((CFeature)(cFeature)).NormalDesc) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_AgainstWinTitleTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201024), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((CTactic)(((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)((CFeature)(cFeature)).AgainstTag)))).Name))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					string text5 = FeatureDescription.GetText((CFeature)(cFeature), (string)(((CFeature)(cFeature)).AgainstWinDesc), ((FP)(totalCost)), out flag2);
					((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_AgainstWinDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text5), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((Item_FeatureBase)(this)).u_ComTxt_AgainstWinDescTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive(((((string.IsNullOrWhiteSpace(((CFeature)(cFeature)).AgainstWinDesc) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					text6 = FeatureDescription.GetLogicHint(((FP)(totalCost)), (((flag | flag2) ? ((byte)1) : ((byte)0))) != 0);
					textMeshProUGUI = ((Item_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI;
					num2 = 2;
					text7 = text6;
					if (text7 == null)
					{
						obj = text7;
						num3 = num2;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 5;
						break;
					}
					goto IL_08b0;
				}
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComRight_UnlockRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComBg_LockedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UIStateBinder)(((Item_FeatureBase)(this)).u_ComItem_FeatureUIStateBinder)).ApplyState(((int)((CFeature)(cFeature)).Rarity));
					num = ((((CFeature)(cFeature)).Cost != 0) ? 6 : 4);
					break;
				case 8:
					{
						((Graphic)(((Item_FeatureBase)(this)).u_ComTxt_CostValueTextMeshProUGUI)).color = (color);
						return;
					}
					IL_02e7:
					num = 8;
					break;
					IL_08b0:
					obj = text7;
					num3 = num2;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 2;
					break;
				}
			}
		}

		private void RefreshTipsTitleStyle(bool unlocked)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			Color color = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				Color color2;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = lockedTipsTitleColor;
					goto IL_008e;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = Color.white;
					goto IL_008e;
				case 3:
					{
						((Graphic)(textMeshProUGUI)).color = (color);
						return;
					}
					IL_008e:
					color = color2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((Item_FeatureBase)(this)).u_ComTipsLockRectTransform)).gameObject)).SetActive(((((unlocked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((Item_FeatureBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI;
				if (!unlocked)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}
	}
}
