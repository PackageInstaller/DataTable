namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Null", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Variables")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Simply returns a NULL", "")]
	[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
	[MemoryPackable(GenerateType.Object)]
	public class NullObject : FlowNode, IMemoryPackable<NullObject>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NullObjectFormatter : MemoryPackFormatter<NullObject>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NullObject value)
			{
				NullObject.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NullObject value)
			{
				NullObject.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NullObject?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static ValueHandler<object> <>9__0_0;

			internal object <RegisterPorts>b__0_0()
			{
				return null;
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			ValueHandler<object> valueHandler = default;
			object obj = default;
			NullObject nullObject = default;
			while (true)
			{
				NullObject nullObject2;
				object obj2;
				ValueHandler<object> valueHandler2;
				switch (num)
				{
				case 3:
					nullObject2 = this;
					obj2 = "Value";
					valueHandler2 = <>c.<>9__0_0;
					if (valueHandler2 == null)
					{
						valueHandler = valueHandler2;
						obj = obj2;
						nullObject = nullObject2;
						num = 1;
						continue;
					}
					goto IL_0088;
				case 1:
					nullObject2 = nullObject;
					obj2 = obj;
					valueHandler2 = (<>c.<>9__0_0 = () => (object)null);
					goto IL_0088;
				case 2:
					{
						((FlowNode)(nullObject)).AddValueOutput((string)(obj), (ValueHandler<object>)(valueHandler), (string)(""));
						return;
					}
					IL_0088:
					valueHandler = valueHandler2;
					obj = obj2;
					nullObject = nullObject2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((107201375));
			goto IL_0020;
		}

		static NullObject()
		{
			NullObject.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_183_default;
			__obf_state_183_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_183_2;
				}
				return;
			__obf_state_183_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_183_1:
				if (!MemoryPackFormatterProvider.IsRegistered<NullObject[]>())
				{
					goto __obf_state_183_4;
				}
				goto IL_0026;
			__obf_state_183_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NullObject>())
				{
					goto __obf_state_183_3;
				}
				goto IL_0092;
			__obf_state_183_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NullObject[]>)(new ArrayFormatter<NullObject>()));
				goto IL_0026;
			__obf_state_183_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NullObject>)(new NullObjectFormatter()));
					goto IL_0092;
				}
			IL_0092:
				goto __obf_state_183_1;
			IL_0026:
				goto __obf_state_183_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NullObject? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NullObject? value)
		{
			int num = 42;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					num = ((value != null) ? 30 : 10);
					break;
				case 34:
					if (value == null)
					{
						goto IL_04c7;
					}
					goto IL_07fa;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_0239;
				case 11:
					value._name = text;
					goto IL_03dd;
				case 17:
					value._ID = iD;
					goto IL_03f5;
				case 6:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0239;
				case 5:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03f5;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_0510;
				case 40:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_03dd;
				case 9:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0239;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NullObject)), ((b2)), ((b)));
					return;
				case 12:
					value._grouptag = grouptag;
					goto IL_0102;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 49 : 36);
					break;
				case 3:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0239;
				case 2:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 29:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_01ae;
				case 10:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_04c7;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 13:
					num = ((value != null) ? 1 : 43);
					break;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_07fa;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_0239;
				case 47:
					value._ID = iD;
					goto IL_01ae;
				case 45:
					value._tag = text2;
					goto IL_0812;
				case 27:
					value._grouptag = grouptag;
					goto IL_02cf;
				case 23:
					value._UID = uID;
					goto IL_04bb;
				case 37:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02c3;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 8;
					}
					else
					{
						num = 25;
					}
					break;
				case 48:
					value._inputPortValues = inputPortValues;
					return;
				case 41:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_0239;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0239;
				case 20:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0812;
				case 36:
					num = ((b > b2) ? 4 : 13);
					break;
				case 22:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 7:
					value._name = text;
					goto IL_02c3;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_0510;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0239;
				case 33:
					value._tag = text2;
					goto IL_0315;
				case 32:
					value = new NullObject();
					num = (MemoryPackSerializer.release ? 15 : 46);
					break;
				case 14:
					value._UID = uID;
					goto IL_01ba;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
					}
					goto IL_0239;
				case 46:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_01ba;
				case 38:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0239;
				case 25:
					value = null;
					return;
				case 35:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02cf;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0239;
				case 16:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0102;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_04bb;
				case 26:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0315;
				case 19:
					value._inputPortValues = inputPortValues;
					return;
				case 28:
					{
						grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 18;
							break;
						}
						goto IL_0239;
					}
					IL_01ae:
					num = 22;
					break;
					IL_01ba:
					num = 37;
					break;
					IL_0315:
					num = 29;
					break;
					IL_03f5:
					num = 2;
					break;
					IL_0102:
					num = 20;
					break;
					IL_03dd:
					num = 16;
					break;
					IL_0510:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 41 : 38);
						break;
					}
					goto IL_0239;
					IL_0239:
					num = 34;
					break;
					IL_02c3:
					num = 35;
					break;
					IL_04bb:
					num = 40;
					break;
					IL_02cf:
					num = 26;
					break;
					IL_0812:
					num = 5;
					break;
					IL_07fa:
					num = 39;
					break;
					IL_04c7:
					num = 32;
					break;
				}
			}
		}
	}
}
