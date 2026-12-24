namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Cutscene", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Cutscene")]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_PlayCutscene : Game.Base.UniScript.TL.ActionClip, IResourceMapping, IMemoryPackable<CLIP_PlayCutscene>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PlayCutsceneFormatter : MemoryPackFormatter<CLIP_PlayCutscene>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayCutscene value)
			{
				CLIP_PlayCutscene.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayCutscene value)
			{
				CLIP_PlayCutscene.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("res")]
		[MemoryPackOrder(0)]
		[ResourceMapping(EResourceMappingType.Cutscene, 0)]
		public string res;

		[fsSerializeAs("b")]
		[MemoryPackOrder(1)]
		public bool bLockToCharacter;

		[fsSerializeAs("o")]
		[MemoryPackOrder(2)]
		public TSVector cutsceneOffset;

		[fsSerializeAs("r")]
		[MemoryPackOrder(3)]
		public TSVector cutsceneRotate;

		[fsSerializeAs("blendStyle")]
		[MemoryPackOrder(4)]
		public CinemachineBlendDefinition.Style blendStyle;

		[fsSerializeAs("blendTime")]
		[MemoryPackOrder(5)]
		public float blendTime;

		[fsSerializeAs("startTime")]
		[MemoryPackOrder(6)]
		public new int startTime;

		[fsSerializeAs("bFinishCutscene")]
		[MemoryPackOrder(7)]
		public bool bFinishCutscene;

		[fsSerializeAs("bMoveWorldToBattleCenter")]
		[MemoryPackOrder(10)]
		public bool bMoveWorldToBattleCenter = (byte)(1) != 0;

		[fsSerializeAs("battleFinishTime")]
		[MemoryPackOrder(6)]
		public FP battleFinishTime = (FP)(0);

		[fsSerializeAs("bPeaceSettle")]
		[MemoryPackOrder(8)]
		public bool bPeaceSettle;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(9)]
		[MemoryPackInclude]
		internal FP _length;

		[NonSerialized]
		private GameObject _cutSceneGo;

		[NonSerialized]
		public bool bEnd;

		[NonSerialized]
		public bool bBattleFinish;

		[NonSerialized]
		public bool bCutsceneTriggered;

		[NonSerialized]
		public Cutscene curCutscene;

		[NonSerialized]
		public Action<Evt_PlayBattleSettleCutscene> _peacePlayCutsceneListener;

		[NonSerialized]
		public Action<Evt_CloseCutscene> _closeCutsceneListener;

		private FP _cachedLength = (FP)(943836882);

		public override FP length
		{
			get
			{
				int num = 1;
				FP fP = default;
				while (true)
				{
					switch (num)
					{
					case 11:
						return _length;
					case 10:
						if (Application.isPlaying)
						{
							num = 13;
							continue;
						}
						goto IL_0196;
					case 6:
						num = ((UnityEngine.Object)(((CLIP_PlayCutscene)(this)).CutScene) != (UnityEngine.Object)(null) ? 4 : 8);
						continue;
					case 3:
						fP = _cachedLength;
						goto IL_00b8;
					case 5:
						if (((Game.Base.UniScript.TL.ActionClip)(this)).root != null)
						{
							num = 12;
							continue;
						}
						goto IL_0196;
					case 0:
						return _length;
					default:
						num = ((_cachedLength) > ((FP)(0)) ? 3 : 6);
						continue;
					case 12:
						return ((Game.Base.UniScript.TL.IDirector)(((Game.Base.UniScript.TL.ActionClip)(this)).root)).length;
					case 8:
						if (bFinishCutscene)
						{
							num = 9;
							continue;
						}
						goto IL_01cc;
					case 7:
						if ((_length) > (fP))
						{
							num = 11;
							continue;
						}
						break;
					case 13:
						if (!string.IsNullOrEmpty(res))
						{
							num = 5;
							continue;
						}
						goto IL_0196;
					case 2:
						if (bFinishCutscene)
						{
							num = 7;
							continue;
						}
						break;
					case 4:
						fP = (FP)(((Cutscene)(((CLIP_PlayCutscene)(this)).CutScene)).length);
						goto IL_00b8;
					case 9:
						{
							if ((_length) > (FP.Zero))
							{
								num = 0;
								continue;
							}
							goto IL_01cc;
						}
						IL_00b8:
						num = 2;
						continue;
						IL_01cc:
						num = 10;
						continue;
						IL_0196:
						return FP.Zero;
					}
					break;
				}
				return fP;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (bFinishCutscene)
						{
							break;
						}
						return;
					case 0:
						_length = value;
						return;
					}
					num = 0;
				}
			}
		}

		public Cutscene CutScene
		{
			get
			{
				int num = 0;
				Cutscene cutscene = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						cutscene = ((GameObject)(_cutSceneGo)).GetComponent<Cutscene>();
						_cachedLength = (FP)(0);
						if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						_cachedLength = (TSMath.Floor((((FP)(((Cutscene)(cutscene)).length)) / (EngineTime.fixedDeltaTime_Orignal)))) * (EngineTime.fixedDeltaTime_Orignal);
						break;
					default:
						num = ((!(UnityEngine.Object)(_cutSceneGo) != (UnityEngine.Object)(null)) ? 5 : 7);
						continue;
					case 5:
						if (string.IsNullOrEmpty(res))
						{
							return null;
						}
						num = 6;
						continue;
					case 7:
						return ((GameObject)(_cutSceneGo)).GetComponent<Cutscene>();
					case 6:
						_cutSceneGo = ((CLIP_PlayCutscene)(this)).tryGetCutScene((string)(res));
						num = ((UnityEngine.Object)(_cutSceneGo) == (UnityEngine.Object)(null) ? 4 : 2);
						continue;
					case 4:
						if (!Application.isPlaying)
						{
							num = 3;
							continue;
						}
						goto IL_0179;
					case 3:
						{
							Log.Error((string)(ZString.Concat((string)("Cutscene not found, path: "), (string)(res))));
							goto IL_0179;
						}
						IL_0179:
						return null;
					}
					break;
				}
				return cutscene;
			}
		}

		private GameObject tryGetCutScene(string path)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return MonoUtil.LoadCutSene((string)(path));
				case 2:
					return AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(path));
				}
				num = ((!Application.isPlaying) ? 1 : 2);
			}
		}

		static CLIP_PlayCutscene()
		{
			CLIP_PlayCutscene.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_784_default;
			__obf_state_784_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_784_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayCutscene>())
				{
					goto __obf_state_784_4;
				}
				goto IL_0077;
			__obf_state_784_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_784_5;
				}
				return;
			__obf_state_784_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayCutscene[]>)(new ArrayFormatter<CLIP_PlayCutscene>()));
				goto IL_0026;
			__obf_state_784_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayCutscene>)(new CLIP_PlayCutsceneFormatter()));
				goto IL_0077;
			__obf_state_784_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayCutscene[]>())
					{
						goto __obf_state_784_1;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_784_2;
			IL_0077:
				goto __obf_state_784_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayCutscene? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.bLockToCharacter, in value.cutsceneOffset, in value.cutsceneRotate, in value.blendStyle, in value.blendTime, in value.startTime, in value.battleFinishTime, in value.bFinishCutscene, in value.bPeaceSettle, in value._length, in value.bMoveWorldToBattleCenter);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayCutscene? value)
		{
			int num = 12;
			FP fP3 = default;
			byte b = default;
			TSVector tSVector = default;
			float num2 = default;
			FP fP2 = default;
			bool flag3 = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			bool flag = default;
			TSVector tSVector2 = default;
			CinemachineBlendDefinition.Style style = default;
			int num3 = default;
			bool flag2 = default;
			bool flag4 = default;
			byte b2 = default;
			int num4 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 13;
						break;
					}
					goto IL_08c6;
				case 42:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_1123;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != 8)
					{
						num = 98;
						break;
					}
					goto IL_08c6;
				case 1:
					value.blendTime = num2;
					goto IL_12a9;
				case 16:
					value.battleFinishTime = fP2;
					goto IL_054b;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 94;
						break;
					}
					goto IL_08c6;
				case 10:
					value.bPeaceSettle = flag3;
					goto IL_08d2;
				case 90:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					text = null;
					flag = (byte)(0) != 0;
					tSVector2 = default;
					tSVector = default;
					style = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0));
					num2 = 1913848805;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					fP2 = default;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					fP3 = default;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_1195;
				case 38:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.res = text;
					value.bLockToCharacter = flag;
					value.cutsceneOffset = tSVector2;
					value.cutsceneRotate = tSVector;
					value.blendStyle = style;
					value.blendTime = num2;
					value.startTime = num3;
					value.battleFinishTime = fP2;
					value.bFinishCutscene = flag2;
					value.bPeaceSettle = flag3;
					value._length = fP3;
					value.bMoveWorldToBattleCenter = flag4;
					return;
				case 8:
					value._enable = enable;
					goto IL_04b5;
				case 18:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a3d;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 83;
						break;
					}
					goto IL_08c6;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_08c6;
				case 102:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04b5;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != (12))
					{
						num = 19;
						break;
					}
					goto IL_08c6;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 65;
						break;
					}
					goto IL_08c6;
				case 36:
					if (16 <= b)
					{
						num = 70;
						break;
					}
					return;
				case 86:
					if (4 <= b)
					{
						num = 92;
						break;
					}
					goto IL_0d1c;
				case 28:
					value.blendStyle = style;
					goto IL_1123;
				case 41:
					value._length = fP3;
					goto IL_0d9b;
				case 17:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 76;
						break;
					}
					goto IL_133f;
				case 14:
					value.cutsceneRotate = tSVector;
					goto IL_0859;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_08c6;
				case 31:
					if (2 <= b)
					{
						num = 97;
						break;
					}
					goto IL_067d;
				case 46:
					value.cutsceneOffset = tSVector2;
					goto IL_0f40;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != (12))
					{
						num = 29;
						break;
					}
					goto IL_08c6;
				case 27:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					text = value.res;
					flag = value.bLockToCharacter;
					tSVector2 = value.cutsceneOffset;
					tSVector = value.cutsceneRotate;
					style = value.blendStyle;
					num2 = value.blendTime;
					num3 = value.startTime;
					fP2 = value.battleFinishTime;
					flag2 = value.bFinishCutscene;
					flag3 = value.bPeaceSettle;
					fP3 = value._length;
					flag4 = value.bMoveWorldToBattleCenter;
					goto IL_1195;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 95;
						break;
					}
					goto IL_08c6;
				case 107:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0d9b;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 101;
						break;
					}
					goto IL_08c6;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 30;
						break;
					}
					goto IL_08c6;
				case 104:
					value._id = id;
					goto IL_05a1;
				case 69:
					value.cutsceneRotate = tSVector;
					goto IL_024f;
				case 55:
					num = ((value == null) ? 23 : 0);
					break;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 9)
					{
						num = 91;
						break;
					}
					goto IL_08c6;
				case 40:
					value._uid = uid;
					goto IL_0a3d;
				case 71:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0cf9;
				case 72:
					value.bFinishCutscene = flag2;
					goto IL_05bc;
				case 81:
					value.bPeaceSettle = flag3;
					goto IL_0865;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_08c6;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != 8)
					{
						num = 87;
						break;
					}
					goto IL_08c6;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 68;
						break;
					}
					goto IL_08c6;
				case 7:
					value.blendTime = num2;
					goto IL_115c;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 66;
						break;
					}
					goto IL_08c6;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 14)
					{
						num = 39;
						break;
					}
					goto IL_08c6;
				case 108:
					num = ((b > b2) ? 75 : 21);
					break;
				case 66:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 99;
						break;
					}
					goto IL_08c6;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 106;
						break;
					}
					goto IL_08c6;
				case 4:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_054b;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 63;
						break;
					}
					goto IL_08c6;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_08c6;
				case 96:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0ced;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 85;
						break;
					}
					goto IL_08c6;
				case 62:
					value.battleFinishTime = fP2;
					goto IL_0415;
				case 75:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PlayCutscene)), ((b2)), ((b)));
					return;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					_ = 16;
					goto IL_08c6;
				case 103:
					value._length = fP3;
					goto IL_0b88;
				case 56:
					value.bLockToCharacter = flag;
					goto IL_0b94;
				case 61:
					if (10 <= b)
					{
						num = 7;
						break;
					}
					goto IL_115c;
				case 67:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 104;
						break;
					}
					goto IL_05a1;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 10)
					{
						num = 26;
						break;
					}
					goto IL_08c6;
				case 3:
					b2 = (byte)num4;
					num = ((b == b2) ? 55 : 108);
					break;
				case 5:
					value.cutsceneOffset = tSVector2;
					goto IL_0cf9;
				case 44:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0859;
				case 79:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0f40;
				case 34:
					value.bFinishCutscene = flag2;
					goto IL_0ac0;
				case 92:
					value._uid = uid;
					goto IL_0d1c;
				case 21:
					num = ((value != null) ? 27 : 90);
					break;
				case 54:
					if (9 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0a31;
				case 88:
					if (14 <= b)
					{
						num = 10;
						break;
					}
					goto IL_08d2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = ((!MemoryPackSerializer.release) ? 16 : 16);
						num = 3;
					}
					else
					{
						num = 15;
					}
					break;
				case 78:
					value.bMoveWorldToBattleCenter = flag4;
					return;
				case 0:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					text = value.res;
					flag = value.bLockToCharacter;
					tSVector2 = value.cutsceneOffset;
					tSVector = value.cutsceneRotate;
					style = value.blendStyle;
					num2 = value.blendTime;
					num3 = value.startTime;
					fP2 = value.battleFinishTime;
					flag2 = value.bFinishCutscene;
					flag3 = value.bPeaceSettle;
					fP3 = value._length;
					flag4 = value.bMoveWorldToBattleCenter;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					goto IL_0fcc;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != 7)
					{
						num = 109;
						break;
					}
					goto IL_08c6;
				case 74:
					if (13 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0ac0;
				case 82:
					value.res = text;
					goto IL_0f9e;
				case 52:
					if (11 <= b)
					{
						num = 48;
						break;
					}
					goto IL_080e;
				case 32:
					if (13 <= b)
					{
						num = 72;
						break;
					}
					goto IL_05bc;
				case 70:
					value.bMoveWorldToBattleCenter = flag4;
					return;
				case 76:
					value.startTime = num3;
					goto IL_133f;
				case 20:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 103;
						break;
					}
					goto IL_0b88;
				case 11:
					value._startTime = fP;
					goto IL_0287;
				case 43:
					if (14 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0865;
				case 80:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_087f;
				case 89:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_12a9;
				case 73:
					if (8 <= b)
					{
						num = 69;
						break;
					}
					goto IL_024f;
				case 48:
					value.startTime = num3;
					goto IL_080e;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 9)
					{
						num = 93;
						break;
					}
					goto IL_08c6;
				case 22:
					value = new CLIP_PlayCutscene();
					num = (MemoryPackSerializer.release ? 67 : 80);
					break;
				case 57:
					value.blendStyle = style;
					goto IL_0a31;
				case 45:
					value._enable = enable;
					goto IL_0bb8;
				case 53:
					value.res = text;
					goto IL_09ad;
				case 15:
					value = null;
					return;
				case 35:
					if (16 <= b)
					{
						num = 78;
						break;
					}
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 16)
					{
					}
					goto IL_08c6;
				case 6:
					value.bLockToCharacter = flag;
					goto IL_0ced;
				case 60:
					if (value == null)
					{
						goto IL_0f5c;
					}
					goto IL_0fcc;
				case 58:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0bb8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, TSVector, TSVector, CinemachineBlendDefinition.Style, float, int, FP, bool, bool, FP, bool>(out *(bool*)((UIntPtr)(&flag)), out *(TSVector*)((UIntPtr)(&tSVector2)), out *(TSVector*)((UIntPtr)(&tSVector)), out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(float*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)), out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(FP*)((UIntPtr)(&fP3)), out *(bool*)((UIntPtr)(&flag4)));
					goto IL_0f5c;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector2)));
					if (b != 7)
					{
						num = 47;
						break;
					}
					goto IL_08c6;
				case 50:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0287;
				case 9:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0b94;
				case 64:
					if ((12) <= b)
					{
						num = 62;
						break;
					}
					goto IL_0415;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 84;
						break;
					}
					goto IL_08c6;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 105;
						break;
					}
					goto IL_08c6;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_08c6;
				case 97:
					value._startTime = fP;
					goto IL_067d;
				case 25:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_09ad;
				case 37:
					value._id = id;
					goto IL_087f;
				case 51:
					{
						if (5 <= b)
						{
							num = 82;
							break;
						}
						goto IL_0f9e;
					}
					IL_0cf9:
					num = 73;
					break;
					IL_0a3d:
					num = 25;
					break;
					IL_024f:
					num = 42;
					break;
					IL_0f5c:
					num = 22;
					break;
					IL_09ad:
					num = 9;
					break;
					IL_0bb8:
					num = 86;
					break;
					IL_05a1:
					num = 31;
					break;
					IL_04b5:
					num = 18;
					break;
					IL_087f:
					num = 50;
					break;
					IL_0287:
					num = 58;
					break;
					IL_1195:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 100 : 77);
						break;
					}
					goto IL_08c6;
					IL_080e:
					num = 64;
					break;
					IL_0f9e:
					num = 96;
					break;
					IL_0fcc:
					num = 38;
					break;
					IL_0f40:
					num = 44;
					break;
					IL_067d:
					num = 102;
					break;
					IL_08c6:
					num = 60;
					break;
					IL_0a31:
					num = 61;
					break;
					IL_0859:
					num = 54;
					break;
					IL_0ac0:
					num = 43;
					break;
					IL_133f:
					num = 4;
					break;
					IL_0d9b:
					num = 36;
					break;
					IL_0b94:
					num = 79;
					break;
					IL_0b88:
					num = 35;
					break;
					IL_0415:
					num = 74;
					break;
					IL_08d2:
					num = 107;
					break;
					IL_0d1c:
					num = 51;
					break;
					IL_0ced:
					num = 71;
					break;
					IL_1123:
					num = 89;
					break;
					IL_054b:
					num = 32;
					break;
					IL_115c:
					num = 52;
					break;
					IL_12a9:
					num = 17;
					break;
					IL_0865:
					num = 20;
					break;
					IL_05bc:
					num = 88;
					break;
				}
			}
		}
	}
}
