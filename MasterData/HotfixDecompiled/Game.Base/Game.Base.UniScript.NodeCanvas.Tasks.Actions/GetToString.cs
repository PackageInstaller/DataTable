namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Name("Get Variable To String", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class GetToString : ActionTask, IMemoryPackable<GetToString>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetToStringFormatter : MemoryPackFormatter<GetToString>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetToString value)
			{
				GetToString.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetToString value)
			{
				GetToString.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GetToString?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("variable")]
		[MemoryPackOrder(0)]
		public BBParameter<object> variable;

		[BlackboardOnly]
		[fsSerializeAs("toString")]
		[MemoryPackOrder(1)]
		public BBParameter<string> toString;

		protected override string info => ZString.Format((string)("{0} = {1}.ToString()"), (BBParameter<string>)(toString), (BBParameter<object>)(variable));

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 0;
			goto IL_0008;
			IL_0008:
			BBParameter<string> bBParameter3 = default;
			BBParameter<string> bBParameter = default;
			object obj = default;
			while (true)
			{
				BBParameter<string> bBParameter2;
				string text;
				switch (num)
				{
				case 0:
				{
					BBParameter<string> bBParameter4 = toString;
					if (((BBParameter)(variable)).isNull)
					{
						bBParameter3 = bBParameter4;
						num = 3;
					}
					else
					{
						bBParameter3 = bBParameter4;
						num = 4;
					}
					continue;
				}
				case 3:
					bBParameter2 = bBParameter3;
					text = "NULL";
					goto IL_00a4;
				case 4:
					bBParameter2 = bBParameter3;
					text = ((BBParameter<object>)(variable)).value.ToString();
					goto IL_00a4;
				case 1:
					{
						((BBParameter<string>)(bBParameter)).value = (string)(obj);
						((ActionTask)(this)).EndAction();
						return;
					}
					IL_00a4:
					obj = text;
					bBParameter = bBParameter2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((91601878));
			goto IL_0081;
		}

		static GetToString()
		{
			GetToString.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_33_default;
			__obf_state_33_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GetToString[]>())
				{
					goto __obf_state_33_1;
				}
				return;
			__obf_state_33_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetToString[]>)(new ArrayFormatter<GetToString>()));
				return;
			__obf_state_33_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetToString>())
				{
					goto __obf_state_33_3;
				}
				goto IL_002c;
			__obf_state_33_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetToString>)(new GetToStringFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_33_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetToString? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.variable);
			writer.WritePackable(in value.toString);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetToString? value)
		{
			int num = 2;
			bool isUserDisabled = default;
			BBParameter<object> bBParameter = default;
			BBParameter<string> bBParameter2 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			GetToString getToString = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((value != null) ? 21 : 7);
					break;
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bBParameter = null;
					bBParameter2 = null;
					goto IL_01fa;
				case 17:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.variable;
					bBParameter2 = value.toString;
					goto IL_01fa;
				case 21:
					isUserDisabled = value._isUserDisabled;
					bBParameter = value.variable;
					bBParameter2 = value.toString;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					goto IL_02b5;
				case 18:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0218;
				case 32:
					value.variable = bBParameter;
					goto IL_0202;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0327;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<object>?*)((UIntPtr)(&bBParameter)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0327;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.variable = bBParameter;
					value.toString = bBParameter2;
					goto IL_0218;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 0 : 5);
					break;
				case 8:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0285;
				case 23:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0454;
				case 3:
					return;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0454;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					if (b != 3)
					{
					}
					goto IL_0327;
				case 34:
					value.toString = bBParameter2;
					goto IL_0218;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetToString)), ((b2)), ((b)));
					goto IL_0218;
				case 6:
					value.variable = bBParameter;
					goto IL_0285;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<object>>();
					bBParameter2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					goto IL_03d7;
				case 0:
					num = ((b > b2) ? 28 : 20);
					break;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter2)));
					_ = 3;
					goto IL_0327;
				case 22:
					if (value != null)
					{
						goto IL_02b5;
					}
					goto IL_03d7;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 4;
					}
					else
					{
						num = 29;
					}
					break;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						break;
					}
					goto IL_0327;
				case 20:
					num = ((value == null) ? 10 : 17);
					break;
				case 30:
				{
					GetToString? obj = value;
					if (obj == null)
					{
						getToString = obj;
						num = 3;
					}
					else
					{
						getToString = obj;
						num = 12;
					}
					break;
				}
				case 16:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0218;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_0162;
				case 26:
					value = new GetToString();
					num = (MemoryPackSerializer.release ? 13 : 23);
					break;
				case 29:
					value = null;
					goto IL_0218;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0162;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0327;
				case 25:
					value.toString = bBParameter2;
					goto IL_0218;
				case 9:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0202;
				case 12:
					{
						((Task)(getToString)).OnAfterDeserialize();
						return;
					}
					IL_0454:
					num = 9;
					break;
					IL_02b5:
					num = 19;
					break;
					IL_0285:
					num = 16;
					break;
					IL_0162:
					num = 8;
					break;
					IL_01fa:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 11);
						break;
					}
					goto IL_0327;
					IL_0202:
					num = 18;
					break;
					IL_0327:
					num = 22;
					break;
					IL_0218:
					num = 30;
					break;
					IL_03d7:
					num = 26;
					break;
				}
			}
		}
	}
}
