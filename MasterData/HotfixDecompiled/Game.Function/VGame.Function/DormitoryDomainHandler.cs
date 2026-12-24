namespace VGame.Function
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Dormitory)]
	public class DormitoryDomainHandler : SwitchableSystemDomainHandler<DormitoryComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryDomainHandler <>4__this;

			public SystemDomainSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryDomainHandler dormitoryDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02eb;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene();
							Evt_ShowUIPanelWithOptions evt_ShowUIPanelWithOptions = new Evt_ShowUIPanelWithOptions
							{
								Options = context.PanelOpenOptions
							};
							TraceRt.ViewEnter((327881916));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanelWithOptions));
							TraceRt.ViewExit();
							break;
						}
						case 9:
						{
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene();
							Evt_ShowUIPanel<cfg.ip_character.IPCharacterEnum> evt_ShowUIPanel = new Evt_ShowUIPanel<cfg.ip_character.IPCharacterEnum>
							{
								PanelName = "DormPanel",
								p1 = ((DormitoryComponent)(((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).DormitoryComp())).GetCurrentDormCharacter()
							};
							TraceRt.ViewEnter((463047626));
							ETTask eTTask3 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0106;
						}
						case 5:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene();
							Evt_CloseUIPanelWithOutTween evt_CloseUIPanelWithOutTween = new Evt_CloseUIPanelWithOutTween
							{
								PanelName = "ActivityCenterPanel"
							};
							TraceRt.ViewEnter((157240018));
							ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_CloseUIPanelWithOutTween));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02eb;
						}
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							PanelOpenOptions panelOpenOptions = context.PanelOpenOptions;
							num2 = (((PanelOpenOptions*)((nint)(&panelOpenOptions)))->IsValid ? 8 : 9);
							continue;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						default:
							num2 = ((num == (1)) ? 3 : 5);
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0106:
							num2 = 0;
							continue;
							IL_02eb:
							num2 = 4;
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
		private struct <OnEnterPreprocess>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryDomainHandler dormitoryDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 7);
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					IPCharacterData iPCharacterData = default;
					DormitoryComponent dormitoryComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							iPCharacterEnum = iPCharacterData.IP;
							((DormitoryComponent)(dormitoryComponent)).SetCurrentDormCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
							goto IL_0095;
						case 5:
							if (((CharacterComponent)(((Entity)(((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene())).CharacterComp())).IsIPCharacterUnlocked((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))
							{
								goto IL_0095;
							}
							goto IL_009e;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a5;
						default:
							dormitoryComponent = ((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).DormitoryComp();
							iPCharacterEnum = ((DormitoryComponent)(dormitoryComponent)).GetCurrentDormCharacter();
							if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 5;
								continue;
							}
							goto IL_009e;
						case 2:
							iPCharacterData = ((CharacterComponent)(((Entity)(((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene())).CharacterComp())).GetUnlockedIPCharacter((Func<IPCharacterData, bool>)(null));
							if (iPCharacterData == null)
							{
								break;
							}
							num2 = 4;
							continue;
						case 0:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner)).ClientScene();
							Evt_PlayDormitoryDomainStory evt_PlayDormitoryDomainStory = new Evt_PlayDormitoryDomainStory
							{
								CharacterIP = iPCharacterEnum
							};
							TraceRt.ViewEnter((392820567));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PlayDormitoryDomainStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01a5;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009e:
							num2 = 2;
							continue;
							IL_0095:
							num2 = 0;
							continue;
							IL_01a5:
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

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__0))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryDomainHandler.<OnEnterPreprocess>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__1))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryDomainHandler.<OnEnterPostprocess>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnAssembleComponents()
		{
			((DormitoryComponent)(((SwitchableSystemDomainHandler<DormitoryComponent>)(this)).Owner)).AssembleDomainComponents();
		}

		protected override void OnDisassembleComponents()
		{
			((DormitoryComponent)(((SwitchableSystemDomainHandler<DormitoryComponent>)(this)).Owner)).DisassembleDomainComponents();
		}
	}
}
