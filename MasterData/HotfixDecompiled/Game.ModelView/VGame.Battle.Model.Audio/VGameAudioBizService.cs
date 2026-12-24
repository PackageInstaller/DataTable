namespace VGame.Battle.Model.Audio
{
	public class VGameAudioBizService
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public ulong snd;

			public VGameAudioBizService <>4__this;

			public string groupKey;

			public Queue<AudioSysPlayInfo> queue;

			internal void <PlayNextInGroup>b__0()
			{
				((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((snd));
				((ETTask)(((VGameAudioBizService)(<>4__this)).PlayNextInGroup((string)(groupKey), (Queue<AudioSysPlayInfo>)(queue)))).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayNextInGroup>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameAudioBizService <>4__this;

			public string groupKey;

			public Queue<AudioSysPlayInfo> queue;

			private <>c__DisplayClass7_0 <>8__1;

			private AudioSysPlayInfo <item>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameAudioBizService vGameAudioBizService = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 18 : 20);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_03b4;
						case 16:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((((AudioSysPlayInfo)(<item>5__2)).Interval), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0326;
						case 9:
							<>8__1 = new <>c__DisplayClass7_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.groupKey = groupKey;
							<>8__1.queue = queue;
							num2 = ((<>8__1.queue.Count != 0) ? 5 : 17);
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0326;
						case 3:
							AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[VoiceSystem] groupKey: {0}, textID: {1}, event: {2}"), (string)(<>8__1.groupKey), (((AudioSysPlayInfo)(<item>5__2)).TextID), (string)(((AudioSysPlayInfo)(<item>5__2)).EventName))), (((byte)(0))) != 0);
							num2 = ((<>8__1.snd != 0L) ? 19 : 4);
							break;
						case 11:
							if (((AudioSysPlayInfo)(<item>5__2)).Interval > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 16;
								break;
							}
							goto IL_026e;
						case 21:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowSubTitle evt_ShowSubTitle2 = new Evt_ShowSubTitle
							{
								isShow = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
								textID = ((AudioSysPlayInfo)(<item>5__2)).TextID
							};
							TraceRt.ViewEnter((349008611));
							((ET.EventSystem)(eventSystem2)).Publish((ET.Scene)(clientScene2), (evt_ShowSubTitle2));
							TraceRt.ViewExit();
							goto IL_031a;
						}
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						default:
							num2 = ((num != (1)) ? 9 : 1);
							break;
						case 7:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							ET.Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowSubTitle evt_ShowSubTitle = new Evt_ShowSubTitle
							{
								isShow = ((byte)(0) != 0)
							};
							TraceRt.ViewEnter((50757871));
							((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_ShowSubTitle));
							TraceRt.ViewExit();
							goto end_IL_0037;
						}
						case 17:
							((HashSet<string>)(vGameAudioBizService._playingGroups)).Remove((string)(<>8__1.groupKey));
							if (((HashSet<string>)(vGameAudioBizService._playingGroups)).Count == 0)
							{
								num2 = 7;
								break;
							}
							goto end_IL_0037;
						case 19:
						{
							Action action = null;
							action = () =>
							{
								((VGameAudioManager)(VGameAudioManager.Instance)).UnregisterCompleteCallback((<>8__1.snd));
								((ETTask)(((VGameAudioBizService)(<>8__1.<>4__this)).PlayNextInGroup((string)(<>8__1.groupKey), (Queue<AudioSysPlayInfo>)(<>8__1.queue)))).Coroutine();
							};
							((VGameAudioManager)(VGameAudioManager.Instance)).RegisterCompleteCallback((<>8__1.snd), (Action)(action));
							goto end_IL_0037;
						}
						case 5:
							<item>5__2 = <>8__1.queue.Dequeue();
							if (((AudioSysPlayInfo)(<item>5__2)).AudioSignalDelay > 0)
							{
								num2 = 15;
								break;
							}
							goto IL_03b4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							if (!string.IsNullOrEmpty(((AudioSysPlayInfo)(<item>5__2)).StateName))
							{
								num2 = 12;
								break;
							}
							goto IL_0546;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_026e;
						case 15:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((((AudioSysPlayInfo)(<item>5__2)).AudioSignalDelay * ExprUtility.Multiply((654786763), (-1431824712))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0111;
						case 4:
							((ETTask)(((VGameAudioBizService)(vGameAudioBizService)).PlayNextInGroup((string)(<>8__1.groupKey), (Queue<AudioSysPlayInfo>)(<>8__1.queue)))).Coroutine();
							goto end_IL_0037;
						case 12:
							((VGameAudioManager)(vGameAudioBizService._mgr)).SetState((string)(((AudioSysPlayInfo)(<item>5__2)).StateGroupName), (string)(((AudioSysPlayInfo)(<item>5__2)).StateName));
							goto IL_0546;
						case 2:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							<>8__1.snd = ((VGameAudioManager)(vGameAudioBizService._mgr)).Play((SoundType)(0), (string)(((AudioSysPlayInfo)(<item>5__2)).EventName), ((ulong)(0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (null), (((AudioSysPlayInfo)(<item>5__2)).StopFadeTime), (((AudioSysPlayInfo)(<item>5__2)).StopFadeCurve), (GameObject)(null), (string)(((AudioSysPlayInfo)(<item>5__2)).BankName), (((byte)(1))) != 0);
							if (!string.IsNullOrEmpty(((AudioSysPlayInfo)(<item>5__2)).StateGroupName))
							{
								num2 = 8;
								break;
							}
							goto IL_0546;
						case 14:
							{
								if (((AudioSysPlayInfo)(<item>5__2)).TextID > 0)
								{
									num2 = 21;
									break;
								}
								goto IL_031a;
							}
							IL_026e:
							num2 = 13;
							break;
							IL_0546:
							num2 = 14;
							break;
							IL_03b4:
							num2 = 11;
							break;
							IL_0326:
							num2 = 6;
							break;
							IL_0111:
							num2 = 10;
							break;
							IL_031a:
							num2 = 3;
							break;
						}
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
					<>8__1 = null;
					<item>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<item>5__2 = null;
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

		private readonly VGameAudioManager _mgr;

		private Dictionary<string, Queue<AudioSysPlayInfo>> _groupQueues = new Dictionary<string, Queue<AudioSysPlayInfo>>();

		private HashSet<string> _playingGroups = new HashSet<string>();

		public VGameAudioBizService(VGameAudioManager mgr)
		{
			_mgr = mgr;
		}

		public void UnloadBankOnBattleLoading()
		{
			int num = 0;
			List<CUnLoadBankInBattlLoading> list = default;
			HashSet<string> hashSet = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((TbUnLoadBankInbattleLoading)(((Tables)(CfgManager.tables)).TbUnLoadBankInbattleLoading)).DataList;
					hashSet = new HashSet<string>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0075;
				case 3:
					num = ((num2 < list.Count) ? 2 : 1);
					break;
				case 2:
					((HashSet<string>)(hashSet)).Add((string)(ZString.Concat((string)(((CUnLoadBankInBattlLoading)(list[num2])).BankName), (string)(".bnk"))));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0075;
				case 1:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).UnloadAllBanks((HashSet<string>)(hashSet));
						AudioUtils.AudioLogInfo((string)("UnloadBankOnBattleLoading"), (((byte)(0))) != 0);
						return;
					}
					IL_0075:
					num = 3;
					break;
				}
			}
		}

		public void UnloadBankOnLobby()
		{
			int num = 3;
			int num2 = default;
			List<CUnLoadBankInLobby> list = default;
			HashSet<string> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= list.Count) ? 2 : 1);
					break;
				default:
					list = ((TbUnLoadBankInLobby)(((Tables)(CfgManager.tables)).TbUnLoadBankInLobby)).DataList;
					hashSet = new HashSet<string>();
					num2 = 0;
					goto IL_006c;
				case 1:
					((HashSet<string>)(hashSet)).Add((string)(((CUnLoadBankInLobby)(list[num2])).BankName));
					num2 += 1;
					goto IL_006c;
				case 2:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).UnloadAllBanks((HashSet<string>)(hashSet));
						AudioUtils.AudioLogInfo((string)("UnloadBankOnLobby"), (((byte)(0))) != 0);
						return;
					}
					IL_006c:
					num = 0;
					break;
				}
			}
		}

		public void PlayVoiceByOrder(List<AudioSysPlayInfo> voiceListAudioSysList)
		{
			switch (0)
			{
			default:
			{
				_groupQueues.Clear();
				((HashSet<string>)(_playingGroups)).Clear();
				List<AudioSysPlayInfo>.Enumerator enumerator = voiceListAudioSysList.GetEnumerator();
				try
				{
					AudioSysPlayInfo current = default;
					string key = default;
					while (true)
					{
						IL_0064:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								key = ((AudioSysPlayInfo)(current)).GroupID.ToString().Substring(0, 4);
								if (!_groupQueues.ContainsKey(key))
								{
									num = 1;
									continue;
								}
								goto IL_006d;
							case 1:
								_groupQueues[key] = new Queue<AudioSysPlayInfo>();
								goto IL_006d;
							case 2:
								break;
							case 0:
								{
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_004b;
								}
								IL_006d:
								num = 2;
								continue;
							}
							_groupQueues[key].Enqueue(current);
							goto IL_0064;
							continue;
							end_IL_004b:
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
				default:
				{
					Dictionary<string, Queue<AudioSysPlayInfo>>.Enumerator enumerator2 = _groupQueues.GetEnumerator();
					try
					{
						KeyValuePair<string, Queue<AudioSysPlayInfo>> current2 = default;
						while (true)
						{
							int num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								default:
									current2 = enumerator2.Current;
									if (current2.Value.Count > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									((HashSet<string>)(_playingGroups)).Add((string)(current2.Key));
									((ETTask)(((VGameAudioBizService)(this)).PlayNextInGroup((string)(current2.Key), (Queue<AudioSysPlayInfo>)(current2.Value)))).Coroutine();
									break;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<PlayNextInGroup>d__7))]
		private unsafe ETTask PlayNextInGroup(string groupKey, Queue<AudioSysPlayInfo> queue)
		{
			<PlayNextInGroup>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.groupKey = groupKey;
			obj.queue = queue;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameAudioBizService.<PlayNextInGroup>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StopAllLoadingAudio()
		{
			_groupQueues.Clear();
			((HashSet<string>)(_playingGroups)).Clear();
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			ET.Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowSubTitle evt_ShowSubTitle = new Evt_ShowSubTitle
			{
				isShow = ((byte)(0) != 0)
			};
			TraceRt.ViewEnter((421212954));
			((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(clientScene), (evt_ShowSubTitle));
			TraceRt.ViewExit();
		}
	}
}
