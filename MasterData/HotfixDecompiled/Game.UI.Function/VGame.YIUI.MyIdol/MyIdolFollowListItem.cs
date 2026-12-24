namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolFollowListItem : MyIdolFollowListItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAllAnimByEvent>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public MyIdolFollowListItem <>4__this;

			public int addParentFrame;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolFollowListItem myIdolFollowListItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					List<ETTask> list = default;
					int num4 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if ((UnityEngine.Object)(((MyIdolFollowListItemBase)(myIdolFollowListItem)).u_ComUIAnimationAdapter_1) == (UnityEngine.Object)(null))
							{
								goto IL_0127;
							}
							num2 = 0;
							continue;
						case 7:
							eTTask = ((ETTask)(((MyIdolFollowListItem)(myIdolFollowListItem)).<>n__0((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0133;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (animEvent == (UIAnimationAdapter.UIAnimEvent)(1))
							{
								num2 = 4;
								continue;
							}
							goto IL_0127;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0133;
						case 0:
							{
								<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
								break;
							}
							IL_0133:
							num2 = 2;
							continue;
							IL_0127:
							num2 = 7;
							continue;
						}
						try
						{
							num2 = 6;
							while (true)
							{
								int num5;
								switch (num2)
								{
								case 7:
									num5 = addParentFrame;
									goto IL_038b;
								case 0:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 1:
									num5 = ((UIAnimationAdapter)(myIdolFollowListItem.uIAnimationAdapter)).GetPlayDelayFrame((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame));
									goto IL_038b;
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 2);
									continue;
								case 3:
									list.Add(((MyIdolFollowListItem)(myIdolFollowListItem)).<>n__0((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (addParentFrame)));
									num2 = ((!(UnityEngine.Object)(myIdolFollowListItem.uIAnimationAdapter) != (UnityEngine.Object)(null)) ? 7 : 1);
									continue;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_029a;
								case 4:
								{
									int num3 = num4;
									((UIAnimationAdapter)(((MyIdolFollowListItemBase)(myIdolFollowListItem)).u_ComUIAnimationAdapter_1)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (0));
									list.Add(((UIAnimationAdapter)(((MyIdolFollowListItemBase)(myIdolFollowListItem)).u_ComUIAnimationAdapter_1)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)((int)animEvent), (num3)));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_029a;
								}
								case 5:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_038b:
									num4 = num5;
									num2 = 4;
									continue;
									IL_029a:
									num2 = 5;
									continue;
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
										goto IL_03db;
									}
									break;
								case 1:
									((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_03db:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_0037:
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
					<_taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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

		private List<FollowIdolData> _followIdolDataList = new List<FollowIdolData>();

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private bool isExist;

		private int _followIdolCount;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((MyIdolFollowListItemBase)(this)).u_ComMyIdolIconUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventClickMyIdolAction)));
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

		protected void OnEventClickMyIdolAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					string text = Lang.GetText((803003), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((399450763));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolAttentionStreamer
					{
						CharacterIP = _ipCharacterEnum,
						AttentionStreamer = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					}));
					return;
				case 3:
					num = ((_followIdolCount >= 4) ? 4 : 1);
					break;
				default:
					num = (isExist ? 2 : 3);
					break;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_MyIdolAttentionStreamer
					{
						CharacterIP = _ipCharacterEnum,
						AttentionStreamer = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					}));
					return;
				}
			}
		}

		public void SetFollowListItemData(cfg.ip_character.IPCharacterEnum ipCharacterEnum, List<FollowIdolData> followIdolDataList, bool playIconShowAnim = false, int iconShowDelayFrame = 0)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					_ipCharacterEnum = ipCharacterEnum;
					cfg.ip_character.CIPCharacter cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					((TMP_Text)(((MyIdolFollowListItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					_followIdolDataList = followIdolDataList;
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					((ETTask)(((Image)(((MyIdolFollowListItemBase)(this)).u_ComMyIdolAvatarIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((MyIdolFollowListItem)(this)).GetFollowIdolCount();
					((MyIdolFollowListItem)(this)).IsExistFollowIdolList();
					((GameObject)(((UnityEngine.Component)(((MyIdolFollowListItemBase)(this)).u_ComImg_SelectFrameImage)).gameObject)).SetActive(((isExist ? ((byte)1) : ((byte)0))) != 0);
					if (playIconShowAnim)
					{
						break;
					}
					return;
				}
				case 0:
					((UIAnimationAdapter)(((MyIdolFollowListItemBase)(this)).u_ComUIAnimationAdapter_1)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (iconShowDelayFrame));
					((ETTask)(((UIAnimationAdapter)(((MyIdolFollowListItemBase)(this)).u_ComUIAnimationAdapter_1)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		public void ResetAnimationState()
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((MyIdolFollowListItemBase)(this)).u_ComUIAnimationAdapter_1;
					if ((object)uIAnimationAdapter4 == null)
					{
						uIAnimationAdapter = uIAnimationAdapter4;
						num = 4;
					}
					else
					{
						uIAnimationAdapter = uIAnimationAdapter4;
						num = 1;
					}
					break;
				}
				case 2:
					((UIAnimationAdapter)(uIAnimationAdapter3)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					goto case 5;
				default:
				{
					UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
					if ((object)uIAnimationAdapter2 == null)
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 5;
					}
					else
					{
						uIAnimationAdapter3 = uIAnimationAdapter2;
						num = 2;
					}
					break;
				}
				case 5:
					num = 0;
					break;
				case 4:
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (1908845755));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__12))]
		protected unsafe override ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			<PlayAllAnimByEvent>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animEvent = animEvent;
			obj.addParentFrame = addParentFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void IsExistFollowIdolList()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					isExist = (byte)(0) != 0;
					if (_followIdolCount <= 0)
					{
						return;
					}
					break;
				case 0:
				{
					List<FollowIdolData>.Enumerator enumerator = _followIdolDataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 2:
									isExist = (byte)(1) != 0;
									return;
								}
								if (enumerator.Current.CharacterIP != _ipCharacterEnum)
								{
									break;
								}
								num = 2;
							}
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
				num = 0;
			}
		}

		private void GetFollowIdolCount()
		{
			int num = 1;
			FollowIdolData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_followIdolCount = ExprUtility.Multiply((-1691519837), (0));
					if (_followIdolDataList.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					break;
				case 0:
				{
					List<FollowIdolData>.Enumerator enumerator = _followIdolDataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (current.CharacterIP != (cfg.ip_character.IPCharacterEnum)-1)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									_followIdolCount += 1;
									break;
								default:
									current = enumerator.Current;
									if (current.CharacterIP != cfg.ip_character.IPCharacterEnum.None)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								}
								break;
							}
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
				num = 0;
			}
		}
	}
}
