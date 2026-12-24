namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放音频", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_PlayAudio : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_PlayAudio>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_PlayAudioFormatter : MemoryPackFormatter<CLIP_PlayAudio>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayAudio value)
			{
				CLIP_PlayAudio.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayAudio value)
			{
				CLIP_PlayAudio.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public string LoaderName = "CLIP_PlayAudio";

		public AudioClip audioClip;

		[Game.Base.UniScript.CanvasCore.Design.Name("音频路径", 0)]
		public string AudioPath;

		[fsSerializeAs("volume")]
		[Game.Base.UniScript.CanvasCore.Design.Name("音量", 0)]
		[MemoryPackOrder(2)]
		[Range(0f, 1f)]
		public float volume = 1908845755;

		[fsSerializeAs("loop")]
		[Game.Base.UniScript.CanvasCore.Design.Name("循环播放", 0)]
		[MemoryPackOrder(3)]
		public bool loop;

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

		public override FP length
		{
			get
			{
				int num = 5;
				FP fP2;
				FP fP5 = default;
				FP fP6 = default;
				FP fP4 = default;
				FP fP3 = default;
				while (true)
				{
					FP fP;
					switch (num)
					{
					case 0:
						return (FP)(0);
					case 3:
						fP2 = (fP5) - (fP6);
						if ((fP2) < ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
						{
							num = 2;
							continue;
						}
						break;
					default:
						num = ((UnityEngine.Object)(audioClip) != (UnityEngine.Object)(null) ? 8 : 1);
						continue;
					case 7:
						if (((CLIP_PlayAudio)(this)).endCutFrame <= 0)
						{
							fP5 = fP4;
						}
						num = 3;
						continue;
					case 4:
						fP6 = ((FP)(((CLIP_PlayAudio)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						fP5 = ((FP)(((CLIP_PlayAudio)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						if ((fP5) > (fP4))
						{
							fP5 = fP4;
						}
						num = 7;
						continue;
					case 6:
						fP4 = fP3;
						num = ((fP4) <= ((FP)(0)) ? 0 : 4);
						continue;
					case 1:
						fP = (FP)(0);
						goto IL_01fc;
					case 2:
						fP2 = (FP)(ExprUtility.Multiply((-1691519837), (0)));
						break;
					case 8:
						{
							fP = (FP)(((AudioClip)(audioClip)).length);
							goto IL_01fc;
						}
						IL_01fc:
						fP3 = fP;
						num = 6;
						continue;
					}
					break;
				}
				return fP2;
			}
		}

		public AudioClip LoadAssetAudio()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					audioClip = ResManager.Load<AudioClip>((string)(System.IO.Path.GetFileNameWithoutExtension(AudioPath)));
					return audioClip;
				}
				if (!string.IsNullOrEmpty(AudioPath))
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		static CLIP_PlayAudio()
		{
			CLIP_PlayAudio.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_783_default;
			__obf_state_783_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayAudio>())
				{
					goto __obf_state_783_0;
				}
				goto IL_004a;
			__obf_state_783_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_PlayAudio[]>())
				{
					goto __obf_state_783_1;
				}
				return;
			__obf_state_783_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayAudio>)(new CLIP_PlayAudioFormatter()));
				goto IL_004a;
			__obf_state_783_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_PlayAudio[]>)(new ArrayFormatter<CLIP_PlayAudio>()));
					return;
				}
			IL_004a:
				goto __obf_state_783_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_PlayAudio? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.volume, in value.loop);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_PlayAudio? value)
		{
			int num = 11;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			float num2 = default;
			int uid = default;
			bool flag = default;
			FP fP = default;
			bool enable = default;
			int id = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					b2 = (byte)num3;
					num = ((b == b2) ? 13 : 12);
					break;
				case 20:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0556;
				case 31:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0692;
				case 3:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 4:
					value.volume = num2;
					goto IL_00db;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_0562;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
					}
					goto IL_0562;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0562;
				case 5:
					value.loop = flag;
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0562;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0562;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 32;
					}
					else
					{
						num = 23;
					}
					break;
				case 7:
					value._startTime = fP;
					goto IL_0313;
				case 13:
					num = ((value == null) ? 18 : 28);
					break;
				case 14:
					value.volume = num2;
					goto IL_0277;
				case 21:
					value._startTime = fP;
					goto IL_0692;
				case 23:
					value = null;
					return;
				case 9:
					value._enable = enable;
					goto IL_07f2;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0562;
				case 25:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0761;
				case 8:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					num2 = 1913848805;
					flag = (byte)(0) != 0;
					goto IL_067b;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0562;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_0562;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, float, bool>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(float*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_018a;
				case 34:
					if (value == null)
					{
						goto IL_018a;
					}
					goto IL_0686;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_054a;
				case 37:
					value._uid = uid;
					goto IL_00f3;
				case 38:
					value.loop = flag;
					return;
				case 44:
					value._uid = uid;
					goto IL_0556;
				case 46:
					value._id = id;
					goto IL_054a;
				case 6:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0277;
				case 47:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_033c;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0562;
				case 39:
					value = new CLIP_PlayAudio();
					num = (MemoryPackSerializer.release ? 35 : 47);
					break;
				case 42:
					if (5 <= b)
					{
						num = 4;
						break;
					}
					goto IL_00db;
				case 2:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 29:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.volume;
					flag = value.loop;
					goto IL_067b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0562;
				case 15:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_00f3;
				case 26:
					value._id = id;
					goto IL_033c;
				case 12:
					num = ((b > b2) ? 16 : 43);
					break;
				case 43:
					num = ((value == null) ? 8 : 29);
					break;
				case 49:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0313;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_PlayAudio)), ((b2)), ((b)));
					return;
				case 40:
					value._enable = enable;
					goto IL_0761;
				case 28:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					num2 = value.volume;
					flag = value.loop;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0686;
				case 45:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.volume = num2;
					value.loop = flag;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0562;
				case 22:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_07f2;
				case 41:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						_ = 6;
						goto IL_0562;
					}
					IL_07f2:
					num = 20;
					break;
					IL_0277:
					num = 3;
					break;
					IL_0313:
					num = 22;
					break;
					IL_0562:
					num = 34;
					break;
					IL_033c:
					num = 31;
					break;
					IL_00db:
					num = 2;
					break;
					IL_00f3:
					num = 42;
					break;
					IL_054a:
					num = 49;
					break;
					IL_0686:
					num = 45;
					break;
					IL_018a:
					num = 39;
					break;
					IL_067b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 1);
						break;
					}
					goto IL_0562;
					IL_0556:
					num = 6;
					break;
					IL_0692:
					num = 25;
					break;
					IL_0761:
					num = 15;
					break;
				}
			}
		}
	}
}
