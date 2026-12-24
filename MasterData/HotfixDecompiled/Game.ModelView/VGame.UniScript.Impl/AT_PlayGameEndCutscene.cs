namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放结算Cutscene", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayGameEndCutscene : AT_PlayCutscene, IMemoryPackable<AT_PlayGameEndCutscene>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayGameEndCutsceneFormatter : MemoryPackFormatter<AT_PlayGameEndCutscene>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayGameEndCutscene value)
			{
				AT_PlayGameEndCutscene.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayGameEndCutscene value)
			{
				AT_PlayGameEndCutscene.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bAttack")]
		[MemoryPackOrder(0)]
		public bool bAttack = (byte)(1) != 0;

		static AT_PlayGameEndCutscene()
		{
			AT_PlayGameEndCutscene.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_737_default;
			__obf_state_737_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayGameEndCutscene>())
				{
					goto __obf_state_737_0;
				}
				goto IL_0034;
			__obf_state_737_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayGameEndCutscene[]>())
				{
					goto __obf_state_737_2;
				}
				return;
			__obf_state_737_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayGameEndCutscene[]>)(new ArrayFormatter<AT_PlayGameEndCutscene>()));
				return;
			__obf_state_737_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayGameEndCutscene>)(new AT_PlayGameEndCutsceneFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_737_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayGameEndCutscene? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.bAttack, in value.startTime);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayGameEndCutscene? value)
		{
			int num = 28;
			byte b = default;
			bool flag = default;
			bool isUserDisabled = default;
			float num3 = default;
			string text = default;
			byte b2 = default;
			int num2 = default;
			AT_PlayGameEndCutscene aT_PlayGameEndCutscene = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 2:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_045c;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_05f6;
				case 5:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					flag = value.bAttack;
					num3 = value.startTime;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					goto IL_051d;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_05f6;
				case 33:
					value.res = text;
					goto IL_02c9;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_05f6;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_05f6;
				case 26:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02c9;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					_ = 4;
					goto IL_05f6;
				case 29:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0290;
				case 22:
					if (value == null)
					{
						goto IL_02bd;
					}
					goto IL_051d;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_05f6;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.res = text;
					value.bAttack = flag;
					value.startTime = num3;
					goto IL_034d;
				case 17:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_034d;
				case 34:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 3);
					break;
				case 21:
					value.startTime = num3;
					goto IL_034d;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0450;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0450;
				case 3:
					num = ((value != null) ? 5 : 18);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 13);
					}
					else
					{
						num = 42;
					}
					break;
				case 13:
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_068a;
				case 19:
					num = ((b <= b2) ? 40 : 11);
					break;
				case 31:
					value.res = text;
					goto IL_0290;
				case 38:
					value = new AT_PlayGameEndCutscene();
					num = (MemoryPackSerializer.release ? 32 : 35);
					break;
				case 14:
					num4 = 4;
					goto IL_068a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, float>(out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&num3)));
					goto IL_02bd;
				case 37:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_034d;
				case 27:
					value.startTime = num3;
					goto IL_034d;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_02e1;
				case 0:
					return;
				case 10:
					value.bAttack = flag;
					goto IL_045c;
				case 25:
					value.bAttack = flag;
					goto IL_00db;
				case 40:
					num = ((value != null) ? 23 : 30);
					break;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_05f6;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayGameEndCutscene)), ((b2)), ((b)));
					goto IL_034d;
				case 39:
				{
					AT_PlayGameEndCutscene? obj = value;
					if (obj == null)
					{
						aT_PlayGameEndCutscene = obj;
						num = 0;
					}
					else
					{
						aT_PlayGameEndCutscene = obj;
						num = 8;
					}
					break;
				}
				case 23:
					isUserDisabled = value._isUserDisabled;
					text = value.res;
					flag = value.bAttack;
					num3 = value.startTime;
					goto IL_01bc;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e1;
				case 30:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					flag = (byte)(0) != 0;
					num3 = 1913848805;
					goto IL_01bc;
				case 42:
					value = null;
					goto IL_034d;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_05f6;
				case 7:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_00db;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayGameEndCutscene)).OnAfterDeserialize();
						return;
					}
					IL_01bc:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 9);
						break;
					}
					goto IL_05f6;
					IL_02c9:
					num = 2;
					break;
					IL_034d:
					num = 39;
					break;
					IL_00db:
					num = 37;
					break;
					IL_02e1:
					num = 29;
					break;
					IL_02bd:
					num = 38;
					break;
					IL_051d:
					num = 1;
					break;
					IL_0290:
					num = 7;
					break;
					IL_068a:
					num2 = num4;
					num = 34;
					break;
					IL_045c:
					num = 17;
					break;
					IL_05f6:
					num = 22;
					break;
					IL_0450:
					num = 26;
					break;
				}
			}
		}
	}
}
