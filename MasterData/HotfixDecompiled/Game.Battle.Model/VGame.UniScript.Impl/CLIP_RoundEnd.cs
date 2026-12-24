namespace VGame.UniScript.Impl
{
	[Name("轮次结束", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("轮次结束", "")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("攻击事件")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_RoundEnd : ActionClip, IMemoryPackable<CLIP_RoundEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_RoundEndFormatter : MemoryPackFormatter<CLIP_RoundEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RoundEnd value)
			{
				CLIP_RoundEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_RoundEnd value)
			{
				CLIP_RoundEnd.Deserialize(ref reader, ref value);
			}
		}

		static CLIP_RoundEnd()
		{
			CLIP_RoundEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2359_default;
			__obf_state_2359_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RoundEnd[]>)(new ArrayFormatter<CLIP_RoundEnd>()));
				return;
			__obf_state_2359_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_RoundEnd>)(new CLIP_RoundEndFormatter()));
				goto IL_0064;
			__obf_state_2359_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RoundEnd>())
				{
					goto __obf_state_2359_3;
				}
				goto IL_0064;
			__obf_state_2359_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_RoundEnd[]>())
					{
						goto __obf_state_2359_2;
					}
					return;
				}
			IL_0064:
				goto __obf_state_2359_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_RoundEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_RoundEnd? value)
		{
			int num = 15;
			bool enable = default;
			byte b = default;
			FP fP = default;
			int uid = default;
			int id = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_05da;
				case 29:
					num = ((value == null) ? 16 : 17);
					break;
				case 10:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_02f7;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_05da;
				case 27:
					value._uid = uid;
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_05da;
				case 11:
					num2 = 4;
					goto IL_0651;
				case 19:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0333;
				case 25:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02ce;
				case 9:
					value._id = id;
					goto IL_051f;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0112;
				case 18:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 16:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0248;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 7);
					}
					else
					{
						num = 5;
					}
					break;
				case 35:
					b2 = (byte)num3;
					num = ((b != b2) ? 34 : 36);
					break;
				case 13:
					value._startTime = fP;
					goto IL_0625;
				case 5:
					value = null;
					return;
				case 7:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0651;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_05da;
				case 33:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_051f;
				case 34:
					num = ((b > b2) ? 30 : 29);
					break;
				case 0:
					value._enable = enable;
					goto IL_02ce;
				case 32:
					value._enable = enable;
					goto IL_0333;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 4;
					goto IL_05da;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_05da;
				case 22:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					goto IL_01be;
				case 24:
					if (value != null)
					{
						goto IL_01be;
					}
					goto IL_05f2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_05da;
				case 37:
					value._uid = uid;
					return;
				case 39:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0625;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_RoundEnd)), ((b2)), ((b)));
					return;
				case 17:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					goto IL_0248;
				case 36:
					num = ((value != null) ? 22 : 31);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out id, out fP, out enable, out uid);
					goto IL_05f2;
				case 20:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					return;
				case 2:
					value = new CLIP_RoundEnd();
					num = (MemoryPackSerializer.release ? 33 : 3);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_05da;
				case 21:
					value._id = id;
					goto IL_0112;
				case 28:
					value._startTime = fP;
					goto IL_02f7;
				case 38:
					{
						if (4 <= b)
						{
							num = 27;
							break;
						}
						return;
					}
					IL_05da:
					num = 24;
					break;
					IL_0112:
					num = 39;
					break;
					IL_05f2:
					num = 2;
					break;
					IL_01be:
					num = 20;
					break;
					IL_051f:
					num = 10;
					break;
					IL_02f7:
					num = 25;
					break;
					IL_02ce:
					num = 38;
					break;
					IL_0625:
					num = 19;
					break;
					IL_0333:
					num = 18;
					break;
					IL_0651:
					num3 = num2;
					num = 35;
					break;
					IL_0248:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 26);
						break;
					}
					goto IL_05da;
				}
			}
		}
	}
}
