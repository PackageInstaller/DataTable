namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamStoryCharacter : Item_TeamStoryCharacterBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<OpenCharacterDetailPanel>b__8_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamStoryCharacter <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamStoryCharacter CS$<>8__locals2 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterDetailsPanel, int, bool, System.Action, string>(((int)CS$<>8__locals2._ipCharacterEnum), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (System.Action)((System.Action)(() =>
							{
								((ETTask)(((Item_TeamStoryCharacter)(CS$<>8__locals2)).BackFromCharacterDetail())).Coroutine();
							})), (string)("GloryMemoryPanel"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0125;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0125:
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

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackFromCharacterDetail>b__9_0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0103;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0103;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0103:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<ETTask> <>9__9_0;

			[AsyncStateMachine(typeof(<<BackFromCharacterDetail>b__9_0>d))]
			internal unsafe ETTask <BackFromCharacterDetail>b__9_0()
			{
				<<BackFromCharacterDetail>b__9_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterDetail>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					object obj = default;
					ETTask eTTask = default;
					Func<ETTask> func = default;
					while (true)
					{
						object obj2;
						Func<ETTask> func2;
						switch (num2)
						{
						case 1:
							obj2 = obj;
							func2 = (<>c.<>9__9_0 = [AsyncStateMachine(typeof(<>c.<<BackFromCharacterDetail>b__9_0>d))] () =>
							{
								<>c.<<BackFromCharacterDetail>b__9_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_0132;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							obj2 = "CommonLoadingPanel";
							func2 = <>c.<>9__9_0;
							if (func2 == null)
							{
								func = func2;
								obj = obj2;
								num2 = 1;
								continue;
							}
							goto IL_0132;
						case 4:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(obj), (Func<ETTask>)(func), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ef;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0132:
							func = func2;
							obj = obj2;
							num2 = 4;
							continue;
							IL_00ef:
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
		private struct <OpenCharacterDetailPanel>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TeamStoryCharacter <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_TeamStoryCharacter CS$<>8__locals3 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 8);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 4);
							continue;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015a;
						case 5:
							eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)CS$<>8__locals3._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_015a;
						case 1:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 6;
							continue;
						case 6:
							eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)((int)CS$<>8__locals3._ipCharacterEnum), (string)("CommonLoadingPanel"), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<<OpenCharacterDetailPanel>b__8_0>d))] () =>
							{
								<<OpenCharacterDetailPanel>b__8_0>d obj = default;
								obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj.<>4__this = CS$<>8__locals3;
								obj.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0215;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0215;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015a:
							num2 = 1;
							continue;
							IL_0215:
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

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		protected override void Initialize()
		{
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

		protected override void OnEventClickDetailsAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ipCharacterEnum == (cfg.ip_character.IPCharacterEnum)-1)
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30015), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((ETTask)(((Item_TeamStoryCharacter)(this)).OpenCharacterDetailPanel())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		public void SetData(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			int num = 4;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Item_TeamStoryCharacterBase)(this)).ApplyStateAny((Item_TeamStoryCharacterBase.EAny)(0));
					((TMP_Text)(((Item_TeamStoryCharacterBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300885)));
					return;
				default:
					_ipCharacterEnum = ipCharacterEnum;
					num = ((ipCharacterEnum == (cfg.ip_character.IPCharacterEnum)-1) ? 0 : 2);
					break;
				case 2:
					((Item_TeamStoryCharacterBase)(this)).ApplyStateAny((Item_TeamStoryCharacterBase.EAny)(1));
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					num = ((cIPCharacter == null) ? 3 : 1);
					break;
				case 3:
					Log.LogError((string)("[GloryMemory][UI] IP角色配置不存在: ipId={0}"), ((int)ipCharacterEnum));
					return;
				case 1:
					((TMP_Text)(((Item_TeamStoryCharacterBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((RawImage)(((Item_TeamStoryCharacterBase)(this)).u_ComImg_CharaImage)).SetCharacterIllustrationByIP((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum), (((byte)(0))) != 0, (System.Action)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenCharacterDetailPanel>d__8))]
		private unsafe ETTask OpenCharacterDetailPanel()
		{
			<OpenCharacterDetailPanel>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterDetail>d__9))]
		private unsafe ETTask BackFromCharacterDetail()
		{
			<BackFromCharacterDetail>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
