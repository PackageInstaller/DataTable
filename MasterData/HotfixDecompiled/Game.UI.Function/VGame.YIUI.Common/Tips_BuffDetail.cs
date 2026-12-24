namespace VGame.YIUI.Common
{
	public sealed class Tips_BuffDetail : Tips_BuffDetailBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<string, Item_Info_Content, int> <>9__25_0;

			public static Action<string, Item_Info_Content, int> <>9__27_0;

			internal void <SetData>b__25_0(string description, Item_Info_Content item, int idx)
			{
				((Item_Info_Content)(item)).SetData((string)(null), (string)(description), (ETextStyle)(2), (null));
			}

			internal void <SetRuleTextContent>b__27_0(string description, Item_Info_Content item, int _)
			{
				((Item_Info_Content)(item)).SetData((string)(null), (string)(description), (ETextStyle)(2), (null));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass24_0
		{
			public float rowWidth;

			internal void <ShowTextParagraphsCore>b__0(TextParagraph paragraph, Item_Info_Content item, int _)
			{
				((Item_Info_Content)(item)).SetWidthOverride((rowWidth));
				((Item_Info_Content)(item)).SetData((string)(paragraph.Title), (string)(paragraph.Content), (ETextStyle)(2), (new Color(1908845755, 1908845755, 1908845755, 1852678144)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public float rowWidth;

			internal void <SetAttributeText>b__0(TextParagraph paragraph, Item_Info_Content item, int _)
			{
				((Item_Info_Content)(item)).SetWidthOverride((rowWidth));
				((Item_Info_Content)(item)).SetData((string)(paragraph.Title), (string)(paragraph.Content), (ETextStyle)(2), (new Color(1908845755, 1908845755, 1908845755, 1852678144)));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetAttributeText>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public string title;

			public int contentTextId;

			public float maxHeight;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 7);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					string text = default;
					<>c__DisplayClass28_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num2 = ((((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed) ? 1 : 3);
							continue;
						case 1:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						case 2:
							text = "<p>" + text.Replace("\n", "</p><p>") + "</p>";
							goto IL_0288;
						case 0:
						{
							<>c__DisplayClass28_0 obj2 = obj;
							Rect rect = ((RectTransform)(((ScrollRect)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComScrollRectScrollRect)).viewport)).rect;
							obj2.rowWidth = ((Rect*)((nint)(&rect)))->width;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<TextParagraph>)(Lang.GetTextParagraphs((string)(text))), (PooledUIElementCollection<Item_Info_Content>)(tips_BuffDetail._contentItems), (Action<TextParagraph, Item_Info_Content, int>)(new Action<TextParagraph, Item_Info_Content, int>(obj.<SetAttributeText>b__0)), (RectTransform)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0090;
						}
						default:
							obj = new <>c__DisplayClass28_0();
							((Tips_BuffDetail)(tips_BuffDetail)).ApplyParagraphLayout((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((TMP_Text)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(title), (((byte)(1))) != 0);
							text = Lang.GetText((contentTextId), (((byte)(0))) != 0).Replace("\r\n", "\n").Replace((char)13, (char)ExprUtility.Add((-201418147), (201418157)));
							if (!text.Contains("<p>"))
							{
								num2 = 2;
								continue;
							}
							goto IL_0288;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ScrollRect)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComScrollRectScrollRect)).StopMovement();
								((Tips_BuffDetail)(tips_BuffDetail)).RefreshPanelHeight((maxHeight));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0288:
							num2 = 0;
							continue;
							IL_0090:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetData>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<int> featureIds;

			public HashSet<int> againstWinFeatureIds;

			public FP? totalLogic;

			public Tips_BuffDetail <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				try
				{
					List<string> list = default;
					List<string> list2 = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						list = new List<string>();
						list2 = new List<string>();
						List<int>.Enumerator enumerator = featureIds.GetEnumerator();
						try
						{
							bool flag = default;
							int current = default;
							List<string> list4 = default;
							List<string> list3 = default;
							List<string> list8 = default;
							CFeature cFeature = default;
							List<string> list5 = default;
							int num3 = default;
							object obj = default;
							while (true)
							{
								IL_0147:
								num2 = 3;
								while (true)
								{
									List<string> list6;
									int num4;
									string text2;
									switch (num2)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0077;
										}
										num2 = 1;
										continue;
									case 0:
										flag = ((HashSet<int>)(againstWinFeatureIds)).Contains((current));
										list4 = (flag ? list : list2);
										num2 = 6;
										continue;
									case 9:
									{
										List<string> list7 = list3;
										if (!flag)
										{
											list8 = list7;
											num2 = 7;
										}
										else
										{
											list8 = list7;
											num2 = 11;
										}
										continue;
									}
									case 11:
										list6 = list8;
										num4 = 201009;
										goto IL_0284;
									default:
										current = enumerator.Current;
										cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current));
										if (cFeature != null)
										{
											num2 = 0;
											continue;
										}
										break;
									case 7:
										list6 = list8;
										num4 = ExprUtility.Multiply((2013865637), (706664394));
										goto IL_0284;
									case 4:
										text2 = ((CFeature)(cFeature)).AgainstWinDesc;
										goto IL_0294;
									case 8:
										list5.Add(Lang.GetText((num3), (((byte)(0))) != 0));
										goto IL_015f;
									case 2:
										text2 = ((CFeature)(cFeature)).NormalDesc;
										goto IL_0294;
									case 10:
										if (!string.IsNullOrEmpty(((CFeature)(cFeature)).AgainstWinDesc))
										{
											num2 = 4;
											continue;
										}
										goto IL_0153;
									case 5:
									{
										string text = (string)obj;
										list3.Add(ZString.Format((string)("<重点色1>{0}<End>\n{1}"), (string)(((CFeature)(cFeature)).Name), (string)(FeatureDescription.GetText((CFeature)(cFeature), (string)(text), (totalLogic)))));
										break;
									}
									case 6:
										{
											list3 = list4;
											if (list3.Count == 0)
											{
												num2 = 9;
												continue;
											}
											goto IL_015f;
										}
										IL_0284:
										num3 = num4;
										list5 = list6;
										num2 = 8;
										continue;
										IL_015f:
										if (flag)
										{
											num2 = 10;
											continue;
										}
										goto IL_0153;
										IL_0153:
										num2 = 2;
										continue;
										IL_0294:
										obj = text2;
										num2 = 5;
										continue;
									}
									goto IL_0147;
									continue;
									end_IL_0077:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_02d8;
									}
									break;
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_02d8:
								num2 = 1;
							}
						}
						num2 = 3;
					}
					else
					{
						num2 = 4;
					}
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					List<string> list10 = default;
					PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection2 = default;
					Action<string, Item_Info_Content, int> action2 = default;
					while (true)
					{
						List<string> list9;
						PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection;
						Action<string, Item_Info_Content, int> action;
						switch (num2)
						{
						case 5:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<string>)(list10), (PooledUIElementCollection<Item_Info_Content>)(pooledUIElementCollection2), (Action<string, Item_Info_Content, int>)(action2), (RectTransform)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_041b;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_041b;
						case 0:
							list9 = list10;
							pooledUIElementCollection = pooledUIElementCollection2;
							action = (<>c.<>9__25_0 = (string description, Item_Info_Content item, int idx) =>
							{
								((Item_Info_Content)(item)).SetData((string)(null), (string)(description), (ETextStyle)(2), (null));
							});
							goto IL_045d;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 2;
							continue;
						default:
							list.AddRange(list2);
							list9 = list;
							pooledUIElementCollection = tips_BuffDetail._contentItems;
							action = <>c.<>9__25_0;
							if (action == null)
							{
								action2 = action;
								pooledUIElementCollection2 = pooledUIElementCollection;
								list10 = list9;
								num2 = 0;
								continue;
							}
							goto IL_045d;
						case 2:
							{
								((Tips_BuffDetail)(tips_BuffDetail)).RefreshPanelHeight((1847522377));
								break;
							}
							IL_041b:
							num2 = 1;
							continue;
							IL_045d:
							action2 = action;
							pooledUIElementCollection2 = pooledUIElementCollection;
							list10 = list9;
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
		private struct <SetRuleText>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int titleTextId;

			public Tips_BuffDetail <>4__this;

			public int contentTextId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					object obj2 = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
						{
							string text = (string)obj2;
							eTTask = ((ETTask)(((Tips_BuffDetail)(tips_BuffDetail)).SetRuleTextContent((string)(Lang.GetText((contentTextId), (((byte)(0))) != 0)), (string)(text)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00dc;
						}
						default:
							if (titleTextId <= 0)
							{
								obj = null;
								goto IL_016c;
							}
							num2 = 5;
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							obj = Lang.GetText((titleTextId), (((byte)(0))) != 0);
							goto IL_016c;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_016c:
							obj2 = obj;
							num2 = 0;
							continue;
							IL_00dc:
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
		private struct <SetRuleTextContent>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string title;

			public Tips_BuffDetail <>4__this;

			public string content;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 9);
					List<string> list = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					List<string> list3 = default;
					PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection2 = default;
					Action<string, Item_Info_Content, int> action2 = default;
					while (true)
					{
						List<string> list2;
						PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection;
						Action<string, Item_Info_Content, int> action;
						switch (num2)
						{
						case 6:
							list.Add(content);
							goto IL_01fc;
						case 8:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f0;
						case 10:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<string>)(list3), (PooledUIElementCollection<Item_Info_Content>)(pooledUIElementCollection2), (Action<string, Item_Info_Content, int>)(action2), (RectTransform)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01f0;
						case 0:
							list2 = list3;
							pooledUIElementCollection = pooledUIElementCollection2;
							action = (<>c.<>9__27_0 = (string description, Item_Info_Content item, int _) =>
							{
								((Item_Info_Content)(item)).SetData((string)(null), (string)(description), (ETextStyle)(2), (null));
							});
							goto IL_0244;
						case 3:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							list2 = list;
							pooledUIElementCollection = tips_BuffDetail._contentItems;
							action = <>c.<>9__27_0;
							if (action == null)
							{
								action2 = action;
								pooledUIElementCollection2 = pooledUIElementCollection;
								list3 = list2;
								num2 = 0;
								continue;
							}
							goto IL_0244;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((TMP_Text)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(title), (((byte)(1))) != 0);
							goto IL_0089;
						case 1:
							list = new List<string>();
							if (!string.IsNullOrEmpty(content))
							{
								num2 = 6;
								continue;
							}
							goto IL_01fc;
						default:
							if (!string.IsNullOrEmpty(title))
							{
								num2 = 7;
								continue;
							}
							goto IL_0089;
						case 2:
							{
								((Tips_BuffDetail)(tips_BuffDetail)).RefreshPanelHeight((1847522377));
								break;
							}
							IL_01fc:
							num2 = 4;
							continue;
							IL_0089:
							num2 = 1;
							continue;
							IL_01f0:
							num2 = 3;
							continue;
							IL_0244:
							action2 = action;
							pooledUIElementCollection2 = pooledUIElementCollection;
							list3 = list2;
							num2 = 10;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowTextParagraphs>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public int contentTextId;

			public string title;

			public Vector3 anchorWorldPos;

			public TipsAlignCorner corner;

			public float xOffset;

			public float yOffset;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						default:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(tips_BuffDetail)).ShowTextParagraphs((string)(Lang.GetText((contentTextId), (((byte)(0))) != 0)), (string)(title), (anchorWorldPos), (TipsAlignCorner)((int)corner), (xOffset), (yOffset), (extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_012e;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_012e:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowTextParagraphs>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public int contentTextId;

			public string title;

			public RectTransform target;

			public TipsAlignCorner corner;

			public TipsAlignDir dir;

			public float xOffset;

			public float yOffset;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(tips_BuffDetail)).ShowTextParagraphs((string)(Lang.GetText((contentTextId), (((byte)(0))) != 0)), (string)(title), (RectTransform)(target), (TipsAlignCorner)((int)corner), (TipsAlignDir)((int)dir), (xOffset), (yOffset), (extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_012c;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012c;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowTextParagraphs>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public string content;

			public string title;

			public Vector3 anchorWorldPos;

			public float xOffset;

			public float yOffset;

			public TipsAlignCorner corner;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(tips_BuffDetail)).ShowTextParagraphsCore((string)(content), (string)(title), (TipsAlignHelper.GetAnchor((anchorWorldPos), (xOffset), (yOffset))), (TipsAlignCorner)((int)corner), (extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011d;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011d;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_011d:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowTextParagraphs>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public string content;

			public string title;

			public RectTransform target;

			public TipsAlignDir dir;

			public float xOffset;

			public float yOffset;

			public TipsAlignCorner corner;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((Tips_BuffDetail)(tips_BuffDetail)).ShowTextParagraphsCore((string)(content), (string)(title), (TipsAlignHelper.GetAnchor((RectTransform)(target), (TipsAlignDir)((int)dir), (xOffset), (yOffset))), (TipsAlignCorner)((int)corner), (extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0059:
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
					<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowTextParagraphsCore>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Tips_BuffDetail <>4__this;

			public string title;

			public string content;

			public Vector2 anchor;

			public TipsAlignCorner corner;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_BuffDetail tips_BuffDetail = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 8 : 10);
					<>c__DisplayClass24_0 obj4 = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					string text = default;
					object obj2 = default;
					TextMeshProUGUI textMeshProUGUI = default;
					object obj = default;
					while (true)
					{
						string text2;
						TextMeshProUGUI textMeshProUGUI2;
						string text3;
						switch (num2)
						{
						case 1:
						{
							<>c__DisplayClass24_0 obj3 = obj4;
							Rect rect = ((RectTransform)(((ScrollRect)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComScrollRectScrollRect)).viewport)).rect;
							obj3.rowWidth = ((Rect*)((nint)(&rect)))->width;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<TextParagraph>)(Lang.GetTextParagraphs((string)(text))), (PooledUIElementCollection<Item_Info_Content>)(tips_BuffDetail._contentItems), (Action<TextParagraph, Item_Info_Content, int>)(new Action<TextParagraph, Item_Info_Content, int>(obj4.<ShowTextParagraphsCore>b__0)), (RectTransform)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ef;
						}
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 11:
							text2 = string.Empty;
							goto IL_02f2;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ef;
						default:
							obj4 = new <>c__DisplayClass24_0();
							((Tips_BuffDetail)(tips_BuffDetail)).ApplyParagraphLayout((((byte)(0))) != 0);
							textMeshProUGUI2 = ((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComTxt_TitleTextMeshProUGUI;
							text3 = title;
							if (text3 == null)
							{
								obj2 = text3;
								textMeshProUGUI = textMeshProUGUI2;
								num2 = 6;
								continue;
							}
							goto IL_02d4;
						case 6:
							textMeshProUGUI2 = textMeshProUGUI;
							text3 = string.Empty;
							goto IL_02d4;
						case 4:
							num2 = ((((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() == YIUIAsyncMatchResult.Committed) ? 3 : 2);
							continue;
						case 7:
							((TMP_Text)(textMeshProUGUI)).SetText((string)(obj2), (((byte)(1))) != 0);
							text2 = content;
							if (text2 == null)
							{
								obj = text2;
								num2 = 11;
								continue;
							}
							goto IL_02f2;
						case 5:
							text = ((string)obj).Replace("\r\n", "\n").Replace((char)13, (char)(10));
							if (!text.Contains("<p>"))
							{
								num2 = 9;
								continue;
							}
							goto IL_022c;
						case 9:
							text = "<p>" + text.Replace("\n", "</p><p>") + "</p>";
							goto IL_022c;
						case 3:
							{
								((ScrollRect)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComScrollRectScrollRect)).StopMovement();
								((Tips_BuffDetail)(tips_BuffDetail)).RefreshPanelHeight((TipsAlignHelper.GetAvailableHeight((-649406715))));
								TipsAlignHelper.Place((RectTransform)(tips_BuffDetail.OwnerRectTransform), (RectTransform)(((Tips_BuffDetailBase)(tips_BuffDetail)).u_ComBg_TipsRectTransform), (anchor), (TipsAlignCorner)((int)corner), (extra), (-649406715), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_022c:
							num2 = 1;
							continue;
							IL_02f2:
							obj = text2;
							num2 = 5;
							continue;
							IL_01ef:
							num2 = 4;
							continue;
							IL_02d4:
							obj2 = text3;
							textMeshProUGUI = textMeshProUGUI2;
							num2 = 7;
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

		private const float TitleHeight = 48f;

		private const float Padding = 24f;

		private const float MaxHeight = 400f;

		private const float AttributeTextExtraWidth = 56f;

		private const float AttributeParagraphSpacing = 28f;

		private const float AttributeContentLeftInset = 9f;

		private const int AttributeContentVerticalPadding = 14;

		private PooledUIElementCollection<Item_Info_Content> _contentItems;

		private Vector2 _baseRootSizeDelta;

		private Vector2 _baseNodeSizeDelta;

		private Vector2 _baseNodeAnchoredPosition;

		private Vector2 _baseContentSizeDelta;

		private Vector2 _baseContentAnchoredPosition;

		private float _baseSpacing;

		private RectOffset _basePadding;

		protected override void Initialize()
		{
			_contentItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Info_Content>((UIBase)(this));
			((TMP_Text)(((Tips_BuffDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetText((string)(Lang.GetText((201014), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			_baseRootSizeDelta = ((RectTransform)(OwnerRectTransform)).sizeDelta;
			_baseNodeSizeDelta = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).sizeDelta;
			_baseNodeAnchoredPosition = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).anchoredPosition;
			_baseContentSizeDelta = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform)).sizeDelta;
			_baseContentAnchoredPosition = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform)).anchoredPosition;
			VerticalLayoutGroup verticalLayoutGroup = ((Tips_BuffDetailBase)(this)).u_ComContentVerticalLayoutGroup;
			_baseSpacing = ((HorizontalOrVerticalLayoutGroup)(verticalLayoutGroup)).spacing;
			RectOffset rectOffset = ((LayoutGroup)(verticalLayoutGroup)).padding;
			_basePadding = new RectOffset(((RectOffset)(rectOffset)).left, ((RectOffset)(rectOffset)).right, ((RectOffset)(rectOffset)).top, ((RectOffset)(rectOffset)).bottom);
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
			int num = 3;
			PooledUIElementCollection<Item_Info_Content> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((PooledUIElementCollection<Item_Info_Content>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 1:
					_contentItems = null;
					return;
				}
				PooledUIElementCollection<Item_Info_Content> contentItems = _contentItems;
				if (contentItems == null)
				{
					pooledUIElementCollection = contentItems;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = contentItems;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowTextParagraphs>d__20))]
		public unsafe ETTask<bool> ShowTextParagraphs(int contentTextId, string title, Vector3 anchorWorldPos, TipsAlignCorner corner = TipsAlignCorner.RightUp, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), bool pivotOnVisualCorner = false)
		{
			<ShowTextParagraphs>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.contentTextId = contentTextId;
			obj.title = title;
			obj.anchorWorldPos = anchorWorldPos;
			obj.corner = corner;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTextParagraphs>d__21))]
		public unsafe ETTask<bool> ShowTextParagraphs(int contentTextId, string title, RectTransform target, TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), bool pivotOnVisualCorner = false)
		{
			<ShowTextParagraphs>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.contentTextId = contentTextId;
			obj.title = title;
			obj.target = target;
			obj.corner = corner;
			obj.dir = dir;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTextParagraphs>d__22))]
		public unsafe ETTask<bool> ShowTextParagraphs(string content, string title, Vector3 anchorWorldPos, TipsAlignCorner corner = TipsAlignCorner.RightUp, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), bool pivotOnVisualCorner = false)
		{
			<ShowTextParagraphs>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.title = title;
			obj.anchorWorldPos = anchorWorldPos;
			obj.corner = corner;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTextParagraphs>d__23))]
		public unsafe ETTask<bool> ShowTextParagraphs(string content, string title, RectTransform target, TipsAlignCorner corner = TipsAlignCorner.LeftDown, TipsAlignDir dir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), bool pivotOnVisualCorner = false)
		{
			<ShowTextParagraphs>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.title = title;
			obj.target = target;
			obj.corner = corner;
			obj.dir = dir;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowTextParagraphsCore>d__24))]
		private unsafe ETTask<bool> ShowTextParagraphsCore(string content, string title, Vector2 anchor, TipsAlignCorner corner, TipsExtraBounds extra, bool pivotOnVisualCorner)
		{
			<ShowTextParagraphsCore>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.title = title;
			obj.anchor = anchor;
			obj.corner = corner;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetData>d__25))]
		public unsafe ETTask SetData(List<int> featureIds, HashSet<int> againstWinFeatureIds, FP? totalLogic = null)
		{
			<SetData>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.featureIds = featureIds;
			obj.againstWinFeatureIds = againstWinFeatureIds;
			obj.totalLogic = totalLogic;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetRuleText>d__26))]
		public unsafe ETTask SetRuleText(int contentTextId, int titleTextId = 0)
		{
			<SetRuleText>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.contentTextId = contentTextId;
			obj.titleTextId = titleTextId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetRuleTextContent>d__27))]
		public unsafe ETTask SetRuleTextContent(string content, string title)
		{
			<SetRuleTextContent>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.content = content;
			obj.title = title;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetAttributeText>d__28))]
		public unsafe ETTask<bool> SetAttributeText(int contentTextId, string title, float maxHeight)
		{
			<SetAttributeText>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.contentTextId = contentTextId;
			obj.title = title;
			obj.maxHeight = maxHeight;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void ApplyParagraphLayout(bool attributeStyle)
		{
			float num = ((!attributeStyle) ? 1913848805 : -629866586);
			int num2 = 12;
			float num5 = default;
			RectTransform rectTransform4 = default;
			RectTransform rectTransform7 = default;
			Vector2 vector4 = default;
			VerticalLayoutGroup verticalLayoutGroup5 = default;
			VerticalLayoutGroup verticalLayoutGroup3 = default;
			RectTransform rectTransform5 = default;
			Vector2 vector3 = default;
			RectTransform rectTransform6 = default;
			RectTransform rectTransform2 = default;
			VerticalLayoutGroup verticalLayoutGroup7 = default;
			VerticalLayoutGroup verticalLayoutGroup9 = default;
			VerticalLayoutGroup verticalLayoutGroup10 = default;
			float num4 = default;
			VerticalLayoutGroup verticalLayoutGroup = default;
			RectOffset rectOffset = default;
			while (true)
			{
				VerticalLayoutGroup verticalLayoutGroup2;
				VerticalLayoutGroup verticalLayoutGroup4;
				float num3;
				VerticalLayoutGroup verticalLayoutGroup6;
				RectOffset rectOffset2;
				RectTransform rectTransform;
				Vector2 vector;
				RectTransform rectTransform3;
				Vector2 vector2;
				switch (num2)
				{
				default:
				{
					num5 = num;
					((RectTransform)(OwnerRectTransform)).sizeDelta = (new Vector2(_baseRootSizeDelta.x + num5, ((RectTransform)(OwnerRectTransform)).sizeDelta.y));
					((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).sizeDelta = (new Vector2(_baseNodeSizeDelta.x + num5, ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).sizeDelta.y));
					RectTransform rectTransform9 = ((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform;
					if (!attributeStyle)
					{
						rectTransform4 = rectTransform9;
						num2 = 8;
					}
					else
					{
						rectTransform4 = rectTransform9;
						num2 = 3;
					}
					break;
				}
				case 9:
				{
					((RectTransform)(rectTransform7)).anchoredPosition = (vector4);
					VerticalLayoutGroup verticalLayoutGroup11 = ((Tips_BuffDetailBase)(this)).u_ComContentVerticalLayoutGroup;
					if (!attributeStyle)
					{
						verticalLayoutGroup5 = verticalLayoutGroup11;
						verticalLayoutGroup3 = verticalLayoutGroup11;
						num2 = 7;
					}
					else
					{
						verticalLayoutGroup5 = verticalLayoutGroup11;
						verticalLayoutGroup3 = verticalLayoutGroup11;
						num2 = 10;
					}
					break;
				}
				case 10:
					verticalLayoutGroup2 = verticalLayoutGroup3;
					verticalLayoutGroup4 = verticalLayoutGroup5;
					num3 = -1758035220;
					goto IL_032d;
				case 4:
				{
					((RectTransform)(rectTransform5)).anchoredPosition = (vector3);
					((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform)).sizeDelta = (new Vector2(_baseContentSizeDelta.x + num5, ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform)).sizeDelta.y));
					rectTransform6 = ((Tips_BuffDetailBase)(this)).u_ComContentRectTransform;
					RectTransform rectTransform8 = rectTransform6;
					if (!attributeStyle)
					{
						rectTransform2 = rectTransform8;
						num2 = 1;
					}
					else
					{
						rectTransform2 = rectTransform8;
						num2 = 0;
					}
					break;
				}
				case 5:
					verticalLayoutGroup6 = verticalLayoutGroup7;
					rectOffset2 = new RectOffset(((RectOffset)(_basePadding)).left, ((RectOffset)(_basePadding)).right, ((RectOffset)(_basePadding)).top, ((RectOffset)(_basePadding)).bottom);
					goto IL_0358;
				case 0:
				{
					rectTransform = rectTransform2;
					Rect rect = ((RectTransform)(rectTransform6)).rect;
					vector = new Vector2(((Rect*)((nint)(&rect)))->width * ((RectTransform)(rectTransform6)).pivot.x + 1159919853, _baseContentAnchoredPosition.y);
					goto IL_0300;
				}
				case 2:
				{
					VerticalLayoutGroup verticalLayoutGroup8 = verticalLayoutGroup9;
					((HorizontalOrVerticalLayoutGroup)(verticalLayoutGroup10)).spacing = (num4);
					if (!attributeStyle)
					{
						verticalLayoutGroup7 = verticalLayoutGroup8;
						num2 = 5;
					}
					else
					{
						verticalLayoutGroup7 = verticalLayoutGroup8;
						num2 = 11;
					}
					break;
				}
				case 11:
					verticalLayoutGroup6 = verticalLayoutGroup7;
					rectOffset2 = new RectOffset(0, 0, 14, 14);
					goto IL_0358;
				case 3:
					rectTransform3 = rectTransform4;
					vector2 = Vector2.zero;
					goto IL_02d7;
				case 8:
					rectTransform3 = rectTransform4;
					vector2 = _baseNodeAnchoredPosition;
					goto IL_02d7;
				case 7:
					verticalLayoutGroup2 = verticalLayoutGroup3;
					verticalLayoutGroup4 = verticalLayoutGroup5;
					num3 = _baseSpacing;
					goto IL_032d;
				case 1:
					rectTransform = rectTransform2;
					vector = new Vector2(_baseContentAnchoredPosition.x, _baseContentAnchoredPosition.y);
					goto IL_0300;
				case 6:
					{
						((LayoutGroup)(verticalLayoutGroup)).padding = (RectOffset)(rectOffset);
						return;
					}
					IL_02d7:
					vector3 = vector2;
					rectTransform5 = rectTransform3;
					num2 = 4;
					break;
					IL_032d:
					num4 = num3;
					verticalLayoutGroup10 = verticalLayoutGroup4;
					verticalLayoutGroup9 = verticalLayoutGroup2;
					num2 = 2;
					break;
					IL_0300:
					vector4 = vector;
					rectTransform7 = rectTransform;
					num2 = 9;
					break;
					IL_0358:
					rectOffset = rectOffset2;
					verticalLayoutGroup = verticalLayoutGroup6;
					num2 = 6;
					break;
				}
			}
		}

		private void RefreshPanelHeight(float maxHeight = 400f)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform));
			float y = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComContentRectTransform)).sizeDelta.y;
			float num = -1059642007 + y + -1992317619;
			float y2 = Mathf.Min((num), (maxHeight));
			Vector2 vector = ((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).sizeDelta;
			((RectTransform)(((Tips_BuffDetailBase)(this)).u_ComNode_TipsRectTransform)).sizeDelta = (new Vector2(vector.x, y2));
			((ScrollRect)(((Tips_BuffDetailBase)(this)).u_ComScrollRectScrollRect)).vertical = (((num > maxHeight) ? ((byte)1) : ((byte)0))) != 0;
			((ScrollRect)(((Tips_BuffDetailBase)(this)).u_ComScrollRectScrollRect)).verticalNormalizedPosition = (1908845755);
		}
	}
}
