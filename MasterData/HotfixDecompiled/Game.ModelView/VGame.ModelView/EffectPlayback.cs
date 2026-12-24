namespace VGame.ModelView
{
	public sealed class EffectPlayback
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass10_0
		{
			public EffectPlayback <>4__this;

			public PlayableDirector director;

			internal void <PlayTimeline>b__0(FxInfo fx)
			{
								goto __obf_state_1036_default;
				__obf_state_1036_default:
					((HashSet<FxInfo>)(<>4__this.effects)).Remove((FxInfo)(fx));
					if (<>4__this.timelineEffect != fx)
					{
						return;
					}
					goto __obf_state_1036_1;
				__obf_state_1036_0:
					((PlayableDirector)(director)).Stop();
					return;
				__obf_state_1036_1:
					<>4__this.timelineEffect = null;
					if ((UnityEngine.Object)(director) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1036_0;
					}
					return;


			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0
		{
			public FxInfo fx;

			public Action<FxInfo> previous;

			internal void <PlayEffect>b__0(FxInfo ended)
			{
				int num = 0;
				Action<FxInfo> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = 3;
						continue;
					case 2:
						action(ended);
						goto case 1;
					case 3:
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StopEffect((FxInfo)(fx));
						return;
					}
					Action<FxInfo> action2 = previous;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 2;
					}
				}
			}
		}

		private readonly CharMaterialController materialController;

		private readonly CharMaterialFxPlayer materialPlayer;

		private readonly HashSet<FxInfo> effects = new HashSet<FxInfo>();

		private FxInfo timelineEffect;

		private string frameAnimKey;

		private int frameAnim = -1;

		public unsafe void BeginFrame(string animKey, int frame)
		{
			switch (0)
			{
			default:
			{
				frameAnimKey = animKey;
				frameAnim = frame;
				HashSet<FxInfo>.Enumerator enumerator = effects.GetEnumerator();
				try
				{
					FxInfo fxInfo = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								fxInfo.ownerAnimFrame = frame;
								break;
							case 3:
								if (!(fxInfo.animKey != animKey))
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
								fxInfo = ((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->Current;
								if (fxInfo.ownerAnimFrame >= 0)
								{
									num = 3;
									continue;
								}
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public EffectPlayback(CharMaterialController materialController, bool resourcesPreloaded = false)
		{
			this.materialController = materialController;
			materialPlayer = new CharMaterialFxPlayer(materialController, resourcesPreloaded);
		}

		public void Tick(string animationKey, FP currentTime)
		{
			((CharMaterialFxPlayer)(materialPlayer)).Tick((string)(animationKey), (currentTime));
		}

		public void PlayMaterials(string animationKey, in EffectPlaybackContext context, List<MaterialClipData> clips)
		{
			((CharMaterialFxPlayer)(materialPlayer)).TryEnter((string)(animationKey), (context.CurrentTime), (context.Frame), (context.EffectFrameStart), ((context.FirstEnter ? ((byte)1) : ((byte)0))) != 0, (List<MaterialClipData>)(clips));
		}

		public unsafe void PlayTimeline(EffectAnimationClipData data, in EffectPlaybackContext context)
		{
			int num = 0;
			<>c__DisplayClass10_0 obj = default;
			int num3 = default;
			int num5 = default;
			float num2 = default;
			while (true)
			{
				FP fP;
				int num6;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass10_0();
					obj.<>4__this = this;
					if (data != null)
					{
						num = 2;
						break;
					}
					return;
				case 11:
					if (context.Frame < num3)
					{
						return;
					}
					goto IL_0119;
				case 3:
					if (num5 == 0)
					{
						num = 9;
						break;
					}
					goto IL_0119;
				case 12:
					Log.Error((string)(ZString.Format((string)("Timeline不存在: {0}"), (string)(data.timelineName))));
					return;
				case 4:
					fP = ((FP)(data.enterTime)) / (EngineTime.fixedDeltaTime_Orignal);
					num3 = ((FP*)((nint)(&fP)))->AsInt();
					num = ((num3 < context.EffectFrameStart) ? 10 : 5);
					break;
				case 5:
					num6 = ((((num3 > context.Frame) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0260;
				case 10:
					num6 = 0;
					goto IL_0260;
				case 9:
					if (context.FirstEnter)
					{
						num = 11;
						break;
					}
					return;
				case 8:
					Log.Error((string)(ZString.Format((string)("Timeline宿主缺少材质控制器: {0}"), (string)(data.timelineName))));
					return;
				case 1:
					num = ((!(UnityEngine.Object)(materialController) == (UnityEngine.Object)(null)) ? 7 : 8);
					break;
				case 7:
				{
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StopEffect((FxInfo)(timelineEffect));
					float num4 = context.Frame - num3;
					fP = EngineTime.fixedDeltaTime_Orignal;
					num2 = ExprUtility.Multiply((num4), (((FP*)((nint)(&fP)))->AsFloat()));
					((CharMaterialController)(materialController)).InitCharacterTimeline((string)(data.timelineName), (num2), out obj.director);
					num = ((UnityEngine.Object)(obj.director) == (UnityEngine.Object)(null) ? 12 : 6);
					break;
				}
				case 2:
					if (!string.IsNullOrEmpty(data.timelineName))
					{
						num = 4;
						break;
					}
					return;
				case 6:
					{
						timelineEffect = new FxInfo
						{
							target = ((UnityEngine.Component)(materialController)).transform,
							unitFromId = context.LogicId,
							startTime = num2,
							duration = -2031774981,
							timelineName = data.timelineName,
							isAllowInterrupt = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
							logicFixedTime = context.LogicFixedTime
						};
						((HashSet<FxInfo>)(effects)).Add((FxInfo)(timelineEffect));
						timelineEffect.onDestroy = obj.<PlayTimeline>b__0;
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartTimelineEffect((FxInfo)(timelineEffect), (((byte)(0))) != 0);
						((PlayableDirector)(obj.director)).time = (num2);
						((PlayableDirector)(obj.director)).Evaluate();
						return;
					}
					IL_0119:
					num = 1;
					break;
					IL_0260:
					num5 = num6;
					num = 3;
					break;
				}
			}
		}

		public unsafe bool PlayEffects(in EffectPlaybackContext context, List<EffectClipData> clips)
		{
			switch ((clips != null) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 0:
			{
				bool result = (byte)(0) != 0;
				List<EffectClipData>.Enumerator enumerator = clips.GetEnumerator();
				try
				{
					float num2 = default;
					EffectClipData current = default;
					Transform transform = default;
					Dictionary<string, Transform> dictionary3 = default;
					object key = default;
					Dictionary<string, Transform> dictionary = default;
					float num3 = default;
					object obj2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							object obj;
							float num4;
							Dictionary<string, Transform> dictionary2;
							string text;
							switch (num)
							{
							case 16:
								if (num2 >= current.Duration)
								{
									break;
								}
								goto IL_01e6;
							case 9:
								if (current.EnterFrame <= context.Frame)
								{
									num = 12;
									continue;
								}
								break;
							case 14:
								if (current.EnterFrame >= context.EffectFrameStart)
								{
									num = 9;
									continue;
								}
								break;
							case 17:
								((EffectPlayback)(this)).PlayEffect((EffectClipData)(current), (Transform)(transform), in *(EffectPlaybackContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)), (num2), (FxInfo)(null));
								break;
							case 15:
								if (current.cameraJointVfx)
								{
									obj = context.CameraTransform;
									goto IL_0330;
								}
								num = 1;
								continue;
							case 13:
							{
								FP fP = (context.SampleTime) - (((FP)(current.EnterFrame)) * (EngineTime.fixedDeltaTime_Orignal));
								num4 = ((FP*)((nint)(&fP)))->AsFloat();
								goto IL_02e6;
							}
							case 12:
								result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								if (!string.IsNullOrEmpty(current.addressablePath))
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (context.Frame == current.EnterFrame)
								{
									num4 = 1913848805;
									goto IL_02e6;
								}
								num = 13;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 14;
									continue;
								}
								break;
							case 1:
							{
								Dictionary<string, Transform> joints = context.Joints;
								if (joints == null)
								{
									dictionary3 = joints;
									num = 10;
								}
								else
								{
									dictionary3 = joints;
									num = 0;
								}
								continue;
							}
							case 5:
								Log.Error((string)(ZString.Format((string)("未找到特效挂点: joint={0}, effect={1}"), (string)(current.joint), (string)(current.addressablePath))));
								break;
							case 0:
								dictionary2 = dictionary3;
								text = current.joint;
								if (text == null)
								{
									key = text;
									dictionary = dictionary2;
									num = 7;
									continue;
								}
								goto IL_0320;
							case 10:
								obj = null;
								goto IL_0330;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								return result;
							case 7:
								dictionary2 = dictionary;
								text = string.Empty;
								goto IL_0320;
							case 8:
								num2 = num3;
								if (current.Duration > 1913848805)
								{
									num = 16;
									continue;
								}
								goto IL_01e6;
							case 4:
								transform = (Transform)obj2;
								num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 5 : 17);
								continue;
							case 11:
								{
									obj = dictionary.GetValueOrDefault((string)key);
									goto IL_0330;
								}
								IL_02e6:
								num3 = num4;
								num = 8;
								continue;
								IL_0320:
								key = text;
								dictionary = dictionary2;
								num = 11;
								continue;
								IL_01e6:
								num = 15;
								continue;
								IL_0330:
								obj2 = obj;
								num = 4;
								continue;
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
		}

		private void PlayEffect(EffectClipData clip, Transform joint, in EffectPlaybackContext context, float elapsed, FxInfo parent = null)
		{
			int num = 2;
			<>c__DisplayClass12_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((HashSet<FxInfo>)(effects)).Remove((FxInfo)(obj.fx));
					return;
				default:
					obj = new <>c__DisplayClass12_0();
					if (string.IsNullOrEmpty(clip.addressablePath))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					obj.previous = parent.onDestroy;
					parent.onDestroy = obj.<PlayEffect>b__0;
					return;
				case 0:
					obj.fx.expiredTime = Math.Max(1124146265, obj.fx.expiredTime - (double)elapsed);
					if (parent != null)
					{
						num = 1;
						break;
					}
					return;
				case 4:
					obj.fx = new FxInfo
					{
						posMode = clip.effectPosMode,
						target = joint,
						lockMask = clip.lockMask,
						treatTargetYAsGround = (((UnityEngine.Object)(joint)).name == "VFX_root"),
						path = clip.addressablePath,
						key = System.IO.Path.GetFileNameWithoutExtension(clip.addressablePath),
						pos = clip.birthPosition,
						rot = Quaternion.Euler((clip.birthRotation)),
						scale = clip.birthScale,
						unitFromId = context.LogicId,
						startTime = elapsed,
						alignAnimation = ((byte)(1) != 0),
						duration = clip.Duration,
						leaveFrameWhenUnLockAxis = TSMath.Max((0), (clip.LeaveFrameWhenUnLockAxis - clip.EnterFrame)),
						animKey = frameAnimKey,
						effectEnterFrame = clip.EnterFrame,
						ownerAnimFrame = frameAnim,
						logicFixedTime = context.LogicFixedTime
					};
					((EffectPlayback)(this)).Track((FxInfo)(obj.fx));
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartEffect((FxInfo)(obj.fx));
					num = ((UnityEngine.Object)(obj.fx.go) == (UnityEngine.Object)(null) ? 3 : 0);
					break;
				}
			}
		}

		private void Track(FxInfo fx)
		{
			((HashSet<FxInfo>)(effects)).Add((FxInfo)(fx));
			fx.onDestroy = (FxInfo ended) =>
			{
				((HashSet<FxInfo>)(effects)).Remove((FxInfo)(ended));
			};
		}

		public unsafe void Clear()
		{
			int num = 4;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CharMaterialController charMaterialController2 = materialController;
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 3;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 0;
					}
					continue;
				}
				default:
					if (timelineEffect != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					((CharMaterialController)(charMaterialController)).InterruptCharacterTimeline();
					break;
				case 1:
				{
					HashSet<FxInfo>.Enumerator enumerator = effects.GetEnumerator();
					try
					{
						switch (0)
						{
						default:
						{
							((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext();
							FxInfo fxInfo = ((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->Current;
							((HashSet<FxInfo>)(effects)).Remove((FxInfo)(fxInfo));
							((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StopEffect((FxInfo)(fxInfo));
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
					break;
				}
				case 3:
					break;
				}
				num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((CharMaterialFxPlayer)(materialPlayer)).ClearAll();
						timelineEffect = null;
						return;
					}
					if (((HashSet<FxInfo>)(effects)).Count > 0)
					{
						break;
					}
					num = 0;
				}
				num = 1;
			}
		}

		public static void CollectResources(ALoader loader, List<EffectClipData> clips, List<MaterialClipData> materials)
		{
			if (clips != null)
			{
				switch (0)
				{
				}
				List<EffectClipData>.Enumerator enumerator = clips.GetEnumerator();
				try
				{
					EffectClipData current = default;
					while (true)
					{
						IL_00b1:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (PrefabSerializeManager.GetSerializeFileIndexByName((string)(current.addressablePath)) == -1)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0037;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (!string.IsNullOrEmpty(current.addressablePath))
								{
									num = 4;
									continue;
								}
								break;
							case 3:
								((ALoader)(loader)).AddLoadTask<GameObject>((string)(current.addressablePath));
								break;
							}
							goto IL_00b1;
							continue;
							end_IL_0037:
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
			}
			if (materials == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<MaterialClipData>.Enumerator enumerator2 = materials.GetEnumerator();
				try
				{
					MaterialClipData current2 = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!string.IsNullOrEmpty(current2.addressablePath))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator2.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
							case 2:
								((ALoader)(loader)).AddLoadTask<object>((string)(current2.addressablePath));
								break;
							default:
								current2 = enumerator2.Current;
								if (current2 != null)
								{
									num = 1;
									continue;
								}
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
