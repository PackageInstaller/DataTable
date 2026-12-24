namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Name("Set Integer Random", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Set a blackboard integer variable at random between min and max value", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SetIntRandom : ActionTask, IMemoryPackable<SetIntRandom>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetIntRandomFormatter : MemoryPackFormatter<SetIntRandom>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetIntRandom value)
			{
				SetIntRandom.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SetIntRandom value)
			{
				SetIntRandom.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SetIntRandom?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("minValue")]
		[MemoryPackOrder(0)]
		public BBParameter<int> minValue;

		[fsSerializeAs("maxValue")]
		[MemoryPackOrder(1)]
		public BBParameter<int> maxValue;

		[BlackboardOnly]
		[fsSerializeAs("intVariable")]
		[MemoryPackOrder(2)]
		public BBParameter<int> intVariable;

		protected override string info => ZString.Concat((string)("Set "), (BBParameter<int>)(intVariable), (string)(" Random("), (BBParameter<int>)(minValue), (string)(", "), (BBParameter<int>)(maxValue), (string)(")"));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				BBParameter<int> bBParameter = intVariable;
				TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
				int num2 = ((BBParameter<int>)(minValue)).value;
				int num3 = ((BBParameter<int>)(maxValue)).value + (1);
				TraceRt.Rand((363170024));
				((BBParameter<int>)(bBParameter)).value = (((TSRandom)(tSRandom)).Range((num2), (num3)));
				((ActionTask)(this)).EndAction();
				return;
			}
			}
			TraceRt.E0((ExprUtility.Xor((2006266441), (1958080895))));
			goto IL_0049;
		}

		static SetIntRandom()
		{
			SetIntRandom.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_43_default;
			__obf_state_43_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SetIntRandom[]>())
				{
					goto __obf_state_43_3;
				}
				return;
			__obf_state_43_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetIntRandom>)(new SetIntRandomFormatter()));
				goto IL_002c;
			__obf_state_43_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SetIntRandom>())
				{
					goto __obf_state_43_1;
				}
				goto IL_002c;
			__obf_state_43_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SetIntRandom[]>)(new ArrayFormatter<SetIntRandom>()));
					return;
				}
			IL_002c:
				goto __obf_state_43_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetIntRandom? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.minValue);
			writer.WritePackable(in value.maxValue);
			writer.WritePackable(in value.intVariable);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetIntRandom? value)
		{
			int num = 42;
			bool isUserDisabled = default;
			byte b = default;
			BBParameter<int> bBParameter = default;
			BBParameter<int> bBParameter3 = default;
			BBParameter<int> bBParameter2 = default;
			SetIntRandom setIntRandom = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_0195;
				case 38:
					value.intVariable = bBParameter;
					goto IL_00bf;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_00bf;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					goto IL_0573;
				case 41:
				{
					SetIntRandom? obj = value;
					if (obj == null)
					{
						setIntRandom = obj;
						num = 37;
					}
					else
					{
						setIntRandom = obj;
						num = 1;
					}
					break;
				}
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter3)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0195;
				case 0:
					value.minValue = bBParameter3;
					goto IL_01a1;
				case 31:
					num = ((value == null) ? 7 : 14);
					break;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetIntRandom)), ((b2)), ((b)));
					goto IL_00bf;
				case 9:
					num2 = 4;
					goto IL_067d;
				case 15:
					if (value != null)
					{
						goto IL_0548;
					}
					goto IL_0573;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_05cd;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0636;
				case 35:
					value._isUserDisabled = isUserDisabled;
					value.minValue = bBParameter3;
					value.maxValue = bBParameter2;
					value.intVariable = bBParameter;
					goto IL_00bf;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0195;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					_ = 4;
					goto IL_0195;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 4)
					{
					}
					goto IL_0195;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 31 : 10);
					break;
				case 14:
					isUserDisabled = value._isUserDisabled;
					bBParameter3 = value.minValue;
					bBParameter2 = value.maxValue;
					bBParameter = value.intVariable;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					goto IL_0548;
				case 22:
					value = null;
					goto IL_00bf;
				case 28:
					value.maxValue = bBParameter2;
					goto IL_0481;
				case 4:
					num = ((value != null) ? 26 : 32);
					break;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0195;
				case 2:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_01a1;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0195;
				case 19:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0374;
				case 36:
					value.maxValue = bBParameter2;
					goto IL_0374;
				case 3:
					value.minValue = bBParameter3;
					goto IL_0293;
				case 6:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_05cd;
				case 17:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0293;
				case 21:
					num2 = 4;
					goto IL_067d;
				case 26:
					isUserDisabled = value._isUserDisabled;
					bBParameter3 = value.minValue;
					bBParameter2 = value.maxValue;
					bBParameter = value.intVariable;
					goto IL_0213;
				case 34:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0636;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 9 : 21);
					}
					else
					{
						num = 22;
					}
					break;
				case 10:
					num = ((b <= b2) ? 4 : 30);
					break;
				case 39:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0481;
				case 5:
					value.intVariable = bBParameter;
					goto IL_00bf;
				case 32:
					isUserDisabled = (byte)(0) != 0;
					bBParameter3 = null;
					bBParameter2 = null;
					bBParameter = null;
					goto IL_0213;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter3)));
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0195;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_00bf;
				case 37:
					return;
				case 18:
					value = new SetIntRandom();
					num = ((!MemoryPackSerializer.release) ? 34 : 6);
					break;
				case 1:
					{
						((Task)(setIntRandom)).OnAfterDeserialize();
						return;
					}
					IL_0573:
					num = 18;
					break;
					IL_0636:
					num = 17;
					break;
					IL_05cd:
					num = 2;
					break;
					IL_0548:
					num = 35;
					break;
					IL_0213:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 8);
						break;
					}
					goto IL_0195;
					IL_067d:
					num3 = num2;
					num = 29;
					break;
					IL_0195:
					num = 15;
					break;
					IL_0293:
					num = 19;
					break;
					IL_0374:
					num = 24;
					break;
					IL_01a1:
					num = 39;
					break;
					IL_00bf:
					num = 41;
					break;
					IL_0481:
					num = 13;
					break;
				}
			}
		}
	}
}
