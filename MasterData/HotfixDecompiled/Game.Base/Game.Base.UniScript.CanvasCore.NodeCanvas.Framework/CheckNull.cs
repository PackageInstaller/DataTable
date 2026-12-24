namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check whether or not a variable is null", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckNull : ConditionTask, IMemoryPackable<CheckNull>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckNullFormatter : MemoryPackFormatter<CheckNull>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckNull value)
			{
				CheckNull.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckNull value)
			{
				Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("variable")]
		[MemoryPackOrder(0)]
		public BBParameter<object> variable;

		protected override string info => ZString.Concat((BBParameter<object>)(variable), (string)(" == null"));

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((BBParameter<object>)(variable)).value == null;
			}
			TraceRt.E0((340024884));
			goto IL_003a;
		}

		static CheckNull()
		{
			Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_238_default;
			__obf_state_238_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull>())
				{
					goto __obf_state_238_0;
				}
				goto IL_002c;
			__obf_state_238_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull[]>())
				{
					goto __obf_state_238_1;
				}
				return;
			__obf_state_238_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull[]>)(new ArrayFormatter<CheckNull>()));
				return;
			__obf_state_238_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.CheckNull>)(new CheckNullFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_238_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckNull? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.variable);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckNull? value)
		{
			int num = 17;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<object> bBParameter = default;
			byte b = default;
			CheckNull checkNull = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.variable;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					goto IL_040e;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_00ab;
				case 10:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_011d;
				case 13:
					value._isUserDisabled = isUserDisabled;
					goto IL_02f0;
				case 0:
					value.Invert = invert;
					goto IL_02ad;
				case 24:
					return;
				case 7:
					value.Invert = invert;
					goto IL_018a;
				case 32:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_018a;
				case 29:
					value.variable = bBParameter;
					goto IL_011d;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_02c5;
				case 27:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_011d;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					bBParameter = value.variable;
					goto IL_0325;
				case 30:
					if (value == null)
					{
						goto IL_03af;
					}
					goto IL_040e;
				case 22:
					value = null;
					goto IL_011d;
				case 5:
				{
					CheckNull? obj = value;
					if (obj == null)
					{
						checkNull = obj;
						num = 24;
					}
					else
					{
						checkNull = obj;
						num = 31;
					}
					break;
				}
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 23 : 1);
					break;
				case 16:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_02c5;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 11;
					}
					else
					{
						num = 22;
					}
					break;
				case 15:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.variable = bBParameter;
					goto IL_011d;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					_ = 3;
					goto IL_00ab;
				case 8:
					num = ((value == null) ? 33 : 18);
					break;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<object>>();
					goto IL_03af;
				case 33:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					bBParameter = null;
					goto IL_0325;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					if (b != 3)
					{
					}
					goto IL_00ab;
				case 28:
					value = new CheckNull();
					num = (MemoryPackSerializer.release ? 19 : 16);
					break;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_00ab;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_00ab;
				case 19:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_02f0;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_00ab;
				case 12:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_02ad;
				case 20:
					value.variable = bBParameter;
					goto IL_011d;
				case 1:
					num = ((value == null) ? 2 : 25);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckNull)), ((b2)), ((b)));
					goto IL_011d;
				case 23:
					num = ((b > b2) ? 14 : 8);
					break;
				case 31:
					{
						((Task)(checkNull)).OnAfterDeserialize();
						return;
					}
					IL_03af:
					num = 28;
					break;
					IL_0325:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 9);
						break;
					}
					goto IL_00ab;
					IL_011d:
					num = 5;
					break;
					IL_040e:
					num = 15;
					break;
					IL_02c5:
					num = 32;
					break;
					IL_018a:
					num = 10;
					break;
					IL_00ab:
					num = 30;
					break;
					IL_02ad:
					num = 27;
					break;
					IL_02f0:
					num = 12;
					break;
				}
			}
		}
	}
}
