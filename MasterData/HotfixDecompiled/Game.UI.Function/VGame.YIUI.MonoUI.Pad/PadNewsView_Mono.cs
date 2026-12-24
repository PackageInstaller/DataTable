namespace VGame.YIUI.MonoUI.Pad
{
	public class PadNewsView_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00b4:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PadNewsView_Mono <>4__this;

			public Evt_ShowNewsGroup evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadNewsView_Mono padNewsView_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PadNewsView_Mono)(padNewsView_Mono)).RefreshNewsAsync((evt)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00f2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f2:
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
		private struct <RefreshNewsAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PadNewsView_Mono <>4__this;

			public Evt_ShowNewsGroup evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadNewsView_Mono padNewsView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 10);
					CNews cNews = default;
					int num3 = default;
					ETTask eTTask = default;
					CNewsGroup cNewsGroup = default;
					bool flag = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (((CNews)(cNews)).Type == NewsType.HEADLINE)
							{
								num2 = 1;
								continue;
							}
							goto IL_026e;
						case 6:
							padNewsView_Mono.newsContext.LastMvp = evt.LastMvp;
							padNewsView_Mono.newsContext.NextEnemy = evt.NextEnemy;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0187;
						case 2:
							((PadNewsView_Mono)(padNewsView_Mono)).MatchNewsItems();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0299;
						default:
							padNewsView_Mono.newsShowList.Clear();
							cNewsGroup = ((TbNewsGroup)(((Tables)(CfgManager.tables)).TbNewsGroup)).GetOrDefault((evt.NewsGroupId));
							num2 = ((cNewsGroup != null) ? 6 : 9);
							continue;
						case 5:
							padNewsView_Mono.newsShowList.Add(new NewsData
							{
								NewsCfg = cNews
							});
							goto IL_019f;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							Log.LogError((string)($"PadNewsView_Mono OnEvt_ShowNew newsGroupCfg is null, newsGroupId={evt.NewsGroupId}"));
							break;
						case 1:
							if (padNewsView_Mono.newsShowList.Count > 0)
							{
								goto IL_019f;
							}
							goto IL_026e;
						case 12:
							num2 = ((num3 >= ((CNewsGroup)(cNewsGroup)).NewsList.Count) ? 2 : 4);
							continue;
						case 11:
							num3 += 1;
							goto IL_0187;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(padNewsView_Mono.u_UIAdPictureItem) == (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0299;
						case 4:
							cNews = ((PadNewsView_Mono)(padNewsView_Mono)).CheckCondition((((CNewsGroup)(cNewsGroup)).NewsList[num3]), out flag);
							if (flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_019f;
						case 14:
							if (!(UnityEngine.Object)(padNewsView_Mono.u_ComContentRectTransform) == (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							break;
						case 8:
							{
								((Transform)(((VGameMonoUIBase)(padNewsView_Mono.u_UIAdPictureItem)).OwnerRectTransform)).SetAsLastSibling();
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(padNewsView_Mono.u_ComContentRectTransform));
								break;
							}
							IL_026e:
							num2 = 5;
							continue;
							IL_0299:
							num2 = 7;
							continue;
							IL_019f:
							num2 = 11;
							continue;
							IL_0187:
							num2 = 12;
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

		public const string ResPath = "VGameUI/Pad_New/Prefabs/PadNewsView_Mono.prefab";

		public const string PkgName = "Pad";

		public const string ResName = "PadNewsView";

		public VerticalLayoutGroup u_ComContentVerticalLayoutGroup;

		public Image u_ComImg_TabImage;

		public RectTransform u_ComContentRectTransform;

		public UIButton u_ComBtn_ExitUIButton;

		public AdPictureItem_Mono u_UIAdPictureItem;

		private readonly List<NewsData> newsShowList = new List<NewsData>();

		private readonly List<PictureItem_Mono> newsItemList = new List<PictureItem_Mono>();

		private readonly NewsContext newsContext = new NewsContext();

		public override void GetDependentRes(List<string> lstRes)
		{
			lstRes.Add(Pad_Mono.PictureItem);
		}

		protected override void UIBind()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_ComBtn_ExitUIButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_ExitUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickExitAction)));
					return;
				}
				num = 0;
			}
		}

		protected override void UnUIBind()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_ExitUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnEventClickExitAction)));
					return;
				}
				if ((UnityEngine.Object)(u_ComBtn_ExitUIButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void Initialize()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ShowNewsGroup>)(new Action<Evt_ShowNewsGroup>(OnEvt_ShowNew)), (((byte)(0))) != 0);
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEvent((Action<Evt_ShowNewsGroup>)(new Action<Evt_ShowNewsGroup>(OnEvt_ShowNew)));
					goto case 1;
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 5;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					break;
				}
				case 1:
				case 5:
					num = 0;
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				case 0:
				{
					List<PictureItem_Mono>.Enumerator enumerator = newsItemList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e7:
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
									goto end_IL_00af;
								}
								VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(enumerator.Current));
								goto IL_00e7;
								continue;
								end_IL_00af:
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
					newsItemList.Clear();
					((VGameMonoUIBase)(this)).OnDestroy();
					return;
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(Evt_ShowNewsGroup evt)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnClose()
		{
			int num = 0;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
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
						num = 1;
					}
					break;
				}
				case 4:
					return;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 3:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		private void OnEvt_ShowNew(Evt_ShowNewsGroup evt)
		{
			((ETTask)(((PadNewsView_Mono)(this)).RefreshNewsAsync((evt)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshNewsAsync>d__20))]
		private unsafe ETTask RefreshNewsAsync(Evt_ShowNewsGroup evt)
		{
			<RefreshNewsAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void MatchNewsItems()
		{
			int num = 4;
			PictureItem_Mono pictureItem_Mono = default;
			int num2 = default;
			int num3 = default;
			PictureItem_Mono pictureItem_Mono2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					pictureItem_Mono = newsItemList[num2];
					goto IL_00d6;
				case 10:
					newsItemList.Add(pictureItem_Mono);
					goto IL_00d6;
				case 13:
					num = ((num2 < newsShowList.Count) ? 6 : 11);
					break;
				case 6:
					num = ((num2 < newsItemList.Count) ? 9 : 1);
					break;
				case 5:
				{
					PictureItem_Mono pictureItem_Mono3 = newsItemList[num3];
					if ((object)pictureItem_Mono3 == null)
					{
						pictureItem_Mono2 = pictureItem_Mono3;
						num = 0;
					}
					else
					{
						pictureItem_Mono2 = pictureItem_Mono3;
						num = 8;
					}
					break;
				}
				default:
					num2 = 0;
					goto IL_00a9;
				case 0:
					num = 2;
					break;
				case 3:
					((VGameMonoUIBase)(pictureItem_Mono)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Transform)(((VGameMonoUIBase)(pictureItem_Mono)).OwnerRectTransform)).SetSiblingIndex((num2));
					((PictureItem_Mono)(pictureItem_Mono)).ShowNews((NewsData)(newsShowList[num2]));
					goto IL_01c6;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0058;
				case 11:
					num3 = newsShowList.Count;
					goto IL_0058;
				case 8:
					((VGameMonoUIBase)(pictureItem_Mono2)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 0;
				case 7:
					if (num3 < newsItemList.Count)
					{
						num = 5;
						break;
					}
					return;
				case 1:
					pictureItem_Mono = VGameMonoUIBase.Instantiate<PictureItem_Mono>((string)(Pad_Mono.PictureItem), (Transform)(u_ComContentRectTransform));
					if (!(UnityEngine.Object)(pictureItem_Mono) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01c6;
				case 12:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00a9;
					}
					IL_00d6:
					num = 3;
					break;
					IL_0058:
					num = 7;
					break;
					IL_01c6:
					num = 12;
					break;
					IL_00a9:
					num = 13;
					break;
				}
			}
		}

		private CNews CheckCondition(int newId, out bool isShow)
		{
			int num = 5;
			object obj4 = default;
			NewsLastMvp newsLastMvp = default;
			NewsConditionBase newsConditionBase = default;
			NewsLocalEvent newsLocalEvent = default;
			NewsLastBattle newsLastBattle = default;
			object obj2 = default;
			object obj = default;
			NewsNextEnemy newsNextEnemy = default;
			CNews cNews = default;
			while (true)
			{
				object obj3;
				string text;
				switch (num)
				{
				case 8:
					isShow = (byte)(1) != 0;
					break;
				case 9:
					obj3 = obj4;
					text = "null";
					goto IL_022f;
				case 3:
					isShow = ((PadNewsView_Mono)(this)).CheckNewsLastMvp((NewsLastMvp)(newsLastMvp));
					break;
				case 1:
					newsLastMvp = newsConditionBase as NewsLastMvp;
					num = ((newsLastMvp == null) ? 0 : 3);
					continue;
				case 13:
					isShow = ((PadNewsView_Mono)(this)).CheckNewsLocalEvent((NewsLocalEvent)(newsLocalEvent));
					break;
				case 4:
					isShow = ((PadNewsView_Mono)(this)).CheckNewsLastBattle((NewsLastBattle)(newsLastBattle));
					break;
				case 7:
					newsLastBattle = newsConditionBase as NewsLastBattle;
					num = ((newsLastBattle != null) ? 4 : 6);
					continue;
				case 6:
					if (newsConditionBase != null)
					{
						obj4 = "PadNewsView_Mono CheckCondition: unsupported NewsConditionBase type {0}, newsId={1}";
						num = 11;
					}
					else
					{
						obj4 = "PadNewsView_Mono CheckCondition: unsupported NewsConditionBase type {0}, newsId={1}";
						num = 9;
					}
					continue;
				case 11:
					obj3 = obj4;
					text = newsConditionBase.GetType().FullName;
					goto IL_022f;
				case 10:
					Log.LogError((string)(obj2), (string)(obj), (newId));
					break;
				case 12:
					isShow = ((PadNewsView_Mono)(this)).CheckNewsNextEnemy((NewsNextEnemy)(newsNextEnemy));
					break;
				case 2:
					newsConditionBase = ((CNews)(cNews)).Condition;
					num = ((newsConditionBase is NewsConditionNone) ? 8 : 1);
					continue;
				default:
					isShow = (byte)(0) != 0;
					cNews = ((TbNews)(((Tables)(CfgManager.tables)).TbNews)).GetOrDefault((newId));
					if (cNews == null)
					{
						return null;
					}
					num = 2;
					continue;
				case 14:
					newsLocalEvent = newsConditionBase as NewsLocalEvent;
					num = ((newsLocalEvent != null) ? 13 : 7);
					continue;
				case 0:
					{
						newsNextEnemy = newsConditionBase as NewsNextEnemy;
						num = ((newsNextEnemy == null) ? 14 : 12);
						continue;
					}
					IL_022f:
					obj = text;
					obj2 = obj3;
					num = 10;
					continue;
				}
				break;
			}
			return cNews;
		}

		private bool CheckNewsLastMvp(NewsLastMvp v)
		{
			int num = 3;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			int lastMvp = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((!((IStoryDataProvider)(storyDataProvider)).IsCharacterLastMatchMVP((num2))) ? 1 : 0);
					continue;
				case 1:
					return lastMvp == num2;
				}
				num2 = ((NewsLastMvp)(v)).Id;
				lastMvp = newsContext.LastMvp;
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider == null) ? 2 : 4);
			}
		}

		private bool CheckNewsNextEnemy(NewsNextEnemy v)
		{
			int num = 3;
			CultivationBattleComponent cultivationBattleComponent2 = default;
			IEnumerable<int> enumerable = default;
			object obj2 = default;
			int num2 = default;
			int nextEnemy = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_00ad;
				case 1:
					obj = ((CultivationBattleComponent)(cultivationBattleComponent2)).GetNextMatchEnemyCharacters();
					goto IL_00ad;
				case 0:
					enumerable = (IEnumerable<int>)obj2;
					if (enumerable != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
				{
					num2 = ((NewsNextEnemy)(v)).Id;
					nextEnemy = newsContext.NextEnemy;
					CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp();
					if (cultivationBattleComponent == null)
					{
						cultivationBattleComponent2 = cultivationBattleComponent;
						num = 4;
					}
					else
					{
						cultivationBattleComponent2 = cultivationBattleComponent;
						num = 1;
					}
					continue;
				}
				case 2:
					{
						using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
						{
							while (true)
							{
								IL_010d:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00cb;
										}
										num = 1;
										continue;
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									if (enumerator.Current == num2)
									{
										num = 0;
										continue;
									}
									goto IL_010d;
									continue;
									end_IL_00cb:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_00ad:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			return 0 switch
			{
				_ => nextEnemy == num2, 
			};
		}

		private bool CheckNewsLocalEvent(NewsLocalEvent v)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((IStoryDataProvider)(storyDataProvider)).GetCharacterLocalEventCompleted((cfg.ip_character.IPCharacterEnum)((int)((NewsLocalEvent)(v)).Id));
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider == null) ? 2 : 1);
			}
		}

		private bool CheckNewsLastBattle(NewsLastBattle v)
		{
			int num = 2;
			EnumFightResult enumFightResult = default;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				EnumFightResult enumFightResult2;
				switch (num)
				{
				case 5:
					return (uint)enumFightResult > (uint)(0);
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 3 : 1);
					break;
				case 1:
					num = ((((NewsLastBattle)(v)).Id == 0) ? 7 : 4);
					break;
				case 4:
					enumFightResult2 = ((IStoryDataProvider)(storyDataProvider)).GetMatchResultInScheduleHistoryRange((((NewsLastBattle)(v)).Id), (-1), (-1));
					goto IL_00ec;
				case 7:
					enumFightResult2 = ((IStoryDataProvider)(storyDataProvider)).GetLastMatchResult();
					goto IL_00ec;
				case 0:
					enumFightResult = (EnumFightResult)num2;
					num = ((((NewsLastBattle)(v)).Result == EBattleResultType.NotCare) ? 5 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					{
						return PadNewsView_Mono.ConvertToEnumFightResult((EBattleResultType)((int)((NewsLastBattle)(v)).Result)) == enumFightResult;
					}
					IL_00ec:
					num2 = (int)enumFightResult2;
					num = 0;
					break;
				}
			}
		}

		private static EnumFightResult ConvertToEnumFightResult(EBattleResultType matchResult)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EnumFightResult)ExprUtility.Add((2018297415), (-2018297411));
				case 1:
					return (EnumFightResult)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (EnumFightResult)(0);
				}
				switch (matchResult - (1))
				{
				default:
					num = 0;
					break;
				case EBattleResultType.Victory:
					return (EnumFightResult)2;
				case EBattleResultType.Defeat:
					return (EnumFightResult)3;
				case EBattleResultType.PerfectVictory:
					num = 2;
					break;
				case EBattleResultType.NotCare:
					num = 1;
					break;
				}
			}
		}

		private void OnEventClickExitAction()
		{
			int num = 2;
			Pad_Mono pad_Mono = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((Pad_Mono)(pad_Mono)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				Pad_Mono pad_Mono2 = Pad_Mono.Instance;
				if ((object)pad_Mono2 == null)
				{
					pad_Mono = pad_Mono2;
					num = 0;
				}
				else
				{
					pad_Mono = pad_Mono2;
					num = 1;
				}
			}
		}
	}
}
