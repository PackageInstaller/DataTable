namespace Slate
{
	[Description("The DirectorGroup is the master group of the Cutscene. There is always one and can't be removed. The target actor of this group is always the 'Director Camera', thus it's possible to add a PropertiesTrack to animate any of the components attached on the DirectorCamera game object. Usualy Image Effects.")]
	public class DirectorGroup : CutsceneGroup, ICutsceneGroupPrepare, ICutscenePreload
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<CutsceneTrack> <>9__25_0;

			public static Predicate<CutsceneTrack> <>9__26_0;

			internal bool <Prepare>b__25_0(CutsceneTrack track)
			{
				return track is CutsceneEffectTrack;
			}

			internal bool <GetDependencies>b__26_0(CutsceneTrack track)
			{
				return track is CutsceneEffectTrack;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DirectorGroup <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DirectorGroup directorGroup = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 10);
					CutsceneTrack cutsceneTrack = default;
					List<CutsceneTrack> list2 = default;
					Predicate<CutsceneTrack> match = default;
					ETTask eTTask = default;
					CutsceneEffectClip cutsceneEffectClip = default;
					int num3 = default;
					while (true)
					{
						List<CutsceneTrack> list;
						Predicate<CutsceneTrack> predicate;
						switch (num2)
						{
						case 9:
							cutsceneTrack = list2.Find(match);
							if ((UnityEngine.Object)(cutsceneTrack) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_0279;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							cutsceneEffectClip = ((CutsceneTrack)(cutsceneTrack)).clips[num3] as CutsceneEffectClip;
							if ((object)cutsceneEffectClip != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0077;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 6:
							if (num3 >= ((CutsceneTrack)(cutsceneTrack)).clips.Count)
							{
								goto IL_0279;
							}
							num2 = 11;
							continue;
						case 12:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0161;
						case 1:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_024a;
						case 8:
							list = list2;
							predicate = (<>c.<>9__25_0 = (CutsceneTrack track) => track is CutsceneEffectTrack);
							goto IL_02b0;
						case 5:
						{
							string text = PathUtil.GetCutsceneEffectJSONPath((string)(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath));
							TraceRt.ViewEnter((428654521));
							GameCfgDataCache.Load<CutsceneEffectInfo>((string)(text));
							TraceRt.ViewExit();
							goto IL_0077;
						}
						default:
							list = ((CutsceneGroup)(directorGroup)).tracks;
							predicate = <>c.<>9__25_0;
							if (predicate == null)
							{
								match = predicate;
								list2 = list;
								num2 = 8;
								continue;
							}
							goto IL_02b0;
						case 7:
							num3 = 0;
							goto IL_024a;
						case 2:
							if (!string.IsNullOrEmpty(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath))
							{
								num2 = 5;
								continue;
							}
							goto IL_0077;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0279:
							num2 = 12;
							continue;
							IL_0077:
							num2 = 1;
							continue;
							IL_02b0:
							match = predicate;
							list2 = list;
							num2 = 9;
							continue;
							IL_024a:
							num2 = 6;
							continue;
							IL_0161:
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

		public override string name
		{
			get
			{
				return "★ DIRECTOR";
			}
			set
			{
			}
		}

		public override GameObject actor
		{
			get
			{
				int num = 0;
				DirectorCamera directorCamera = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((UnityEngine.Component)(directorCamera)).gameObject;
					}
					DirectorCamera directorCamera2 = DirectorCamera.current;
					if ((object)directorCamera2 == null)
					{
						directorCamera = directorCamera2;
						num = 1;
					}
					else
					{
						directorCamera = directorCamera2;
						num = 2;
					}
				}
			}
			set
			{
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return (ActorReferenceMode)(0);
			}
			set
			{
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return (ActorInitialTransformation)ExprUtility.Multiply((-1691519837), (0));
			}
			set
			{
			}
		}

		public override Vector3 initialLocalPosition
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		public override Vector3 initialLocalRotation
		{
			get
			{
				return Vector3.zero;
			}
			set
			{
			}
		}

		public override bool displayVirtualMeshGizmo
		{
			get
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			set
			{
			}
		}

		public override string Tag { get; set; }

		[AsyncStateMachine(typeof(<Prepare>d__25))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(Slate.DirectorGroup.<Prepare>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 5;
			string text = default;
			CutsceneEffectClip cutsceneEffectClip = default;
			Predicate<CutsceneTrack> match = default;
			List<CutsceneTrack> list = default;
			int num2 = default;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				List<CutsceneTrack> list2;
				Predicate<CutsceneTrack> predicate;
				switch (num)
				{
				case 6:
					text = PathUtil.GetCutsceneEffectJSONPath((string)(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath));
					if (!string.IsNullOrEmpty(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath))
					{
						num = 3;
						break;
					}
					goto IL_010e;
				default:
					list2 = ((CutsceneGroup)(this)).tracks;
					predicate = <>c.<>9__26_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						num = 8;
						break;
					}
					goto IL_01dd;
				case 10:
					if (!string.IsNullOrEmpty(((CutsceneEffectClip)(cutsceneEffectClip)).dataPath))
					{
						num = 6;
						break;
					}
					goto IL_010e;
				case 3:
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						break;
					}
					goto IL_010e;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0102;
				case 0:
					if (num2 < ((CutsceneTrack)(cutsceneTrack)).clips.Count)
					{
						num = 11;
						break;
					}
					return;
				case 11:
					cutsceneEffectClip = ((CutsceneTrack)(cutsceneTrack)).clips[num2] as CutsceneEffectClip;
					if ((object)cutsceneEffectClip != null)
					{
						num = 10;
						break;
					}
					goto IL_010e;
				case 8:
					list2 = list;
					predicate = (<>c.<>9__26_0 = (CutsceneTrack track) => track is CutsceneEffectTrack);
					goto IL_01dd;
				case 7:
					lstRes.Add(text);
					goto IL_010e;
				case 4:
					cutsceneTrack = list.Find(match);
					if ((UnityEngine.Object)(cutsceneTrack) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 9:
					num2 += 1;
					goto IL_0102;
				case 1:
					{
						if (!lstRes.Contains(text))
						{
							num = 7;
							break;
						}
						goto IL_010e;
					}
					IL_010e:
					num = 9;
					break;
					IL_0102:
					num = 0;
					break;
					IL_01dd:
					match = predicate;
					list = list2;
					num = 4;
					break;
				}
			}
		}
	}
}
