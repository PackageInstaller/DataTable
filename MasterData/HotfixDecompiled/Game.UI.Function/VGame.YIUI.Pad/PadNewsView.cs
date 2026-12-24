namespace VGame.YIUI.Pad
{
	public sealed class PadNewsView : PadNewsViewBase, IYIUIOpen<Evt_ShowNewsGroup>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<NewsData, PictureItem, int> <>9__5_0;

			internal void <RefreshNewsAsync>b__5_0(NewsData data, PictureItem item, int _)
			{
				((PictureItem)(item)).ShowNews((NewsData)(data));
			}
		}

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

			public PadNewsView <>4__this;

			public Evt_ShowNewsGroup evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadNewsView padNewsView = <>4__this;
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
							eTTask = ((ETTask)(((PadNewsView)(padNewsView)).RefreshNewsAsync((evt)))).GetAwaiter();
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
		private struct <RefreshNewsAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PadNewsView <>4__this;

			public Evt_ShowNewsGroup evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PadNewsView padNewsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 12 : 5);
					CNews cNews = default;
					Action<NewsData, PictureItem, int> action = default;
					PooledUIElementCollection<PictureItem> pooledUIElementCollection = default;
					List<NewsData> list = default;
					CNewsGroup cNewsGroup = default;
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num3 = default;
					bool flag = default;
					while (true)
					{
						List<NewsData> list2;
						PooledUIElementCollection<PictureItem> pooledUIElementCollection2;
						Action<NewsData, PictureItem, int> action2;
						switch (num2)
						{
						case 1:
							if (((CNews)(cNews)).Type == NewsType.HEADLINE)
							{
								num2 = 14;
								continue;
							}
							goto IL_00bc;
						case 8:
							list2 = padNewsView.newsShowList;
							pooledUIElementCollection2 = padNewsView.newsItemList;
							action2 = <>c.<>9__5_0;
							if (action2 == null)
							{
								action = action2;
								pooledUIElementCollection = pooledUIElementCollection2;
								list = list2;
								num2 = 10;
								continue;
							}
							goto IL_03d3;
						default:
							padNewsView.newsShowList.Clear();
							cNewsGroup = ((TbNewsGroup)(((Tables)(CfgManager.tables)).TbNewsGroup)).GetOrDefault((evt.NewsGroupId));
							num2 = ((cNewsGroup == null) ? 0 : 7);
							continue;
						case 10:
							list2 = list;
							pooledUIElementCollection2 = pooledUIElementCollection;
							action2 = (<>c.<>9__5_0 = (NewsData data, PictureItem item, int _) =>
							{
								((PictureItem)(item)).ShowNews((NewsData)(data));
							});
							goto IL_03d3;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							Log.LogError((string)($"PadNewsView OnEvt_ShowNew newsGroupCfg is null, newsGroupId={evt.NewsGroupId}"));
							break;
						case 4:
							num2 = ((num3 >= ((CNewsGroup)(cNewsGroup)).NewsList.Count) ? 8 : 6);
							continue;
						case 15:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (((PadNewsViewBase)(padNewsView)).u_UIAdPictureItem == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 14:
							if (padNewsView.newsShowList.Count <= 0)
							{
								goto IL_00bc;
							}
							goto IL_03a9;
						case 11:
							if ((UnityEngine.Object)(((PadNewsViewBase)(padNewsView)).u_ComContentRectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 6:
							cNews = ((PadNewsView)(padNewsView)).CheckCondition((((CNewsGroup)(cNewsGroup)).NewsList[num3]), out flag);
							if (flag)
							{
								num2 = 1;
								continue;
							}
							goto IL_03a9;
						case 2:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<NewsData>)(list), (PooledUIElementCollection<PictureItem>)(pooledUIElementCollection), (Action<NewsData, PictureItem, int>)(action), (RectTransform)(((PadNewsViewBase)(padNewsView)).u_ComContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0391;
						case 16:
							padNewsView.newsShowList.Add(new NewsData
							{
								NewsCfg = cNews
							});
							goto IL_03a9;
						case 7:
							padNewsView.newsContext.LastMvp = evt.LastMvp;
							padNewsView.newsContext.NextEnemy = evt.NextEnemy;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0108;
						case 5:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0391;
						case 9:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0108;
						case 3:
							{
								((Transform)(((PadNewsViewBase)(padNewsView)).u_UIAdPictureItem.OwnerRectTransform)).SetAsLastSibling();
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((PadNewsViewBase)(padNewsView)).u_ComContentRectTransform));
								break;
							}
							IL_0108:
							num2 = 4;
							continue;
							IL_0391:
							num2 = 15;
							continue;
							IL_03d3:
							action = action2;
							pooledUIElementCollection = pooledUIElementCollection2;
							list = list2;
							num2 = 2;
							continue;
							IL_03a9:
							num2 = 9;
							continue;
							IL_00bc:
							num2 = 16;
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

		private List<NewsData> newsShowList = new List<NewsData>();

		private PooledUIElementCollection<PictureItem> newsItemList;

		private NewsContext newsContext = new NewsContext();

		protected override void Initialize()
		{
			newsItemList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<PictureItem>((UIBase)(this));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ShowNewsGroup>)(new Action<Evt_ShowNewsGroup>(OnEvt_ShowNew)), (((byte)(0))) != 0);
		}

		private void OnEvt_ShowNew(Evt_ShowNewsGroup evt)
		{
			((ETTask)(((PadNewsView)(this)).RefreshNewsAsync((evt)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RefreshNewsAsync>d__5))]
		private unsafe ETTask RefreshNewsAsync(Evt_ShowNewsGroup evt)
		{
			<RefreshNewsAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CNews CheckCondition(int newId, out bool isShow)
		{
			int num = 1;
			NewsConditionBase newsConditionBase = default;
			object obj2 = default;
			CNews cNews = default;
			NewsLocalEvent newsLocalEvent = default;
			NewsLastBattle newsLastBattle = default;
			object obj3 = default;
			object obj4 = default;
			NewsNextEnemy newsNextEnemy = default;
			NewsLastMvp newsLastMvp = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				case 2:
					if (newsConditionBase != null)
					{
						obj2 = "PadNewsView CheckCondition: unsupported NewsConditionBase type {0}, newsId={1}";
						num = 13;
					}
					else
					{
						obj2 = "PadNewsView CheckCondition: unsupported NewsConditionBase type {0}, newsId={1}";
						num = 6;
					}
					continue;
				default:
					isShow = (byte)(0) != 0;
					cNews = ((TbNews)(((Tables)(CfgManager.tables)).TbNews)).GetOrDefault((newId));
					if (cNews != null)
					{
						num = 12;
						continue;
					}
					return null;
				case 6:
					obj = obj2;
					text = "null";
					goto IL_0229;
				case 8:
					newsLocalEvent = newsConditionBase as NewsLocalEvent;
					num = ((newsLocalEvent == null) ? 5 : 7);
					continue;
				case 10:
					isShow = ((PadNewsView)(this)).CheckNewsLastBattle((NewsLastBattle)(newsLastBattle));
					break;
				case 14:
					Log.LogError((string)(obj3), (string)(obj4), (newId));
					break;
				case 7:
					isShow = ((PadNewsView)(this)).CheckNewsLocalEvent((NewsLocalEvent)(newsLocalEvent));
					break;
				case 9:
					isShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					break;
				case 5:
					newsLastBattle = newsConditionBase as NewsLastBattle;
					num = ((newsLastBattle != null) ? 10 : 2);
					continue;
				case 3:
					newsNextEnemy = newsConditionBase as NewsNextEnemy;
					num = ((newsNextEnemy == null) ? 8 : 0);
					continue;
				case 11:
					isShow = ((PadNewsView)(this)).CheckNewsLastMvp((NewsLastMvp)(newsLastMvp));
					break;
				case 4:
					newsLastMvp = newsConditionBase as NewsLastMvp;
					num = ((newsLastMvp == null) ? 3 : 11);
					continue;
				case 12:
					newsConditionBase = ((CNews)(cNews)).Condition;
					num = ((newsConditionBase is NewsConditionNone) ? 9 : 4);
					continue;
				case 0:
					isShow = ((PadNewsView)(this)).CheckNewsNextEnemy((NewsNextEnemy)(newsNextEnemy));
					break;
				case 13:
					{
						obj = obj2;
						text = newsConditionBase.GetType().FullName;
						goto IL_0229;
					}
					IL_0229:
					obj4 = text;
					obj3 = obj;
					num = 14;
					continue;
				}
				break;
			}
			return cNews;
		}

		private bool CheckNewsLastMvp(NewsLastMvp v)
		{
			int num = 1;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			int lastMvp = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = (((IStoryDataProvider)(storyDataProvider)).IsCharacterLastMatchMVP((num2)) ? 0 : 2);
					continue;
				case 2:
					return lastMvp == num2;
				}
				num2 = ((NewsLastMvp)(v)).Id;
				lastMvp = newsContext.LastMvp;
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider == null) ? 3 : 4);
			}
		}

		private bool CheckNewsNextEnemy(NewsNextEnemy v)
		{
			int num = 2;
			int num2 = default;
			int nextEnemy = default;
			CultivationBattleComponent cultivationBattleComponent2 = default;
			IEnumerable<int> enumerable = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					num2 = ((NewsNextEnemy)(v)).Id;
					nextEnemy = newsContext.NextEnemy;
					CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp();
					if (cultivationBattleComponent == null)
					{
						cultivationBattleComponent2 = cultivationBattleComponent;
						num = 0;
					}
					else
					{
						cultivationBattleComponent2 = cultivationBattleComponent;
						num = 4;
					}
					continue;
				}
				case 4:
					obj2 = ((CultivationBattleComponent)(cultivationBattleComponent2)).GetNextMatchEnemyCharacters();
					goto IL_00a7;
				case 0:
					obj2 = null;
					goto IL_00a7;
				case 3:
					enumerable = (IEnumerable<int>)obj;
					if (enumerable != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						using (IEnumerator<int> enumerator = enumerable.GetEnumerator())
						{
							while (true)
							{
								IL_0107:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c5;
										}
										num = 2;
										continue;
									}
									if (enumerator.Current == num2)
									{
										num = 1;
										continue;
									}
									goto IL_0107;
									continue;
									end_IL_00c5:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_00a7:
					obj = obj2;
					num = 3;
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
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((IStoryDataProvider)(storyDataProvider)).GetCharacterLocalEventCompleted((cfg.ip_character.IPCharacterEnum)((int)((NewsLocalEvent)(v)).Id));
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider != null) ? 1 : 0);
			}
		}

		private bool CheckNewsLastBattle(NewsLastBattle v)
		{
			int num = 3;
			EnumFightResult enumFightResult = default;
			IStoryDataProvider storyDataProvider = default;
			int num2 = default;
			while (true)
			{
				EnumFightResult enumFightResult2;
				switch (num)
				{
				case 2:
					return (uint)enumFightResult > (uint)ExprUtility.Multiply((-1691519837), (0));
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					enumFightResult2 = ((IStoryDataProvider)(storyDataProvider)).GetMatchResultInScheduleHistoryRange((((NewsLastBattle)(v)).Id), (-1), (-1));
					goto IL_0104;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 7 : 1);
					break;
				case 4:
					enumFightResult2 = ((IStoryDataProvider)(storyDataProvider)).GetLastMatchResult();
					goto IL_0104;
				case 5:
					enumFightResult = (EnumFightResult)num2;
					num = ((((NewsLastBattle)(v)).Result == EBattleResultType.NotCare) ? 2 : 6);
					break;
				case 1:
					num = ((((NewsLastBattle)(v)).Id == 0) ? 4 : 0);
					break;
				case 6:
					{
						return PadNewsView.ConvertToEnumFightResult((EBattleResultType)((int)((NewsLastBattle)(v)).Result)) == enumFightResult;
					}
					IL_0104:
					num2 = (int)enumFightResult2;
					num = 5;
					break;
				}
			}
		}

		private static EnumFightResult ConvertToEnumFightResult(EBattleResultType matchResult)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (EnumFightResult)(1);
				case 1:
					return (EnumFightResult)(4);
				case 0:
					return (EnumFightResult)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (ExprUtility.Subtract(((int)matchResult), (1)))
				{
				case 2:
					return (EnumFightResult)3;
				case 1:
					return (EnumFightResult)2;
				case 0:
					num = 3;
					break;
				case 3:
					num = 1;
					break;
				default:
					num = 0;
					break;
				}
			}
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
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ShowNewsGroup>)(new Action<Evt_ShowNewsGroup>(OnEvt_ShowNew)));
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
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		protected unsafe override ETTask<bool> OnOpen()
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

		protected override void OnClose()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}
	}
}
