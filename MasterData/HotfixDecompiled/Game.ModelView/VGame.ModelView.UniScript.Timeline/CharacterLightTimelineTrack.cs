namespace VGame.ModelView.UniScript.Timeline
{
	[Game.Base.UniScript.CanvasCore.Design.Name("CharacterLight Timeline Track", 0)]
	[ViewScript]
	[ExecuteInEdit]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorGroup) })]
	[MemoryPackable(GenerateType.Object)]
	public class CharacterLightTimelineTrack : LightTimelineTrack, IMemoryPackable<CharacterLightTimelineTrack>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterLightTimelineTrackFormatter : MemoryPackFormatter<CharacterLightTimelineTrack>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterLightTimelineTrack value)
			{
				CharacterLightTimelineTrack.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterLightTimelineTrack value)
			{
				CharacterLightTimelineTrack.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bEnableColorCard")]
		[MemoryPackOrder(1)]
		public bool bEnableColorCard;

		internal bool bSym;

		internal CharMaterialController collector;

		internal float mirroredYaw;

		private CharMaterialController _colorCardController;

		private CharacterColorCardPreset _colorCardPreset;

		private CharMaterialGlobalController _colorCardScene;

		private float _colorCardStart;

		private float _colorCardLength;

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					TraceRt.ViewEnter((319607487));
					((Game.Base.UniScript.TL.ActionTrack)(this)).OnEnter();
					TraceRt.ViewExit();
					if (bEnableColorCard)
					{
						break;
					}
					return;
				case 0:
					((CharacterLightTimelineTrack)(this)).BindColorCard();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CharacterLightTimelineTrack)(this)).BindColorCard();
					return;
				}
				((TimelineTrack)(this)).OnReverseEnter();
				if (bEnableColorCard)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected unsafe override void OnUpdate(FP time, FP previousTime)
		{
			int num = 24;
			CharacterLightTimelineTrack characterLightTimelineTrack8 = default;
			CameraComponent cameraComponent = default;
			IViewMirrorSource viewMirrorSource = default;
			IActor actor = default;
			CharacterLightTimelineTrack characterLightTimelineTrack2 = default;
			ET.Scene scene2 = default;
			CharacterLightTimelineTrack characterLightTimelineTrack13 = default;
			int num6 = default;
			bool flag = default;
			CharacterLightTimelineTrack characterLightTimelineTrack6 = default;
			GameObject gameObject2 = default;
			IActor actor3 = default;
			CharacterLightTimelineTrack characterLightTimelineTrack4 = default;
			CharacterLightTimelineTrack characterLightTimelineTrack11 = default;
			object obj4 = default;
			CharacterLightTimelineTrack characterLightTimelineTrack3 = default;
			object obj2 = default;
			object obj5 = default;
			int num2 = default;
			while (true)
			{
				CharacterLightTimelineTrack characterLightTimelineTrack9;
				int num3;
				object obj6;
				int num5;
				CharacterLightTimelineTrack characterLightTimelineTrack5;
				object obj3;
				CharacterLightTimelineTrack characterLightTimelineTrack;
				object obj;
				CharacterLightTimelineTrack characterLightTimelineTrack12;
				switch (num)
				{
				case 17:
					characterLightTimelineTrack9 = characterLightTimelineTrack8;
					num3 = (((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke<Evt_DetermineIsOnRightSide, bool>((new Evt_DetermineIsOnRightSide
					{
						camSys = cameraComponent,
						UnitId = ((IViewMirrorSource)(viewMirrorSource)).ViewId
					})) ? 1 : 0);
					goto IL_04d2;
				case 7:
				{
					CharacterLightTimelineTrack characterLightTimelineTrack7 = characterLightTimelineTrack8;
					IActor actor4 = ((TimelineTrack)(this)).actor;
					if (actor4 == null)
					{
						actor = actor4;
						characterLightTimelineTrack2 = characterLightTimelineTrack7;
						num = 13;
					}
					else
					{
						actor = actor4;
						characterLightTimelineTrack2 = characterLightTimelineTrack7;
						num = 12;
					}
					break;
				}
				case 20:
					obj6 = ((Entity)(scene2)).GetComponent<CameraComponent>();
					goto IL_045c;
				case 10:
					num5 = 0;
					goto IL_0432;
				case 22:
					characterLightTimelineTrack13.bSym = (byte)num6 != 0;
					if (bSym != flag)
					{
						num = 9;
						break;
					}
					goto IL_0295;
				case 18:
					characterLightTimelineTrack5 = characterLightTimelineTrack6;
					obj3 = ((GameObject)(gameObject2)).GetComponentInChildren<CharMaterialController>();
					goto IL_0422;
				case 5:
				{
					bSym = (byte)(0) != 0;
					IActor actor2 = ((TimelineTrack)(this)).actor;
					if (actor2 == null)
					{
						actor3 = actor2;
						characterLightTimelineTrack4 = this;
						num = 8;
					}
					else
					{
						actor3 = actor2;
						characterLightTimelineTrack4 = this;
						num = 25;
					}
					break;
				}
				case 12:
					characterLightTimelineTrack = characterLightTimelineTrack2;
					obj = ((IActor)(actor)).Agent;
					goto IL_04a6;
				case 8:
					characterLightTimelineTrack5 = characterLightTimelineTrack4;
					obj3 = null;
					goto IL_0422;
				case 1:
					if ((UnityEngine.Object)(_colorCardController) != (UnityEngine.Object)(null))
					{
						num = 28;
						break;
					}
					return;
				case 11:
					characterLightTimelineTrack12 = characterLightTimelineTrack8;
					if (cameraComponent != null)
					{
						characterLightTimelineTrack8 = characterLightTimelineTrack12;
						num = 7;
						break;
					}
					goto IL_04c4;
				default:
					((TimelineTrack)(this)).OnUpdate((time), (previousTime));
					if (bChangeBybEnemy)
					{
						num = 19;
						break;
					}
					goto IL_009f;
				case 23:
					characterLightTimelineTrack11.collector = (CharMaterialController)obj4;
					goto IL_009f;
				case 2:
					num = ((!bSym) ? 10 : 6);
					break;
				case 9:
					collector.MainLightDir.y = 0f - collector.MainLightDir.y;
					goto IL_0295;
				case 21:
					characterLightTimelineTrack12 = characterLightTimelineTrack3;
					viewMirrorSource = obj2 as IViewMirrorSource;
					if (viewMirrorSource != null)
					{
						characterLightTimelineTrack8 = characterLightTimelineTrack12;
						num = 17;
						break;
					}
					goto IL_04c4;
				case 4:
					characterLightTimelineTrack9 = characterLightTimelineTrack8;
					num3 = 0;
					goto IL_04d2;
				case 15:
					obj6 = null;
					goto IL_045c;
				case 26:
					cameraComponent = (CameraComponent)obj5;
					characterLightTimelineTrack12 = this;
					if (bChangeBybEnemy)
					{
						characterLightTimelineTrack8 = characterLightTimelineTrack12;
						num = 11;
						break;
					}
					goto IL_04c4;
				case 6:
					num5 = ((collector.MainLightDir.y == mirroredYaw) ? 1 : 0);
					goto IL_0432;
				case 25:
				{
					CharacterLightTimelineTrack characterLightTimelineTrack10 = characterLightTimelineTrack4;
					GameObject gameObject = ((IActor)(actor3)).GameObject();
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						characterLightTimelineTrack6 = characterLightTimelineTrack10;
						num = 14;
					}
					else
					{
						gameObject2 = gameObject;
						characterLightTimelineTrack6 = characterLightTimelineTrack10;
						num = 18;
					}
					break;
				}
				case 28:
				{
					FP fP = (time) + (((TimelineTrack)(this)).startTime);
					float num4 = ((FP*)((nint)(&fP)))->AsFloat() - _colorCardStart;
					((CharMaterialController)(_colorCardController)).SetSkillColorCard((this), (CharacterColorCardPreset)(_colorCardPreset), (CharMaterialGlobalController)(_colorCardScene), (CharacterLightTimelineTrack.EvaluateColorCardWeight((CharacterColorCardPreset)(_colorCardPreset), (num4), (_colorCardLength))));
					return;
				}
				case 27:
					mirroredYaw = collector.MainLightDir.y;
					goto IL_01f2;
				case 3:
					if ((UnityEngine.Object)(collector) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01f2;
				case 16:
					if (bSym)
					{
						num = 27;
						break;
					}
					goto IL_01f2;
				case 13:
					characterLightTimelineTrack = characterLightTimelineTrack2;
					obj = null;
					goto IL_04a6;
				case 14:
					characterLightTimelineTrack5 = characterLightTimelineTrack6;
					obj3 = null;
					goto IL_0422;
				case 19:
					if ((UnityEngine.Object)(collector) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_009f;
				case 0:
					{
						flag = (byte)num2 != 0;
						ET.Scene scene = BattleViewActor.Scene;
						if (scene == null)
						{
							scene2 = scene;
							num = 15;
						}
						else
						{
							scene2 = scene;
							num = 20;
						}
						break;
					}
					IL_04a6:
					obj2 = obj;
					characterLightTimelineTrack3 = characterLightTimelineTrack;
					num = 21;
					break;
					IL_01f2:
					num = 1;
					break;
					IL_0422:
					obj4 = obj3;
					characterLightTimelineTrack11 = characterLightTimelineTrack5;
					num = 23;
					break;
					IL_04d2:
					num6 = num3;
					characterLightTimelineTrack13 = characterLightTimelineTrack9;
					num = 22;
					break;
					IL_0295:
					num = 16;
					break;
					IL_0432:
					num2 = num5;
					num = 0;
					break;
					IL_009f:
					num = 3;
					break;
					IL_04c4:
					characterLightTimelineTrack8 = characterLightTimelineTrack12;
					num = 4;
					break;
					IL_045c:
					obj5 = obj6;
					num = 26;
					break;
				}
			}
		}

		private unsafe void BindColorCard()
		{
			int num = 1;
			IActor actor2 = default;
			CharacterLightData characterLightData = default;
			object obj6 = default;
			GameObject gameObject = default;
			object obj8 = default;
			CharacterColorCardPreset characterColorCardPreset = default;
			object obj5 = default;
			CharMaterialController charMaterialController = default;
			object obj3 = default;
			FP fP = default;
			FP fP3 = default;
			while (true)
			{
				object obj7;
				object obj;
				object obj2;
				object obj4;
				switch (num)
				{
				case 3:
					obj7 = ((IActor)(actor2)).GameObject();
					goto IL_0165;
				case 0:
					obj = ((CharacterLightData)(characterLightData)).GetColorCardPreset();
					goto IL_018f;
				case 6:
					characterLightData = (CharacterLightData)obj6;
					if (!(UnityEngine.Object)(characterLightData) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_018f;
					}
					num = 0;
					break;
				case 5:
					gameObject = (GameObject)obj8;
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0173;
					}
					num = 4;
					break;
				default:
				{
					IActor actor = ((TimelineTrack)(this)).actor;
					if (actor == null)
					{
						actor2 = actor;
						num = 8;
					}
					else
					{
						actor2 = actor;
						num = 3;
					}
					break;
				}
				case 8:
					obj7 = null;
					goto IL_0165;
				case 7:
					characterColorCardPreset = (CharacterColorCardPreset)obj5;
					if (characterColorCardPreset == null)
					{
						return;
					}
					num = 11;
					break;
				case 2:
					obj4 = ((CharMaterialController)(charMaterialController)).ActiveBaseLightData;
					goto IL_0181;
				case 10:
					charMaterialController = (CharMaterialController)obj3;
					if (!(UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
					{
						obj4 = null;
						goto IL_0181;
					}
					num = 2;
					break;
				case 4:
					obj2 = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
					goto IL_0173;
				case 11:
					if (((CharacterLightTimelineTrack)(this)).TryGetClipSpan(out *(FP*)((UIntPtr)(&fP)), out *(FP*)((UIntPtr)(&fP3))))
					{
						num = 9;
						break;
					}
					return;
				case 9:
					{
						_colorCardController = charMaterialController;
						_colorCardPreset = characterColorCardPreset;
						_colorCardScene = ((CharacterLightTimelineTrack)(this)).FindSceneGlobalController();
						_colorCardStart = ((FP*)((nint)(&fP)))->AsFloat();
						FP fP2 = (fP3) - (fP);
						_colorCardLength = ((FP*)((nint)(&fP2)))->AsFloat();
						return;
					}
					IL_0173:
					obj3 = obj2;
					num = 10;
					break;
					IL_018f:
					obj5 = obj;
					num = 7;
					break;
					IL_0181:
					obj6 = obj4;
					num = 6;
					break;
					IL_0165:
					obj8 = obj7;
					num = 5;
					break;
				}
			}
		}

		private CharMaterialGlobalController FindSceneGlobalController()
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = DirectorLightTimelineTrack.GetSceneRoot((DirectorLightTimelineTrack)(null));
					if (!(UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((GameObject)(gameObject)).GetComponent<CharMaterialGlobalController>();
				}
				num = 0;
			}
		}

		private bool TryGetClipSpan(out FP spanStart, out FP spanEnd)
		{
			int num = 4;
			IActionClip actionClip2 = default;
			int num2 = default;
			List<IActionClip> list = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 10:
				{
					IActionClip actionClip4 = actionClip2;
					TraceRt.ViewEnter((227174208));
					FP fP2 = ((IActionClip)(actionClip4)).endTime;
					TraceRt.ViewExit();
					spanEnd = fP2;
					goto IL_01f7;
				}
				case 0:
				{
					IActionClip actionClip3 = actionClip2;
					TraceRt.ViewEnter((ExprUtility.Multiply((1354231265), (1253219463))));
					bool flag2 = ((Game.Base.UniScript.TL.IDirectable)(actionClip3)).isActive;
					TraceRt.ViewExit();
					if (flag2)
					{
						num = 5;
						break;
					}
					goto IL_01f7;
				}
				case 2:
					if (num2 < list.Count)
					{
						num = 8;
					}
					else
					{
						num = ((!flag) ? 1 : 3);
					}
					break;
				case 11:
					return (byte)(0) != 0;
				default:
					spanStart = FP.MaxValue;
					spanEnd = FP.MinValue;
					list = ((TimelineTrack)(this)).clips;
					num = ((list != null) ? 7 : 11);
					break;
				case 9:
					spanStart = ((IActionClip)(actionClip2)).startTime;
					goto IL_01eb;
				case 8:
					actionClip2 = list[num2];
					if (actionClip2 != null)
					{
						num = 0;
						break;
					}
					goto IL_01f7;
				case 3:
					return (spanEnd) > (spanStart);
				case 5:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if ((((IActionClip)(actionClip2)).startTime) < (spanStart))
					{
						num = 9;
						break;
					}
					goto IL_01eb;
				case 7:
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_00dc;
				case 6:
				{
					IActionClip actionClip = actionClip2;
					TraceRt.ViewEnter((277507065));
					FP fP = ((IActionClip)(actionClip)).endTime;
					TraceRt.ViewExit();
					if ((fP) > (spanEnd))
					{
						num = 10;
						break;
					}
					goto IL_01f7;
				}
				case 12:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00dc;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00dc:
					num = 2;
					break;
					IL_01eb:
					num = 6;
					break;
					IL_01f7:
					num = 12;
					break;
				}
			}
		}

		private static float EvaluateColorCardWeight(CharacterColorCardPreset preset, float t, float length)
		{
			float num2 = default;
						goto __obf_state_1076_default;
			__obf_state_1076_3:
				if (preset.fadeOut > 1913848805)
				{
					goto __obf_state_1076_2;
				}
				goto IL_0053;
			__obf_state_1076_default:
				if (!(t < 1913848805))
				{
					goto __obf_state_1076_5;
				}
				goto IL_00aa;
			__obf_state_1076_4:
				num2 = Mathf.Min((num2), (t / preset.fadeIn));
				goto IL_0041;
			__obf_state_1076_2:
				num2 = Mathf.Min((num2), ((length - t) / preset.fadeOut));
				goto IL_0053;
			__obf_state_1076_5:
				if (!(t > length))
				{
					goto __obf_state_1076_6;
				}
				goto IL_00aa;
			__obf_state_1076_6:
				num2 = 1908845755;
				if (preset.fadeIn > 1913848805)
				{
					goto __obf_state_1076_4;
				}
				goto IL_0041;
			__obf_state_1076_0:
				{
					return Mathf.SmoothStep((1913848805), (1908845755), (Mathf.Clamp01((num2))));
				}
			IL_00aa:
				return 1913848805;
			IL_0041:
				goto __obf_state_1076_3;
			IL_0053:
				goto __obf_state_1076_0;


		}

		private void ReleaseColorCard()
		{
						goto __obf_state_1077_default;
			__obf_state_1077_default:
				if ((UnityEngine.Object)(_colorCardController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1077_0;
				}
				goto IL_001a;
			__obf_state_1077_0:
				((CharMaterialController)(_colorCardController)).ReleaseSkillColorCard((this));
				goto IL_001a;
			__obf_state_1077_1:
				{
					_colorCardController = null;
					_colorCardPreset = null;
					_colorCardScene = null;
					return;
				}
			IL_001a:
				goto __obf_state_1077_1;


		}

		protected override void OnExit()
		{
						goto __obf_state_1078_default;
			__obf_state_1078_0:
				collector.MainLightDir.y = 0f - mirroredYaw;
				goto IL_00a2;
			__obf_state_1078_default:
				((CharacterLightTimelineTrack)(this)).ReleaseColorCard();
				if (bSym)
				{
					goto __obf_state_1078_3;
				}
				goto IL_00a2;
			__obf_state_1078_3:
				if ((UnityEngine.Object)(collector) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1078_2;
				}
				goto IL_00a2;
			__obf_state_1078_2:
				if (collector.MainLightDir.y == mirroredYaw)
				{
					goto __obf_state_1078_0;
				}
				goto IL_00a2;
			__obf_state_1078_4:
				{
					bSym = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					collector = null;
					TraceRt.ViewEnter((408270081));
					((Game.Base.UniScript.TL.ActionTrack)(this)).OnExit();
					TraceRt.ViewExit();
					return;
				}
			IL_00a2:
				goto __obf_state_1078_4;


		}

		protected override void OnReverse()
		{
						goto __obf_state_1079_default;
			__obf_state_1079_default:
				if (bSym)
				{
					goto __obf_state_1079_3;
				}
				goto IL_0056;
			__obf_state_1079_2:
				collector.MainLightDir.y = ExprUtility.Negate((mirroredYaw));
				goto IL_0056;
			__obf_state_1079_4:
				if (collector.MainLightDir.y == mirroredYaw)
				{
					goto __obf_state_1079_2;
				}
				goto IL_0056;
			__obf_state_1079_3:
				if ((UnityEngine.Object)(collector) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1079_4;
				}
				goto IL_0056;
			__obf_state_1079_0:
				{
					bSym = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					collector = null;
					((TimelineTrack)(this)).OnReverse();
					return;
				}
			IL_0056:
				goto __obf_state_1079_0;


		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_1080_default;
			__obf_state_1080_3:
				if (collector.MainLightDir.y == mirroredYaw)
				{
					goto __obf_state_1080_0;
				}
				goto IL_004c;
			__obf_state_1080_0:
				collector.MainLightDir.y = ExprUtility.Negate((mirroredYaw));
				goto IL_004c;
			__obf_state_1080_1:
				if ((UnityEngine.Object)(collector) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1080_3;
				}
				goto IL_004c;
			__obf_state_1080_default:
				((CharacterLightTimelineTrack)(this)).ReleaseColorCard();
				if (bSym)
				{
					goto __obf_state_1080_1;
				}
				goto IL_004c;
			__obf_state_1080_4:
				{
					bSym = (byte)(0) != 0;
					collector = null;
					TraceRt.ViewEnter((91936655));
					((Game.Base.UniScript.TL.ActionTrack)(this)).OnRootDestroyed();
					TraceRt.ViewExit();
					return;
				}
			IL_004c:
				goto __obf_state_1080_4;


		}

		static CharacterLightTimelineTrack()
		{
			CharacterLightTimelineTrack.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_1081_default;
			__obf_state_1081_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<Game.Base.UniScript.TL.ActionClip>>())
				{
					goto __obf_state_1081_2;
				}
				return;
			__obf_state_1081_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterLightTimelineTrack>())
				{
					goto __obf_state_1081_3;
				}
				goto IL_0045;
			__obf_state_1081_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterLightTimelineTrack[]>)(new ArrayFormatter<CharacterLightTimelineTrack>()));
				goto IL_0098;
			__obf_state_1081_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterLightTimelineTrack[]>())
				{
					goto __obf_state_1081_4;
				}
				goto IL_0098;
			__obf_state_1081_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterLightTimelineTrack>)(new CharacterLightTimelineTrackFormatter()));
				goto IL_0045;
			__obf_state_1081_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Game.Base.UniScript.TL.ActionClip>>)(new ListFormatter<Game.Base.UniScript.TL.ActionClip>()));
					return;
				}
			IL_0045:
				goto __obf_state_1081_0;
			IL_0098:
				goto __obf_state_1081_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterLightTimelineTrack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.bConditionTrigger, in value.bOnlyCheckOwner);
			writer.WriteString(value.evt);
			writer.WriteUnmanaged(in value.bEvtTrigger);
			writer.WritePackable(in value._condition);
			writer.WriteUnmanaged(in value._uid, in value._id);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._active, in value._isLocked);
			writer.WriteValue(in value._serializeActionClips);
			writer.WriteUnmanaged(in value.bChangeBybEnemy, in value.bEnableColorCard);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterLightTimelineTrack? value)
		{
			int num = 91;
			byte b = default;
			bool active = default;
			bool flag4 = default;
			bool flag5 = default;
			bool flag6 = default;
			ConditionList conditionList = default;
			int uid = default;
			int id = default;
			bool flag2 = default;
			List<Game.Base.UniScript.TL.ActionClip> serializeActionClips = default;
			bool flag = default;
			bool flag3 = default;
			string text = default;
			string text2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					value.evt = text;
					goto IL_0ce2;
				case 29:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0939;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 71;
						break;
					}
					goto IL_0bb4;
				case 61:
					value.bConditionTrigger = flag4;
					goto IL_08b7;
				case 0:
					if ((12) <= b)
					{
						num = 24;
						break;
					}
					goto IL_02b6;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != (1))
					{
						num = 90;
						break;
					}
					goto IL_0bb4;
				case 67:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_08de;
				case 49:
					value.evt = text;
					goto IL_0d69;
				case 18:
					value._active = active;
					goto IL_0b0f;
				case 25:
					value.bConditionTrigger = flag4;
					value.bOnlyCheckOwner = flag5;
					value.evt = text;
					value.bEvtTrigger = flag6;
					value._condition = conditionList;
					value._uid = uid;
					value._id = id;
					value._name = text2;
					value._active = active;
					value._isLocked = flag2;
					value._serializeActionClips = serializeActionClips;
					value.bChangeBybEnemy = flag;
					value.bEnableColorCard = flag3;
					return;
				case 5:
					value.bEvtTrigger = flag6;
					goto IL_0a52;
				case 13:
					flag4 = value.bConditionTrigger;
					flag5 = value.bOnlyCheckOwner;
					text = value.evt;
					flag6 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag2 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag = value.bChangeBybEnemy;
					flag3 = value.bEnableColorCard;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					goto IL_0992;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 88;
						break;
					}
					goto IL_0bb4;
				case 12:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07b7;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0bb4;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 84;
						break;
					}
					goto IL_0bb4;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					goto IL_0bb4;
				case 83:
					if ((1) <= b)
					{
						num = 60;
						break;
					}
					goto IL_0830;
				case 87:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterLightTimelineTrack)), ((b2)), ((b)));
					return;
				case 66:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0d69;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 72;
						break;
					}
					goto IL_0bb4;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 13)
					{
					}
					goto IL_0bb4;
				case 65:
					value._serializeActionClips = serializeActionClips;
					goto IL_0ed3;
				case 11:
					value._id = id;
					goto IL_07b7;
				case 40:
					value.bOnlyCheckOwner = flag5;
					goto IL_0a05;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					conditionList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&uid)), out *(int*)((UIntPtr)(&id)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&active)), out *(bool*)((UIntPtr)(&flag2)));
					serializeActionClips = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<Game.Base.UniScript.TL.ActionClip>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag3)));
					goto IL_0aa3;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_0bb4;
				case 33:
					if (2 <= b)
					{
						num = 89;
						break;
					}
					goto IL_02f4;
				case 59:
					if (7 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0dbc;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 70;
						break;
					}
					goto IL_0bb4;
				case 9:
					value._isLocked = flag2;
					goto IL_099e;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					_ = 13;
					goto IL_0bb4;
				case 44:
					value._serializeActionClips = serializeActionClips;
					goto IL_07fa;
				case 80:
					num = ((value != null) ? 51 : 41);
					break;
				case 17:
					value = null;
					return;
				case 50:
					if (8 <= b)
					{
						num = 73;
						break;
					}
					goto IL_08ab;
				case 32:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_07fa;
				case 56:
					value.bEvtTrigger = flag6;
					goto IL_07ab;
				case 26:
					b2 = (byte)num2;
					num = ((b != b2) ? 77 : 14);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 79;
						break;
					}
					goto IL_0bb4;
				case 77:
					num = ((b <= b2) ? 80 : 87);
					break;
				case 89:
					value.bOnlyCheckOwner = flag5;
					goto IL_02f4;
				case 10:
					value._isLocked = flag2;
					goto IL_0ba8;
				case 20:
					value._active = active;
					goto IL_0574;
				case 70:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_0bb4;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&active)));
					if (b != 9)
					{
						num = 48;
						break;
					}
					goto IL_0bb4;
				case 46:
					value._uid = uid;
					goto IL_071e;
				case 55:
					if (value != null)
					{
						goto IL_0992;
					}
					goto IL_0aa3;
				case 62:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 65;
						break;
					}
					goto IL_0ed3;
				case 86:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a52;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0bb4;
				case 31:
					value._name = text2;
					goto IL_0679;
				case 58:
					value = new CharacterLightTimelineTrack();
					num = (MemoryPackSerializer.release ? 83 : 78);
					break;
				case 54:
					if (13 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
						num = 42;
						break;
					}
					goto IL_0bb4;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0bb4;
				case 64:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					goto IL_071e;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0bb4;
				case 36:
					if (5 <= b)
					{
						num = 75;
						break;
					}
					goto IL_05ba;
				case 7:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_0889;
				case 28:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0ce2;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0bb4;
				case 3:
					value.bEnableColorCard = flag3;
					return;
				case 8:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0679;
				case 14:
					num = ((value != null) ? 13 : 30);
					break;
				case 24:
					value.bChangeBybEnemy = flag;
					goto IL_02b6;
				case 51:
					flag4 = value.bConditionTrigger;
					flag5 = value.bOnlyCheckOwner;
					text = value.evt;
					flag6 = value.bEvtTrigger;
					conditionList = value._condition;
					uid = value._uid;
					id = value._id;
					text2 = value._name;
					active = value._active;
					flag2 = value._isLocked;
					serializeActionClips = value._serializeActionClips;
					flag = value.bChangeBybEnemy;
					flag3 = value.bEnableColorCard;
					goto IL_09fa;
				case 15:
					if (13 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 73:
					value._name = text2;
					goto IL_08ab;
				case 78:
					if ((1) <= b)
					{
						num = 61;
						break;
					}
					goto IL_08b7;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 76;
						break;
					}
					goto IL_0bb4;
				case 21:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a05;
				case 75:
					value._condition = conditionList;
					goto IL_05ba;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 26;
					}
					else
					{
						num = 17;
					}
					break;
				case 27:
					if (10 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0ba8;
				case 45:
					if (9 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0574;
				case 85:
					value._id = id;
					goto IL_0dbc;
				case 22:
					if (10 <= b)
					{
						num = 9;
						break;
					}
					goto IL_099e;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0bb4;
				case 41:
					flag4 = (byte)(0) != 0;
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					flag6 = (byte)(0) != 0;
					conditionList = null;
					uid = ExprUtility.Multiply((-1691519837), (0));
					id = 0;
					text2 = null;
					active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					serializeActionClips = null;
					flag = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					goto IL_09fa;
				case 53:
					value._condition = conditionList;
					goto IL_0939;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 5)
					{
						num = 81;
						break;
					}
					goto IL_0bb4;
				case 6:
					value.bEnableColorCard = flag3;
					return;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 37;
						break;
					}
					goto IL_0bb4;
				case 74:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_07ab;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<Game.Base.UniScript.TL.ActionClip>?*)((UIntPtr)(&serializeActionClips)));
					if (b != 11)
					{
						num = 19;
						break;
					}
					goto IL_0bb4;
				case 60:
					value.bConditionTrigger = flag4;
					goto IL_0830;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_0bb4;
				case 47:
					if (9 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0b0f;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 68;
						break;
					}
					goto IL_0bb4;
				case 38:
					value.bChangeBybEnemy = flag;
					goto IL_0889;
				case 63:
					{
						value._uid = uid;
						goto IL_08de;
					}
					IL_07fa:
					num = 7;
					break;
					IL_099e:
					num = 62;
					break;
					IL_08de:
					num = 12;
					break;
					IL_0dbc:
					num = 50;
					break;
					IL_02f4:
					num = 28;
					break;
					IL_0aa3:
					num = 58;
					break;
					IL_0ce2:
					num = 74;
					break;
					IL_0a05:
					num = 66;
					break;
					IL_09fa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 52 : 82);
						break;
					}
					goto IL_0bb4;
					IL_0ed3:
					num = 0;
					break;
					IL_0939:
					num = 64;
					break;
					IL_02b6:
					num = 54;
					break;
					IL_0889:
					num = 15;
					break;
					IL_0830:
					num = 21;
					break;
					IL_05ba:
					num = 67;
					break;
					IL_08b7:
					num = 33;
					break;
					IL_0679:
					num = 45;
					break;
					IL_07b7:
					num = 8;
					break;
					IL_071e:
					num = 59;
					break;
					IL_0bb4:
					num = 55;
					break;
					IL_0574:
					num = 22;
					break;
					IL_0ba8:
					num = 32;
					break;
					IL_0992:
					num = 25;
					break;
					IL_0a52:
					num = 29;
					break;
					IL_07ab:
					num = 36;
					break;
					IL_0b0f:
					num = 27;
					break;
					IL_08ab:
					num = 47;
					break;
					IL_0d69:
					num = 86;
					break;
				}
			}
		}
	}
}
