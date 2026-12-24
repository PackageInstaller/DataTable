namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check the parent state status. This condition is only meant to be used along with an FSM system.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckStateStatus : ConditionTask, IMemoryPackable<CheckStateStatus>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckStateStatusFormatter : MemoryPackFormatter<CheckStateStatus>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckStateStatus value)
			{
				CheckStateStatus.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckStateStatus value)
			{
				CheckStateStatus.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CheckStateStatus?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("status")]
		[MemoryPackOrder(0)]
		public CompactStatus status = (CompactStatus)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override string info => ZString.Format((string)("State == {0}"), (CompactStatus)((int)status));

		protected override bool OnCheck()
		{
			int num = 2;
			FSM fSM = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Node)(((FSM)(fSM)).currentState)).status == (Status)status;
				case 0:
					return (byte)(0) != 0;
				}
				fSM = ((Task)(this)).ownerSystem as FSM;
				num = ((fSM != null) ? 1 : 0);
			}
		}

		static CheckStateStatus()
		{
			CheckStateStatus.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_28_default;
			__obf_state_28_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckStateStatus[]>)(new ArrayFormatter<CheckStateStatus>()));
				goto IL_0071;
			__obf_state_28_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckStateStatus[]>())
				{
					goto __obf_state_28_4;
				}
				goto IL_0071;
			__obf_state_28_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CompactStatus>())
				{
					goto __obf_state_28_2;
				}
				return;
			__obf_state_28_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckStateStatus>())
				{
					goto __obf_state_28_3;
				}
				goto IL_00a6;
			__obf_state_28_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckStateStatus>)(new CheckStateStatusFormatter()));
				goto IL_00a6;
			__obf_state_28_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompactStatus>)(new UnmanagedFormatter<CompactStatus>()));
					return;
				}
			IL_0071:
				goto __obf_state_28_1;
			IL_00a6:
				goto __obf_state_28_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckStateStatus? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.status);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckStateStatus? value)
		{
			int num = 9;
			bool invert = default;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			CompactStatus compactStatus = default;
			CheckStateStatus checkStateStatus = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num = ((value != null) ? 17 : 25);
					break;
				case 18:
					value.Invert = invert;
					goto IL_0310;
				case 14:
					num = ((b2 <= b) ? 31 : 24);
					break;
				case 28:
					if ((1) <= b2)
					{
						num = 2;
						break;
					}
					goto IL_0198;
				case 31:
					num = ((value != null) ? 5 : 22);
					break;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					compactStatus = (CompactStatus)(0);
					goto IL_013f;
				case 30:
					if ((1) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0133;
				case 15:
				{
					CheckStateStatus? obj = value;
					if (obj == null)
					{
						checkStateStatus = obj;
						num = 13;
					}
					else
					{
						checkStateStatus = obj;
						num = 4;
					}
					break;
				}
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					compactStatus = value.status;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_0293;
				case 20:
					if (3 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_02b5;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 8;
					}
					else
					{
						num = 19;
					}
					break;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 10;
						break;
					}
					goto IL_048b;
				case 26:
					value.status = compactStatus;
					goto IL_02b5;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					_ = 3;
					goto IL_048b;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, CompactStatus>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)), out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					goto IL_025e;
				case 33:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_01a4;
				case 3:
					value = new CheckStateStatus();
					num = ((!MemoryPackSerializer.release) ? 28 : 30);
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 27;
						break;
					}
					goto IL_048b;
				case 0:
					if (value == null)
					{
						goto IL_025e;
					}
					goto IL_0293;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0133;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 32;
						break;
					}
					goto IL_048b;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0198;
				case 16:
					if (2 <= b2)
					{
						num = 18;
						break;
					}
					goto IL_0310;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					compactStatus = value.status;
					goto IL_013f;
				case 1:
					if (3 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_02b5;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b2 != 2)
					{
						num = 34;
						break;
					}
					goto IL_048b;
				case 8:
					b = (byte)num2;
					num = ((b2 != b) ? 14 : 23);
					break;
				case 29:
					value.status = compactStatus;
					goto IL_02b5;
				case 21:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.status = compactStatus;
					goto IL_02b5;
				case 11:
					value.Invert = invert;
					goto IL_01a4;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompactStatus>(out *(CompactStatus*)((UIntPtr)(&compactStatus)));
					if (b2 != 3)
					{
					}
					goto IL_048b;
				case 19:
					value = null;
					goto IL_02b5;
				case 13:
					return;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckStateStatus)), ((b)), ((b2)));
					goto IL_02b5;
				case 4:
					{
						((Task)(checkStateStatus)).OnAfterDeserialize();
						return;
					}
					IL_02b5:
					num = 15;
					break;
					IL_0293:
					num = 21;
					break;
					IL_0310:
					num = 20;
					break;
					IL_0133:
					num = 16;
					break;
					IL_01a4:
					num = 1;
					break;
					IL_025e:
					num = 3;
					break;
					IL_013f:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 7);
						break;
					}
					goto IL_048b;
					IL_048b:
					num = 0;
					break;
					IL_0198:
					num = 33;
					break;
				}
			}
		}
	}
}
