namespace VGame.UniScript.Impl
{
	[Name("攻击结束", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("攻击结束", "")]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("攻击事件")]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_AttackEnd : ActionClip, IMemoryPackable<CLIP_AttackEnd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_AttackEndFormatter : MemoryPackFormatter<CLIP_AttackEnd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_AttackEnd value)
			{
				CLIP_AttackEnd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_AttackEnd value)
			{
				CLIP_AttackEnd.Deserialize(ref reader, ref value);
			}
		}

		static CLIP_AttackEnd()
		{
			CLIP_AttackEnd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2323_default;
			__obf_state_2323_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_AttackEnd[]>())
				{
					goto __obf_state_2323_3;
				}
				return;
			__obf_state_2323_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_AttackEnd>())
				{
					goto __obf_state_2323_1;
				}
				goto IL_0042;
			__obf_state_2323_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_AttackEnd[]>)(new ArrayFormatter<CLIP_AttackEnd>()));
				return;
			__obf_state_2323_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_AttackEnd>)(new CLIP_AttackEndFormatter()));
					goto IL_0042;
				}
			IL_0042:
				goto __obf_state_2323_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_AttackEnd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_AttackEnd? value)
		{
			int num = 18;
			byte b = default;
			int uid = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 39:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_014a;
				case 7:
					num2 = 4;
					goto IL_064b;
				case 15:
					value = new CLIP_AttackEnd();
					num = (MemoryPackSerializer.release ? 10 : 30);
					break;
				case 30:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0270;
				case 14:
					if (value != null)
					{
						goto IL_03b8;
					}
					goto IL_04a8;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
					}
					goto IL_0417;
				case 10:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0358;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0417;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out id, out fP, out enable, out uid);
					goto IL_04a8;
				case 36:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0370;
				case 26:
					value._uid = uid;
					return;
				case 13:
					value._uid = uid;
					return;
				case 1:
					value._startTime = fP;
					goto IL_00b3;
				case 2:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					goto IL_0179;
				case 6:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 16:
					value._enable = enable;
					goto IL_0370;
				case 31:
					value._id = id;
					goto IL_0358;
				case 0:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0364;
				case 17:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					goto IL_0179;
				case 33:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					_ = 4;
					goto IL_0417;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0417;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0417;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 13;
						break;
					}
					return;
				case 32:
					value._enable = enable;
					goto IL_0364;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_AttackEnd)), ((b2)), ((b)));
					return;
				case 38:
					value._startTime = fP;
					goto IL_014a;
				case 22:
					value._id = id;
					goto IL_0270;
				case 29:
					num = ((value != null) ? 17 : 2);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0417;
				case 21:
					value = null;
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0417;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0417;
				case 27:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_00b3;
				case 28:
					num = ((value != null) ? 5 : 20);
					break;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 34 : 28);
					break;
				case 34:
					num = ((b > b2) ? 25 : 29);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 7);
					}
					else
					{
						num = 21;
					}
					break;
				case 11:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_064b;
				case 5:
					{
						id = value._id;
						fP = value._startTime;
						enable = value._enable;
						uid = value._uid;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
						goto IL_03b8;
					}
					IL_0270:
					num = 27;
					break;
					IL_00b3:
					num = 36;
					break;
					IL_0370:
					num = 6;
					break;
					IL_014a:
					num = 0;
					break;
					IL_0358:
					num = 39;
					break;
					IL_0417:
					num = 14;
					break;
					IL_03b8:
					num = 33;
					break;
					IL_04a8:
					num = 15;
					break;
					IL_0364:
					num = 19;
					break;
					IL_0179:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 8);
						break;
					}
					goto IL_0417;
					IL_064b:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}
	}
}
