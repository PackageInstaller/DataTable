namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard boolean variable", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetBoolean : ActionTask, IMemoryPackable<SetBoolean>, IMemoryPackFormatterRegister
	{
		public enum BoolSetModes
		{
			False,
			True,
			Toggle
		}

		[Preserve]
		private sealed class SetBooleanFormatter : MemoryPackFormatter<SetBoolean>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetBoolean value)
			{
				SetBoolean.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetBoolean value)
			{
				SetBoolean.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetBoolean?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("boolVariable")]
		[MemoryPackOrder(0)]
		public BBParameter<bool> boolVariable;

		[fsSerializeAs("setTo")]
		[MemoryPackOrder(1)]
		public BoolSetModes setTo = (BoolSetModes)(1);

		protected override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ZString.Concat((string)("Toggle "), (string)(boolVariable.ToString()));
					case 0:
						return ZString.Concat((string)("Set "), (string)(boolVariable.ToString()), (string)(" to "), (string)(setTo.ToString()));
					}
					num = ((setTo == (BoolSetModes)2) ? 2 : 0);
				}
			}
		}

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00df;
			IL_00df:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					bool flag = setTo == (BoolSetModes)(1);
					((BBParameter<bool>)(boolVariable)).value = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00d4;
				}
				case 2:
					num = ((setTo == (BoolSetModes)2) ? 0 : 1);
					continue;
				case 0:
					((BBParameter<bool>)(boolVariable)).value = ((((((BBParameter<bool>)(boolVariable)).value ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00d4;
				case 4:
					{
						((ActionTask)(this)).EndAction();
						return;
					}
					IL_00d4:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((62664732));
			goto IL_00df;
		}

		static SetBoolean()
		{
			SetBoolean.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<SetBoolean.BoolSetModes>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetBoolean[]>)(new ArrayFormatter<SetBoolean>()));
					goto IL_0061;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetBoolean.BoolSetModes>)(new UnmanagedFormatter<BoolSetModes>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<SetBoolean>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetBoolean>)(new SetBooleanFormatter()));
					break;
				case 5:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<SetBoolean[]>())
						{
							num = 3;
							continue;
						}
						goto IL_0061;
					}
					IL_0061:
					num = 0;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetBoolean? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.boolVariable);
			writer.WriteUnmanaged(in value.setTo);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetBoolean? value)
		{
			int num = 20;
			byte b = default;
			int num2 = default;
			BoolSetModes boolSetModes = default;
			bool isUserDisabled = default;
			byte b2 = default;
			BBParameter<bool> bBParameter = default;
			SetBoolean setBoolean = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 8;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 3;
					break;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_027a;
				case 16:
					value.setTo = boolSetModes;
					goto IL_00b4;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_027a;
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 27 : 13);
					break;
				case 25:
					value.boolVariable = bBParameter;
					goto IL_02c9;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_04b5;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SetBoolean.BoolSetModes>(out *(SetBoolean.BoolSetModes*)((UIntPtr)(&boolSetModes)));
					_ = 3;
					goto IL_04b5;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_04b5;
				case 32:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_010c;
				case 2:
					value.setTo = boolSetModes;
					goto IL_00b4;
				case 30:
					value.boolVariable = bBParameter;
					goto IL_0455;
				case 24:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02c9;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetBoolean)), ((b2)), ((b)));
					goto IL_00b4;
				case 33:
					value = new SetBoolean();
					num = (MemoryPackSerializer.release ? 5 : 32);
					break;
				case 13:
					num = ((b <= b2) ? 23 : 1);
					break;
				case 10:
					value._isUserDisabled = isUserDisabled;
					value.boolVariable = bBParameter;
					value.setTo = boolSetModes;
					goto IL_00b4;
				case 11:
					if (value == null)
					{
						goto IL_023e;
					}
					goto IL_02de;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_04b5;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SetBoolean.BoolSetModes>(out *(SetBoolean.BoolSetModes*)((UIntPtr)(&boolSetModes)));
					if (b != 3)
					{
					}
					goto IL_04b5;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_010c;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<bool>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SetBoolean.BoolSetModes>(out *(SetBoolean.BoolSetModes*)((UIntPtr)(&boolSetModes)));
					goto IL_023e;
				case 23:
					num = ((value == null) ? 34 : 26);
					break;
				case 22:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.boolVariable;
					boolSetModes = value.setTo;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<bool>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SetBoolean.BoolSetModes>(out *(SetBoolean.BoolSetModes*)((UIntPtr)(&boolSetModes)));
					goto IL_02de;
				case 34:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter = null;
					boolSetModes = (BoolSetModes)(0);
					goto IL_0398;
				case 17:
				{
					SetBoolean? obj = value;
					if (obj == null)
					{
						setBoolean = obj;
						num = 31;
					}
					else
					{
						setBoolean = obj;
						num = 18;
					}
					break;
				}
				case 27:
					num = ((value == null) ? 15 : 22);
					break;
				case 21:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0455;
				case 8:
					value = null;
					goto IL_00b4;
				case 9:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_00b4;
				case 4:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_00b4;
				case 26:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.boolVariable;
					boolSetModes = value.setTo;
					goto IL_0398;
				case 31:
					return;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_04b5;
				case 18:
					{
						((Task)(setBoolean)).OnAfterDeserialize();
						return;
					}
					IL_0455:
					num = 9;
					break;
					IL_010c:
					num = 21;
					break;
					IL_0398:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 19);
						break;
					}
					goto IL_04b5;
					IL_00b4:
					num = 17;
					break;
					IL_04b5:
					num = 11;
					break;
					IL_02de:
					num = 10;
					break;
					IL_023e:
					num = 33;
					break;
					IL_02c9:
					num = 4;
					break;
					IL_027a:
					num = 24;
					break;
				}
			}
		}
	}
}
