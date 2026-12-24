namespace VGame.YIUI.Common
{
	public sealed class Panel_SmallTips : Panel_SmallTipsBase
	{
		public struct LayoutOverride
		{
			public EWidth? FixedWidth;

			public float MinHeight;

			public string Description;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RectTransform itemRect;

			public Panel_SmallTips <>4__this;

			public string warnTipText;

			public TipsAlignCorner tipsPivot;

			public TipsAlignDir tipsAlignDir;

			public float xOffset;

			public float yOffset;

			public LayoutOverride layout;

			public string title;

			public string desc;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTips panel_SmallTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Vector2 vector = Panel_SmallTips.ItemCenterInCanvas((RectTransform)(itemRect));
							((Panel_SmallTips)(panel_SmallTips)).ShowWarnTip((string)(warnTipText));
							((Panel_SmallTips)(panel_SmallTips)).HandlePivot((TipsAlignCorner)((int)tipsPivot));
							Vector2 vector2 = ((Panel_SmallTips)(panel_SmallTips)).HandleOffset((RectTransform)(itemRect), (TipsAlignDir)((int)tipsAlignDir), (xOffset), (yOffset));
							vector = (vector) + (vector2);
							((UIBase)(panel_SmallTips)).SetActive((((byte)(1))) != 0);
							((Panel_SmallTips)(panel_SmallTips)).RefreshDescription((string)(layout.Description));
							((TMP_Text)(((Panel_SmallTipsBase)(panel_SmallTips)).u_ComTitleTextMeshProUGUI)).text = (string)(title);
							panel_SmallTips._contentListData = Panel_SmallTips.BuildContentList((string)(desc));
							((RectTransform)(panel_SmallTips.OwnerRectTransform)).anchoredPosition = (vector);
							eTTask = ((ETTask)(((Panel_SmallTips)(panel_SmallTips)).ShowContent((extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (layout)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0062;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0062:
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
		private struct <Show>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RectTransform itemRect;

			public Panel_SmallTips <>4__this;

			public string warnTipText;

			public TipsAlignCorner tipsPivot;

			public TipsAlignDir tipsAlignDir;

			public float xOffset;

			public float yOffset;

			public LayoutOverride layout;

			public string title;

			public List<(string, string)> content;

			public TipsExtraBounds extra;

			public bool pivotOnVisualCorner;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTips panel_SmallTips = <>4__this;
				try
				{
					Vector2 vector = default;
					List<(string, string)> list = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						vector = Panel_SmallTips.ItemCenterInCanvas((RectTransform)(itemRect));
						((Panel_SmallTips)(panel_SmallTips)).ShowWarnTip((string)(warnTipText));
						((Panel_SmallTips)(panel_SmallTips)).HandlePivot((TipsAlignCorner)((int)tipsPivot));
						Vector2 vector2 = ((Panel_SmallTips)(panel_SmallTips)).HandleOffset((RectTransform)(itemRect), (TipsAlignDir)((int)tipsAlignDir), (xOffset), (yOffset));
						vector = (vector) + (vector2);
						((UIBase)(panel_SmallTips)).SetActive((((byte)(1))) != 0);
						((Panel_SmallTips)(panel_SmallTips)).RefreshDescription((string)(layout.Description));
						((TMP_Text)(((Panel_SmallTipsBase)(panel_SmallTips)).u_ComTitleTextMeshProUGUI)).text = (string)(title);
						list = new List<(string, string)>(content.Count);
						List<(string, string)>.Enumerator enumerator = content.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0136:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0125;
										}
										num2 = 1;
										continue;
									}
									(string, string) current = enumerator.Current;
									list.Add((Lang.ConvertPAndHTags((string)(current.Item1)), Lang.ConvertPAndHTags((string)(current.Item2))));
									goto IL_0136;
									continue;
									end_IL_0125:
									break;
								}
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
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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
						num2 = 0;
					}
					else
					{
						num2 = 3;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							panel_SmallTips._contentListData = list;
							((RectTransform)(panel_SmallTips.OwnerRectTransform)).anchoredPosition = (vector);
							eTTask = ((ETTask)(((Panel_SmallTips)(panel_SmallTips)).ShowContent((extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (layout)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02a3;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a3;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02a3:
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
		private struct <ShowContent>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Panel_SmallTips <>4__this;

			public LayoutOverride layout;

			public bool pivotOnVisualCorner;

			public TipsExtraBounds extra;

			private CanvasGroup <hideGroup>5__2;

			private int <version>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Panel_SmallTips panel_SmallTips = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<hideGroup>5__2 = ((Panel_SmallTips)(panel_SmallTips)).MatchHideGroup;
						<version>5__3 = (panel_SmallTips._contentVersion = ExprUtility.Add((panel_SmallTips._contentVersion), (ExprUtility.Xor((-2097817526), (-2097817525)))));
						((CanvasGroup)(<hideGroup>5__2)).alpha = (1913848805);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 1);
						ETTask<YIUIAsyncMatchResult> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((Panel_SmallTips)(panel_SmallTips)).ApplyMinHeight((layout.MinHeight));
								((Panel_SmallTips)(panel_SmallTips)).ApplyWidthByContentHeight(((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0, (layout.FixedWidth));
								if (pivotOnVisualCorner)
								{
									num2 = 4;
									continue;
								}
								goto IL_021f;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<(string, string)>)(panel_SmallTips._contentListData), (PooledUIElementCollection<Item_Info_Content>)(panel_SmallTips._contentItems), (Action<(string, string), Item_Info_Content, int>)(new Action<(string, string), Item_Info_Content, int>(panel_SmallTips.SetContentItemData)), (RectTransform)(((Panel_SmallTips)(panel_SmallTips)).ContentParent), (default)))).GetAwaiter();
								if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_01bb;
							case 3:
								eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01bb;
							case 4:
								((Panel_SmallTips)(panel_SmallTips)).SnapPivotToVisualCorner();
								goto IL_021f;
							case 6:
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								if (<version>5__3 == panel_SmallTips._contentVersion)
								{
									num2 = 0;
									continue;
								}
								break;
							case 2:
								{
									((Panel_SmallTips)(panel_SmallTips)).EnsureTipWithinScreenBounds((extra), ((pivotOnVisualCorner ? ((byte)1) : ((byte)0))) != 0);
									((Panel_SmallTips)(panel_SmallTips)).ApplyParentOrigin();
									Canvas.ForceUpdateCanvases();
									break;
								}
								IL_021f:
								num2 = 2;
								continue;
								IL_01bb:
								num2 = 6;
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
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								if (<version>5__3 == panel_SmallTips._contentVersion)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								((CanvasGroup)(<hideGroup>5__2)).alpha = (1908845755);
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
					<hideGroup>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<hideGroup>5__2 = null;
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

		private List<(string title, string content)> _contentListData = new List<(string, string)>();

		private PooledUIElementCollection<Item_Info_Content> _contentItems;

		private RectTransform _contentParent;

		private CanvasGroup _matchHideGroup;

		private int _contentVersion;

		private const float TipScreenEdgePadding = 90f;

		private const float TipScreenMargin = 10f;

		private RectTransform _bgRect;

		private LayoutElement _rootLayoutElement;

		private bool _minHeightCached;

		private float _defaultMinHeight;

		private CanvasGroup MatchHideGroup
		{
			get
			{
								goto __obf_state_1304_default;
				__obf_state_1304_default:
					if ((UnityEngine.Object)(_matchHideGroup) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1304_1;
					}
					goto IL_001e;
				__obf_state_1304_1:
					_matchHideGroup = ((GameObject)(OwnerGameObject)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(_matchHideGroup) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1304_0;
					}
					goto IL_001e;
				__obf_state_1304_0:
					_matchHideGroup = ((GameObject)(OwnerGameObject)).AddComponent<CanvasGroup>();
					goto IL_001e;
				__obf_state_1304_2:
					{
						return _matchHideGroup;
					}
				IL_001e:
					goto __obf_state_1304_2;


			}
		}

		private RectTransform ContentParent
		{
			get
			{
								goto __obf_state_1305_default;
				__obf_state_1305_2:
					if ((UnityEngine.Object)(((Panel_SmallTipsBase)(this)).u_ComPanel_ListRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1305_1;
					}
					goto IL_005d;
				__obf_state_1305_default:
					if ((UnityEngine.Object)(_contentParent) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1305_2;
					}
					goto IL_005d;
				__obf_state_1305_1:
					_contentParent = ((Panel_SmallTipsBase)(this)).u_ComPanel_ListRectTransform;
					goto IL_005d;
				__obf_state_1305_0:
					{
						return _contentParent;
					}
				IL_005d:
					goto __obf_state_1305_0;


			}
		}

		private RectTransform BgRect
		{
			get
			{
								goto __obf_state_1306_default;
				__obf_state_1306_default:
					if ((UnityEngine.Object)(_bgRect) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1306_2;
					}
					goto IL_007c;
				__obf_state_1306_3:
					_bgRect = ((Transform)(((Transform)(((Panel_SmallTips)(this)).ContentParent)).parent)).Find((string)("Img_Bg")) as RectTransform;
					goto IL_007c;
				__obf_state_1306_2:
					if ((UnityEngine.Object)(((Panel_SmallTips)(this)).ContentParent) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1306_3;
					}
					goto IL_007c;
				__obf_state_1306_1:
					{
						return _bgRect;
					}
				IL_007c:
					goto __obf_state_1306_1;


			}
		}

		protected override void Initialize()
		{
			_contentItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Info_Content>((UIBase)(this));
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

		[AsyncStateMachine(typeof(<Show>d__23))]
		public unsafe ETTask Show(RectTransform itemRect, string desc, string title, TipsAlignCorner tipsPivot = TipsAlignCorner.LeftDown, TipsAlignDir tipsAlignDir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), string warnTipText = null, bool pivotOnVisualCorner = false, LayoutOverride layout = default(LayoutOverride))
		{
			<Show>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemRect = itemRect;
			obj.desc = desc;
			obj.title = title;
			obj.tipsPivot = tipsPivot;
			obj.tipsAlignDir = tipsAlignDir;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.warnTipText = warnTipText;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.layout = layout;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Show>d__24))]
		public unsafe ETTask Show(RectTransform itemRect, string title, List<(string, string)> content, TipsAlignCorner tipsPivot = TipsAlignCorner.LeftDown, TipsAlignDir tipsAlignDir = TipsAlignDir.Center, float xOffset = 0f, float yOffset = 0f, TipsExtraBounds extra = default(TipsExtraBounds), string warnTipText = null, bool pivotOnVisualCorner = false, LayoutOverride layout = default(LayoutOverride))
		{
			<Show>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemRect = itemRect;
			obj.title = title;
			obj.content = content;
			obj.tipsPivot = tipsPivot;
			obj.tipsAlignDir = tipsAlignDir;
			obj.xOffset = xOffset;
			obj.yOffset = yOffset;
			obj.extra = extra;
			obj.warnTipText = warnTipText;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.layout = layout;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<(string title, string content)> BuildContentList(string desc)
		{
			int num;
			if (desc != null)
			{
				num = 0;
				goto IL_000c;
			}
			object obj = null;
			goto IL_0099;
			IL_000c:
			object obj2 = default;
			List<TextParagraph> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					desc = (string)obj2;
					list2 = Lang.GetTextParagraphs((string)(desc));
					num = ((list2.Count == 0) ? 2 : 1);
					continue;
				case 2:
					return new List<(string, string)>(1) { (null, string.Empty) };
				case 1:
				{
					List<(string, string)> list = new List<(string, string)>(list2.Count);
					List<TextParagraph>.Enumerator enumerator = list2.GetEnumerator();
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
									return list;
								}
								break;
							}
							TextParagraph current = enumerator.Current;
							list.Add((Lang.ConvertPAndHTags((string)(current.Title)), Lang.ConvertPAndHTags((string)(current.Content))));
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
				break;
			}
			obj = desc.Replace("\r", "\n");
			goto IL_0099;
			IL_0099:
			obj2 = obj;
			num = 3;
			goto IL_000c;
		}

		private unsafe static Vector2 ItemCenterInCanvas(RectTransform itemRect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(itemRect) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 2:
					return Vector2.zero;
				case 0:
				{
					UICameraMgr uICameraMgr = UICameraMgr.Instance;
					Rect rect = ((RectTransform)(itemRect)).rect;
					return ((UICameraMgr)(uICameraMgr)).UIPosToCanvasPos((((Transform)(itemRect)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->center)))));
				}
				}
			}
		}

		private void ApplyParentOrigin()
		{
			UITipsHelper.ApplyParentOrigin((RectTransform)(OwnerRectTransform));
		}

		private unsafe Vector2 HandleOffset(RectTransform itemRect, TipsAlignDir tipsAlignDir, float xOffset, float yOffset)
		{
			int num = 5;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (vector) + (new Vector2(1913848805, vector2.y / -1492999995));
				case 3:
					return (vector) + (new Vector2(ExprUtility.Divide((vector2.x), (-1492999995)), ExprUtility.Divide((0f - vector2.y), (-1492999995))));
				case 1:
					return (vector) + (new Vector2(ExprUtility.Negate((vector2.x)) / -1492999995, 1913848805));
				case 2:
					return (vector) + (new Vector2(vector2.x / -1492999995, 1913848805));
				case 7:
					return (vector) + (new Vector2(1913848805, (0f - vector2.y) / -1492999995));
				case 8:
					return (vector) + ((-(vector2)) / (-1492999995));
				case 6:
					return (vector) + (new Vector2(ExprUtility.Negate((vector2.x)) / -1492999995, vector2.y / -1492999995));
				case 4:
					return (vector) + ((vector2) / (-1492999995));
				}
				Rect rect = ((RectTransform)(itemRect)).rect;
				vector2 = ((Rect*)((nint)(&rect)))->size;
				vector = new Vector2(xOffset, yOffset);
				switch (ExprUtility.Subtract(((int)tipsAlignDir), (1)))
				{
				case 3:
					num = 2;
					break;
				case 7:
					num = 0;
					break;
				case 4:
					num = 4;
					break;
				case 6:
					num = 7;
					break;
				case 1:
					num = 8;
					break;
				case 0:
					num = 1;
					break;
				case 5:
					num = 3;
					break;
				case 2:
					num = 6;
					break;
				default:
					return vector;
				}
			}
		}

		private void ShowWarnTip(string warnTipText)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					bool flag = (string.IsNullOrEmpty(warnTipText) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((Panel_SmallTipsBase)(this)).u_ComTitleBg_1RectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (!flag)
					{
						return;
					}
					break;
				}
				case 1:
					((TMP_Text)(((Panel_SmallTipsBase)(this)).u_ComTxt_WarningTextMeshProUGUI)).text = (string)(warnTipText);
					return;
				}
				num = 1;
			}
		}

		private void HandlePivot(TipsAlignCorner tipsPivot)
		{
			int num;
			switch (tipsPivot)
			{
			case TipsAlignCorner.RightCenter:
				num = 5;
				break;
			case TipsAlignCorner.LeftDown:
				num = 4;
				break;
			default:
				return;
			case TipsAlignCorner.LeftUp:
				num = 6;
				break;
			case TipsAlignCorner.RightDown:
				num = 2;
				break;
			case TipsAlignCorner.RightUp:
				num = 0;
				break;
			case TipsAlignCorner.TopCenter:
				num = 1;
				break;
			case TipsAlignCorner.Center:
				num = 3;
				break;
			}
			switch (num)
			{
			case 5:
				((RectTransform)(OwnerRectTransform)).pivot = (new Vector2(1908845755, 1671585825));
				break;
			case 0:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.one);
				break;
			case 4:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.zero);
				break;
			case 2:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.right);
				break;
			case 6:
				((RectTransform)(OwnerRectTransform)).pivot = (Vector2.up);
				break;
			default:
				((RectTransform)(OwnerRectTransform)).pivot = ((Vector2.one) * (1671585825));
				break;
			case 1:
				((RectTransform)(OwnerRectTransform)).pivot = (new Vector2(1671585825, 1908845755));
				break;
			}
		}

		private void RefreshDescription(string desc)
		{
			bool flag = default;
						goto __obf_state_1307_default;
			__obf_state_1307_2:
				((TMP_Text)(((Panel_SmallTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.ConvertPAndHTags((string)(desc)));
				return;
			__obf_state_1307_3:
				((GameObject)(((UnityEngine.Component)(((Panel_SmallTipsBase)(this)).u_ComDescriptionRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00d1;
			__obf_state_1307_0:
				if ((UnityEngine.Object)(((Panel_SmallTipsBase)(this)).u_ComTxt_TipsTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1307_2;
				}
				return;
			__obf_state_1307_default:
				{
					flag = (string.IsNullOrEmpty(desc) ? 1 : 0) == 0;
					if ((UnityEngine.Object)(((Panel_SmallTipsBase)(this)).u_ComDescriptionRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1307_3;
					}
					goto IL_00d1;
				}
			IL_00d1:
				if (flag)
				{
					goto __obf_state_1307_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<ShowContent>d__32))]
		private unsafe ETTask ShowContent(TipsExtraBounds extra, bool pivotOnVisualCorner = false, LayoutOverride layout = default(LayoutOverride))
		{
			<ShowContent>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.extra = extra;
			obj.pivotOnVisualCorner = pivotOnVisualCorner;
			obj.layout = layout;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyMinHeight(float minHeight)
		{
			int num = 7;
			LayoutElement layoutElement3 = default;
			LayoutElement layoutElement = default;
			float num2 = default;
			while (true)
			{
				LayoutElement layoutElement2;
				float num3;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_rootLayoutElement) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00f0;
				case 2:
					_defaultMinHeight = ((LayoutElement)(_rootLayoutElement)).minHeight;
					_minHeightCached = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_002e;
				case 4:
					if (!_minHeightCached)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 1:
					_rootLayoutElement = ((GameObject)(OwnerGameObject)).GetComponent<LayoutElement>();
					if ((UnityEngine.Object)(_rootLayoutElement) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto IL_00f0;
				case 6:
				{
					LayoutElement rootLayoutElement = _rootLayoutElement;
					if (!(minHeight > 1913848805))
					{
						layoutElement3 = rootLayoutElement;
						num = 3;
					}
					else
					{
						layoutElement3 = rootLayoutElement;
						num = 0;
					}
					break;
				}
				case 3:
					layoutElement2 = layoutElement3;
					num3 = _defaultMinHeight;
					goto IL_0117;
				case 0:
					layoutElement2 = layoutElement3;
					num3 = minHeight;
					goto IL_0117;
				case 5:
					{
						((LayoutElement)(layoutElement)).minHeight = (num2);
						return;
					}
					IL_0117:
					num2 = num3;
					layoutElement = layoutElement2;
					num = 5;
					break;
					IL_002e:
					num = 6;
					break;
					IL_00f0:
					num = 4;
					break;
				}
			}
		}

		private unsafe void ApplyWidthByContentHeight(bool useRectGeometry, EWidth? fixedWidth = null)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Bounds bounds = ((Panel_SmallTips)(this)).GetVisualBounds(((useRectGeometry ? ((byte)1) : ((byte)0))) != 0);
					if (((Bounds*)((nint)(&bounds)))->size.y <= num2)
					{
						return;
					}
					num = 0;
					break;
				}
				case 4:
					((Panel_SmallTips)(this)).ApplyWidth((Panel_SmallTipsBase.EWidth)(0));
					num2 = Panel_SmallTips.GetCanvasSize().y - 1281707553;
					if (!(num2 <= 1913848805))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((Panel_SmallTips)(this)).ApplyWidth((Panel_SmallTipsBase.EWidth)((int)fixedWidth.Value));
					return;
				default:
					num = (fixedWidth.HasValue ? 1 : 4);
					break;
				case 0:
					((Panel_SmallTips)(this)).ApplyWidth((Panel_SmallTipsBase.EWidth)(1));
					return;
				}
			}
		}

		private void ApplyWidth(EWidth state)
		{
			((Panel_SmallTips)(this)).ApplyWidthState((Panel_SmallTipsBase.EWidth)((int)state));
			((Panel_SmallTips)(this)).RebuildLayout();
		}

		private void ApplyWidthState(EWidth state)
		{
						goto __obf_state_1308_default;
			__obf_state_1308_1:
				if (((UIStateBinder)(((Panel_SmallTipsBase)(this)).u_ComWidth)).CurrentState == (int)state)
				{
					return;
				}
				goto __obf_state_1308_0;
			__obf_state_1308_default:
				if ((UnityEngine.Object)(((Panel_SmallTipsBase)(this)).u_ComWidth) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1308_1;
			__obf_state_1308_0:
				((Panel_SmallTipsBase)(this)).ApplyStateWidth((Panel_SmallTipsBase.EWidth)((int)state));
				return;


		}

		private void RebuildLayout()
		{
			Canvas.ForceUpdateCanvases();
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
		}

		private Bounds GetVisualBounds(bool useRectGeometry)
		{
			return ((!useRectGeometry) ? 0 : 1) switch
			{
				1 => ((Panel_SmallTips)(this)).GetRectVisualBounds(), 
				_ => ((Panel_SmallTips)(this)).GetRenderVisualBounds(), 
			};
		}

		private unsafe Bounds GetRenderVisualBounds()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
					return new Bounds((Vector3)(((Rect*)((nint)(&rect)))->center), (Vector3)(((Rect*)((nint)(&rect)))->size));
				}
				default:
					rectTransform = ((Panel_SmallTips)(this)).BgRect;
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 0:
					return RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(OwnerRectTransform), (Transform)(rectTransform));
				}
			}
		}

		private unsafe Bounds GetRectVisualBounds()
		{
			int num = 1;
			int num2 = default;
			Vector3[] array = default;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			RectTransform ownerRectTransform = default;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num2 < 4) ? 2 : 0);
					break;
				case 3:
					array = new Vector3[4];
					((RectTransform)(rectTransform)).GetWorldCorners((array));
					vector = new Vector2(198212703, 198212703);
					vector2 = new Vector2(-1069793968, -1069793968);
					num2 = 0;
					goto IL_018d;
				case 2:
				{
					Vector2 vector3 = (Vector2)(((Transform)(ownerRectTransform)).InverseTransformPoint((array[num2])));
					vector = Vector2.Min((vector), (vector3));
					vector2 = Vector2.Max((vector2), (vector3));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_018d;
				}
				default:
					ownerRectTransform = OwnerRectTransform;
					rect = ((RectTransform)(ownerRectTransform)).rect;
					rectTransform = ((Panel_SmallTips)(this)).BgRect;
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				case 4:
					return new Bounds((Vector3)(((Rect*)((nint)(&rect)))->center), (Vector3)(((Rect*)((nint)(&rect)))->size));
				case 0:
					{
						vector.y = Mathf.Min((vector.y), (((Rect*)((nint)(&rect)))->yMin));
						vector2.y = Mathf.Max((vector2.y), (((Rect*)((nint)(&rect)))->yMax));
						return new Bounds(new Vector3((vector.x + vector2.x) * 1671585825, (vector.y + vector2.y) * 1671585825, 1913848805), new Vector3(vector2.x - vector.x, vector2.y - vector.y, 1913848805));
					}
					IL_018d:
					num = 5;
					break;
				}
			}
		}

		private unsafe void SnapPivotToVisualCorner()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
			Bounds bounds = ((Panel_SmallTips)(this)).GetRectVisualBounds();
			Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
			Vector2 vector = ((RectTransform)(OwnerRectTransform)).pivot;
			Vector2 vector2 = new Vector2(Mathf.Lerp((((Bounds*)((nint)(&bounds)))->min.x), (((Bounds*)((nint)(&bounds)))->max.x), (vector.x)), Mathf.Lerp((((Bounds*)((nint)(&bounds)))->min.y), (((Bounds*)((nint)(&bounds)))->max.y), (vector.y)));
			Vector2 vector3 = new Vector2(Mathf.Lerp((((Rect*)((nint)(&rect)))->min.x), (((Rect*)((nint)(&rect)))->max.x), (vector.x)), Mathf.Lerp((((Rect*)((nint)(&rect)))->min.y), (((Rect*)((nint)(&rect)))->max.y), (vector.y)));
			RectTransform ownerRectTransform = OwnerRectTransform;
			((RectTransform)(ownerRectTransform)).anchoredPosition = ((((RectTransform)(ownerRectTransform)).anchoredPosition) - ((vector2) - (vector3)));
		}

		private void SetContentItemData((string title, string content) data, Item_Info_Content item, int index)
		{
			((Item_Info_Content)(item)).SetData((string)(data.title), (string)(data.content), (ETextStyle)(1), (null));
		}

		private unsafe void EnsureTipWithinScreenBounds(TipsExtraBounds extra, bool useRectGeometry)
		{
			int num = 3;
			Vector2 vector4 = default;
			Vector2 vector7 = default;
			float num2 = default;
			Vector2 vector2 = default;
			Vector2 vector6 = default;
			Vector2 vector3 = default;
			Vector2 vector5 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (vector4.y > vector7.y - num2)
					{
						num = 8;
						break;
					}
					goto IL_01c3;
				case 2:
					vector2.x -= ExprUtility.Subtract((vector6.x), (vector7.x - num2));
					goto IL_00d4;
				case 7:
					vector2.y += vector7.y - num2 - vector4.y;
					goto IL_01c3;
				case 5:
					vector2.y += num2 - vector3.y;
					goto IL_01c3;
				case 10:
					vector2.x += num2 - vector5.x;
					goto IL_00d4;
				case 9:
					if (vector6.x > vector7.x - num2)
					{
						num = 10;
						break;
					}
					goto IL_0130;
				case 8:
					vector2.y -= vector4.y - (vector7.y - num2);
					goto IL_01c3;
				case 14:
					vector2.x += num2 - vector5.x;
					goto IL_00d4;
				case 0:
					num = ((!(vector5.x < num2)) ? 1 : 14);
					break;
				case 1:
					if (vector6.x > vector7.x - num2)
					{
						num = 2;
						break;
					}
					goto IL_00d4;
				case 4:
					if (vector4.y > vector7.y - num2)
					{
						num = 7;
						break;
					}
					goto IL_0124;
				case 12:
					num = ((!(vector3.y < num2)) ? 6 : 5);
					break;
				default:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					Bounds bounds = ((Panel_SmallTips)(this)).GetVisualBounds(((useRectGeometry ? ((byte)1) : ((byte)0))) != 0);
					vector = ((RectTransform)(OwnerRectTransform)).anchoredPosition;
					vector4 = (vector) + (new Vector2(1913848805, ExprUtility.Add((((Bounds*)((nint)(&bounds)))->max.y), (extra.Top))));
					vector3 = (vector) + (new Vector2(1913848805, ((Bounds*)((nint)(&bounds)))->min.y - extra.Bottom));
					vector5 = (vector) + (new Vector2(((Bounds*)((nint)(&bounds)))->min.x - extra.Left, 1913848805));
					vector6 = (vector) + (new Vector2(ExprUtility.Add((((Bounds*)((nint)(&bounds)))->max.x), (extra.Right)), 1913848805));
					vector7 = Panel_SmallTips.GetCanvasSize();
					num2 = -649406715;
					vector2 = new Vector2(1913848805, 1913848805);
					if (vector5.x < num2)
					{
						num = 9;
						break;
					}
					goto IL_0130;
				}
				case 13:
					if (vector3.y < num2)
					{
						num = 4;
						break;
					}
					goto IL_0124;
				case 11:
					{
						((RectTransform)(OwnerRectTransform)).anchoredPosition = ((vector) + (vector2));
						return;
					}
					IL_01c3:
					num = 11;
					break;
					IL_0130:
					num = 0;
					break;
					IL_0124:
					num = 12;
					break;
					IL_00d4:
					num = 13;
					break;
				}
			}
		}

		private unsafe static Vector2 GetCanvasSize()
		{
			int num = 1;
			RectTransform rectTransform = default;
			Vector2 result = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((UnityEngine.Component)(YIUIFramework.Singleton<PanelMgr>.Inst.UICanvas)).GetComponent<RectTransform>();
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 3 : 2);
					continue;
				case 4:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					result = ((Rect*)((nint)(&rect)))->size;
					break;
				}
				case 3:
					result = ((RectTransform)(rectTransform)).sizeDelta;
					if (!(result.x <= 1913848805))
					{
						num = 0;
						continue;
					}
					goto IL_0022;
				case 2:
					return Vector2.zero;
				case 0:
					{
						if (!(result.y <= 1913848805))
						{
							break;
						}
						goto IL_0022;
					}
					IL_0022:
					num = 4;
					continue;
				}
				break;
			}
			return result;
		}
	}
}
