namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class FeatureList : FeatureListBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public int boardIdx;

			public Item_CoreBox_2 node;

			public FeatureList <>4__this;

			internal void <FreshBoardList>b__0(bool x)
			{
				((FeatureList)(<>4__this)).OnSelectedBoardChange(((x ? ((byte)1) : ((byte)0))) != 0, (boardIdx), (Item_CoreBox_2)(node));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseAnime>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FeatureList <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FeatureList featureList = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Behaviour)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0064;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0064;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								break;
							}
							IL_0064:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshHelpContent>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETextStyle style;

			public int textId;

			public PooledUIElementCollection<Item_Info_Content> items;

			public RectTransform list;

			public RectTransform tips;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!((GameObject)(((UnityEngine.Component)(tips)).gameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (!(UnityEngine.Object)(tips) == (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 5:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 6;
							continue;
						default:
						{
							ETextStyle style = this.style;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<TextParagraph>)(FeatureList.GetHelpParagraphs((string)(Lang.GetText((textId), (((byte)(0))) != 0)))), (PooledUIElementCollection<Item_Info_Content>)(items), (Action<TextParagraph, Item_Info_Content, int>)((Action<TextParagraph, Item_Info_Content, int>)((TextParagraph paragraph, Item_Info_Content item, int _) =>
							{
								((Item_Info_Content)(item)).SetData((string)(paragraph.Title), (string)(paragraph.Content), (ETextStyle)((int)style), (new Color(1908845755, 1908845755, 1908845755, 1852678144)));
							})), (RectTransform)(list), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f7;
						}
						case 2:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f7;
						case 3:
							{
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(list));
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(tips));
								break;
							}
							IL_00f7:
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
		private struct <ShowAnime>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FeatureList <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FeatureList featureList = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Behaviour)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("Show"))), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_011a;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Behaviour)(((FeatureListBase)(featureList)).u_ComFeatureListAnimator)).enabled = (((byte)(0))) != 0;
								break;
							}
							IL_011a:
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
		private struct <UpdateDataAsync>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FeatureList <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FeatureList featureList = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						featureList._updating = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					try
					{
						int num2;
						if (num == 0)
						{
							num2 = 0;
							goto IL_0075;
						}
						goto IL_013f;
						IL_0075:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (featureList._updateDirty)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_0075;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014b;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								if ((UnityEngine.Object)(featureList.OwnerGameObject) != (UnityEngine.Object)(null))
								{
									break;
								}
								goto end_IL_0075;
							default:
								{
									featureList._updateDirty = (byte)(0) != 0;
									eTTask = ((ETTask)(((FeatureList)(featureList)).UpdateDataStep())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_014b;
								}
								IL_014b:
								num2 = 4;
								continue;
							}
							goto IL_013f;
							continue;
							end_IL_0075:
							break;
						}
						goto end_IL_006c;
						IL_013f:
						num2 = 3;
						goto IL_0075;
						end_IL_006c:;
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								featureList._updating = (byte)(0) != 0;
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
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
		private struct <UpdateDataStep>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FeatureList <>4__this;

			private VGame.Core.Pool.PooledObject<List<int>> <__AllID>5__2;

			private List<int> <AllID>5__3;

			private RectTransform <root>5__4;

			private int <idx>5__5;

			private int <AddCnt>5__6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FeatureList featureList = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_008f;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<__AllID>5__2 = VGame.Core.Pool.ListPool<int>.Get(out <AllID>5__3);
							break;
						default:
							if (!(UnityEngine.Object)(featureList.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								goto IL_0053;
							}
							goto end_IL_0034;
						}
						goto IL_008f;
						IL_0053:
						num2 = 1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_008f:
					try
					{
						num2 = ((num == 0) ? 29 : 7);
						Item_Feature item_Feature2 = default;
						int featureID = default;
						Item_Feature item_Feature = default;
						ETTask<Item_Feature> eTTask = default;
						int num3 = default;
						FeatureBuildConf value = default;
						Transform transform = default;
						while (true)
						{
							switch (num2)
							{
							case 28:
							{
								((Item_Feature)(item_Feature2)).SetData((FeatureBuildConf)(featureList.curBattleConf.Features[featureID]));
								featureList.featureList.Add(featureID);
								<AllID>5__3.Remove(featureID);
								int num4 = <idx>5__5;
								<idx>5__5 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0844;
							}
							case 23:
								if (<AllID>5__3.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 14;
									break;
								}
								goto IL_07dd;
							case 13:
							{
								((ETTask)(((Item_Feature)(item_Feature2)).ClearData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
								int num4 = <idx>5__5;
								<idx>5__5 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0844;
							}
							case 5:
								featureList._reorderPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								((FeatureList)(featureList)).ReorderItems();
								goto end_IL_009b;
							case 19:
								featureList.featureList.AddRange(featureList.curBattleConf.FeatureList);
								featureList.featureList.Sort(featureList.SortFeature);
								<AllID>5__3.AddRange(featureList.featureList);
								goto IL_0229;
							case 20:
								((FeatureList)(featureList)).FreshBoardMembers();
								((FeatureList)(featureList)).ApplySortState();
								if (featureList._reorderPending)
								{
									num2 = 5;
									break;
								}
								goto end_IL_009b;
							case 3:
								((Item_Feature)(item_Feature)).Init((BoardData)(featureList.curBoardData), (BattleBuildConf)(featureList.curBattleConf), (FeatureList)(featureList));
								goto IL_0459;
							case 29:
								eTTask = (ETTask<Item_Feature>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02dc;
							case 10:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 25:
								num3 -= 1;
								goto IL_02f4;
							case 12:
								if (!(UnityEngine.Object)(<root>5__4) == (UnityEngine.Object)(null))
								{
									num2 = 3;
									break;
								}
								goto IL_07dd;
							case 8:
								item_Feature2 = YIUIFactory.GetOrCreateCommon<Item_Feature>((GameObject)(((UnityEngine.Component)(((Transform)(<root>5__4)).GetChild((<idx>5__5)))).gameObject));
								featureID = item_Feature2.FeatureID;
								num2 = ((featureID == -1) ? 23 : 22);
								break;
							case 17:
								eTTask = ((ETTask<Item_Feature>)(YIUIFactory.InstantiateAsync<Item_Feature>((RectTransform)(<root>5__4)))).GetAwaiter();
								if (!((ETTask<Item_Feature>)(eTTask)).IsCompleted)
								{
									num2 = 10;
									break;
								}
								goto IL_02dc;
							case 14:
								num2 = (featureList.curBattleConf.Features.TryGetValue(<AllID>5__3[ExprUtility.Multiply((-1691519837), (0))], out value) ? 0 : 27);
								break;
							case 21:
								if (!(UnityEngine.Object)(item_Feature.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									num2 = 12;
									break;
								}
								goto IL_07dd;
							case 22:
								num2 = (featureList.curBattleConf.Features.ContainsKey(featureID) ? 28 : 13);
								break;
							case 27:
								<AllID>5__3.RemoveAt(0);
								goto IL_0844;
							case 18:
								<AllID>5__3.AddRange(featureList.curBattleConf.FeatureList);
								goto IL_0229;
							case 26:
								transform = ((Transform)(<root>5__4)).GetChild((num3));
								if (YIUIFactory.GetOrCreateCommon<Item_Feature>((GameObject)(((UnityEngine.Component)(transform)).gameObject)).FeatureID == -1)
								{
									num2 = 11;
									break;
								}
								goto IL_06fa;
							case 24:
								if (<idx>5__5 >= ((Transform)(<root>5__4)).childCount)
								{
									num2 = 17;
									break;
								}
								goto IL_0459;
							case 15:
								if (!(UnityEngine.Object)(<root>5__4) == (UnityEngine.Object)(null))
								{
									num2 = 24;
									break;
								}
								goto IL_07dd;
							case 2:
								((TMP_Text)(((FeatureListBase)(featureList)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}"), (featureList.curBattleConf.TotalCost))), (((byte)(1))) != 0);
								<root>5__4 = ((FeatureListBase)(featureList)).u_ComFeatureRootRectTransform;
								num3 = ((Transform)(<root>5__4)).childCount - ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_02f4;
							case 11:
								((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((Transform)(transform)).SetAsLastSibling();
								goto IL_06fa;
							case 0:
							{
								featureList.isSorted = (byte)(0) != 0;
								((Item_Feature)(item_Feature2)).SetData((FeatureBuildConf)(value));
								featureList.featureList.Add(value.id);
								<AllID>5__3.RemoveAt(0);
								((Transform)(((GameObject)(item_Feature2.OwnerGameObject)).transform)).SetSiblingIndex((<AddCnt>5__6));
								((ETTask)(((Item_Feature)(item_Feature2)).ShowAnime())).Coroutine();
								int num4 = <AddCnt>5__6;
								<AddCnt>5__6 = ExprUtility.Add((num4), (1));
								num4 = <idx>5__5;
								<idx>5__5 = num4 + ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0844;
							}
							case 9:
								featureList.featureList.Clear();
								<idx>5__5 = ExprUtility.Multiply((-1691519837), (0));
								<AddCnt>5__6 = 0;
								goto IL_0844;
							case 4:
								item_Feature = ((ETTask<Item_Feature>)(eTTask)).GetResult();
								if (item_Feature != null)
								{
									num2 = 21;
									break;
								}
								goto IL_07dd;
							case 16:
								num2 = ((num3 < ExprUtility.Multiply((-1691519837), (0))) ? 9 : 26);
								break;
							default:
								num2 = ((featureList.featureList.Count == 0) ? 19 : 18);
								break;
							case 6:
								if (<AllID>5__3.Count > 0)
								{
									goto IL_07c5;
								}
								goto IL_07dd;
							case 1:
								{
									if (<idx>5__5 >= ((Transform)(<root>5__4)).childCount)
									{
										num2 = 6;
										break;
									}
									goto IL_07c5;
								}
								IL_07c5:
								num2 = 15;
								break;
								IL_07dd:
								num2 = 20;
								break;
								IL_02f4:
								num2 = 16;
								break;
								IL_02dc:
								num2 = 4;
								break;
								IL_0459:
								num2 = 8;
								break;
								IL_06fa:
								num2 = 25;
								break;
								IL_0229:
								num2 = 2;
								break;
								IL_0844:
								num2 = 1;
								break;
							}
							continue;
							end_IL_009b:
							break;
						}
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_089e;
								}
								break;
							case 0:
								((IDisposable)<__AllID>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_089e:
							num2 = 0;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__AllID>5__2 = default;
					<AllID>5__3 = null;
					<root>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__AllID>5__2 = default;
				<AllID>5__3 = null;
				<root>5__4 = null;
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

		private PooledUIElementCollection<Item_Info_Content> _contentItems;

		protected TeamSaveData curSaveData;

		protected BoardData curBoardData;

		protected BattleBuildConf curBattleConf;

		protected List<Item_CoreBox_2> coreBoxList = new List<Item_CoreBox_2>();

		protected List<int> featureList = new List<int>();

		protected int SortType;

		private bool isSorted = (byte)(1) != 0;

		protected BoardViewItem board;

		public Button tipsRoot;

		public int HelpTextID = 300059;

		private bool _updating;

		private bool _updateDirty;

		private bool _reorderPending;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnNewbieGuideFlowStart)));
		}

		protected override void OnDestroy()
		{
			int num = 2;
			PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 0:
					((PooledUIElementCollection<Item_Info_Content>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 3:
					_contentItems = null;
					return;
				}
				PooledUIElementCollection<Item_Info_Content> contentItems = _contentItems;
				if (contentItems == null)
				{
					pooledUIElementCollection = contentItems;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = contentItems;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowAnime>d__16))]
		public unsafe ETTask ShowAnime()
		{
			<ShowAnime>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseAnime>d__17))]
		public unsafe ETTask CloseAnime()
		{
			<CloseAnime>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void InitData(BoardData data, BattleBuildConf battleConf, BoardViewItem _board)
		{
			bool flag = default;
			PlayerComponent playerComponent = default;
						goto __obf_state_917_default;
			__obf_state_917_0:
				if (!BattleAPI.HasBattlePlayer((Scene)(((Scene)(YIUIComponent.ClientScene)).CurrentScene())))
				{
					goto __obf_state_917_6;
				}
				goto IL_004a;
			__obf_state_917_1:
				flag = (byte)(1) != 0;
				goto IL_023a;
			__obf_state_917_3:
				if (((PlayerComponent)(playerComponent)).bFromLogin)
				{
					goto __obf_state_917_1;
				}
				goto IL_023a;
			__obf_state_917_default:
				curBoardData = data;
				curSaveData = data.parent;
				curBattleConf = battleConf;
				SortType = 0;
				isSorted = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((FeatureList)(this)).ApplySortState();
				((UnityEngine.Events.UnityEvent)(((Button)(((FeatureListBase)(this)).u_ComBtn_BoardSwitchUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnOpenCoreSwitch)));
				((UnityEngine.Events.UnityEvent)(((Button)(((FeatureListBase)(this)).u_ComTog_QualityUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ChangeSortType_Quality)));
				((UnityEngine.Events.UnityEvent)(((Button)(((FeatureListBase)(this)).u_ComTog_StateUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(ChangeSortType_State)));
				board = _board;
				_contentItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Info_Content>((UIBase)(this));
				((ETTask)(((FeatureList)(this)).RefreshHelpContent())).Coroutine();
				((UnityEngine.Events.UnityEvent)(((Button)(((FeatureListBase)(this)).u_ComBtn_HelpYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OpenHelp)));
				playerComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<PlayerComponent>();
				flag = (byte)(0) != 0;
				if (playerComponent != null)
				{
					goto __obf_state_917_3;
				}
				goto IL_023a;
			__obf_state_917_6:
				if (!((FunctionUnlockComponent)(((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp())).IsSystemUnlocked((ESystemType)(29)))
				{
					goto __obf_state_917_5;
				}
				goto IL_004a;
			__obf_state_917_5:
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTitleRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTitle_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComLoopScrollVerticalRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComPnl_CardDetailsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchToggleGruopRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComCoverRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_004a;
			__obf_state_917_2:
				{
					((FeatureList)(this)).FreshBoardList();
					return;
				}
			IL_023a:
				if (flag)
				{
					goto __obf_state_917_0;
				}
				goto IL_004a;
			IL_004a:
				goto __obf_state_917_2;


		}

		public void OnOpenCoreSwitch()
		{
			int num = 3;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((NewbieGuideComponent)(newbieGuideComponent)).FireWait((string)("GuideCompleteKey_ClickCoreSwitch"));
					return;
				case 1:
					return;
				case 0:
				{
					NewbieGuideComponent newbieGuideComponent2 = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
					if (newbieGuideComponent2 == null)
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 1;
					}
					else
					{
						newbieGuideComponent = newbieGuideComponent2;
						num = 2;
					}
					continue;
				}
				}
				((FeatureList)(this)).FreshBoardMembers();
				((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				((Transform)(((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform)).gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(tipsRoot)).transform));
				((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)(1))) != 0);
				((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
				((UnityEngine.Events.UnityEvent)(((Button)(tipsRoot)).onClick)).AddListener((UnityAction)(new UnityAction(OnCloseCoreSwitch)));
				((FeatureList)(this)).FreshBoardSelect();
				if (GuideTriggerService.RunningGuideId == 3013001)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void OnCloseCoreSwitch()
		{
			((Transform)(((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform)).gameObject)).transform)).SetParent((Transform)(((GameObject)(OwnerGameObject)).transform));
			((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComSwitchCoreRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
		}

		public unsafe void FreshBoardList()
		{
			switch (0)
			{
			default:
			{
				List<int> list = default;
				VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out list);
				try
				{
					int num = 6;
					<>c__DisplayClass21_0 obj = default;
					int num3 = default;
					int count = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 1:
						{
							obj.node = coreBoxList[num3];
							((GameObject)(obj.node.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((Item_CoreBox_2)(obj.node)).UpdateData((list[num3]), (((TeamSaveData)(curSaveData)).GetCharacterChessCntOnBoard((num3))), (((byte)(1))) != 0);
							Toggle toggle = ((UnityEngine.Component)(((GameObject)(obj.node.OwnerGameObject)).transform)).GetOrAddComponent<Toggle>();
							((Toggle)(toggle)).group = (ToggleGroup)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComCoreBoxRootRectTransform)).GetOrAddComponent<ToggleGroup>());
							obj.boardIdx = num3;
							((Selectable)(toggle)).transition = (Selectable.Transition)(0);
							((UnityEventBase)(toggle.onValueChanged)).RemoveAllListeners();
							((UnityEvent<bool>)(toggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(obj.<FreshBoardList>b__0)));
							((Toggle)(toggle)).SetIsOnWithoutNotify((((num3 == curSaveData.selectBoardIdx) ? ((byte)1) : ((byte)0))) != 0);
							((Item_CoreBox_2)(obj.node)).SetSelect((((num3 == curSaveData.selectBoardIdx) ? ((byte)1) : ((byte)0))) != 0);
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_025b;
						}
						case 5:
							obj = new <>c__DisplayClass21_0();
							obj.<>4__this = this;
							if (num3 >= coreBoxList.Count)
							{
								num = 2;
								break;
							}
							goto IL_0066;
						default:
						{
							TeamSaveData teamSaveData = curSaveData;
							List<int> list2 = list;
							TraceRt.ViewEnter((ExprUtility.Multiply((420288643), (-460502445))));
							((TeamSaveData)(teamSaveData)).GetAllBoardList((List<int>)(list2));
							TraceRt.ViewExit();
							count = list.Count;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_025b;
						}
						case 2:
						{
							Item_CoreBox_2 item_CoreBox_ = YIUIFactory.Instantiate<Item_CoreBox_2>((RectTransform)(((FeatureListBase)(this)).u_ComCoreBoxRootRectTransform));
							((Transform)(((GameObject)(item_CoreBox_.OwnerGameObject)).transform)).SetAsLastSibling();
							coreBoxList.Add(item_CoreBox_);
							goto IL_0066;
						}
						case 3:
							if (num2 < coreBoxList.Count)
							{
								num = 4;
								break;
							}
							return;
						case 0:
							num2 = count + (1);
							goto IL_005d;
						case 7:
							num = ((num3 < count) ? 5 : 0);
							break;
						case 4:
							{
								((GameObject)(coreBoxList[num2].OwnerGameObject)).SetActive((((byte)(0))) != 0);
								num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_005d;
							}
							IL_025b:
							num = 7;
							break;
							IL_0066:
							num = 1;
							break;
							IL_005d:
							num = 3;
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

		public void FreshBoardToggle()
		{
			int num2 = default;
			RectTransform rectTransform = default;
						goto __obf_state_918_default;
			__obf_state_918_1:
				if (num2 < ((Transform)(rectTransform)).childCount)
				{
					goto __obf_state_918_0;
				}
				return;
			__obf_state_918_0:
				((Toggle)(((UnityEngine.Component)(((UnityEngine.Component)(((Transform)(rectTransform)).GetChild((num2)))).transform)).GetComponent<Toggle>())).SetIsOnWithoutNotify((((num2 == curSaveData.selectBoardIdx) ? ((byte)1) : ((byte)0))) != 0);
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_001a;
			__obf_state_918_default:
				{
					rectTransform = ((FeatureListBase)(this)).u_ComCoreBoxRootRectTransform;
					num2 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_918_1;


		}

		private void FreshBoardSelect()
		{
			int num = 4;
			int num2 = default;
			Item_CoreBox_2 item_CoreBox_ = default;
			Toggle toggle = default;
			bool flag = default;
			while (true)
			{
				Item_CoreBox_2 item_CoreBox_2;
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_005e;
				case 2:
					item_CoreBox_2 = item_CoreBox_;
					((Toggle)(toggle)).SetIsOnWithoutNotify(((flag ? ((byte)1) : ((byte)0))) != 0);
					break;
				case 1:
					if (num2 >= coreBoxList.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					flag = num2 == curSaveData.selectBoardIdx;
					item_CoreBox_2 = coreBoxList[num2];
					toggle = ((UnityEngine.Component)(((GameObject)(item_CoreBox_2.OwnerGameObject)).transform)).GetComponent<Toggle>();
					if ((UnityEngine.Object)(toggle) != (UnityEngine.Object)(null))
					{
						item_CoreBox_ = item_CoreBox_2;
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						((Item_CoreBox_2)(item_CoreBox_)).SetSelect(((flag ? ((byte)1) : ((byte)0))) != 0);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_005e;
					}
					IL_005e:
					num = 1;
					continue;
				}
				item_CoreBox_ = item_CoreBox_2;
				num = 3;
			}
		}

		public void OnSelectedBoardChange(bool isOn, int idx, Item_CoreBox_2 node)
		{
			int num;
			if (isOn)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_009c;
			IL_009c:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					break;
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					num = (((BoardViewItem)(board)).CheckBoardData() ? 3 : 0);
					continue;
				case 0:
					((FeatureList)(this)).FreshBoardToggle();
					((Item_CoreBox_2)(coreBoxList[curSaveData.selectBoardIdx])).SetSelect((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					((Item_CoreBox_2)(node)).SetSelect(((isOn ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			((BoardViewItem)(board)).ChangeSelectedIdx((idx));
			((FeatureList)(this)).OnClickCoreBoxInGuide();
			goto IL_009c;
		}

		private void OnClickCoreBoxInGuide()
		{
			int num = 2;
			NewbieGuideComponent newbieGuideComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					break;
				default:
					if (GuideTriggerService.RunningGuideId == 3013001)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					((NewbieGuideComponent)(newbieGuideComponent2)).FireWait((string)("GuideCompleteKey_ClickCoreBox"));
					goto case 1;
				case 3:
					((FeatureList)(this)).OnCloseCoreSwitch();
					return;
				case 4:
				{
					NewbieGuideComponent newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
					if (newbieGuideComponent == null)
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 1;
					}
					else
					{
						newbieGuideComponent2 = newbieGuideComponent;
						num = 0;
					}
					break;
				}
				}
			}
		}

		private void OnNewbieGuideFlowStart(Evt_NewbieGuideFlowStart evt)
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((FeatureList)(this)).OnOpenCoreSwitch();
					System.Action completeCallback = evt.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 0;
					}
					else
					{
						action = completeCallback;
						num = 3;
					}
					break;
				}
				default:
					if (evt.GuideId == 3013001)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				case 3:
					action();
					return;
				}
			}
		}

		public void UpdateData()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!_updating) ? 0 : 1);
					break;
				case 1:
					_updateDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 0:
					((ETTask)(((FeatureList)(this)).UpdateDataAsync())).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateDataAsync>d__31))]
		private unsafe ETTask UpdateDataAsync()
		{
			<UpdateDataAsync>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateDataStep>d__32))]
		private unsafe ETTask UpdateDataStep()
		{
			<UpdateDataStep>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FreshBoardMembers()
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				case 4:
					if (num2 >= coreBoxList.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					num4 = ((TeamSaveData)(curSaveData)).GetCharacterChessCntOnBoard((num2));
					break;
				case 5:
					num4 = ((BoardData)(curBoardData)).GetChessCntOnBoard();
					break;
				case 1:
				{
					int value = num3;
					((Item_CoreBox_2)(coreBoxList[num2])).FreshCharacter((value));
					num2 += 1;
					goto IL_0026;
				}
				case 3:
					{
						num = ((num2 == curSaveData.selectBoardIdx) ? 5 : 2);
						continue;
					}
					IL_0026:
					num = 4;
					continue;
				}
				num3 = num4;
				num = 1;
			}
		}

		public void ChangeSortType_Quality()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			SortType = 0;
			isSorted = (byte)(1) != 0;
			((FeatureList)(this)).FreshList((((byte)(1))) != 0);
		}

		public void ChangeSortType_State()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30052), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			SortType = ExprUtility.Xor((-2097817526), (-2097817525));
			isSorted = (byte)(1) != 0;
			((FeatureList)(this)).FreshList((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void ApplySortState()
		{
			int num = 2;
			UIStateBinder uIStateBinder7 = default;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder5 = default;
			int num4 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder8;
				UIStateBinder uIStateBinder2;
				int num3;
				UIStateBinder uIStateBinder6;
				int num5;
				UIStateBinder uIStateBinder4;
				switch (num)
				{
				case 4:
					uIStateBinder8 = uIStateBinder7;
					if (SortType != (1))
					{
						goto IL_0125;
					}
					uIStateBinder7 = uIStateBinder8;
					num = 8;
					break;
				case 5:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010b;
				case 0:
					uIStateBinder6 = uIStateBinder7;
					num5 = 1;
					goto IL_013f;
				case 6:
					((UIStateBinder)(uIStateBinder5)).ApplyState((num4));
					uIStateBinder8 = ((FeatureListBase)(this)).u_ComTog_StateUIStateBinder;
					if (isSorted)
					{
						uIStateBinder7 = uIStateBinder8;
						num = 4;
						break;
					}
					goto IL_0125;
				default:
					uIStateBinder4 = ((FeatureListBase)(this)).u_ComTog_QualityUIStateBinder;
					if (isSorted)
					{
						uIStateBinder3 = uIStateBinder4;
						num = 1;
						break;
					}
					goto IL_00f3;
				case 8:
					uIStateBinder6 = uIStateBinder7;
					num5 = 0;
					goto IL_013f;
				case 1:
					uIStateBinder4 = uIStateBinder3;
					if (SortType != 0)
					{
						goto IL_00f3;
					}
					uIStateBinder3 = uIStateBinder4;
					num = 3;
					break;
				case 3:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_010b;
				case 7:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_010b:
					num4 = num3;
					uIStateBinder5 = uIStateBinder2;
					num = 6;
					break;
					IL_00f3:
					uIStateBinder3 = uIStateBinder4;
					num = 5;
					break;
					IL_0125:
					uIStateBinder7 = uIStateBinder8;
					num = 0;
					break;
					IL_013f:
					num2 = num5;
					uIStateBinder = uIStateBinder6;
					num = 7;
					break;
				}
			}
		}

		private int SortFeature(int a, int b)
		{
			int num = 18;
			FeatureBuildConf featureBuildConf2 = default;
			CFeature cFeature = default;
			CFeature cFeature2 = default;
			FeatureBuildConf featureBuildConf = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (featureBuildConf2.bSelected)
					{
						num = 8;
						break;
					}
					goto IL_00cd;
				case 2:
					if (featureBuildConf2.bSelected)
					{
						num = 5;
						break;
					}
					goto IL_00df;
				case 7:
					if (((CFeature)(cFeature)).Rarity < ((CFeature)(cFeature2)).Rarity)
					{
						num = 4;
						break;
					}
					goto IL_022a;
				case 0:
					return 1;
				case 16:
					if (featureBuildConf.bSelected)
					{
						num = 15;
						break;
					}
					goto IL_00eb;
				case 8:
					if (!featureBuildConf.bSelected)
					{
						return -1;
					}
					goto IL_00cd;
				case 13:
					if (!featureBuildConf2.bSelected)
					{
						num = 14;
						break;
					}
					goto IL_022a;
				case 14:
					if (featureBuildConf.bSelected)
					{
						num = 0;
						break;
					}
					goto IL_022a;
				case 1:
					if (((CFeature)(cFeature)).Rarity <= ((CFeature)(cFeature2)).Rarity)
					{
						num = 3;
						break;
					}
					return -1;
				case 6:
					return 1;
				case 11:
					if (!featureBuildConf2.bSelected)
					{
						num = 16;
						break;
					}
					goto IL_00eb;
				case 4:
					return 1;
				case 17:
					if (((CFeature)(cFeature)).Rarity <= ((CFeature)(cFeature2)).Rarity)
					{
						num = 7;
						break;
					}
					return -1;
				case 3:
					num = ((((CFeature)(cFeature)).Rarity < ((CFeature)(cFeature2)).Rarity) ? 6 : 9);
					break;
				default:
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((a));
					cFeature2 = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((b));
					featureBuildConf2 = curBattleConf.Features[a];
					featureBuildConf = curBattleConf.Features[b];
					num = ((SortType == 0) ? 1 : 2);
					break;
				case 15:
					return 1;
				case 5:
					if (!featureBuildConf.bSelected)
					{
						return -1;
					}
					goto IL_00df;
				case 12:
					if (a >= b)
					{
						num = 10;
						break;
					}
					return -1;
				case 10:
					{
						return 1;
					}
					IL_022a:
					num = 12;
					break;
					IL_00cd:
					num = 13;
					break;
					IL_00df:
					num = 11;
					break;
					IL_00eb:
					num = 17;
					break;
				}
			}
		}

		public void FreshList(bool reorderItems = false)
		{
			int num = 5;
			RectTransform rectTransform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_reorderPending = (byte)(1) != 0;
					goto IL_0036;
				default:
					featureList.Clear();
					rectTransform = ((FeatureListBase)(this)).u_ComFeatureRootRectTransform;
					num2 = ExprUtility.Subtract((((Transform)(rectTransform)).childCount), (1));
					goto IL_00b3;
				case 2:
					num = ((num2 >= 0) ? 4 : 3);
					break;
				case 6:
					num = ((!_updating) ? 7 : 1);
					break;
				case 4:
					((ETTask)(((Item_Feature)(YIUIFactory.GetOrCreateCommon<Item_Feature>((GameObject)(((UnityEngine.Component)(((Transform)(rectTransform)).GetChild((num2)))).gameObject)))).ClearData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b3;
				case 3:
					((FeatureList)(this)).UpdateData();
					if (reorderItems)
					{
						num = 6;
						break;
					}
					goto IL_0036;
				case 7:
					((FeatureList)(this)).ReorderItems();
					goto IL_0036;
				case 0:
					{
						((ScrollRect)(((FeatureListBase)(this)).u_ComLoopScrollVerticalScrollRect)).verticalNormalizedPosition = (1908845755);
						((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComFeatureRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComFeatureRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_0036:
					num = 0;
					break;
					IL_00b3:
					num = 2;
					break;
				}
			}
		}

		private unsafe void ReorderItems()
		{
			switch (0)
			{
			default:
			{
				List<Item_Feature> list = default;
				VGame.Core.Pool.PooledObject<List<Item_Feature>> pooledObject = VGame.Core.Pool.ListPool<Item_Feature>.Get(out list);
				try
				{
					int num = 2;
					Item_Feature item_Feature = default;
					RectTransform rectTransform = default;
					int num3 = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							item_Feature = YIUIFactory.GetOrCreateCommon<Item_Feature>((GameObject)(((UnityEngine.Component)(((Transform)(rectTransform)).GetChild((num3)))).gameObject));
							if (item_Feature.FeatureID != -1)
							{
								num = 6;
								break;
							}
							goto IL_005a;
						default:
							rectTransform = ((FeatureListBase)(this)).u_ComFeatureRootRectTransform;
							num3 = 0;
							goto IL_0063;
						case 4:
							num = ((num3 >= ((Transform)(rectTransform)).childCount) ? 0 : 7);
							break;
						case 6:
							list.Add(item_Feature);
							goto IL_005a;
						case 5:
							((Transform)(((GameObject)(list[num2].OwnerGameObject)).transform)).SetSiblingIndex((num2));
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_00e3;
						case 0:
							list.Sort((Item_Feature a, Item_Feature b) => ((FeatureList)(this)).SortFeature((a.FeatureID), (b.FeatureID)));
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00e3;
						case 1:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_0063;
						case 3:
							{
								if (num2 < list.Count)
								{
									num = 5;
									break;
								}
								return;
							}
							IL_0063:
							num = 4;
							break;
							IL_00e3:
							num = 3;
							break;
							IL_005a:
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
		}

		public void RebuildBoard()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (board != null)
					{
						break;
					}
					return;
				case 0:
					((BoardViewItem)(board)).RebuildBoard((((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void OpenHelp()
		{
			((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((Transform)(((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(tipsRoot)).transform));
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)(1))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(tipsRoot)).onClick)).AddListener((UnityAction)(new UnityAction(CloseHelp)));
			((ETTask)(((FeatureList)(this)).RefreshHelpContent())).Coroutine();
		}

		public void CloseHelp()
		{
			((Transform)(((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComBtn_HelpYIUIButton)).transform)).parent));
			((GameObject)(((UnityEngine.Component)(((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(tipsRoot)).gameObject)).SetActive((((byte)(0))) != 0);
			((UnityEventBase)(((Button)(tipsRoot)).onClick)).RemoveAllListeners();
		}

		private ETTask RefreshHelpContent()
		{
			return FeatureList.RefreshHelpContent((HelpTextID), (PooledUIElementCollection<Item_Info_Content>)(_contentItems), (RectTransform)(((FeatureListBase)(this)).u_ComPanel_ListRectTransform), (RectTransform)(((FeatureListBase)(this)).u_ComTips_HlepDetailRectTransform), (ETextStyle)(2));
		}

		internal static List<TextParagraph> GetHelpParagraphs(string text)
		{
						goto __obf_state_919_default;
			__obf_state_919_default:
				if (!text.Contains("<p>"))
				{
					goto __obf_state_919_0;
				}
				goto IL_0052;
			__obf_state_919_0:
				text = Regex.Replace((string)(text), (string)("(?m)^[ \\t]*[•-][ \\t]*([^\\r\\n]+)"), (string)("<p>$1</p>"));
				goto IL_0052;
			__obf_state_919_2:
				{
					return Lang.GetTextParagraphs((string)(text));
				}
			IL_0052:
				goto __obf_state_919_2;


		}

		[AsyncStateMachine(typeof(<RefreshHelpContent>d__45))]
		internal unsafe static ETTask RefreshHelpContent(int textId, PooledUIElementCollection<Item_Info_Content> items, RectTransform list, RectTransform tips, ETextStyle style = ETextStyle.WhiteNotInBattle)
		{
			<RefreshHelpContent>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.textId = textId;
			obj.items = items;
			obj.list = list;
			obj.tips = tips;
			obj.style = style;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
