namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Plays a 'Beep' in editor only", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DebugBeep : ActionTask, IMemoryPackable<DebugBeep>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DebugBeepFormatter : MemoryPackFormatter<DebugBeep>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugBeep value)
			{
				DebugBeep.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DebugBeep value)
			{
				DebugBeep.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(DebugBeep?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((49333403));
			goto IL_0029;
		}

		static DebugBeep()
		{
			DebugBeep.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_45_default;
			__obf_state_45_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DebugBeep>())
				{
					goto __obf_state_45_0;
				}
				goto IL_003c;
			__obf_state_45_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugBeep>)(new DebugBeepFormatter()));
				goto IL_003c;
			__obf_state_45_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugBeep[]>)(new ArrayFormatter<DebugBeep>()));
				return;
			__obf_state_45_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DebugBeep[]>())
					{
						goto __obf_state_45_1;
					}
					return;
				}
			IL_003c:
				goto __obf_state_45_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugBeep? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DebugBeep? value)
		{
			int num = 7;
			DebugBeep debugBeep = default;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 18:
				{
					DebugBeep? obj = value;
					if (obj == null)
					{
						debugBeep = obj;
						num = 24;
					}
					else
					{
						debugBeep = obj;
						num = 1;
					}
					break;
				}
				case 17:
					num = ((value != null) ? 20 : 16);
					break;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0222;
				case 0:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0312;
				case 21:
					num3 = 1;
					goto IL_0312;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_01b1;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0100;
				case 4:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_01b1;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DebugBeep)), ((b2)), ((b)));
					goto IL_01b1;
				case 11:
					num = ((value == null) ? 2 : 13);
					break;
				case 22:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 11);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 0);
					}
					else
					{
						num = 3;
					}
					break;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b1;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0217;
				case 24:
					return;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
					}
					goto IL_0222;
				case 15:
					if (value != null)
					{
						goto IL_010b;
					}
					goto IL_0217;
				case 19:
					num = ((b > b2) ? 12 : 17);
					break;
				case 3:
					value = null;
					goto IL_01b1;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b1;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b1;
				case 10:
					value = new DebugBeep();
					num = ((!MemoryPackSerializer.release) ? 23 : 4);
					break;
				case 13:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_010b;
				case 20:
					isUserDisabled = value._isUserDisabled;
					goto IL_0100;
				case 1:
					{
						((Task)(debugBeep)).OnAfterDeserialize();
						return;
					}
					IL_0312:
					num2 = num3;
					num = 22;
					break;
					IL_0100:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 8);
						break;
					}
					goto IL_0222;
					IL_010b:
					num = 14;
					break;
					IL_0217:
					num = 10;
					break;
					IL_0222:
					num = 15;
					break;
					IL_01b1:
					num = 18;
					break;
				}
			}
		}
	}
}
