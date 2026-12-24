namespace Slate
{
	public abstract class CharacterHostActorGroup : ActorGroup
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterHostActorGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterHostActorGroup characterHostActorGroup = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					GameObject gameObject = default;
					Cutscene cutscene = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							gameObject = ((CharacterHostActorGroup)(characterHostActorGroup)).AcquireActor((Cutscene)(cutscene));
							if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							if (((CharacterHostActorGroup)(characterHostActorGroup)).TryGetRootCutscene(out *(Cutscene*)((UIntPtr)(&cutscene))))
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							((CharacterHostActorGroup)(characterHostActorGroup)).BindActorCommon((GameObject)(gameObject), ((((CharacterHostActorGroup)(characterHostActorGroup)).ActorAutoActiveOnAcquire ? ((byte)1) : ((byte)0))) != 0);
							((CharacterHostActorGroup)(characterHostActorGroup)).OnAfterBindActor((GameObject)(gameObject), (Cutscene)(cutscene));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ff;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ff;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ff:
							num2 = 0;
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

		public abstract int CharacterId { get; }

		public virtual int SlotId => 0;

		public virtual int SharedIndex => 0;

		public virtual int SignBoardCharacterId => -1;

		public virtual AvatarType ActorAvatarType => (AvatarType)ExprUtility.Multiply((-1691519837), (0));

		protected virtual bool ActorAutoActiveOnAcquire => AutoActiveOnAcquire;

		protected bool TryGetRootCutscene(out Cutscene cutscene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError(("cutscene not found"));
					return (byte)(0) != 0;
				default:
					cutscene = ((CutsceneGroup)(this)).root as Cutscene;
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				}
			}
		}

		protected void BindActorCommon(GameObject characterGo, bool autoActive)
		{
			CharacterMainManager characterMainManager = default;
						goto __obf_state_301_default;
			__obf_state_301_2:
				((GameObject)(characterGo)).Active(((autoActive ? ((byte)1) : ((byte)0))) != 0);
				GameObjectExt.GetOrAddComponent<Animator>((GameObject)(characterGo));
				characterMainManager = GameObjectExt.GetOrAddComponent<CharacterMainManager>((GameObject)(characterGo));
				if ((UnityEngine.Object)(characterMainManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_301_3;
				}
				goto IL_008b;
			__obf_state_301_default:
				if ((UnityEngine.Object)(characterGo) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_301_2;
			__obf_state_301_3:
				((CharacterMainManager)(characterMainManager)).Initialize((((CharacterHostActorGroup)(this)).CharacterId));
				goto IL_008b;
			__obf_state_301_0:
				{
					((CutsceneGroup)(this)).actor = (GameObject)(characterGo);
					return;
				}
			IL_008b:
				goto __obf_state_301_0;


		}

		[AsyncStateMachine(typeof(<Prepare>d__12))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterHostActorGroup.<Prepare>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected abstract GameObject AcquireActor(Cutscene cutscene);

		protected virtual void OnAfterBindActor(GameObject characterGo, Cutscene cutscene)
		{
		}

		internal unsafe void EnsureProceduralAnimation(bool enable)
		{
			MagClothHandler magClothHandler = default;
			RigConstraintHandler rigConstraintHandler = default;
						goto __obf_state_302_default;
			__obf_state_302_4:
				if (Application.isPlaying)
				{
					goto __obf_state_302_0;
				}
				goto IL_009e;
			__obf_state_302_0:
				((MagClothHandler)(magClothHandler)).ResetSessionState();
				goto IL_006a;
			__obf_state_302_5:
				((MagClothHandler)(magClothHandler)).EnableMagicCloth(((enable ? ((byte)1) : ((byte)0))) != 0);
				goto IL_006a;
			__obf_state_302_3:
				if (!((GameObject)(refDuplicateActor)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
				{
					goto IL_006a;
				}
				if (enable)
				{
					goto __obf_state_302_4;
				}
				goto IL_009e;
			__obf_state_302_default:
				if (!(UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_302_3;
				}
				return;
			__obf_state_302_1:
				if (((GameObject)(refDuplicateActor)).TryGetComponent(out *(RigConstraintHandler*)((UIntPtr)(&rigConstraintHandler))))
				{
					goto __obf_state_302_6;
				}
				return;
			__obf_state_302_6:
				{
					((RigConstraintHandler)(rigConstraintHandler)).SetRigConstraintEnabled(((enable ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_006a:
				goto __obf_state_302_1;
			IL_009e:
				goto __obf_state_302_5;


		}
	}
}
