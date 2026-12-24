namespace Slate.VideoClips
{
	[Attachable(new System.Type[] { typeof(VideoTrack) })]
	[Name("序列帧切换")]
	[Description("Play an imported Video Clip on a gameobject renderer.")]
	public class SequenceFramesClip : ActionClip, ISubClipContainable, IDirectable, IRecordAbleVideoClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CutsceneAwakePreLoad>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((SequenceFramesClip)(sequenceFramesClip)).Init())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0096;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0096;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0096:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Init>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00eb;
						default:
							taskAwaiter = ((SequenceFramesClip)(sequenceFramesClip)).LoadImagesFromPath((0)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00eb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 2:
							{
								taskAwaiter.GetResult();
								break;
							}
							IL_00eb:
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
		private struct <LoadImagesFromPath>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			public int startKey;

			private int <maxWait>5__2;

			private int <waitCount>5__3;

			private TaskAwaiter <>u__1;

			private int <i>5__4;

			private object <>u__2;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 10);
					ETTask awaiter = default;
					TaskAwaiter awaiter2 = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							((ETTask)(((SequenceFramesClip)(sequenceFramesClip)).LoadPng((<i>5__4)))).Coroutine();
							goto IL_032a;
						case 6:
							<maxWait>5__2 = 1000;
							<waitCount>5__3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02db;
						case 7:
							((ETTask)(awaiter)).GetResult();
							goto IL_032a;
						case 0:
							awaiter2 = System.Threading.Tasks.Task.Delay(ExprUtility.Add((-201418147), (201418157))).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0263;
						case 17:
							awaiter2.GetResult();
							<waitCount>5__3 += 10;
							if (<waitCount>5__3 > <maxWait>5__2)
							{
								num2 = 13;
								continue;
							}
							goto IL_02db;
						case 10:
							awaiter2 = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_0263;
						case 16:
						{
							int num3 = <i>5__4;
							<i>5__4 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0292;
						}
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter2;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						case 15:
							sequenceFramesClip._lock = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<i>5__4 = startKey;
							goto IL_0292;
						case 2:
							num = (<>1__state = 1);
							<>u__2 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 6 : 1);
							continue;
						case 4:
							if (sequenceFramesClip._lock)
							{
								num2 = 0;
								continue;
							}
							goto IL_022a;
						case 12:
							awaiter = ((ETTask)(((SequenceFramesClip)(sequenceFramesClip)).LoadPng((<i>5__4)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_034e;
						case 3:
							num2 = ((<i>5__4 >= startKey + ExprUtility.Add((-201418147), (201418157))) ? 5 : 9);
							continue;
						case 9:
							num2 = ((<i>5__4 == startKey) ? 12 : 14);
							continue;
						case 1:
							awaiter = (ETTask)<>u__2;
							<>u__2 = null;
							num = (<>1__state = -1);
							goto IL_034e;
						case 13:
							sequenceFramesClip._lock = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_022a;
						case 5:
							{
								sequenceFramesClip._lock = (byte)(0) != 0;
								break;
							}
							IL_032a:
							num2 = 16;
							continue;
							IL_0263:
							num2 = 17;
							continue;
							IL_034e:
							num2 = 7;
							continue;
							IL_022a:
							num2 = 15;
							continue;
							IL_02db:
							num2 = 4;
							continue;
							IL_0292:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadPng>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			public int index;

			private string <path>5__2;

			private ResourceRequest <request>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					Texture2D texture2D = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							UnityEngine.Debug.LogError(("加载失败: " + <path>5__2));
							goto end_IL_0037;
						case 4:
							sequenceFramesClip._loadedImages[index] = texture2D;
							UnityEngine.Debug.Log(($"已加载: {<path>5__2}, 尺寸: {((UnityEngine.Texture)(texture2D)).width}x{((UnityEngine.Texture)(texture2D)).height}"));
							goto end_IL_0037;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0105;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<path>5__2 = $"{sequenceFramesClip.resourcePath}_{index:D5}";
							<request>5__3 = Resources.LoadAsync<Texture2D>((string)(<path>5__2));
							eTTask = ((AsyncOperation)(<request>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0105;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								texture2D = ((ResourceRequest)(<request>5__3)).asset as Texture2D;
								num2 = ((!(UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null)) ? 3 : 4);
								break;
							}
							IL_0105:
							num2 = 1;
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
					<>1__state = -2;
					<path>5__2 = null;
					<request>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<path>5__2 = null;
				<request>5__3 = null;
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
		private struct <OnEnterAsync>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					switch (0)
					{
					default:
						((SequenceFramesClip)(sequenceFramesClip)).RegisterToCutsceneRecord();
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
		private struct <UpdateAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SequenceFramesClip <>4__this;

			public float time;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SequenceFramesClip sequenceFramesClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_013c;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						default:
							((SequenceFramesClip)(sequenceFramesClip)).SetVideoNotReadyToRecord();
							sequenceFramesClip._curFrameTime = (int)ExprUtility.Divide((time), (-1860229462));
							((SequenceFramesClip)(sequenceFramesClip)).ReleaseImage((ExprUtility.Subtract((sequenceFramesClip._curFrameTime), (1))));
							taskAwaiter = ((SequenceFramesClip)(sequenceFramesClip)).LoadImagesFromPath((sequenceFramesClip._curFrameTime)).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_013c;
						case 1:
							taskAwaiter.GetResult();
							num2 = (sequenceFramesClip._loadedImages.ContainsKey(sequenceFramesClip._curFrameTime) ? 5 : 0);
							continue;
						case 0:
							Log.Info((string)($"@@@ 没有{sequenceFramesClip._curFrameTime}"));
							((SequenceFramesClip)(sequenceFramesClip)).SetVideoReadyToRecord();
							break;
						case 5:
							{
								Graphics.Blit((UnityEngine.Texture)(sequenceFramesClip._loadedImages[sequenceFramesClip._curFrameTime]), (RenderTexture)(((SequenceFramesClip)(sequenceFramesClip)).track.renderTexture));
								string text = $"{sequenceFramesClip.resourcePath}_{sequenceFramesClip._curFrameTime:D5}";
								Log.Info((string)("<color=green>@@@ 设置序列帧" + text + "</color>"));
								((SequenceFramesClip)(sequenceFramesClip)).SetVideoReadyToRecord();
								break;
							}
							IL_013c:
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

		private int _curFrameTime;

		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		private float _clipOffset;

		[Tooltip("资源必须以_5位数结尾!!如：Assets/Resources/FrameVideo/frameTest1/Video_1040_phone_00000.png 等，则填 FrameVideo/frameTest1/Video_1040_phone")]
		public string resourcePath;

		public int startFrame;

		private bool _selfEnable;

		private IRecordAbleVideoClip _recordAbleVideoClipImplementation;

		private readonly Dictionary<int, Texture2D> _loadedImages = new Dictionary<int, Texture2D>();

		private List<string> _aapathes;

		private bool _lock;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		private VideoTrack track => ((Slate.ActionClip)(this)).parent as VideoTrack;

		public float subClipOffset
		{
			get
			{
				return 1913848805;
			}
			set
			{
				_clipOffset = value;
			}
		}

		public float subClipSpeed => 1908845755;

		public float subClipLength => 1908845755;

		protected override bool OnInitialize()
		{
			((SequenceFramesClip)(this)).Init();
			return (byte)(1) != 0;
		}

		protected override void OnRootDestroyed()
		{
			switch (0)
			{
			}
			Dictionary<int, Texture2D>.KeyCollection.Enumerator enumerator = _loadedImages.Keys.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0070:
					int num = 1;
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
							goto end_IL_0033;
						}
						int current = enumerator.Current;
						Resources.UnloadAsset((UnityEngine.Object)(_loadedImages[current]));
						_loadedImages[current] = null;
						goto IL_0070;
						continue;
						end_IL_0033:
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
			_loadedImages.Clear();
			_aapathes = null;
		}

		[AsyncStateMachine(typeof(<Init>d__32))]
		private unsafe ETTask Init()
		{
			<Init>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SequenceFramesClip.<Init>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CutsceneAwakePreLoad>d__33))]
		public unsafe ETTask CutsceneAwakePreLoad()
		{
			<CutsceneAwakePreLoad>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SequenceFramesClip.<CutsceneAwakePreLoad>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__34))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SequenceFramesClip.<OnEnterAsync>d__34*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnReverseEnter()
		{
			((SequenceFramesClip)(this)).RegisterToCutsceneRecord();
		}

		protected override void OnReverse()
		{
			((SequenceFramesClip)(this)).UnRegisterToCutsceneRecord();
		}

		protected override void OnExit()
		{
			((SequenceFramesClip)(this)).UnRegisterToCutsceneRecord();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			((ETTask)(((SequenceFramesClip)(this)).UpdateAsync((time), (previousTime)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<UpdateAsync>d__39))]
		private unsafe ETTask UpdateAsync(float time, float previousTime)
		{
			<UpdateAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.time = time;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SequenceFramesClip.<UpdateAsync>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private Cutscene GetCutscene()
		{
			return ((Slate.ActionClip)(this)).root as Cutscene;
		}

		[AsyncStateMachine(typeof(<LoadImagesFromPath>d__41))]
		public System.Threading.Tasks.Task LoadImagesFromPath(int startKey = 0)
		{
			<LoadImagesFromPath>d__41 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.startKey = startKey;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private void ReleaseImage(int index)
		{
			int num2 = default;
						goto __obf_state_430_default;
			__obf_state_430_4:
				num2 -= 1;
				goto IL_003a;
			__obf_state_430_1:
				if (num2 > index - 3)
				{
					goto __obf_state_430_0;
				}
				return;
			__obf_state_430_default:
				num2 = index;
				goto IL_003a;
			__obf_state_430_0:
				if (_loadedImages.ContainsKey(num2))
				{
					goto __obf_state_430_2;
				}
				goto IL_0022;
			__obf_state_430_2:
				{
					Resources.UnloadAsset((UnityEngine.Object)(_loadedImages[num2]));
					_loadedImages[num2] = null;
					_loadedImages.Remove(num2);
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_430_4;
			IL_003a:
				goto __obf_state_430_1;


		}

		public void RegisterToCutsceneRecord()
		{
		}

		public void UnRegisterToCutsceneRecord()
		{
		}

		public void SetVideoNotReadyToRecord()
		{
		}

		public void SetVideoReadyToRecord()
		{
		}

		[AsyncStateMachine(typeof(<LoadPng>d__47))]
		public unsafe ETTask LoadPng(int index)
		{
			<LoadPng>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SequenceFramesClip.<LoadPng>d__47*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
