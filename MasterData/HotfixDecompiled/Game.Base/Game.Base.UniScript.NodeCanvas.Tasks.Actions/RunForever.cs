namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("An action that will simply run forever and never finish", "")]
	[MemoryPackable(GenerateType.Object)]
	public class RunForever : ActionTask, IMemoryPackable<RunForever>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RunForeverFormatter : MemoryPackFormatter<RunForever>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RunForever value)
			{
				RunForever.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RunForever value)
			{
				RunForever.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(RunForever?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static RunForever()
		{
			RunForever.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<RunForever[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<RunForever[]>)(new ArrayFormatter<RunForever>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<RunForever>)(new RunForeverFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<RunForever>())
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RunForever? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RunForever? value)
		{
			int num = 17;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			RunForever runForever = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					value = null;
					goto IL_019e;
				case 19:
					num = ((b2 <= b) ? 10 : 12);
					break;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_01f6;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_019e;
				case 10:
					num = ((value != null) ? 6 : 1);
					break;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
					}
					goto IL_029b;
				case 15:
					if (value == null)
					{
						goto IL_01f6;
					}
					goto IL_0262;
				case 16:
					value = new RunForever();
					num = ((!MemoryPackSerializer.release) ? 21 : 7);
					break;
				case 22:
					num = ((value != null) ? 4 : 0);
					break;
				case 21:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_019e;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_019e;
				case 6:
					isUserDisabled = value._isUserDisabled;
					goto IL_02c5;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_029b;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_019e;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 9 : 23);
					}
					else
					{
						num = 8;
					}
					break;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RunForever)), ((b)), ((b2)));
					goto IL_019e;
				case 9:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0318;
				case 13:
				{
					RunForever? obj = value;
					if (obj == null)
					{
						runForever = obj;
						num = 14;
					}
					else
					{
						runForever = obj;
						num = 11;
					}
					break;
				}
				case 1:
					isUserDisabled = (byte)(0) != 0;
					goto IL_02c5;
				case 23:
					num3 = 1;
					goto IL_0318;
				case 14:
					return;
				case 7:
					if ((1) <= b2)
					{
						num = 3;
						break;
					}
					goto IL_019e;
				case 4:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0262;
				case 5:
					b = (byte)num2;
					num = ((b2 != b) ? 19 : 22);
					break;
				case 11:
					{
						((Task)(runForever)).OnAfterDeserialize();
						return;
					}
					IL_01f6:
					num = 16;
					break;
					IL_0318:
					num2 = num3;
					num = 5;
					break;
					IL_0262:
					num = 20;
					break;
					IL_02c5:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 24);
						break;
					}
					goto IL_029b;
					IL_029b:
					num = 15;
					break;
					IL_019e:
					num = 13;
					break;
				}
			}
		}
	}
}
