namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(DirectorLightTimelineTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.CanvasCore.Design.Name("导演全局光照参数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("导演全局光照参数", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("灯光")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_DirectorLight : KeyableActionClip, IMemoryPackable<CLIP_DirectorLight>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_DirectorLightFormatter : MemoryPackFormatter<CLIP_DirectorLight>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_DirectorLight value)
			{
				CLIP_DirectorLight.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_DirectorLight value)
			{
				CLIP_DirectorLight.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_length")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal FP _length = (FP)(1);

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
				TerrainViewComponent terrainViewComponent = default;
				ET.Scene scene = default;
								goto __obf_state_827_default;
				__obf_state_827_3:
					terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					if (terrainViewComponent != null)
					{
						goto __obf_state_827_0;
					}
					goto IL_0063;
				__obf_state_827_0:
					return ((TerrainViewComponent)(terrainViewComponent)).TerrainRoot;
				__obf_state_827_default:
					scene = SceneUtil.FirstCurrentScene();
					if (scene != null)
					{
						goto __obf_state_827_3;
					}
					goto IL_0063;
				__obf_state_827_2:
					{
						Log.Error((string)("CLIP_DirectorLight: animatedParametersTarget terrainViewComponent.TerrainRoot is null"));
						return null;
					}
				IL_0063:
					goto __obf_state_827_2;


			}
		}

		static CLIP_DirectorLight()
		{
			CLIP_DirectorLight.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_828_default;
			__obf_state_828_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_DirectorLight>)(new CLIP_DirectorLightFormatter()));
				goto IL_0037;
			__obf_state_828_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.Animation.EaseType>())
				{
					goto __obf_state_828_0;
				}
				return;
			__obf_state_828_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_DirectorLight[]>())
				{
					goto __obf_state_828_4;
				}
				goto IL_0074;
			__obf_state_828_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>)(new UnmanagedFormatter<Game.Base.UniScript.CanvasCore.Animation.EaseType>()));
				return;
			__obf_state_828_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_DirectorLight>())
				{
					goto __obf_state_828_5;
				}
				goto IL_0037;
			__obf_state_828_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_DirectorLight[]>)(new ArrayFormatter<CLIP_DirectorLight>()));
					goto IL_0074;
				}
			IL_0037:
				goto __obf_state_828_3;
			IL_0074:
				goto __obf_state_828_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_DirectorLight? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.interpolation, in value._blendOut, in value._blendIn);
			writer.WritePackable(in value._animationData);
			writer.WriteUnmanaged(in value._id, in value._startTime, in value._enable, in value._uid, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_DirectorLight? value)
		{
			int num = 7;
			byte b = default;
			VGame.ModelView.UniScript.Timeline.AnimationDataCollection animationDataCollection = default;
			FP fP3 = default;
			Game.Base.UniScript.CanvasCore.Animation.EaseType easeType = default;
			int uid = default;
			FP fP2 = default;
			FP fP = default;
			int id = default;
			bool enable = default;
			FP fP4 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_029d;
				case 44:
					value._animationData = animationDataCollection;
					goto IL_07cc;
				case 16:
					value = new CLIP_DirectorLight();
					num = ((!MemoryPackSerializer.release) ? 19 : 2);
					break;
				case 24:
					value._startTime = fP3;
					goto IL_0684;
				case 30:
					if (value == null)
					{
						goto IL_020d;
					}
					goto IL_0273;
				case 63:
					value._startTime = fP3;
					goto IL_05e8;
				case 59:
					num = ((value != null) ? 38 : 26);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_0a21;
				case 62:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_015e;
				case 46:
					value.interpolation = easeType;
					goto IL_07e4;
				case 20:
					value.interpolation = easeType;
					goto IL_09c9;
				case 36:
					value._uid = uid;
					goto IL_0945;
				case 32:
					if (5 <= b)
					{
						num = 56;
						break;
					}
					goto IL_055a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != (1))
					{
						num = 49;
						break;
					}
					goto IL_0a21;
				case 35:
					if (8 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0a79;
				case 27:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0945;
				case 19:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_09c9;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0a21;
				case 1:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_02b5;
				case 51:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0542;
				case 38:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP2 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP4 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					goto IL_0273;
				case 23:
					value._id = id;
					goto IL_02fd;
				case 56:
					value._id = id;
					goto IL_055a;
				case 13:
					num = ((b > b2) ? 22 : 48);
					break;
				case 53:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0644;
				case 33:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07cc;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType, FP, FP>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)), out *(FP*)((UIntPtr)(&fP)), out *(FP*)((UIntPtr)(&fP2)));
					animationDataCollection = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<VGame.ModelView.UniScript.Timeline.AnimationDataCollection>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP3)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(FP*)((UIntPtr)(&fP4)));
					goto IL_020d;
				case 48:
					num = ((value == null) ? 25 : 42);
					break;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					if (b != 9)
					{
					}
					goto IL_0a21;
				case 25:
					easeType = (Game.Base.UniScript.CanvasCore.Animation.EaseType)(0);
					fP = default;
					fP2 = default;
					animationDataCollection = null;
					id = 0;
					fP3 = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					fP4 = default;
					goto IL_0139;
				case 52:
					value._enable = enable;
					goto IL_0b34;
				case 47:
					if (9 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_0a21;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0a21;
				case 10:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_05e8;
				case 66:
					if (9 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.CanvasCore.Animation.EaseType>(out *(Game.Base.UniScript.CanvasCore.Animation.EaseType*)((UIntPtr)(&easeType)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 55;
						break;
					}
					goto IL_0a21;
				case 39:
					value._length = fP4;
					return;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_0a21;
				case 64:
					value = null;
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_0a21;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0a21;
				case 67:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07a8;
				case 9:
					value.interpolation = easeType;
					value._blendOut = fP;
					value._blendIn = fP2;
					value._animationData = animationDataCollection;
					value._id = id;
					value._startTime = fP3;
					value._enable = enable;
					value._uid = uid;
					value._length = fP4;
					return;
				case 17:
					b2 = (byte)num2;
					num = ((b == b2) ? 59 : 13);
					break;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP4)));
					_ = 9;
					goto IL_0a21;
				case 60:
					value._enable = enable;
					goto IL_0644;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(VGame.ModelView.UniScript.Timeline.AnimationDataCollection?*)((UIntPtr)(&animationDataCollection)));
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0a21;
				case 37:
					value._blendIn = fP2;
					goto IL_02b5;
				case 11:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0684;
				case 50:
					value._length = fP4;
					return;
				case 29:
					value._blendOut = fP;
					goto IL_0542;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_DirectorLight)), ((b2)), ((b)));
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 64;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 9 : 9);
					num = 17;
					break;
				case 42:
					easeType = value.interpolation;
					fP = value._blendOut;
					fP2 = value._blendIn;
					animationDataCollection = value._animationData;
					id = value._id;
					fP3 = value._startTime;
					enable = value._enable;
					uid = value._uid;
					fP4 = value._length;
					goto IL_0139;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0a21;
				case 31:
					value._uid = uid;
					goto IL_0a79;
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_07e4;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 8)
					{
						num = 45;
						break;
					}
					goto IL_0a21;
				case 34:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b34;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_0a21;
				case 43:
					value._animationData = animationDataCollection;
					goto IL_029d;
				case 57:
					value._blendIn = fP2;
					goto IL_015e;
				case 12:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_02fd;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP3)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0a21;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_0a21;
				case 6:
					value._blendOut = fP;
					goto IL_07a8;
				case 55:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						if (b != 2)
						{
							num = 41;
							break;
						}
						goto IL_0a21;
					}
					IL_02fd:
					num = 10;
					break;
					IL_0542:
					num = 1;
					break;
					IL_05e8:
					num = 34;
					break;
					IL_02b5:
					num = 33;
					break;
					IL_020d:
					num = 16;
					break;
					IL_0273:
					num = 9;
					break;
					IL_0a79:
					num = 66;
					break;
					IL_0684:
					num = 53;
					break;
					IL_07a8:
					num = 62;
					break;
					IL_055a:
					num = 11;
					break;
					IL_0945:
					num = 47;
					break;
					IL_09c9:
					num = 51;
					break;
					IL_07e4:
					num = 67;
					break;
					IL_0b34:
					num = 35;
					break;
					IL_0139:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 28);
						break;
					}
					goto IL_0a21;
					IL_015e:
					num = 54;
					break;
					IL_029d:
					num = 32;
					break;
					IL_0a21:
					num = 30;
					break;
					IL_0644:
					num = 27;
					break;
					IL_07cc:
					num = 12;
					break;
				}
			}
		}
	}
}
