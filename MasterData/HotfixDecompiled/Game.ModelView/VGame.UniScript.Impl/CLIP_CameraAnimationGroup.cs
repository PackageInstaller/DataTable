namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画相机多选一")]
	[Game.Base.UniScript.CanvasCore.Design.Name("动画相机多选一", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_CameraAnimationGroup : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_CameraAnimationGroup>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_CameraAnimationGroupFormatter : MemoryPackFormatter<CLIP_CameraAnimationGroup>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraAnimationGroup value)
			{
				CLIP_CameraAnimationGroup.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraAnimationGroup value)
			{
				CLIP_CameraAnimationGroup.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		[fsSerializeAs("_camAnimeCruveKeys")]
		[MemoryPackOrder(1)]
		[ResourceMapping(EResourceMappingType.AssetList, 0)]
		public List<string> _camAnimeCruveKeys = new List<string>();

		[fsSerializeAs("type")]
		[MemoryPackOrder(2)]
		public ECameraAnimationType type;

		[fsSerializeAs("ignoreMidpointLookAtHeight")]
		[MemoryPackInclude]
		[MemoryPackOrder(12)]
		private bool ignoreMidpointLookAtHeight;

		[fsSerializeAs("midpointYOffset")]
		[MemoryPackOrder(13)]
		[Tooltip("以世界 Y = 0 为基准。负值降低镜头基准高度。")]
		public float midpointYOffset;

		[fsSerializeAs("reverseMidpointSide")]
		[MemoryPackOrder(14)]
		public bool reverseMidpointSide;

		[fsSerializeAs("modifiedTargetTransform")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("type", 1)]
		public bool modifiedTargetTransform = (byte)(1) != 0;

		[fsSerializeAs("bExitOnStop")]
		[MemoryPackOrder(4)]
		public bool bExitOnStop = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("bChangeBlendIn")]
		[MemoryPackOrder(5)]
		public bool bChangeBlendIn;

		[fsSerializeAs("blendInStyle")]
		[MemoryPackOrder(6)]
		public CinemachineBlendDefinition.Style blendInStyle;

		[fsSerializeAs("blendInTime")]
		[MemoryPackOrder(7)]
		public float blendInTime;

		[fsSerializeAs("bSetNextCam")]
		[MemoryPackOrder(8)]
		public bool bSetNextCam;

		[fsSerializeAs("NextCamConf")]
		[MemoryPackOrder(9)]
		public SwitchVCamDetailConf NextCamConf;

		[fsSerializeAs("bIsPvpOpening")]
		[MemoryPackOrder(10)]
		public bool bIsPvpOpening;

		[fsSerializeAs("sf")]
		[MemoryPackOrder(11)]
		public int startCutFrame;

		[fsHideInInspector]
		public FP startPlayTime;

		public int regID;

		[NonSerialized]
		public CameraAnimationCruve CamAnimeCruve;

		[NonSerialized]
		public List<CameraAnimationCruve> _CamAnimeCruves = new List<CameraAnimationCruve>();

		[MemoryPackIgnore]
		[Tooltip("关闭时，Midpoint 的基准高度由 Y 偏移决定。")]
		public bool UseMidpointLookAtHeight
		{
			get
			{
				return (ignoreMidpointLookAtHeight ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}
			set
			{
				ignoreMidpointLookAtHeight = (value ? 1 : 0) == 0;
			}
		}

		private bool ShowMidpointYOffset
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (((CLIP_CameraAnimationGroup)(this)).UseMidpointLookAtHeight ? 1 : 0) == 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((type == (ECameraAnimationType)2) ? 2 : 1);
				}
			}
		}

		public bool bStart { get; set; }

		public List<string> CamAnimeCruveKeys => _camAnimeCruveKeys;

		public List<CameraAnimationCruve> CamAnimeCruves
		{
			get
			{
				switch (0)
				{
				default:
				{
					_CamAnimeCruves.Clear();
					List<string>.Enumerator enumerator = ((CLIP_CameraAnimationGroup)(this)).CamAnimeCruveKeys.GetEnumerator();
					try
					{
						string current = default;
						while (true)
						{
							IL_00b3:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									_CamAnimeCruves.Add(null);
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_003e;
								default:
									current = enumerator.Current;
									num = ((!string.IsNullOrEmpty(current)) ? 1 : 2);
									continue;
								case 1:
									_CamAnimeCruves.Add(AssetCache.GetCachedAssetAutoLoad<CameraAnimationCruve>((string)(current)));
									break;
								}
								goto IL_00b3;
								continue;
								end_IL_003e:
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
					return 0 switch
					{
						_ => _CamAnimeCruves, 
					};
				}
				}
			}
		}

		public override bool isValid
		{
			get
			{
				switch (0)
				{
				default:
				{
					List<CameraAnimationCruve>.Enumerator enumerator = ((CLIP_CameraAnimationGroup)(this)).CamAnimeCruves.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0072:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0033;
								case 0:
									return (byte)(1) != 0;
								}
								if ((UnityEngine.Object)(enumerator.Current) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								goto IL_0072;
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
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 1;
				CameraAnimationCruve current = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						TraceRt.ViewEnter((399224862));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						if (!flag)
						{
							return "0";
						}
						break;
					}
					case 0:
					{
						float num2 = 1913848805;
						List<CameraAnimationCruve>.Enumerator enumerator = ((CLIP_CameraAnimationGroup)(this)).CamAnimeCruves.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a9:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007e;
										}
										num = 1;
										continue;
									case 0:
										num2 = ((CameraAnimationCruve)(current)).length;
										break;
									default:
										current = enumerator.Current;
										if (((CameraAnimationCruve)(current)).length > num2)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_00a9;
									continue;
									end_IL_007e:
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
						return 0 switch
						{
							_ => (((FP)(TSMath.CeilToInt((((FP)(num2)) / (EngineTime.fixedDeltaTime_Orignal))))) * (EngineTime.fixedDeltaTime_Orignal)) - ((FP)(240918158)).ToString(), 
						};
					}
					}
					num = 0;
				}
			}
		}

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

		static CLIP_CameraAnimationGroup()
		{
			CLIP_CameraAnimationGroup.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_772_default;
			__obf_state_772_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_010b;
			__obf_state_772_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraAnimationGroup>())
				{
					goto __obf_state_772_4;
				}
				goto IL_0099;
			__obf_state_772_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraAnimationGroup[]>)(new ArrayFormatter<CLIP_CameraAnimationGroup>()));
				goto IL_00c3;
			__obf_state_772_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_772_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECameraAnimationType>)(new UnmanagedFormatter<ECameraAnimationType>()));
				goto IL_0116;
			__obf_state_772_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ECameraAnimationType>())
				{
					goto __obf_state_772_1;
				}
				goto IL_0116;
			__obf_state_772_8:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_772_2;
				}
				return;
			__obf_state_772_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_CameraAnimationGroup>)(new CLIP_CameraAnimationGroupFormatter()));
				goto IL_0099;
			__obf_state_772_6:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_CameraAnimationGroup[]>())
				{
					goto __obf_state_772_3;
				}
				goto IL_00c3;
			__obf_state_772_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						goto __obf_state_772_5;
					}
					goto IL_010b;
				}
			IL_010b:
				goto __obf_state_772_7;
			IL_0099:
				goto __obf_state_772_6;
			IL_0116:
				goto __obf_state_772_8;
			IL_00c3:
				goto __obf_state_772_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_CameraAnimationGroup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (19) : (19));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
			writer.WriteValue(in value._camAnimeCruveKeys);
			writer.WriteUnmanaged(in value.type, in value.modifiedTargetTransform, in value.bExitOnStop, in value.bChangeBlendIn, in value.blendInStyle, in value.blendInTime, in value.bSetNextCam, in value.NextCamConf, in value.bIsPvpOpening, in value.startCutFrame, in value.ignoreMidpointLookAtHeight, in value.midpointYOffset, in value.reverseMidpointSide);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_CameraAnimationGroup? value)
		{
			int num = 93;
			byte b = default;
			float num4 = default;
			float num2 = default;
			ECameraAnimationType eCameraAnimationType = default;
			FP fP2 = default;
			bool flag6 = default;
			CinemachineBlendDefinition.Style style = default;
			int num3 = default;
			SwitchVCamDetailConf nextCamConf = default;
			bool flag7 = default;
			bool enable = default;
			byte b2 = default;
			List<string> camAnimeCruveKeys = default;
			int id = default;
			bool flag4 = default;
			bool flag = default;
			bool flag2 = default;
			FP fP = default;
			bool flag3 = default;
			int uid = default;
			bool flag5 = default;
			int num6 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_02c3;
				case 117:
					value.midpointYOffset = num4;
					goto IL_05b6;
				case 15:
					if (7 <= b)
					{
						num = 113;
						break;
					}
					goto IL_067a;
				case 73:
					num = ((value == null) ? 106 : 104);
					break;
				case 47:
					value.blendInTime = num2;
					goto IL_104e;
				case 113:
					value.type = eCameraAnimationType;
					goto IL_067a;
				case 82:
					value._length = fP2;
					goto IL_138a;
				case 123:
					num5 = ExprUtility.Add((-603827156), (603827175));
					goto IL_16f1;
				case 74:
					if (17 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0824;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 17)
					{
						num = 32;
						break;
					}
					goto IL_0ded;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 11)
					{
						num = 64;
						break;
					}
					goto IL_0ded;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 16)
					{
						num = 31;
						break;
					}
					goto IL_0ded;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 102;
						break;
					}
					goto IL_087c;
				case 122:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 4;
						break;
					}
					goto IL_0ded;
				case 37:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_099b;
				case 13:
					if (14 <= b)
					{
						num = 90;
						break;
					}
					goto IL_03f0;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 11)
					{
						num = 40;
						break;
					}
					goto IL_0ded;
				case 16:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 91;
						break;
					}
					goto IL_0f0d;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					if (b != 19)
					{
					}
					goto IL_0ded;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 97;
						break;
					}
					goto IL_0ded;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 72;
						break;
					}
					goto IL_0ded;
				case 68:
					num = ((b <= b2) ? 121 : 66);
					break;
				case 1:
					value._camAnimeCruveKeys = camAnimeCruveKeys;
					goto IL_06e8;
				case 110:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_1490;
				case 103:
					value._id = id;
					goto IL_04f7;
				case 126:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_0ded;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					ExprUtility.Add((-603827156), (603827175));
					goto IL_0ded;
				case 98:
					if (5 <= b)
					{
						num = 82;
						break;
					}
					goto IL_138a;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 17)
					{
						num = 105;
						break;
					}
					goto IL_0ded;
				case 67:
					if (19 <= b)
					{
						num = 111;
						break;
					}
					return;
				case 88:
					if (5 <= b)
					{
						num = 101;
						break;
					}
					goto IL_0ed0;
				case 58:
					value.type = eCameraAnimationType;
					goto IL_092d;
				case 46:
					if (19 <= b)
					{
						num = 96;
						break;
					}
					return;
				case 111:
					value.reverseMidpointSide = flag7;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 92;
						break;
					}
					goto IL_0ded;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 18)
					{
						num = 36;
						break;
					}
					goto IL_0ded;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 13)
					{
						num = 122;
						break;
					}
					goto IL_0ded;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 18)
					{
						num = 80;
						break;
					}
					goto IL_0ded;
				case 79:
					value.modifiedTargetTransform = flag;
					goto IL_0686;
				case 21:
					value._camAnimeCruveKeys = camAnimeCruveKeys;
					goto IL_0edc;
				case 95:
					if (9 <= b)
					{
						num = 60;
						break;
					}
					goto IL_089e;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 114;
						break;
					}
					goto IL_0ded;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 5)
					{
						num = 71;
						break;
					}
					goto IL_0ded;
				case 19:
					value.ignoreMidpointLookAtHeight = flag6;
					goto IL_0824;
				case 55:
					if (14 <= b)
					{
						num = 116;
						break;
					}
					goto IL_168b;
				case 76:
					if (13 <= b)
					{
						num = 9;
						break;
					}
					goto IL_16d9;
				case 100:
					if (10 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0735;
				case 38:
					value._startTime = fP;
					goto IL_03d8;
				case 96:
					value.reverseMidpointSide = flag7;
					return;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 24;
						break;
					}
					goto IL_0ded;
				case 66:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_CameraAnimationGroup)), ((b2)), ((b)));
					return;
				case 28:
					value.bSetNextCam = flag4;
					goto IL_054a;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					if (b != 14)
					{
						num = 78;
						break;
					}
					goto IL_0ded;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 16)
					{
						num = 81;
						break;
					}
					goto IL_0ded;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&camAnimeCruveKeys)));
					if (b != 6)
					{
						num = 126;
						break;
					}
					goto IL_0ded;
				case 109:
					value.midpointYOffset = num4;
					goto IL_07fb;
				case 11:
					value.startCutFrame = num3;
					goto IL_0de1;
				case 112:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					camAnimeCruveKeys = value._camAnimeCruveKeys;
					eCameraAnimationType = value.type;
					flag = value.modifiedTargetTransform;
					flag2 = value.bExitOnStop;
					flag3 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num2 = value.blendInTime;
					flag4 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag5 = value.bIsPvpOpening;
					num3 = value.startCutFrame;
					flag6 = value.ignoreMidpointLookAtHeight;
					num4 = value.midpointYOffset;
					flag7 = value.reverseMidpointSide;
					goto IL_1037;
				case 90:
					value.NextCamConf = nextCamConf;
					goto IL_03f0;
				case 9:
					value.bSetNextCam = flag4;
					goto IL_16d9;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != (12))
					{
						num = 83;
						break;
					}
					goto IL_0ded;
				case 60:
					value.bExitOnStop = flag2;
					goto IL_089e;
				case 121:
					num = ((value != null) ? 112 : 53);
					break;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP2)));
					camAnimeCruveKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType, bool, bool, bool, CinemachineBlendDefinition.Style, float, bool, SwitchVCamDetailConf, bool, int, bool, float, bool>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag4)), out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)), out *(bool*)((UIntPtr)(&flag5)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag6)), out *(float*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag7)));
					goto IL_121c;
				case 43:
					value = null;
					return;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 86;
						break;
					}
					goto IL_0ded;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_0ded;
				case 6:
					if (16 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0de1;
				case 99:
					if (value != null)
					{
						goto IL_0909;
					}
					goto IL_121c;
				case 63:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06e8;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_0ded;
				case 65:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0edc;
				case 0:
					value.bChangeBlendIn = flag3;
					goto IL_1228;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
						num = 128;
						break;
					}
					goto IL_0ded;
				case 26:
					value.blendInStyle = style;
					goto IL_1467;
				case 17:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._length = fP2;
					value._camAnimeCruveKeys = camAnimeCruveKeys;
					value.type = eCameraAnimationType;
					value.modifiedTargetTransform = flag;
					value.bExitOnStop = flag2;
					value.bChangeBlendIn = flag3;
					value.blendInStyle = style;
					value.blendInTime = num2;
					value.bSetNextCam = flag4;
					value.NextCamConf = nextCamConf;
					value.bIsPvpOpening = flag5;
					value.startCutFrame = num3;
					value.ignoreMidpointLookAtHeight = flag6;
					value.midpointYOffset = num4;
					value.reverseMidpointSide = flag7;
					return;
				case 12:
					value._enable = enable;
					goto IL_1490;
				case 44:
					value.blendInTime = num2;
					goto IL_0db1;
				case 52:
					if (4 <= b)
					{
						num = 87;
						break;
					}
					goto IL_0915;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0ded;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 115;
						break;
					}
					goto IL_0ded;
				case 51:
					value.bIsPvpOpening = flag5;
					goto IL_0700;
				case 125:
					if (18 <= b)
					{
						num = 117;
						break;
					}
					goto IL_05b6;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 27;
						break;
					}
					goto IL_0ded;
				case 107:
					b2 = (byte)num6;
					num = ((b == b2) ? 73 : 68);
					break;
				case 89:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_1088;
				case 119:
					value.startCutFrame = num3;
					goto IL_0581;
				case 101:
					value._length = fP2;
					goto IL_0ed0;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0ded;
				case 56:
					value._enable = enable;
					goto IL_02b7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 25 : 123);
					}
					else
					{
						num = 43;
					}
					break;
				case 33:
					value.bChangeBlendIn = flag3;
					goto IL_0735;
				case 102:
					value._uid = uid;
					goto IL_087c;
				case 42:
					if (8 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0686;
				case 48:
					value._id = id;
					goto IL_02c3;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 127;
						break;
					}
					goto IL_0ded;
				case 108:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_06dc;
				case 7:
					value.ignoreMidpointLookAtHeight = flag6;
					goto IL_1240;
				case 129:
					if (10 <= b)
					{
						num = 0;
						break;
					}
					goto IL_1228;
				case 84:
					if (9 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0f19;
				case 94:
					if ((12) <= b)
					{
						num = 47;
						break;
					}
					goto IL_104e;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 13)
					{
						num = 70;
						break;
					}
					goto IL_0ded;
				case 128:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 57;
						break;
					}
					goto IL_0ded;
				case 53:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					camAnimeCruveKeys = null;
					eCameraAnimationType = (ECameraAnimationType)(0);
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					style = (CinemachineBlendDefinition.Style)(0);
					num2 = 1913848805;
					flag4 = (byte)(0) != 0;
					nextCamConf = default;
					flag5 = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag6 = (byte)(0) != 0;
					num4 = 1913848805;
					flag7 = (byte)(0) != 0;
					goto IL_1037;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&camAnimeCruveKeys)));
					if (b != 6)
					{
						num = 77;
						break;
					}
					goto IL_0ded;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0ded;
				case 2:
					value.bExitOnStop = flag2;
					goto IL_0f19;
				case 3:
					if (7 <= b)
					{
						num = 58;
						break;
					}
					goto IL_092d;
				case 75:
					if (13 <= b)
					{
						num = 28;
						break;
					}
					goto IL_054a;
				case 61:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0db1;
				case 91:
					value.bIsPvpOpening = flag5;
					goto IL_0f0d;
				case 49:
					if (16 <= b)
					{
						num = 119;
						break;
					}
					goto IL_0581;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 34;
						break;
					}
					goto IL_0ded;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0ded;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
						num = 85;
						break;
					}
					goto IL_0ded;
				case 10:
					value.blendInStyle = style;
					goto IL_06dc;
				case 118:
					value = new CLIP_CameraAnimationGroup();
					num = ((!MemoryPackSerializer.release) ? 59 : 22);
					break;
				case 59:
					if ((1) <= b)
					{
						num = 103;
						break;
					}
					goto IL_04f7;
				case 25:
					num5 = ExprUtility.Add((-603827156), (603827175));
					goto IL_16f1;
				case 87:
					value._uid = uid;
					goto IL_0915;
				case 62:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_1467;
				case 116:
					value.NextCamConf = nextCamConf;
					goto IL_168b;
				case 35:
					value._startTime = fP;
					goto IL_099b;
				case 30:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03d8;
				case 20:
					if (18 <= b)
					{
						num = 109;
						break;
					}
					goto IL_07fb;
				case 104:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP2 = value._length;
					camAnimeCruveKeys = value._camAnimeCruveKeys;
					eCameraAnimationType = value.type;
					flag = value.modifiedTargetTransform;
					flag2 = value.bExitOnStop;
					flag3 = value.bChangeBlendIn;
					style = value.blendInStyle;
					num2 = value.blendInTime;
					flag4 = value.bSetNextCam;
					nextCamConf = value.NextCamConf;
					flag5 = value.bIsPvpOpening;
					num3 = value.startCutFrame;
					flag6 = value.ignoreMidpointLookAtHeight;
					num4 = value.midpointYOffset;
					flag7 = value.reverseMidpointSide;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&camAnimeCruveKeys)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECameraAnimationType>(out *(ECameraAnimationType*)((UIntPtr)(&eCameraAnimationType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SwitchVCamDetailConf>(out *(SwitchVCamDetailConf*)((UIntPtr)(&nextCamConf)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag7)));
					goto IL_0909;
				case 50:
					value.modifiedTargetTransform = flag;
					goto IL_1088;
				case 23:
					if (17 <= b)
					{
						num = 7;
						break;
					}
					goto IL_1240;
				case 69:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_02b7;
				case 124:
					{
						if ((0x7FE0CA88 ^ 2145438343) <= b)
						{
							num = 51;
							break;
						}
						goto IL_0700;
					}
					IL_089e:
					num = 129;
					break;
					IL_0edc:
					num = 3;
					break;
					IL_0686:
					num = 95;
					break;
					IL_087c:
					num = 88;
					break;
					IL_02c3:
					num = 30;
					break;
					IL_092d:
					num = 42;
					break;
					IL_0f19:
					num = 100;
					break;
					IL_0ed0:
					num = 65;
					break;
					IL_1240:
					num = 20;
					break;
					IL_06dc:
					num = 61;
					break;
					IL_067a:
					num = 89;
					break;
					IL_0ded:
					num = 99;
					break;
					IL_02b7:
					num = 52;
					break;
					IL_0581:
					num = 74;
					break;
					IL_1088:
					num = 84;
					break;
					IL_04f7:
					num = 37;
					break;
					IL_0824:
					num = 125;
					break;
					IL_0700:
					num = 49;
					break;
					IL_1490:
					num = 8;
					break;
					IL_06e8:
					num = 15;
					break;
					IL_0915:
					num = 98;
					break;
					IL_0db1:
					num = 76;
					break;
					IL_1467:
					num = 94;
					break;
					IL_1228:
					num = 108;
					break;
					IL_16f1:
					num6 = num5;
					num = 107;
					break;
					IL_0909:
					num = 17;
					break;
					IL_138a:
					num = 63;
					break;
					IL_121c:
					num = 118;
					break;
					IL_1037:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 120);
						break;
					}
					goto IL_0ded;
					IL_0f0d:
					num = 6;
					break;
					IL_0de1:
					num = 23;
					break;
					IL_07fb:
					num = 67;
					break;
					IL_104e:
					num = 75;
					break;
					IL_03f0:
					num = 124;
					break;
					IL_054a:
					num = 55;
					break;
					IL_03d8:
					num = 110;
					break;
					IL_0735:
					num = 62;
					break;
					IL_099b:
					num = 69;
					break;
					IL_16d9:
					num = 13;
					break;
					IL_168b:
					num = 16;
					break;
					IL_05b6:
					num = 46;
					break;
				}
			}
		}
	}
}
