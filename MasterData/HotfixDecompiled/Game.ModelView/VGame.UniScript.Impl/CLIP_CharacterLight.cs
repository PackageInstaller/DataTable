namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(CharacterLightTimelineTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.CanvasCore.Design.Name("角色光照参数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("角色光照参数", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("灯光")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_CharacterLight : KeyableActionClip, IMemoryPackable<CLIP_CharacterLight>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_CharacterLightFormatter : MemoryPackFormatter<CLIP_CharacterLight>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CharacterLight value)
			{
				CLIP_CharacterLight.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CharacterLight value)
			{
				CLIP_CharacterLight.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(ExprUtility.Xor((-2097817526), (-2097817525)));

		[fsSerializeAs("useMaterialOutlineColor")]
		[MemoryPackOrder(5)]
		[Tooltip("勾选后片段期间不套用灯光数据里的描边颜色覆盖，描边退回 shader 上设置的颜色；角色脚本面板上的 Mesh 描边覆盖和本片段 K 的描边颜色照常生效。片段结束后恢复。")]
		public bool useMaterialOutlineColor;

		[fsSerializeAs("outlineColorMeshes")]
		[MemoryPackOrder(1)]
		[Tooltip("每个 Mesh 单独 K 描边颜色。选中 Mesh 后点材质 ID，颜色轨道出现在该 Mesh 下面。One 金属，Two 皮革，Three 塑料，Four 布料，Five 皮肤。LOD0/LOD1 同名合并为一项。")]
		public List<string> outlineColorMeshes = new List<string>();

		[fsSerializeAs("outlineColorChannels")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public List<int> outlineColorChannels = new List<int>();

		[fsSerializeAs("overlayIgnoreMeshes")]
		[MemoryPackOrder(3)]
		[Tooltip("每个 Mesh 单独 K 忽略开关：关闭时正常受主光颜色和明暗叠加色影响，开启时完全忽略，只在关键帧处切换 片段内覆盖角色脚本里的同名配置，片段结束后恢复LOD0/LOD1同名合并为一项")]
		public List<string> overlayIgnoreMeshes = new List<string>();

		[fsSerializeAs("overlayIgnoreChannels")]
		[MemoryPackOrder(4)]
		[HideInInspector]
		public List<int> overlayIgnoreChannels = new List<int>();

		[NonSerialized]
		private CharMaterialController _outlineColorController;

		[NonSerialized]
		private readonly List<SkillOutlineColorBinding> _outlineBindings = new List<SkillOutlineColorBinding>(4);

		[NonSerialized]
		private CharMaterialController _outlineSuppressController;

		[NonSerialized]
		private CharMaterialController _overlayIgnoreController;

		[NonSerialized]
		private readonly List<SkillOverlayIgnoreBinding> _overlayIgnoreBindings = new List<SkillOverlayIgnoreBinding>(4);

		[NonSerialized]
		private CharMaterialController _faceOverlayController;

		[NonSerialized]
		private CharMaterialController _shadowColorController;

		public override FP length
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

		public override object animatedParametersTarget
		{
			get
			{
				int num = 1;
				CharMaterialController charMaterialController = default;
				while (true)
				{
					switch (num)
					{
					default:
						charMaterialController = ((CLIP_CharacterLight)(this)).ResolveController();
						num = ((!(UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null)) ? 2 : 0);
						break;
					case 0:
						Log.Info((string)("CLIP_CharacterLight: animatedParametersTarget is null"));
						return null;
					case 2:
						return ((UnityEngine.Component)(charMaterialController)).gameObject;
					}
				}
			}
		}

		private CharMaterialController ResolveController()
		{
			int num = 2;
			IActor actor = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return null;
				default:
				{
					IActor actor2 = ((Game.Base.UniScript.TL.ActionClip)(this)).actor;
					if (actor2 == null)
					{
						actor = actor2;
						num = 4;
					}
					else
					{
						actor = actor2;
						num = 3;
					}
					break;
				}
				case 1:
					return null;
				case 3:
				{
					GameObject gameObject2 = ((IActor)(actor)).GameObject();
					if ((object)gameObject2 == null)
					{
						gameObject = gameObject2;
						num = 1;
					}
					else
					{
						gameObject = gameObject2;
						num = 0;
					}
					break;
				}
				case 0:
					return ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
				}
			}
		}

		public override void OnEnter()
		{
			int num = 3;
			CharMaterialController charMaterialController = default;
			CharacterLightTimelineTrack characterLightTimelineTrack = default;
			object obj = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num2;
				switch (num)
				{
				case 0:
					charMaterialController.MainLightDir.y = characterLightTimelineTrack.mirroredYaw;
					goto IL_0104;
				default:
					characterLightTimelineTrack = ((Game.Base.UniScript.TL.ActionClip)(this)).parent as CharacterLightTimelineTrack;
					obj = characterLightTimelineTrack?.collector;
					num = 9;
					break;
				case 4:
					if (characterLightTimelineTrack.bSym)
					{
						num = 1;
						break;
					}
					goto IL_00f9;
				case 7:
					num4 = num5;
					charMaterialController.MainLightDir.y = 0f - characterLightTimelineTrack.mirroredYaw;
					goto IL_0174;
				case 6:
				{
					int num6 = num5;
					((CLIP_CharacterLight)(this)).ApplyFaceOverlayLayer((((byte)(1))) != 0);
					((CLIP_CharacterLight)(this)).SeedShadowColorLayer();
					((KeyableActionClip)(this)).OnEnter();
					if (num6 != 0)
					{
						num = 0;
						break;
					}
					goto IL_0104;
				}
				case 8:
					num4 = num3;
					if (num4 != 0)
					{
						num5 = num4;
						num = 7;
						break;
					}
					goto IL_0174;
				case 2:
					num2 = 0;
					goto IL_015a;
				case 9:
					charMaterialController = (CharMaterialController)obj;
					if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00f9;
				case 1:
					num2 = ((charMaterialController.MainLightDir.y == characterLightTimelineTrack.mirroredYaw) ? 1 : 0);
					goto IL_015a;
				case 5:
					{
						((CLIP_CharacterLight)(this)).ApplyOutlineColorLayer();
						((CLIP_CharacterLight)(this)).ApplyOutlineTemplateSuppress();
						((CLIP_CharacterLight)(this)).ApplyOverlayIgnoreLayer();
						((CLIP_CharacterLight)(this)).ApplyShadowColorLayer();
						return;
					}
					IL_00f9:
					num = 2;
					break;
					IL_015a:
					num3 = num2;
					num = 8;
					break;
					IL_0174:
					num5 = num4;
					num = 6;
					break;
					IL_0104:
					num = 5;
					break;
				}
			}
		}

		protected override void OnReverseEnter()
		{
			((Game.Base.UniScript.TL.ActionClip)(this)).OnReverseEnter();
			((CLIP_CharacterLight)(this)).ApplyOutlineColorLayer();
			((CLIP_CharacterLight)(this)).ApplyOutlineTemplateSuppress();
			((CLIP_CharacterLight)(this)).ApplyOverlayIgnoreLayer();
			((CLIP_CharacterLight)(this)).ApplyFaceOverlayLayer((((byte)(0))) != 0);
			((CLIP_CharacterLight)(this)).ApplyShadowColorLayer();
		}

		public override void OnUpdate(FP time, FP previousTime)
		{
			CharMaterialController charMaterialController = default;
			CharacterLightTimelineTrack characterLightTimelineTrack = default;
			object obj = default;
						goto __obf_state_818_default;
			__obf_state_818_0:
				if (charMaterialController.MainLightDir.y == characterLightTimelineTrack.mirroredYaw)
				{
					goto __obf_state_818_7;
				}
				goto IL_00d3;
			__obf_state_818_5:
				((KeyableActionClip)(this)).OnUpdate((time), (previousTime));
				if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_818_3;
				}
				return;
			__obf_state_818_1:
				charMaterialController.MainLightDir.y = ExprUtility.Negate((charMaterialController.MainLightDir.y));
				characterLightTimelineTrack.mirroredYaw = charMaterialController.MainLightDir.y;
				return;
			__obf_state_818_3:
				if (characterLightTimelineTrack.bSym)
				{
					goto __obf_state_818_1;
				}
				return;
			__obf_state_818_7:
				charMaterialController.MainLightDir.y = 0f - characterLightTimelineTrack.mirroredYaw;
				goto IL_00d3;
			__obf_state_818_4:
				charMaterialController = (CharMaterialController)obj;
				if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_818_6;
				}
				goto IL_00d3;
			__obf_state_818_6:
				if (characterLightTimelineTrack.bSym)
				{
					goto __obf_state_818_0;
				}
				goto IL_00d3;
			__obf_state_818_default:
				{
					characterLightTimelineTrack = ((Game.Base.UniScript.TL.ActionClip)(this)).parent as CharacterLightTimelineTrack;
					obj = characterLightTimelineTrack?.collector;
					goto __obf_state_818_4;
				}
			IL_00d3:
				goto __obf_state_818_5;


		}

		protected override void OnExit()
		{
			((CLIP_CharacterLight)(this)).ClearOutlineColorLayer();
			((CLIP_CharacterLight)(this)).ClearOutlineTemplateSuppress();
			((CLIP_CharacterLight)(this)).ClearOverlayIgnoreLayer();
			((CLIP_CharacterLight)(this)).ClearFaceOverlayLayer();
			((CLIP_CharacterLight)(this)).ClearShadowColorLayer();
			((Game.Base.UniScript.TL.ActionClip)(this)).OnExit();
		}

		protected override void OnReverse()
		{
			((CLIP_CharacterLight)(this)).ClearOutlineColorLayer();
			((CLIP_CharacterLight)(this)).ClearOutlineTemplateSuppress();
			((CLIP_CharacterLight)(this)).ClearOverlayIgnoreLayer();
			((CLIP_CharacterLight)(this)).ClearFaceOverlayLayer();
			((CLIP_CharacterLight)(this)).ClearShadowColorLayer();
			((Game.Base.UniScript.TL.ActionClip)(this)).OnReverse();
		}

		protected override void OnRootDestroyed()
		{
			((CLIP_CharacterLight)(this)).ClearOutlineColorLayer();
			((CLIP_CharacterLight)(this)).ClearOutlineTemplateSuppress();
			((CLIP_CharacterLight)(this)).ClearOverlayIgnoreLayer();
			((CLIP_CharacterLight)(this)).ClearFaceOverlayLayer();
			((CLIP_CharacterLight)(this)).ClearShadowColorLayer();
			((Game.Base.UniScript.TL.ActionClip)(this)).OnRootDestroyed();
		}

		private void ApplyOutlineColorLayer()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					CharMaterialController outlineColorController = _outlineColorController;
					TraceRt.ViewEnter((201997146));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(outlineColorController)).SetSkillOutlineColorLayer((num2), (List<SkillOutlineColorBinding>)(_outlineBindings));
					return;
				}
				default:
					((CLIP_CharacterLight)(this)).RebuildOutlineBindings();
					num = ((_outlineBindings.Count == 0) ? 0 : 4);
					break;
				case 2:
					_outlineColorController = ((CLIP_CharacterLight)(this)).ResolveController();
					goto IL_0026;
				case 4:
					if ((UnityEngine.Object)(_outlineColorController) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 3:
					if ((UnityEngine.Object)(_outlineColorController) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					{
						((CLIP_CharacterLight)(this)).ClearOutlineColorLayer();
						return;
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}

		private void ClearOutlineColorLayer()
		{
						goto __obf_state_819_default;
			__obf_state_819_2:
				{
					CharMaterialController outlineColorController = _outlineColorController;
					TraceRt.ViewEnter((ExprUtility.Add((-1171227291), (1523966861))));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(outlineColorController)).ClearSkillOutlineColorLayer((num2));
					goto IL_001a;
				}
			__obf_state_819_default:
				if ((UnityEngine.Object)(_outlineColorController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_819_2;
				}
				goto IL_001a;
			__obf_state_819_1:
				{
					_outlineColorController = null;
					return;
				}
			IL_001a:
				goto __obf_state_819_1;


		}

		private void ApplyOutlineTemplateSuppress()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(_outlineSuppressController) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					_outlineSuppressController = ((CLIP_CharacterLight)(this)).ResolveController();
					break;
				case 5:
					if ((UnityEngine.Object)(_outlineSuppressController) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					((CLIP_CharacterLight)(this)).ClearOutlineTemplateSuppress();
					return;
				default:
					num = ((!useMaterialOutlineColor) ? 1 : 5);
					continue;
				case 0:
				{
					CharMaterialController outlineSuppressController = _outlineSuppressController;
					TraceRt.ViewEnter((131162155));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(outlineSuppressController)).SuppressOutlineColorTemplateLayer((num2));
					return;
				}
				}
				num = 4;
			}
		}

		private void ClearOutlineTemplateSuppress()
		{
						goto __obf_state_820_default;
			__obf_state_820_default:
				if ((UnityEngine.Object)(_outlineSuppressController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_820_2;
				}
				goto IL_007b;
			__obf_state_820_2:
				{
					CharMaterialController outlineSuppressController = _outlineSuppressController;
					TraceRt.ViewEnter((0x7D7A7DA1 ^ 1836118639));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(outlineSuppressController)).ReleaseOutlineColorTemplateLayer((num2));
					goto IL_007b;
				}
			__obf_state_820_0:
				{
					_outlineSuppressController = null;
					return;
				}
			IL_007b:
				goto __obf_state_820_0;


		}

		private void RebuildOutlineBindings()
		{
			int num4 = default;
			int num3 = default;
			int num6 = default;
			int num7 = default;
			int num5 = default;
			int num2 = default;
						goto __obf_state_821_default;
			__obf_state_821_12:
				if (outlineColorMeshes.Count == 0)
				{
					goto IL_00bd;
				}
				goto __obf_state_821_5;
			__obf_state_821_9:
				if (outlineColorMeshes == null)
				{
					return;
				}
				goto __obf_state_821_13;
			__obf_state_821_10:
				if (num4 >= outlineColorMeshes.Count)
				{
					goto IL_01e4;
				}
				goto __obf_state_821_7;
			__obf_state_821_14:
				if (!string.IsNullOrEmpty(outlineColorMeshes[num3]))
				{
					goto __obf_state_821_11;
				}
				goto IL_0057;
			__obf_state_821_2:
				_outlineBindings.Add(new SkillOutlineColorBinding(outlineColorMeshes[num3], num6, num7));
				goto IL_0057;
			__obf_state_821_13:
				if (outlineColorChannels == null)
				{
					return;
				}
				goto __obf_state_821_15;
			__obf_state_821_6:
				_outlineBindings.Add(new SkillOutlineColorBinding(outlineColorMeshes[num4], -1, num5));
				goto IL_0073;
			__obf_state_821_5:
				num4 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0060;
			__obf_state_821_default:
				_outlineBindings.Clear();
				num5 = ((CLIP_CharacterLight)(this)).GetOutlineSlotMask((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-1));
				if (num5 != 0)
				{
					goto __obf_state_821_3;
				}
				goto IL_01e4;
			__obf_state_821_4:
				num4 = ExprUtility.Add((num4), (1));
				goto IL_0060;
			__obf_state_821_11:
				num6 = outlineColorChannels[num3];
				num7 = ((CLIP_CharacterLight)(this)).GetOutlineSlotMask((((byte)(0))) != 0, (num6));
				if (num7 != 0)
				{
					goto __obf_state_821_2;
				}
				goto IL_0057;
			__obf_state_821_1:
				num3 = ExprUtility.Add((num3), (1));
				goto IL_008e;
			__obf_state_821_16:
				_outlineBindings.Add(new SkillOutlineColorBinding(null, -1, num5));
				goto IL_01e4;
			__obf_state_821_7:
				if (!string.IsNullOrEmpty(outlineColorMeshes[num4]))
				{
					goto __obf_state_821_6;
				}
				goto IL_0073;
			__obf_state_821_0:
				if (num3 < num2)
				{
					goto __obf_state_821_14;
				}
				return;
			__obf_state_821_15:
				num2 = Math.Min(outlineColorMeshes.Count, outlineColorChannels.Count);
				num3 = 0;
				goto IL_008e;
			__obf_state_821_3:
				{
					if (outlineColorMeshes != null)
					{
						goto __obf_state_821_12;
					}
					goto IL_00bd;
				}
			IL_00bd:
				goto __obf_state_821_16;
			IL_0057:
				goto __obf_state_821_1;
			IL_008e:
				goto __obf_state_821_0;
			IL_01e4:
				goto __obf_state_821_9;
			IL_0060:
				goto __obf_state_821_10;
			IL_0073:
				goto __obf_state_821_4;


		}

		private unsafe int GetOutlineSlotMask(bool legacy, int channel)
		{
			int num = 10;
			VGame.ModelView.UniScript.Timeline.AnimatedParameter animatedParameter = default;
			List<VGame.ModelView.UniScript.Timeline.AnimatedParameter> list = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					animatedParameter = list[num3];
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).enabled)
					{
						num = 6;
						break;
					}
					goto IL_00d8;
				default:
					num = (((KeyableActionClip)(this)).hasParameters ? 5 : 9);
					break;
				case 1:
					num3 += 1;
					goto IL_0121;
				case 5:
					num2 = 0;
					list = ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters;
					num3 = 0;
					goto IL_0121;
				case 7:
					if (num5 == channel)
					{
						goto IL_00c0;
					}
					goto IL_00d8;
				case 8:
					if (num3 < list.Count)
					{
						num = 2;
						break;
					}
					return num2;
				case 0:
					if (num5 < ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_00c0;
					}
					goto IL_00d8;
				case 9:
					return 0;
				case 4:
					if (CharMaterialController.TryParseSkillOutlineColorParameter((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).parameterName), out *(int*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&num4))))
					{
						num = (legacy ? 0 : 7);
						break;
					}
					goto IL_00d8;
				case 3:
					num2 = ExprUtility.Or((num2), (ExprUtility.ShiftLeft((ExprUtility.Xor((-2097817526), (-2097817525))), (num4 & ExprUtility.Add((-883016648), (883016679))))));
					goto IL_00d8;
				case 6:
					{
						if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).HasAnyKey())
						{
							num = 4;
							break;
						}
						goto IL_00d8;
					}
					IL_0121:
					num = 8;
					break;
					IL_00d8:
					num = 1;
					break;
					IL_00c0:
					num = 3;
					break;
				}
			}
		}

		private void ApplyOverlayIgnoreLayer()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(_overlayIgnoreController) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00fc;
				case 4:
					if ((UnityEngine.Object)(_overlayIgnoreController) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					((CLIP_CharacterLight)(this)).ClearOverlayIgnoreLayer();
					return;
				default:
					((CLIP_CharacterLight)(this)).RebuildOverlayIgnoreBindings();
					num = ((_overlayIgnoreBindings.Count != 0) ? 2 : 1);
					break;
				case 0:
				{
					CharMaterialController overlayIgnoreController = _overlayIgnoreController;
					TraceRt.ViewEnter((496901801));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(overlayIgnoreController)).SetSkillOverlayIgnoreLayer((num2), (List<SkillOverlayIgnoreBinding>)(_overlayIgnoreBindings));
					return;
				}
				case 3:
					{
						_overlayIgnoreController = ((CLIP_CharacterLight)(this)).ResolveController();
						goto IL_00fc;
					}
					IL_00fc:
					num = 4;
					break;
				}
			}
		}

		private void ClearOverlayIgnoreLayer()
		{
						goto __obf_state_822_default;
			__obf_state_822_0:
				{
					CharMaterialController overlayIgnoreController = _overlayIgnoreController;
					TraceRt.ViewEnter((43959663));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(overlayIgnoreController)).ClearSkillOverlayIgnoreLayer((num2));
					goto IL_0058;
				}
			__obf_state_822_default:
				if ((UnityEngine.Object)(_overlayIgnoreController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_822_0;
				}
				goto IL_0058;
			__obf_state_822_1:
				{
					_overlayIgnoreController = null;
					return;
				}
			IL_0058:
				goto __obf_state_822_1;


		}

		private void RebuildOverlayIgnoreBindings()
		{
			VGame.ModelView.UniScript.Timeline.AnimatedParameter animatedParameter = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_823_default;
			__obf_state_823_4:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).enabled)
				{
					goto __obf_state_823_6;
				}
				goto IL_0145;
			__obf_state_823_5:
				animatedParameter = ((CLIP_CharacterLight)(this)).FindOverlayIgnoreParameter((overlayIgnoreChannels[num2]));
				if (animatedParameter != null)
				{
					goto __obf_state_823_4;
				}
				goto IL_0145;
			__obf_state_823_7:
				if (!string.IsNullOrEmpty(overlayIgnoreMeshes[num2]))
				{
					goto __obf_state_823_5;
				}
				goto IL_0145;
			__obf_state_823_2:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_015a;
			__obf_state_823_8:
				if (overlayIgnoreMeshes != null)
				{
					goto __obf_state_823_1;
				}
				return;
			__obf_state_823_0:
				num3 = Math.Min(overlayIgnoreMeshes.Count, overlayIgnoreChannels.Count);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_015a;
			__obf_state_823_10:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_823_7;
			__obf_state_823_1:
				if (overlayIgnoreChannels != null)
				{
					goto __obf_state_823_0;
				}
				return;
			__obf_state_823_3:
				_overlayIgnoreBindings.Add(new SkillOverlayIgnoreBinding(overlayIgnoreMeshes[num2], overlayIgnoreChannels[num2]));
				goto IL_0145;
			__obf_state_823_6:
				if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).HasAnyKey())
				{
					goto __obf_state_823_3;
				}
				goto IL_0145;
			__obf_state_823_default:
				{
					_overlayIgnoreBindings.Clear();
					if (((KeyableActionClip)(this)).hasParameters)
					{
						goto __obf_state_823_8;
					}
					return;
				}
			IL_015a:
				goto __obf_state_823_10;
			IL_0145:
				goto __obf_state_823_2;


		}

		private VGame.ModelView.UniScript.Timeline.AnimatedParameter FindOverlayIgnoreParameter(int channel)
		{
			int num = 3;
			List<VGame.ModelView.UniScript.Timeline.AnimatedParameter> list = default;
			int num2 = default;
			string b = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (string.Equals(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(list[num2])).parameterName, b, (StringComparison)(4)) ? 2 : 0);
					break;
				case 4:
					b = CharMaterialController.GetSkillOverlayIgnoreMemberPath((channel));
					list = ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters;
					num2 = 0;
					goto IL_0052;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0052;
				case 2:
					return list[num2];
				case 1:
					if (num2 < list.Count)
					{
						num = 5;
						break;
					}
					return null;
				default:
					{
						if (!((KeyableActionClip)(this)).hasParameters)
						{
							return null;
						}
						num = 4;
						break;
					}
					IL_0052:
					num = 1;
					break;
				}
			}
		}

		private void ApplyFaceOverlayLayer(bool seed = false)
		{
			int num = 0;
			bool flag2 = default;
			bool flag = default;
			bool flag3 = default;
			bool flag4 = default;
			VGame.ModelView.UniScript.Timeline.AnimatedParameter current = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag2 = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)(0) != 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (((KeyableActionClip)(this)).hasParameters)
					{
						goto IL_0018;
					}
					break;
				case 1:
				{
					List<VGame.ModelView.UniScript.Timeline.AnimatedParameter>.Enumerator enumerator = ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0208:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 5:
									_faceOverlayController = ((CLIP_CharacterLight)(this)).ResolveController();
									goto IL_0214;
								default:
									current = enumerator.Current;
									if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(current)).enabled)
									{
										num = 4;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00a3;
									}
									num = 12;
									continue;
								case 13:
									num = ((text == "skillFaceLight.isOverride") ? 8 : 9);
									continue;
								case 7:
									if (!(UnityEngine.Object)(_faceOverlayController) == (UnityEngine.Object)(null))
									{
										if (seed)
										{
											num = 11;
											continue;
										}
										break;
									}
									return;
								case 1:
									flag4 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto IL_0260;
								case 14:
									flag3 = (byte)(1) != 0;
									goto IL_0260;
								case 10:
									flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									goto IL_0260;
								case 2:
									if (!(text == "skillFaceShadow.isOverride"))
									{
										break;
									}
									num = 1;
									continue;
								case 9:
									num = ((text == "skillFaceShadow.value") ? 14 : 2);
									continue;
								case 4:
									if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(current)).HasAnyKey())
									{
										num = 6;
										continue;
									}
									break;
								case 6:
									text = ((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(current)).parameterName;
									num = ((!(text == "skillFaceLight.value")) ? 13 : 10);
									continue;
								case 8:
									flag = (byte)(1) != 0;
									goto IL_0260;
								case 11:
									((CharMaterialController)(_faceOverlayController)).SeedSkillFaceOverlay((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(current)).parameterName));
									break;
								case 0:
									{
										if ((UnityEngine.Object)(_faceOverlayController) == (UnityEngine.Object)(null))
										{
											num = 5;
											continue;
										}
										goto IL_0214;
									}
									IL_0260:
									num = 0;
									continue;
									IL_0214:
									num = 7;
									continue;
								}
								goto IL_0208;
								continue;
								end_IL_00a3:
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
					break;
				}
				}
				break;
				IL_0018:
				num = 1;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_faceOverlayController) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					CharMaterialController faceOverlayController = _faceOverlayController;
					TraceRt.ViewEnter((464294964));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(faceOverlayController)).SetSkillFaceOverlayLayer((num2), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0, ((flag4 ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		private void ClearFaceOverlayLayer()
		{
						goto __obf_state_824_default;
			__obf_state_824_default:
				if ((UnityEngine.Object)(_faceOverlayController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_824_1;
				}
				goto IL_009d;
			__obf_state_824_1:
				{
					CharMaterialController faceOverlayController = _faceOverlayController;
					TraceRt.ViewEnter((460347458));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(faceOverlayController)).SetSkillFaceOverlayLayer((num2), (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_009d;
				}
			__obf_state_824_2:
				{
					_faceOverlayController = null;
					return;
				}
			IL_009d:
				goto __obf_state_824_2;


		}

		private void SeedShadowColorLayer()
		{
			int num2 = default;
			CharMaterialController charMaterialController = default;
						goto __obf_state_825_default;
			__obf_state_825_default:
				num2 = ((CLIP_CharacterLight)(this)).GetShadowColorSlotMask();
				if (num2 != 0)
				{
					goto __obf_state_825_1;
				}
				return;
			__obf_state_825_0:
				((CharMaterialController)(charMaterialController)).SeedSkillShadowColors((num2));
				return;
			__obf_state_825_1:
				charMaterialController = ((CLIP_CharacterLight)(this)).ResolveController();
				if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_825_0;
				}
				return;


		}

		private void ApplyShadowColorLayer()
		{
			int num = 3;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((CLIP_CharacterLight)(this)).GetShadowColorSlotMask();
					num = ((num3 == 0) ? 5 : 1);
					break;
				case 0:
				{
					CharMaterialController shadowColorController = _shadowColorController;
					TraceRt.ViewEnter((190629555));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(shadowColorController)).SetSkillShadowColorLayer((num2), (num3));
					return;
				}
				case 4:
					_shadowColorController = ((CLIP_CharacterLight)(this)).ResolveController();
					goto IL_00a0;
				case 5:
					((CLIP_CharacterLight)(this)).ClearShadowColorLayer();
					return;
				case 2:
					if ((UnityEngine.Object)(_shadowColorController) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
					{
						if ((UnityEngine.Object)(_shadowColorController) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_00a0;
					}
					IL_00a0:
					num = 2;
					break;
				}
			}
		}

		private void ClearShadowColorLayer()
		{
						goto __obf_state_826_default;
			__obf_state_826_default:
				if ((UnityEngine.Object)(_shadowColorController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_826_2;
				}
				goto IL_0022;
			__obf_state_826_2:
				{
					CharMaterialController shadowColorController = _shadowColorController;
					TraceRt.ViewEnter((7607124));
					int num2 = ((Game.Base.UniScript.TL.ActionClip)(this)).UID;
					TraceRt.ViewExit();
					((CharMaterialController)(shadowColorController)).ClearSkillShadowColorLayer((num2));
					goto IL_0022;
				}
			__obf_state_826_1:
				{
					_shadowColorController = null;
					return;
				}
			IL_0022:
				goto __obf_state_826_1;


		}

		private unsafe int GetShadowColorSlotMask()
		{
			int num = 1;
			int num2 = default;
			List<VGame.ModelView.UniScript.Timeline.AnimatedParameter> list = default;
			int num3 = default;
			int num4 = default;
			VGame.ModelView.UniScript.Timeline.AnimatedParameter animatedParameter = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (num2 < list.Count)
					{
						num = 0;
						break;
					}
					return num3;
				case 3:
					num3 |= ExprUtility.Xor((-2097817526), (-2097817525)) << ExprUtility.And((num4), (ExprUtility.Add((-883016648), (883016679))));
					goto IL_00e1;
				case 0:
					animatedParameter = list[num2];
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).enabled)
					{
						num = 7;
						break;
					}
					goto IL_00e1;
				case 2:
					if (CharMaterialController.TryParseSkillShadowColorParameter((string)(((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).parameterName), out *(int*)((UIntPtr)(&num4))))
					{
						num = 3;
						break;
					}
					goto IL_00e1;
				case 7:
					if (((VGame.ModelView.UniScript.Timeline.AnimatedParameter)(animatedParameter)).HasAnyKey())
					{
						num = 2;
						break;
					}
					goto IL_00e1;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					num = (((KeyableActionClip)(this)).hasParameters ? 6 : 5);
					break;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					list = ((VGame.ModelView.UniScript.Timeline.AnimationDataCollection)(((KeyableActionClip)(this)).animationData)).animatedParameters;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ed;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00ed;
					}
					IL_00ed:
					num = 8;
					break;
					IL_00e1:
					num = 4;
					break;
				}
			}
		}

		static CLIP_CharacterLight()
		{
			CLIP_CharacterLight.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						num = 9;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>)(new UnmanagedFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>()));
					goto IL_00de;
				case 9:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CharacterLight>())
					{
						num = 7;
						continue;
					}
					goto IL_0132;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						num = 8;
						continue;
					}
					goto IL_0077;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.Animation.EaseType>())
					{
						num = 3;
						continue;
					}
					goto IL_00de;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CharacterLight>)(new CLIP_CharacterLightFormatter()));
					goto IL_0132;
				case 8:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					goto IL_0077;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CharacterLight[]>())
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CharacterLight[]>)(new ArrayFormatter<CLIP_CharacterLight>()));
						break;
					}
					IL_00de:
					num = 2;
					continue;
					IL_0077:
					num = 1;
					continue;
					IL_0132:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CharacterLight? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : (14));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.interpolation, in value._blendOut, in value._blendIn);
			writer.WritePackable(in value._animationData);
			writer.WriteUnmanaged(in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteValue(in value.outlineColorMeshes);
			writer.WriteValue(in value.outlineColorChannels);
			writer.WriteValue(in value.overlayIgnoreMeshes);
			writer.WriteValue(in value.overlayIgnoreChannels);
			writer.WriteUnmanaged(in value.useMaterialOutlineColor);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CharacterLight? value)
		{
			int num = 35;
			byte b = default;
			FP fP = default;
			Game.Base.UniScript.CanvasCore.Animation.EaseType easeType = default;
			FP fP2 = default;
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection = default;
			int id = default;
			FP fP3 = default;
			bool enable = default;
			int uid = default;
			FP fP4 = default;
			List<string> list = default;
			List<int> list2 = default;
			List<string> list3 = default;
			List<int> list4 = default;
			bool flag = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_07d7;
				case 56:
					value._blendOut = fP;
					goto IL_0f1b;
				case 4:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					goto IL_03ab;
				case 25:
					if (14 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 12:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP2 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP4 = value._length;
					list = value.outlineColorMeshes;
					list2 = value.outlineColorChannels;
					list3 = value.overlayIgnoreMeshes;
					list4 = value.overlayIgnoreChannels;
					flag = value.useMaterialOutlineColor;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_04ed;
				case 8:
					value.outlineColorChannels = list2;
					goto IL_0662;
				case 18:
					num = ((b > b2) ? 64 : 31);
					break;
				case 7:
					value = null;
					return;
				case 62:
					value._id = id;
					goto IL_03b7;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_04cc;
				case 29:
					if (13 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0604;
				case 43:
					value._id = id;
					goto IL_05df;
				case 22:
					value = new CLIP_CharacterLight();
					num = (MemoryPackSerializer.release ? 19 : 42);
					break;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_04cc;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 9)
					{
						num = 87;
						break;
					}
					goto IL_04cc;
				case 0:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_09f2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 69 : 37);
					}
					else
					{
						num = 7;
					}
					break;
				case 38:
					value._blendIn = fP2;
					goto IL_0ba6;
				case 63:
					if (10 <= b)
					{
						num = 23;
						break;
					}
					goto IL_036d;
				case 47:
					value.interpolation = easeType;
					goto IL_104b;
				case 76:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0f1b;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 68;
						break;
					}
					goto IL_04cc;
				case 52:
					value._length = fP4;
					goto IL_0576;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 9)
					{
						num = 85;
						break;
					}
					goto IL_04cc;
				case 50:
					if ((12) <= b)
					{
						num = 10;
						break;
					}
					goto IL_095c;
				case 96:
					if (8 <= b)
					{
						num = 77;
						break;
					}
					goto IL_06b7;
				case 57:
					value._blendOut = fP;
					goto IL_0a40;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_04cc;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_04cc;
				case 64:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CharacterLight)), ((b2)), ((b)));
					return;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 81;
						break;
					}
					goto IL_04cc;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					if (b != 13)
					{
						num = 75;
						break;
					}
					goto IL_04cc;
				case 23:
					value.outlineColorMeshes = list;
					goto IL_036d;
				case 24:
					value._blendIn = fP2;
					goto IL_09f2;
				case 82:
					value.interpolation = easeType;
					goto IL_0d11;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_04cc;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 60;
						break;
					}
					goto IL_04cc;
				case 72:
					if (10 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0825;
				case 6:
					if (13 <= b)
					{
						num = 67;
						break;
					}
					goto IL_053b;
				case 92:
					value._startTime = fP3;
					goto IL_0d1d;
				case 14:
					value.overlayIgnoreMeshes = list3;
					goto IL_10c0;
				case 26:
					if (7 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0a9f;
				case 10:
					value.overlayIgnoreMeshes = list3;
					goto IL_095c;
				case 86:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0ba6;
				case 58:
					value.outlineColorChannels = list2;
					goto IL_0ca3;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 84;
						break;
					}
					goto IL_04cc;
				case 80:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP2 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP4 = value._length;
					list = value.outlineColorMeshes;
					list2 = value.outlineColorChannels;
					list3 = value.overlayIgnoreMeshes;
					list4 = value.overlayIgnoreChannels;
					flag = value.useMaterialOutlineColor;
					goto IL_04e5;
				case 74:
					if (6 <= b)
					{
						num = 92;
						break;
					}
					goto IL_0d1d;
				case 65:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0662;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 78;
						break;
					}
					goto IL_04cc;
				case 40:
					b2 = (byte)num3;
					num = ((b != b2) ? 18 : 55);
					break;
				case 1:
					value.useMaterialOutlineColor = flag;
					return;
				case 42:
					if ((1) <= b)
					{
						num = 82;
						break;
					}
					goto IL_0d11;
				case 36:
					if (5 <= b)
					{
						num = 62;
						break;
					}
					goto IL_03b7;
				case 37:
					num2 = 14;
					goto IL_1182;
				case 67:
					value.overlayIgnoreChannels = list4;
					goto IL_053b;
				case 31:
					num = ((value != null) ? 80 : 54);
					break;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_104b;
				case 53:
					value._uid = uid;
					goto IL_0547;
				case 77:
					value._uid = uid;
					goto IL_06b7;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_04cc;
				case 49:
					value._startTime = fP3;
					goto IL_0553;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_04cc;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_04cc;
				case 91:
					if (9 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0576;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_04cc;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 90;
						break;
					}
					goto IL_04cc;
				case 34:
					value._animationData = animationDataCollection;
					goto IL_07d7;
				case 83:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0547;
				case 54:
					easeType = (Game.Base.UniScript.CanvasCore.Animation.EaseType)(0);
					fP = default;
					fP2 = default;
					animationDataCollection = null;
					id = 0;
					fP3 = default;
					enable = (byte)(0) != 0;
					uid = 0;
					fP4 = default;
					list = null;
					list2 = null;
					list3 = null;
					list4 = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_04e5;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 14;
					goto IL_04cc;
				case 88:
					value.overlayIgnoreChannels = list4;
					goto IL_0604;
				case 70:
					value._enable = enable;
					goto IL_0a9f;
				case 45:
					value._animationData = animationDataCollection;
					goto IL_0ee6;
				case 41:
					value.useMaterialOutlineColor = flag;
					return;
				case 3:
					if ((12) <= b)
					{
						num = 14;
						break;
					}
					goto IL_10c0;
				case 44:
					value.interpolation = easeType;
					value._blendOut = fP;
					value._blendIn = fP2;
					value._animationData = animationDataCollection;
					value._id = id;
					value._startTime = fP3;
					value._enable = enable;
					value._uid = uid;
					value._length = fP4;
					value.outlineColorMeshes = list;
					value.outlineColorChannels = list2;
					value.overlayIgnoreMeshes = list3;
					value.overlayIgnoreChannels = list4;
					value.useMaterialOutlineColor = flag;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_04cc;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list4)));
					if (b != 13)
					{
						num = 94;
						break;
					}
					goto IL_04cc;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 11)
					{
						num = 48;
						break;
					}
					goto IL_04cc;
				case 69:
					num2 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1182;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 73;
						break;
					}
					goto IL_04cc;
				case 11:
					if (value != null)
					{
						goto IL_04ed;
					}
					goto IL_07cb;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_04cc;
				case 21:
					value.outlineColorMeshes = list;
					goto IL_0825;
				case 95:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0ee6;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
						num = 27;
						break;
					}
					goto IL_04cc;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 14)
					{
					}
					goto IL_04cc;
				case 32:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 1;
						break;
					}
					return;
				case 20:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0553;
				case 61:
					value._length = fP4;
					goto IL_03ab;
				case 55:
					num = ((value != null) ? 12 : 98);
					break;
				case 93:
					if (11 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0ca3;
				case 89:
					value._enable = enable;
					goto IL_0b80;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 97;
						break;
					}
					goto IL_04cc;
				case 15:
					if (7 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0b80;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType, FP, FP>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)), out *(FP*)((UIntPtr)(&fP)), out *(FP*)((UIntPtr)(&fP2)));
					animationDataCollection = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP3)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP4)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_07cb;
				case 79:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0a40;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_04cc;
				case 71:
					{
						if (5 <= b)
						{
							num = 43;
							break;
						}
						goto IL_05df;
					}
					IL_0604:
					num = 32;
					break;
					IL_0b80:
					num = 96;
					break;
					IL_0a40:
					num = 86;
					break;
					IL_03ab:
					num = 72;
					break;
					IL_06b7:
					num = 4;
					break;
					IL_04cc:
					num = 11;
					break;
					IL_095c:
					num = 6;
					break;
					IL_07cb:
					num = 22;
					break;
					IL_0576:
					num = 63;
					break;
					IL_0ee6:
					num = 71;
					break;
					IL_03b7:
					num = 74;
					break;
					IL_104b:
					num = 79;
					break;
					IL_0553:
					num = 15;
					break;
					IL_0547:
					num = 91;
					break;
					IL_036d:
					num = 93;
					break;
					IL_0ba6:
					num = 95;
					break;
					IL_1182:
					num3 = num2;
					num = 40;
					break;
					IL_0f1b:
					num = 0;
					break;
					IL_0662:
					num = 3;
					break;
					IL_04e5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 99 : 28);
						break;
					}
					goto IL_04cc;
					IL_09f2:
					num = 59;
					break;
					IL_04ed:
					num = 44;
					break;
					IL_0ca3:
					num = 50;
					break;
					IL_0a9f:
					num = 83;
					break;
					IL_10c0:
					num = 29;
					break;
					IL_0d1d:
					num = 26;
					break;
					IL_053b:
					num = 25;
					break;
					IL_0825:
					num = 65;
					break;
					IL_05df:
					num = 20;
					break;
					IL_0d11:
					num = 76;
					break;
					IL_07d7:
					num = 36;
					break;
				}
			}
		}
	}
}
