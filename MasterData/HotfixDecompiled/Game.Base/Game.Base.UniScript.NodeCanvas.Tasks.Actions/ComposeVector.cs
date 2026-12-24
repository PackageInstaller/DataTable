namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Create a new Vector out of 3 floats and save it to the blackboard", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ComposeVector : ActionTask, IMemoryPackable<ComposeVector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ComposeVectorFormatter : MemoryPackFormatter<ComposeVector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ComposeVector value)
			{
				ComposeVector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ComposeVector value)
			{
				ComposeVector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ComposeVector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("x")]
		[MemoryPackOrder(0)]
		public BBParameter<FP> x;

		[fsSerializeAs("y")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> y;

		[fsSerializeAs("z")]
		[MemoryPackOrder(2)]
		public BBParameter<FP> z;

		[BlackboardOnly]
		[fsSerializeAs("saveAs")]
		[MemoryPackOrder(3)]
		public BBParameter<TSVector> saveAs;

		protected override string info => ZString.Concat((string)("New Vector as "), (BBParameter<TSVector>)(saveAs));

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
				((BBParameter<TSVector>)(saveAs)).value = (new TSVector(((BBParameter<FP>)(x)).value, ((BBParameter<FP>)(y)).value, ((BBParameter<FP>)(z)).value));
				((ActionTask)(this)).EndAction();
				return;
			}
			TraceRt.E0((153794391));
			goto IL_0029;
		}

		static ComposeVector()
		{
			ComposeVector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_31_default;
			__obf_state_31_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ComposeVector[]>())
				{
					goto __obf_state_31_1;
				}
				return;
			__obf_state_31_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ComposeVector>())
				{
					goto __obf_state_31_2;
				}
				goto IL_004a;
			__obf_state_31_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ComposeVector>)(new ComposeVectorFormatter()));
				goto IL_004a;
			__obf_state_31_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ComposeVector[]>)(new ArrayFormatter<ComposeVector>()));
					return;
				}
			IL_004a:
				goto __obf_state_31_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ComposeVector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.x);
			writer.WritePackable(in value.y);
			writer.WritePackable(in value.z);
			writer.WritePackable(in value.saveAs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ComposeVector? value)
		{
			int num = 43;
			byte b = default;
			BBParameter<FP> bBParameter = default;
			bool isUserDisabled = default;
			int num2 = default;
			BBParameter<FP> bBParameter3 = default;
			BBParameter<TSVector> bBParameter4 = default;
			byte b2 = default;
			BBParameter<FP> bBParameter2 = default;
			ComposeVector composeVector = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02ce;
				case 34:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_058b;
				case 16:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_035c;
				case 14:
					num = ((value == null) ? 29 : 6);
					break;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_014f;
				case 45:
					value.x = bBParameter;
					goto IL_01b7;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_065e;
				case 24:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0109;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 18;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 3;
					break;
				case 15:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0484;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_014f;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_065e;
				case 9:
					return;
				case 42:
					value.z = bBParameter3;
					goto IL_0109;
				case 36:
					if (value != null)
					{
						goto IL_0202;
					}
					goto IL_02e6;
				case 8:
					value.x = bBParameter;
					goto IL_0484;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter4)));
					if (b != 5)
					{
					}
					goto IL_014f;
				case 37:
					num = ((b > b2) ? 0 : 12);
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_014f;
				case 12:
					num = ((value == null) ? 25 : 35);
					break;
				case 18:
					value = null;
					goto IL_058b;
				case 20:
					value.saveAs = bBParameter4;
					goto IL_058b;
				case 25:
					isUserDisabled = (byte)(0) != 0;
					bBParameter = null;
					bBParameter2 = null;
					bBParameter3 = null;
					bBParameter4 = null;
					goto IL_04de;
				case 41:
					value.y = bBParameter2;
					goto IL_02ce;
				case 2:
					value.saveAs = bBParameter4;
					goto IL_058b;
				case 33:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0680;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ComposeVector)), ((b2)), ((b)));
					goto IL_058b;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_014f;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					bBParameter4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<TSVector>>();
					goto IL_02e6;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_014f;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter4)));
					_ = 5;
					goto IL_014f;
				case 5:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_058b;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.x = bBParameter;
					value.y = bBParameter2;
					value.z = bBParameter3;
					value.saveAs = bBParameter4;
					goto IL_058b;
				case 40:
					value.z = bBParameter3;
					goto IL_035c;
				case 10:
					value = new ComposeVector();
					num = ((!MemoryPackSerializer.release) ? 33 : 22);
					break;
				case 44:
				{
					ComposeVector? obj = value;
					if (obj == null)
					{
						composeVector = obj;
						num = 9;
					}
					else
					{
						composeVector = obj;
						num = 46;
					}
					break;
				}
				case 3:
					b2 = (byte)num2;
					num = ((b == b2) ? 14 : 37);
					break;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_014f;
				case 6:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.x;
					bBParameter2 = value.y;
					bBParameter3 = value.z;
					bBParameter4 = value.saveAs;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<TSVector>?*)((UIntPtr)(&bBParameter4)));
					goto IL_0202;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0680;
				case 13:
					value.y = bBParameter2;
					goto IL_05e2;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_014f;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_014f;
				case 35:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.x;
					bBParameter2 = value.y;
					bBParameter3 = value.z;
					bBParameter4 = value.saveAs;
					goto IL_04de;
				case 19:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01b7;
				case 17:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05e2;
				case 46:
					{
						((Task)(composeVector)).OnAfterDeserialize();
						return;
					}
					IL_0202:
					num = 1;
					break;
					IL_02e6:
					num = 10;
					break;
					IL_05e2:
					num = 16;
					break;
					IL_014f:
					num = 36;
					break;
					IL_0484:
					num = 17;
					break;
					IL_02ce:
					num = 24;
					break;
					IL_0680:
					num = 15;
					break;
					IL_04de:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 7);
						break;
					}
					goto IL_014f;
					IL_058b:
					num = 44;
					break;
					IL_035c:
					num = 5;
					break;
					IL_0109:
					num = 34;
					break;
					IL_065e:
					num = 19;
					break;
					IL_01b7:
					num = 23;
					break;
				}
			}
		}
	}
}
