namespace Slate.ActionClips
{
	[Name("动画镜头配置")]
	[Attachable(new System.Type[] { typeof(CCameraTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimatedCameraTransClip : CCameraClipParent, ICutscenePreload, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorCameraAnimTable, ValueDropdownItem> <>9__3_0;

			internal ValueDropdownItem <CameraAnimConfig>b__3_0(CEditorCameraAnimTable x)
			{
				return new ValueDropdownItem($"{((CEditorCameraAnimTable)(x)).ID}-{((CEditorCameraAnimTable)(x)).Detail} [{((CEditorCameraAnimTable)(x)).FileName}]", ((CEditorCameraAnimTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimatedCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimatedCameraTransClip cAnimatedCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask eTTask = default;
					CCameraTransTrack cCameraTransTrack = default;
					AnimationClip animationClip = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!cAnimatedCameraTransClip._entered)
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0037;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 1:
							cCameraTransTrack = ((Slate.ActionClip)(cAnimatedCameraTransClip)).parent as CCameraTransTrack;
							if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 3:
							((CCameraTransTrack)(cCameraTransTrack)).InitStationTemplateOriginalTransform((string)(cAnimatedCameraTransClip.CamPickerName));
							break;
						case 7:
						{
							CameraSwitchPerformConfig cameraSwitchPerformConfig = new CameraSwitchPerformConfig
							{
								blendStyle = cAnimatedCameraTransClip.lensCutBlendType,
								custromBlendCurve = cAnimatedCameraTransClip.lensCutCustomBlendCurve,
								blendTime = cAnimatedCameraTransClip.lensCutBlendTime
							};
							SimplePerformConfigMeta simplePerformConfigMeta = new SimplePerformConfigMeta
							{
								animationClip = animationClip,
								playingMode = cAnimatedCameraTransClip.playingMode,
								startCutTime = cAnimatedCameraTransClip.startTime,
								startThenLoopMidTime = cAnimatedCameraTransClip.loopStartTime,
								endCutTime = cAnimatedCameraTransClip.endTime,
								transABBlendType = cAnimatedCameraTransClip.animSelfBlendType,
								transABFullTime = cAnimatedCameraTransClip.animSelfBlendTypeBlendTime,
								transABCustomCurve = cAnimatedCameraTransClip.animSelfCustomCurve
							};
							((StorySceneManager)(StationTemplateManager.instance)).SetAnimatedCamera((CameraSwitchPerformConfig)(cameraSwitchPerformConfig), (SimplePerformConfigMeta)(simplePerformConfigMeta), (cAnimatedCameraTransClip.nearClipPlane), (cAnimatedCameraTransClip.farClipPlane));
							cAnimatedCameraTransClip._entered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto end_IL_0037;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0276;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0276;
						case 2:
							{
								animationClip = ((CAnimatedCameraTransClip)(cAnimatedCameraTransClip)).GetPreloadedCameraAnim();
								if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
								{
									num2 = 7;
									continue;
								}
								goto end_IL_0037;
							}
							IL_0276:
							num2 = 6;
							continue;
						}
						num2 = 2;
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
		private struct <Prepare>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimatedCameraTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimatedCameraTransClip cAnimatedCameraTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(cAnimatedCameraTransClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ab;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ab:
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

		[UnityEngine.Header("索引逻辑（使用表ID/Addressable ID）")]
		[SerializeField]
		public bool useAddressableID;

		[SerializeField]
		public string addressableID = "";

		[SerializeField]
		public int cameraAnimKey;

		private AnimationClip _cameraAnimClip;

		[UnityEngine.Header("播放逻辑")]
		[SerializeField]
		public PlayingMode playingMode;

		[SerializeField]
		public new float startTime;

		[SerializeField]
		public float loopStartTime;

		[SerializeField]
		public new float endTime = 1840432228;

		[UnityEngine.Header("自循环过渡配置")]
		[SerializeField]
		public BlendType animSelfBlendType = (BlendType)(1);

		[SerializeField]
		public AnimationCurve animSelfCustomCurve;

		[SerializeField]
		public float animSelfBlendTypeBlendTime = 1671585825;

		[UnityEngine.Header("镜头切换过渡逻辑")]
		[SerializeField]
		public float lensCutBlendTime;

		[SerializeField]
		public CinemachineBlendDefinition.Style lensCutBlendType;

		[SerializeField]
		public AnimationCurve lensCutCustomBlendCurve;

		[UnityEngine.Header("相机截面")]
		[SerializeField]
		public float nearClipPlane = 755033775;

		[SerializeField]
		public float farClipPlane = 474423589;

		private bool _entered;

		public override string info
		{
			get
			{
				int num = 2;
				CEditorCameraAnimTable cEditorCameraAnimTable = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return ((CEditorCameraAnimTable)(cEditorCameraAnimTable)).Detail;
					case 1:
						cEditorCameraAnimTable = ((TbCEditorCameraAnimTable)(((Tables)(CfgManager.tables)).TbCEditorCameraAnimTable)).GetOrDefault((cameraAnimKey));
						if (cEditorCameraAnimTable != null)
						{
							num = 4;
							continue;
						}
						break;
					default:
						num = (useAddressableID ? 0 : 1);
						continue;
					case 0:
						if (!string.IsNullOrEmpty(addressableID))
						{
							num = 3;
							continue;
						}
						break;
					case 3:
						return addressableID;
					}
					break;
				}
				return "动画镜头配置";
			}
		}

		private IEnumerable CameraAnimConfig()
		{
			int num = 2;
			List<CEditorCameraAnimTable> list = default;
			Func<CEditorCameraAnimTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorCameraAnimTable> list2;
				Func<CEditorCameraAnimTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__3_0 = (CEditorCameraAnimTable x) => new ValueDropdownItem($"{((CEditorCameraAnimTable)(x)).ID}-{((CEditorCameraAnimTable)(x)).Detail} [{((CEditorCameraAnimTable)(x)).FileName}]", ((CEditorCameraAnimTable)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorCameraAnimTable)(((Tables)(CfgManager.tables)).TbCEditorCameraAnimTable)).DataList;
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 0:
					{
						return ((IEnumerable<CEditorCameraAnimTable>)(list)).Select((Func<CEditorCameraAnimTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public AnimationClip GetPreloadedCameraAnim()
		{
			int num = 9;
			CEditorCameraAnimTable cEditorCameraAnimTable = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = (string.IsNullOrEmpty(addressableID) ? 4 : 6);
					break;
				case 3:
					Log.Error((string)("[CAnimatedCameraTransClip] preloaded asset not found, addressableID=" + addressableID));
					goto IL_0207;
				case 0:
					Log.Error((string)($"[CAnimatedCameraTransClip] camera anim cfg invalid, key={cameraAnimKey}"));
					return null;
				case 11:
					cEditorCameraAnimTable = ((TbCEditorCameraAnimTable)(((Tables)(CfgManager.tables)).TbCEditorCameraAnimTable)).GetOrDefault((cameraAnimKey));
					if (cEditorCameraAnimTable != null)
					{
						num = 10;
						break;
					}
					goto IL_013b;
				case 4:
					Log.Error((string)("[CAnimatedCameraTransClip] addressableID is empty"));
					return null;
				case 12:
					Log.Error((string)("[CAnimatedCameraTransClip] preloaded asset not found, file=" + ((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName));
					goto IL_0069;
				case 8:
					return _cameraAnimClip;
				case 6:
					_cameraAnimClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(addressableID));
					if ((UnityEngine.Object)(_cameraAnimClip) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0207;
				case 13:
					_cameraAnimClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName));
					if ((UnityEngine.Object)(_cameraAnimClip) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0069;
				case 5:
					return _cameraAnimClip;
				default:
					num = ((!(UnityEngine.Object)(_cameraAnimClip) != (UnityEngine.Object)(null)) ? 1 : 8);
					break;
				case 1:
					num = (useAddressableID ? 7 : 11);
					break;
				case 10:
					if (!string.IsNullOrEmpty(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName))
					{
						num = 13;
						break;
					}
					goto IL_013b;
				case 2:
					{
						return _cameraAnimClip;
					}
					IL_013b:
					num = 0;
					break;
					IL_0207:
					num = 5;
					break;
					IL_0069:
					num = 2;
					break;
				}
			}
		}

		public void OnCameraAnimChange()
		{
			_cameraAnimClip = null;
		}

		[AsyncStateMachine(typeof(<Prepare>d__22))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimatedCameraTransClip.<Prepare>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__23))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimatedCameraTransClip.<OnEnterAsync>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
			_entered = (byte)(0) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 4;
			CEditorCameraAnimTable cEditorCameraAnimTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cEditorCameraAnimTable = ((TbCEditorCameraAnimTable)(((Tables)(CfgManager.tables)).TbCEditorCameraAnimTable)).GetOrDefault((cameraAnimKey));
					if (cEditorCameraAnimTable != null)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					lstRes.Add(addressableID);
					return;
				case 7:
					if (!string.IsNullOrEmpty(addressableID))
					{
						num = 5;
						break;
					}
					return;
				default:
					num = ((!useAddressableID) ? 1 : 7);
					break;
				case 5:
					if (lstRes.Contains(addressableID))
					{
						return;
					}
					num = 3;
					break;
				case 0:
					if (!string.IsNullOrEmpty(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					if (!lstRes.Contains(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					lstRes.Add(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).FileName);
					return;
				}
			}
		}
	}
}
