namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Text", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(Game.Base.UniScript.TL.ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("动画")]
	[ViewScript]
	[ExecuteInEdit]
	public class CLIP_ShowText : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_ShowText>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_ShowTextFormatter : MemoryPackFormatter<CLIP_ShowText>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ShowText value)
			{
				CLIP_ShowText.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_ShowText value)
			{
				CLIP_ShowText.Deserialize(ref reader, ref value);
			}
		}

		public string textContent = "";

		public UnityEngine.UI.Text textConponent;

		public int startCutFrame { get; set; }

		public int endCutFrame { get; set; }

		public override FP length
		{
			get
			{
				int num = 3;
				FP fP2;
				while (true)
				{
					switch (num)
					{
					case 2:
						fP2 = (FP)(0);
						break;
					case 1:
					{
						FP fP = ((FP)(((CLIP_ShowText)(this)).startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal);
						fP2 = (((FP)(((CLIP_ShowText)(this)).endCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)) - (fP);
						if ((fP2) < ((FP)(0)))
						{
							num = 2;
							continue;
						}
						break;
					}
					default:
					{
						TraceRt.ViewEnter((36318110));
						bool flag = ((Game.Base.UniScript.TL.ActionClip)(this)).isValid;
						TraceRt.ViewExit();
						num = ((!flag) ? 0 : 1);
						continue;
					}
					case 0:
						return (FP)(0);
					}
					break;
				}
				return fP2;
			}
		}

		static CLIP_ShowText()
		{
			CLIP_ShowText.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_809_default;
			__obf_state_809_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ShowText>())
				{
					goto __obf_state_809_0;
				}
				goto IL_003d;
			__obf_state_809_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ShowText>)(new CLIP_ShowTextFormatter()));
				goto IL_003d;
			__obf_state_809_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_ShowText[]>())
				{
					goto __obf_state_809_1;
				}
				return;
			__obf_state_809_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_ShowText[]>)(new ArrayFormatter<CLIP_ShowText>()));
					return;
				}
			IL_003d:
				goto __obf_state_809_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_ShowText? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_ShowText? value)
		{
			int num = 4;
			byte b = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			int uid = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 18);
					}
					else
					{
						num = 38;
					}
					break;
				case 10:
					num2 = 4;
					goto IL_065a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					goto IL_064e;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_01a4;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_01a4;
				case 28:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0255;
				case 13:
					value._startTime = fP;
					goto IL_02b5;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 35);
					break;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_ShowText)), ((b2)), ((b)));
					return;
				case 22:
					value._uid = uid;
					return;
				case 11:
					value._uid = uid;
					return;
				case 17:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_02b5;
				case 15:
					value._id = id;
					goto IL_0255;
				case 18:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_065a;
				case 36:
					num = ((value == null) ? 31 : 5);
					break;
				case 0:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 25:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_00c8;
				case 38:
					value = null;
					return;
				case 5:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					goto IL_015f;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_01a4;
				case 29:
					value._id = id;
					goto IL_0442;
				case 9:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					goto IL_0332;
				case 12:
					if (value != null)
					{
						goto IL_0332;
					}
					goto IL_064e;
				case 24:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_02e4;
				case 32:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 21:
					value._enable = enable;
					goto IL_00c8;
				case 14:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 30;
						break;
					}
					goto IL_01a4;
				case 35:
					num = ((value == null) ? 7 : 9);
					break;
				case 6:
					num = ((b > b2) ? 3 : 36);
					break;
				case 23:
					value = new CLIP_ShowText();
					num = (MemoryPackSerializer.release ? 28 : 19);
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_01a4;
				case 31:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015f;
				case 33:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_059d;
				case 1:
					value._startTime = fP;
					goto IL_059d;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
					}
					goto IL_01a4;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_01a4;
				case 16:
					value._enable = enable;
					goto IL_02e4;
				case 19:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0442;
				case 2:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						if (b != 2)
						{
							num = 39;
							break;
						}
						goto IL_01a4;
					}
					IL_059d:
					num = 25;
					break;
					IL_01a4:
					num = 12;
					break;
					IL_064e:
					num = 23;
					break;
					IL_02e4:
					num = 0;
					break;
					IL_0332:
					num = 14;
					break;
					IL_0442:
					num = 17;
					break;
					IL_02b5:
					num = 24;
					break;
					IL_015f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 26);
						break;
					}
					goto IL_01a4;
					IL_0255:
					num = 33;
					break;
					IL_00c8:
					num = 32;
					break;
					IL_065a:
					num3 = num2;
					num = 20;
					break;
				}
			}
		}
	}
}
