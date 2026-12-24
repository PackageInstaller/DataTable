namespace Slate
{
	[Name("光照/角色光照模板")]
	public class ChangeCharLightTemplateClip : ActionClip, ICutscenePreload, IPrepareAbleClip
	{
		private sealed class BlendRuntime
		{
			public bool isPlaying;

			public bool clipEnabled;

			public int instanceID;

			public bool hasPrevClip;

			public ChangeCharLightTemplateClip prevClip;

			public bool isBlending;

			public bool suspended;

			public bool hasPrepared;

			public bool prepareOk;

			public int fromTemplateId;

			public int toTemplateId;

			public GameObject preparedActor;

			public ChangeCharLightTemplateClip preparedPrevClip;

			public int prevInstanceID;

			public CharMaterialController controller;

			public CharacterLightData fromData;

			public CharacterLightData toData;

			public EaseType easeType;

			public Func<float, float> easeFunc;

			public void Reset(ChangeCharLightTemplateClip owner)
			{
				isPlaying = Application.isPlaying;
				clipEnabled = ((Behaviour)(owner)).enabled;
				instanceID = ((UnityEngine.Object)(owner)).GetInstanceID();
				hasPrevClip = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				prevClip = null;
				isBlending = (byte)(0) != 0;
				suspended = (byte)(0) != 0;
				hasPrepared = (byte)(0) != 0;
				prepareOk = (byte)(0) != 0;
				preparedActor = null;
				preparedPrevClip = null;
				controller = null;
				fromData = null;
				toData = null;
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorLightTemplateTable, ValueDropdownItem> <>9__10_0;

			internal ValueDropdownItem <LightTemplateConfig>b__10_0(CEditorLightTemplateTable x)
			{
				return new ValueDropdownItem($"{((CEditorLightTemplateTable)(x)).ID}-{((CEditorLightTemplateTable)(x)).Detail}", ((CEditorLightTemplateTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChangeCharLightTemplateClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChangeCharLightTemplateClip changeCharLightTemplateClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					CharMaterialController charMaterialController = default;
					ETTask eTTask = default;
					int num3 = default;
					CharacterLightData characterLightData = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							charMaterialController = CharMaterialController.FindBodyController((GameObject)(((Slate.ActionClip)(changeCharLightTemplateClip)).actor));
							if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_0227;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(((Slate.ActionClip)(changeCharLightTemplateClip)).actor) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							break;
						case 2:
							Log.LogInfo((string)("templateID override {0} -> {1}"), (changeCharLightTemplateClip.templateId), (num3));
							changeCharLightTemplateClip.templateId = num3;
							goto IL_01a3;
						case 1:
							((CharMaterialController)(charMaterialController)).SetCutsceneLightLayer((((UnityEngine.Object)(changeCharLightTemplateClip)).GetInstanceID()), (CharacterLightData)(characterLightData));
							changeCharLightTemplateClip._boundController = charMaterialController;
							goto IL_0227;
						case 5:
							num3 = ((ChangeCharLightTemplateClip)(changeCharLightTemplateClip)).ResolveTemplateId();
							if (changeCharLightTemplateClip.useBlackBoardTemplateID)
							{
								num2 = 2;
								continue;
							}
							goto IL_01a3;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f2;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							characterLightData = ChangeCharLightTemplateClip.ResolveLightData((num3));
							if (!(UnityEngine.Object)(characterLightData) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01f2;
						case 9:
							{
								Log.LogInfo((string)("ChangeCharLightTemplateClip templateId={0} actor={1}"), (changeCharLightTemplateClip.templateId), (string)(((UnityEngine.Object)(((Slate.ActionClip)(changeCharLightTemplateClip)).actor)).name));
								break;
							}
							IL_0227:
							num2 = 9;
							continue;
							IL_01f2:
							num2 = 3;
							continue;
							IL_01a3:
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
		private struct <Prepare>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ChangeCharLightTemplateClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ChangeCharLightTemplateClip changeCharLightTemplateClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(changeCharLightTemplateClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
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
							IL_0050:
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

		public int templateId;

		public bool useBlackBoardTemplateID;

		[HideInInspector]
		public int orderInTrack;

		[HideInInspector]
		public bool isOrderValid = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[Tooltip("开启后：从同轨道上一个光照模板的起点开始、到本模板起点结束，按两者之间的时间距离把灯光从上一模板插值过渡到本模板。\n离散参数（开关 / 枚举 / 特效）在过渡起点直接切换；只在上一模板中覆盖的参数保持上一模板的值；\n被站位灯覆盖、本模板未覆盖的参数平滑回到站位灯值。关闭或没有上一模板时保持原有硬切。")]
		public bool blendFromPrevious;

		[Tooltip("过渡区间内本模板权重随时间的缓动方式。Elastic / Back 等回弹类型的超出部分会截断到 0~1，避免灯光参数越界。")]
		public EaseType blendEase;

		private const float MinBlendDuration = 0.0001f;

		[NonSerialized]
		private BlendRuntime _blend;

		[NonSerialized]
		private CharMaterialController _boundController;

		public override bool isValid => isOrderValid;

		private IEnumerable LightTemplateConfig()
		{
			int num = 2;
			Func<CEditorLightTemplateTable, ValueDropdownItem> func = default;
			List<CEditorLightTemplateTable> list = default;
			while (true)
			{
				List<CEditorLightTemplateTable> list2;
				Func<CEditorLightTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).DataList;
					func2 = <>c.<>9__10_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__10_0 = (CEditorLightTemplateTable x) => new ValueDropdownItem($"{((CEditorLightTemplateTable)(x)).ID}-{((CEditorLightTemplateTable)(x)).Detail}", ((CEditorLightTemplateTable)(x)).ID));
					goto IL_006f;
				case 0:
					{
						return ((IEnumerable<CEditorLightTemplateTable>)(list)).Select((Func<CEditorLightTemplateTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__11))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ChangeCharLightTemplateClip.<Prepare>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__12))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ChangeCharLightTemplateClip.<OnEnterAsync>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int ResolveTemplateId()
		{
			int num = 9;
			Cutscene cutscene = default;
			IDirectable directable2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if (cutscene.sourceGraph != null)
					{
						num = 10;
						break;
					}
					goto IL_0085;
				case 5:
					obj = ((Slate.IDirectable)(directable2)).parent;
					goto IL_0141;
				case 10:
					if (((Graph)(cutscene.sourceGraph)).blackboard == null)
					{
						goto IL_0085;
					}
					num = 0;
					break;
				default:
					num = (useBlackBoardTemplateID ? 1 : 8);
					break;
				case 8:
					return templateId;
				case 6:
					dialogueActorGroup = obj2 as DialogueActorGroup;
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if (!(UnityEngine.Object)(dialogueActorGroup) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0085;
				case 1:
				{
					IDirectable directable = ((Slate.ActionClip)(this)).parent;
					if (directable == null)
					{
						directable2 = directable;
						num = 7;
					}
					else
					{
						directable2 = directable;
						num = 5;
					}
					break;
				}
				case 3:
					return templateId;
				case 4:
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0085;
				case 7:
					obj = null;
					goto IL_0141;
				case 0:
					{
						return ((IBlackboard)(((Graph)(cutscene.sourceGraph)).blackboard)).GetVariableValue<int>((string)(ZString.Format((string)("light_{0}"), (dialogueActorGroup.CharacterID))));
					}
					IL_0085:
					num = 3;
					break;
					IL_0141:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		internal static CharacterLightData ResolveLightData(int resolvedTemplateId)
		{
			int num = 1;
			CEditorLightTemplateTable cEditorLightTemplateTable = default;
			while (true)
			{
				switch (num)
				{
				default:
					cEditorLightTemplateTable = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).GetOrDefault((resolvedTemplateId));
					if (cEditorLightTemplateTable == null)
					{
						return null;
					}
					break;
				case 0:
					return DialogueUtil.GetPreloadedAsset<object>((string)(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName)) as CharacterLightData;
				}
				num = 0;
			}
		}

		protected override void OnRootEnabled()
		{
						goto __obf_state_285_default;
			__obf_state_285_default:
				if (!blendFromPrevious)
				{
					goto __obf_state_285_0;
				}
				goto IL_003e;
			__obf_state_285_0:
				if (_blend != null)
				{
					goto IL_003e;
				}
				return;
			__obf_state_285_1:
				{
					((ChangeCharLightTemplateClip.BlendRuntime)(((ChangeCharLightTemplateClip)(this)).GetOrCreateBlendRuntime())).Reset((ChangeCharLightTemplateClip)(this));
					return;
				}
			IL_003e:
				goto __obf_state_285_1;


		}

		protected override void OnRootDisabled()
		{
			int num = 2;
			BlendRuntime blend = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!Application.isPlaying)
					{
						num = 3;
						continue;
					}
					return;
				default:
					blend = _blend;
					if (blend != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					((ChangeCharLightTemplateClip)(this)).ClearOwnerLightLayer();
					return;
				case 1:
					ChangeCharLightTemplateClip.StopBlend((ChangeCharLightTemplateClip.BlendRuntime)(blend));
					((ChangeCharLightTemplateClip.BlendRuntime)(blend)).Reset((ChangeCharLightTemplateClip)(this));
					break;
				}
				num = 0;
			}
		}

		protected override void OnRootDestroyed()
		{
			((ChangeCharLightTemplateClip)(this)).ClearOwnerLightLayer();
		}

		private void ClearOwnerLightLayer()
		{
			int num = 1;
			CharMaterialController boundController = default;
			while (true)
			{
				switch (num)
				{
				default:
					boundController = _boundController;
					_boundController = null;
					if ((UnityEngine.Object)(boundController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CharMaterialController)(boundController)).ClearCutsceneLightLayer((((UnityEngine.Object)(this)).GetInstanceID()));
					return;
				}
				num = 0;
			}
		}

		private BlendRuntime GetOrCreateBlendRuntime()
		{
						goto __obf_state_286_default;
			__obf_state_286_default:
				if (_blend == null)
				{
					goto __obf_state_286_0;
				}
				goto IL_002a;
			__obf_state_286_0:
				_blend = new BlendRuntime();
				((ChangeCharLightTemplateClip.BlendRuntime)(_blend)).Reset((ChangeCharLightTemplateClip)(this));
				goto IL_002a;
			__obf_state_286_2:
				{
					return _blend;
				}
			IL_002a:
				goto __obf_state_286_2;


		}

		protected override void OnRootUpdated(float time, float previousTime)
		{
			int num = 6;
			BlendRuntime blendRuntime = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!blendRuntime.isBlending)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					ChangeCharLightTemplateClip.StopBlend((ChangeCharLightTemplateClip.BlendRuntime)(blendRuntime));
					return;
				default:
					blendRuntime = _blend;
					if (blendFromPrevious)
					{
						if (blendRuntime == null)
						{
							num = 2;
							break;
						}
						goto IL_005f;
					}
					if (blendRuntime == null)
					{
						return;
					}
					num = 0;
					break;
				case 8:
					if (!blendRuntime.isPlaying)
					{
						num = 3;
						break;
					}
					goto IL_00c2;
				case 5:
					num = ((!blendRuntime.clipEnabled) ? 7 : 1);
					break;
				case 3:
					blendRuntime.clipEnabled = ((Behaviour)(this)).enabled;
					goto IL_00c2;
				case 7:
					ChangeCharLightTemplateClip.StopBlend((ChangeCharLightTemplateClip.BlendRuntime)(blendRuntime));
					return;
				case 2:
					blendRuntime = ((ChangeCharLightTemplateClip)(this)).GetOrCreateBlendRuntime();
					goto IL_005f;
				case 1:
					{
						((ChangeCharLightTemplateClip)(this)).UpdateBlendFromPrevious((ChangeCharLightTemplateClip.BlendRuntime)(blendRuntime), (time), (previousTime));
						return;
					}
					IL_005f:
					num = 8;
					break;
					IL_00c2:
					num = 5;
					break;
				}
			}
		}

		private void UpdateBlendFromPrevious(BlendRuntime b, float time, float previousTime)
		{
			int num = 10;
			float num8 = default;
			float num5 = default;
			float num3 = default;
			float num7 = default;
			ChangeCharLightTemplateClip changeCharLightTemplateClip = default;
			int num2 = default;
			while (true)
			{
				int num4;
				float num6;
				switch (num)
				{
				case 0:
					ChangeCharLightTemplateClip.StopBlend((ChangeCharLightTemplateClip.BlendRuntime)(b));
					return;
				case 13:
					if (ExprUtility.Subtract((num8), (num5)) <= 240918158)
					{
						goto IL_01f2;
					}
					num = 1;
					break;
				case 14:
					num3 = ((ChangeCharLightTemplateClip)(this)).EvaluateBlendWeight((ChangeCharLightTemplateClip.BlendRuntime)(b), (ExprUtility.Divide((ExprUtility.Subtract((time), (num5))), (ExprUtility.Subtract((num8), (num5))))));
					num = (b.isPlaying ? 16 : 6);
					break;
				case 7:
					num5 = num7;
					if (!(UnityEngine.Object)(changeCharLightTemplateClip) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_01f2;
				case 15:
					num = (((ChangeCharLightTemplateClip)(this)).TryPrepareBlend((ChangeCharLightTemplateClip.BlendRuntime)(b), (ChangeCharLightTemplateClip)(changeCharLightTemplateClip)) ? 9 : 21);
					break;
				case 3:
					b.isBlending = (byte)(0) != 0;
					b.suspended = (byte)(1) != 0;
					return;
				case 2:
					num = (b.isBlending ? 20 : 12);
					break;
				case 4:
					b.isBlending = (byte)(0) != 0;
					b.suspended = (byte)(0) != 0;
					return;
				case 19:
					if (((CharMaterialController)(b.controller)).SetCutsceneLightBlendWeight((b.instanceID), (num3)))
					{
						return;
					}
					num = 3;
					break;
				case 11:
					if (!(time < num5))
					{
						num = 13;
						break;
					}
					goto IL_01f2;
				case 20:
					num4 = 0;
					goto IL_03a3;
				case 5:
					ChangeCharLightTemplateClip.StopBlend((ChangeCharLightTemplateClip.BlendRuntime)(b));
					b.suspended = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 16:
					num = (b.isBlending ? 19 : 15);
					break;
				case 9:
					((CharMaterialController)(b.controller)).BeginCutsceneLightBlend((b.instanceID), (CharacterLightData)(b.fromData), (CharacterLightData)(b.toData), (num3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					b.isBlending = (byte)(1) != 0;
					return;
				default:
					num8 = ((Slate.ActionClip)(this)).startTime;
					num = ((time >= num8) ? 4 : 17);
					break;
				case 17:
					changeCharLightTemplateClip = ((ChangeCharLightTemplateClip)(this)).GetPreviousTemplateClip((ChangeCharLightTemplateClip.BlendRuntime)(b));
					if ((UnityEngine.Object)(changeCharLightTemplateClip) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					num6 = 1913848805;
					goto IL_0395;
				case 6:
					num = ((!((ChangeCharLightTemplateClip)(this)).TryPrepareBlend((ChangeCharLightTemplateClip.BlendRuntime)(b), (ChangeCharLightTemplateClip)(changeCharLightTemplateClip))) ? 0 : 2);
					break;
				case 21:
					b.suspended = (byte)(1) != 0;
					return;
				case 18:
					num6 = ((Slate.ActionClip)(changeCharLightTemplateClip)).startTime;
					goto IL_0395;
				case 12:
					num4 = ((((!(previousTime <= num5)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_03a3;
				case 1:
					if (!b.suspended)
					{
						num = 14;
						break;
					}
					return;
				case 8:
					{
						bool flag = (byte)num2 != 0;
						((CharMaterialController)(b.controller)).BeginCutsceneLightBlend((b.instanceID), (CharacterLightData)(b.fromData), (CharacterLightData)(b.toData), (num3), ((flag ? ((byte)1) : ((byte)0))) != 0);
						b.isBlending = (byte)(1) != 0;
						return;
					}
					IL_0395:
					num7 = num6;
					num = 7;
					break;
					IL_01f2:
					num = 5;
					break;
					IL_03a3:
					num2 = num4;
					num = 8;
					break;
				}
			}
		}

		private bool TryPrepareBlend(BlendRuntime b, ChangeCharLightTemplateClip prevClip)
		{
			int num = 13;
			int num2 = default;
			int num3 = default;
			GameObject gameObject = default;
			BlendRuntime blendRuntime3 = default;
			BlendRuntime blendRuntime5 = default;
			BlendRuntime blendRuntime4 = default;
			object fromData = default;
			BlendRuntime blendRuntime = default;
			object toData = default;
			while (true)
			{
				BlendRuntime blendRuntime6;
				object obj2;
				BlendRuntime blendRuntime2;
				object obj;
				switch (num)
				{
				case 5:
					b.hasPrepared = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					b.fromTemplateId = num2;
					b.toTemplateId = num3;
					b.preparedActor = gameObject;
					b.preparedPrevClip = prevClip;
					b.prevInstanceID = ((UnityEngine.Object)(prevClip)).GetInstanceID();
					b.controller = CharMaterialController.FindBodyController((GameObject)(gameObject));
					if (!(UnityEngine.Object)(b.controller) != (UnityEngine.Object)(null))
					{
						blendRuntime3 = b;
						num = 4;
					}
					else
					{
						blendRuntime3 = b;
						num = 9;
					}
					break;
				case 14:
					blendRuntime6 = blendRuntime5;
					obj2 = ChangeCharLightTemplateClip.ResolveLightData((num3));
					goto IL_0246;
				case 4:
					blendRuntime2 = blendRuntime3;
					obj = null;
					goto IL_021d;
				case 6:
					blendRuntime4.fromData = (CharacterLightData)fromData;
					if (!(UnityEngine.Object)(b.fromData) != (UnityEngine.Object)(null))
					{
						blendRuntime5 = b;
						num = 0;
					}
					else
					{
						blendRuntime5 = b;
						num = 14;
					}
					break;
				default:
					gameObject = ((Slate.ActionClip)(this)).actor;
					num2 = ((ChangeCharLightTemplateClip)(prevClip)).ResolveTemplateId();
					num3 = ((ChangeCharLightTemplateClip)(this)).ResolveTemplateId();
					if (b.hasPrepared)
					{
						num = 10;
						break;
					}
					goto IL_015a;
				case 10:
					if (num2 == b.fromTemplateId)
					{
						num = 8;
						break;
					}
					goto IL_015a;
				case 0:
					blendRuntime6 = blendRuntime5;
					obj2 = null;
					goto IL_0246;
				case 7:
					if ((object)gameObject == b.preparedActor)
					{
						num = 1;
						break;
					}
					goto IL_015a;
				case 8:
					if (num3 == b.toTemplateId)
					{
						num = 7;
						break;
					}
					goto IL_015a;
				case 2:
					if (b.prepareOk)
					{
						num = 11;
						break;
					}
					goto IL_011e;
				case 1:
					if ((object)prevClip == b.preparedPrevClip)
					{
						num = 2;
						break;
					}
					goto IL_015a;
				case 11:
					if ((UnityEngine.Object)(b.controller) != (UnityEngine.Object)(null))
					{
						goto IL_011e;
					}
					goto IL_015a;
				case 9:
					blendRuntime2 = blendRuntime3;
					obj = ChangeCharLightTemplateClip.ResolveLightData((num2));
					goto IL_021d;
				case 3:
					return b.prepareOk;
				case 12:
					{
						blendRuntime.toData = (CharacterLightData)toData;
						b.prepareOk = (UnityEngine.Object)(b.toData) != (UnityEngine.Object)(null);
						return b.prepareOk;
					}
					IL_0246:
					toData = obj2;
					blendRuntime = blendRuntime6;
					num = 12;
					break;
					IL_011e:
					num = 3;
					break;
					IL_021d:
					fromData = obj;
					blendRuntime4 = blendRuntime2;
					num = 6;
					break;
					IL_015a:
					num = 5;
					break;
				}
			}
		}

		private ChangeCharLightTemplateClip GetPreviousTemplateClip(BlendRuntime b)
		{
			int num = 10;
			ChangeCharLightTemplateClip changeCharLightTemplateClip = default;
			ChangeCharLightTemplateClip changeCharLightTemplateClip2 = default;
			List<ActionClip> list = default;
			object obj = default;
			int num2 = default;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					if (!(UnityEngine.Object)(changeCharLightTemplateClip) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_010a;
				case 14:
					if (b.isPlaying)
					{
						num = 11;
						break;
					}
					goto IL_01ec;
				case 15:
					if ((object)changeCharLightTemplateClip2 != this)
					{
						num = 12;
						break;
					}
					goto IL_0057;
				case 8:
					list = (List<ActionClip>)obj;
					if (list != null)
					{
						num = 4;
						break;
					}
					goto IL_00ba;
				case 1:
					if (num2 >= list.Count)
					{
						goto IL_00ba;
					}
					num = 7;
					break;
				case 6:
					obj2 = ((CutsceneTrack)(cutsceneTrack)).clips;
					goto IL_0260;
				case 5:
					if (!(((Slate.ActionClip)(changeCharLightTemplateClip2)).startTime >= ((Slate.ActionClip)(this)).startTime))
					{
						num = 0;
						break;
					}
					goto IL_0057;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01e0;
				case 11:
					return b.prevClip;
				case 9:
					changeCharLightTemplateClip = null;
					cutsceneTrack = ((Slate.ActionClip)(this)).parent as CutsceneTrack;
					if (!(UnityEngine.Object)(cutsceneTrack) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0260;
					}
					num = 6;
					break;
				case 2:
					if (!(((Slate.ActionClip)(changeCharLightTemplateClip2)).startTime > ((Slate.ActionClip)(changeCharLightTemplateClip)).startTime))
					{
						goto IL_0057;
					}
					goto IL_010a;
				case 7:
					changeCharLightTemplateClip2 = list[num2] as ChangeCharLightTemplateClip;
					if (!(UnityEngine.Object)(changeCharLightTemplateClip2) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0057;
				case 12:
					if (((Behaviour)(changeCharLightTemplateClip2)).enabled)
					{
						num = 16;
						break;
					}
					goto IL_0057;
				case 4:
					num2 = 0;
					goto IL_01e0;
				default:
					if (b.hasPrevClip)
					{
						num = 14;
						break;
					}
					goto IL_01ec;
				case 16:
					if (((Slate.ActionClip)(changeCharLightTemplateClip2)).isActive)
					{
						num = 5;
						break;
					}
					goto IL_0057;
				case 13:
					{
						b.prevClip = changeCharLightTemplateClip;
						b.hasPrevClip = (byte)(1) != 0;
						return changeCharLightTemplateClip;
					}
					IL_00ba:
					num = 13;
					break;
					IL_0057:
					num = 3;
					break;
					IL_01e0:
					num = 1;
					break;
					IL_010a:
					changeCharLightTemplateClip = changeCharLightTemplateClip2;
					goto IL_0057;
					IL_0260:
					obj = obj2;
					num = 8;
					break;
					IL_01ec:
					num = 9;
					break;
				}
			}
		}

		private float EvaluateBlendWeight(BlendRuntime b, float normalizedTime)
		{
			int num = 1;
			EaseType easeType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (b.easeType == easeType)
					{
						goto IL_002d;
					}
					goto IL_0084;
				case 4:
					if (b.easeFunc != null)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 0:
					b.easeFunc = Slate.Easing.Function((Slate.EaseType)((int)easeType));
					b.easeType = easeType;
					goto IL_002d;
				case 2:
					{
						return Mathf.Clamp01((b.easeFunc(normalizedTime)));
					}
					IL_0084:
					num = 0;
					continue;
					IL_002d:
					num = 2;
					continue;
				}
				normalizedTime = Mathf.Clamp01((normalizedTime));
				easeType = blendEase;
				if (easeType != EaseType.Linear)
				{
					num = 4;
					continue;
				}
				return normalizedTime;
			}
		}

		private static void StopBlend(BlendRuntime b)
		{
			CharMaterialController controller = default;
						goto __obf_state_287_default;
			__obf_state_287_3:
				if ((UnityEngine.Object)(b.fromData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_287_2;
				}
				return;
			__obf_state_287_1:
				b.isBlending = (byte)(0) != 0;
				controller = b.controller;
				if ((UnityEngine.Object)(controller) != (UnityEngine.Object)(null))
				{
					goto __obf_state_287_3;
				}
				return;
			__obf_state_287_2:
				if (((CharMaterialController)(controller)).IsCutsceneLightBlendOwner((b.instanceID)))
				{
					goto __obf_state_287_4;
				}
				return;
			__obf_state_287_default:
				if (!b.isBlending)
				{
					return;
				}
				goto __obf_state_287_1;
			__obf_state_287_4:
				((CharMaterialController)(controller)).SetCutsceneLightLayer((b.prevInstanceID), (CharacterLightData)(b.fromData));
				return;


		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 0;
			CEditorLightTemplateTable cEditorLightTemplateTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (lstRes.Contains(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					lstRes.Add(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName);
					return;
				}
				cEditorLightTemplateTable = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).GetOrDefault((templateId));
				if (cEditorLightTemplateTable != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
