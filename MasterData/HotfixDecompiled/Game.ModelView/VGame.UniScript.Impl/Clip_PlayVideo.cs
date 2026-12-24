namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放视频", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[ViewScript]
	public class Clip_PlayVideo : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<Clip_PlayVideo>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class Clip_PlayVideoFormatter : MemoryPackFormatter<Clip_PlayVideo>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Clip_PlayVideo value)
			{
				Clip_PlayVideo.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Clip_PlayVideo value)
			{
				Clip_PlayVideo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("VideoUrl")]
		[Game.Base.UniScript.CanvasCore.Design.Name("视频URL", 0)]
		[MemoryPackOrder(1)]
		public string VideoUrl;

		[NonSerialized]
		[MemoryPackIgnore]
		public bool IsReplayingIntro;

		static Clip_PlayVideo()
		{
			Clip_PlayVideo.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_788_default;
			__obf_state_788_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Clip_PlayVideo[]>)(new ArrayFormatter<Clip_PlayVideo>()));
				return;
			__obf_state_788_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Clip_PlayVideo>)(new Clip_PlayVideoFormatter()));
				goto IL_005e;
			__obf_state_788_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Clip_PlayVideo[]>())
				{
					goto __obf_state_788_3;
				}
				return;
			__obf_state_788_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Clip_PlayVideo>())
					{
						goto __obf_state_788_1;
					}
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_788_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Clip_PlayVideo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteString(value.VideoUrl);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Clip_PlayVideo? value)
		{
			int num = 13;
			byte b = default;
			int id = default;
			int uid = default;
			FP fP = default;
			byte b2 = default;
			bool enable = default;
			int num2 = default;
			string videoUrl = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_046d;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_06c6;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_06c6;
				case 43:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0179;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_06c6;
				case 7:
					value._startTime = fP;
					goto IL_013e;
				case 37:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(Clip_PlayVideo)), ((b2)), ((b)));
					return;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_06c6;
				case 29:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.VideoUrl = videoUrl;
					return;
				case 6:
					value._startTime = fP;
					goto IL_06f6;
				case 4:
					value.VideoUrl = videoUrl;
					return;
				case 10:
					value._uid = uid;
					goto IL_0179;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_040d;
				case 40:
					num = ((value == null) ? 18 : 30);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_06c6;
				case 41:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06f6;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					videoUrl = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_062a;
				case 0:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0206;
				case 42:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 40);
					break;
				case 33:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_013e;
				case 27:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_00c3;
				case 3:
					value = new Clip_PlayVideo();
					num = ((!MemoryPackSerializer.release) ? 11 : 27);
					break;
				case 28:
					value.VideoUrl = videoUrl;
					return;
				case 15:
					value._id = id;
					goto IL_040d;
				case 5:
					value = null;
					return;
				case 23:
					value._enable = enable;
					goto IL_0206;
				case 38:
					value._enable = enable;
					goto IL_0331;
				case 30:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					videoUrl = value.VideoUrl;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					videoUrl = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_05d2;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_06c6;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_06c6;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_06c6;
				case 2:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					videoUrl = value.VideoUrl;
					goto IL_0355;
				case 24:
					videoUrl = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
					}
					goto IL_06c6;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 5;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 42;
					break;
				case 17:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0331;
				case 35:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					videoUrl = null;
					goto IL_0355;
				case 32:
					videoUrl = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 5;
					goto IL_06c6;
				case 14:
					value._id = id;
					goto IL_00c3;
				case 25:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 34:
					value._uid = uid;
					goto IL_046d;
				case 1:
					if (value != null)
					{
						goto IL_05d2;
					}
					goto IL_062a;
				case 31:
					num = ((b > b2) ? 19 : 12);
					break;
				case 12:
					{
						num = ((value == null) ? 35 : 2);
						break;
					}
					IL_062a:
					num = 3;
					break;
					IL_046d:
					num = 25;
					break;
					IL_06c6:
					num = 1;
					break;
					IL_0179:
					num = 37;
					break;
					IL_040d:
					num = 33;
					break;
					IL_0355:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 26);
						break;
					}
					goto IL_06c6;
					IL_06f6:
					num = 17;
					break;
					IL_05d2:
					num = 29;
					break;
					IL_0331:
					num = 21;
					break;
					IL_00c3:
					num = 41;
					break;
					IL_013e:
					num = 0;
					break;
					IL_0206:
					num = 43;
					break;
				}
			}
		}
	}
}
