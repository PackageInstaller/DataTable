namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check if a boolean variable is true and if so, it is immediately reset to false.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckBooleanTrigger : ConditionTask, IMemoryPackable<CheckBooleanTrigger>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckBooleanTriggerFormatter : MemoryPackFormatter<CheckBooleanTrigger>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBooleanTrigger value)
			{
				CheckBooleanTrigger.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckBooleanTrigger value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("trigger")]
		[MemoryPackOrder(0)]
		public BBParameter<bool> trigger;

		protected override string info => ZString.Format((string)("Trigger {0}"), (BBParameter<bool>)(trigger));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0094;
			IL_0094:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BBParameter<bool>)(trigger)).value = (((byte)(0))) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!((BBParameter<bool>)(trigger)).value) ? 2 : 1);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-694890851), (-263096961))));
			goto IL_0094;
		}

		static CheckBooleanTrigger()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_234_default;
			__obf_state_234_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger[]>)(new ArrayFormatter<CheckBooleanTrigger>()));
				return;
			__obf_state_234_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger[]>())
				{
					goto __obf_state_234_1;
				}
				return;
			__obf_state_234_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger>)(new CheckBooleanTriggerFormatter()));
				goto IL_004e;
			__obf_state_234_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckBooleanTrigger>())
					{
						goto __obf_state_234_3;
					}
					goto IL_004e;
				}
			IL_004e:
				goto __obf_state_234_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckBooleanTrigger? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.trigger);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckBooleanTrigger? value)
		{
			int num = 0;
			byte b2 = default;
			byte b = default;
			bool invert = default;
			int num2 = default;
			CheckBooleanTrigger checkBooleanTrigger = default;
			bool isUserDisabled = default;
			BBParameter<bool> bBParameter = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckBooleanTrigger)), ((b2)), ((b)));
					goto IL_0282;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0124;
				case 29:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 16);
					break;
				case 33:
				{
					CheckBooleanTrigger? obj = value;
					if (obj == null)
					{
						checkBooleanTrigger = obj;
						num = 7;
					}
					else
					{
						checkBooleanTrigger = obj;
						num = 27;
					}
					break;
				}
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					goto IL_03d7;
				case 22:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_028e;
				case 6:
					value.Invert = invert;
					goto IL_028e;
				case 14:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_00f4;
				case 2:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.trigger;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					goto IL_022d;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0124;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0124;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					_ = 3;
					goto IL_0124;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0100;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_050f;
				case 7:
					return;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
					}
					goto IL_0124;
				case 17:
					value = null;
					goto IL_0282;
				case 32:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.trigger;
					goto IL_019a;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.trigger = bBParameter;
					goto IL_0282;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_050f;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_0100;
				case 5:
					value.Invert = invert;
					goto IL_00f4;
				case 19:
					value.trigger = bBParameter;
					goto IL_0282;
				case 12:
					num = ((b > b2) ? 18 : 3);
					break;
				case 24:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter = null;
					goto IL_019a;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0124;
				case 3:
					num = ((value == null) ? 24 : 32);
					break;
				case 21:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0282;
				case 31:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0282;
				case 23:
					value = new CheckBooleanTrigger();
					num = (MemoryPackSerializer.release ? 15 : 34);
					break;
				case 8:
					if (value != null)
					{
						goto IL_022d;
					}
					goto IL_03d7;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 17;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 29;
					break;
				case 30:
					value.trigger = bBParameter;
					goto IL_0282;
				case 16:
					num = ((value == null) ? 9 : 2);
					break;
				case 27:
					{
						((Task)(checkBooleanTrigger)).OnAfterDeserialize();
						return;
					}
					IL_0100:
					num = 22;
					break;
					IL_0282:
					num = 33;
					break;
					IL_022d:
					num = 11;
					break;
					IL_0124:
					num = 8;
					break;
					IL_00f4:
					num = 31;
					break;
					IL_019a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 20);
						break;
					}
					goto IL_0124;
					IL_028e:
					num = 21;
					break;
					IL_03d7:
					num = 23;
					break;
					IL_050f:
					num = 14;
					break;
				}
			}
		}
	}
}
