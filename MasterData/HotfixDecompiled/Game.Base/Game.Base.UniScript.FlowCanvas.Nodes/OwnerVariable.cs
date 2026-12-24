namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Self", 100)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Variables")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns the Owner GameObject", "")]
	[MemoryPackable(GenerateType.Object)]
	public class OwnerVariable : FlowNode, IMemoryPackable<OwnerVariable>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OwnerVariableFormatter : MemoryPackFormatter<OwnerVariable>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OwnerVariable value)
			{
				OwnerVariable.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OwnerVariable value)
			{
				OwnerVariable.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(OwnerVariable?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override string name => "RootGraph.Owner";

		protected override void RegisterPorts()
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
				((FlowNode)(this)).AddValueOutput((string)("Value"), (ValueHandler<IUniAgent>)((ValueHandler<IUniAgent>)(() =>
				{
					int num2 = 1;
					Graph graph3 = default;
					Graph graph = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							Graph graph4 = ((Node)(this)).graph;
							if (graph4 == null)
							{
								graph3 = graph4;
								num2 = 2;
							}
							else
							{
								graph3 = graph4;
								num2 = 3;
							}
							break;
						}
						case 2:
							return (IUniAgent)null;
						case 0:
							return (IUniAgent)null;
						case 3:
						{
							Graph graph2 = ((Graph)(graph3)).rootGraph;
							if (graph2 == null)
							{
								graph = graph2;
								num2 = 0;
							}
							else
							{
								graph = graph2;
								num2 = 4;
							}
							break;
						}
						case 4:
							return ((Graph)(graph)).agent;
						}
					}
				})), (string)(""));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-1498036635), (1685724557))));
			goto IL_0049;
		}

		static OwnerVariable()
		{
			OwnerVariable.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_184_default;
			__obf_state_184_0:
				if (!MemoryPackFormatterProvider.IsRegistered<OwnerVariable[]>())
				{
					goto __obf_state_184_1;
				}
				goto IL_0026;
			__obf_state_184_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OwnerVariable>)(new OwnerVariableFormatter()));
				goto IL_006d;
			__obf_state_184_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_184_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_184_2;
				}
				return;
			__obf_state_184_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OwnerVariable[]>)(new ArrayFormatter<OwnerVariable>()));
				goto IL_0026;
			__obf_state_184_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<OwnerVariable>())
					{
						goto __obf_state_184_5;
					}
					goto IL_006d;
				}
			IL_0026:
				goto __obf_state_184_3;
			IL_006d:
				goto __obf_state_184_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OwnerVariable? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OwnerVariable? value)
		{
			int num = 16;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					value._grouptag = grouptag;
					goto IL_0331;
				case 39:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_013c;
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_0446;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_0710;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0710;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 38;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 23;
					break;
				case 23:
					b2 = (byte)num2;
					num = ((b == b2) ? 29 : 8);
					break;
				case 42:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_030a;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0710;
				case 6:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0710;
				case 10:
					value._ID = iD;
					goto IL_049a;
				case 5:
					value._grouptag = grouptag;
					goto IL_030a;
				case 11:
					value._name = text;
					goto IL_05d9;
				case 12:
					value._ID = iD;
					goto IL_06a2;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_05f1;
				case 49:
					value._UID = uID;
					goto IL_018a;
				case 41:
					value._name = text;
					goto IL_0560;
				case 38:
					value = null;
					return;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_0710;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 45;
						break;
					}
					goto IL_0710;
				case 25:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 34:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_0446;
				case 7:
					if (value != null)
					{
						goto IL_02aa;
					}
					goto IL_05f1;
				case 13:
					num = ((value != null) ? 3 : 47);
					break;
				case 30:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0331;
				case 29:
					num = ((value == null) ? 40 : 44);
					break;
				case 37:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0710;
				case 32:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0710;
				case 21:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_049a;
				case 9:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_053b;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0710;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OwnerVariable)), ((b2)), ((b)));
					return;
				case 46:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06a2;
				case 0:
					value = new OwnerVariable();
					num = (MemoryPackSerializer.release ? 20 : 39);
					break;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0710;
				case 14:
					value._inputPortValues = inputPortValues;
					return;
				case 36:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0560;
				case 17:
					value._inputPortValues = inputPortValues;
					return;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
					}
					goto IL_0710;
				case 1:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05d9;
				case 20:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_018a;
				case 43:
					value._UID = uID;
					goto IL_013c;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_0710;
				case 27:
					value._tag = text2;
					goto IL_053b;
				case 26:
					value._tag = text2;
					goto IL_02e8;
				case 44:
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
					goto IL_02aa;
				case 8:
					num = ((b > b2) ? 18 : 13);
					break;
				case 48:
					{
						if (4 <= b)
						{
							num = 26;
							break;
						}
						goto IL_02e8;
					}
					IL_05f1:
					num = 0;
					break;
					IL_06a2:
					num = 25;
					break;
					IL_02e8:
					num = 46;
					break;
					IL_05d9:
					num = 42;
					break;
					IL_049a:
					num = 34;
					break;
					IL_053b:
					num = 21;
					break;
					IL_0710:
					num = 7;
					break;
					IL_030a:
					num = 48;
					break;
					IL_02aa:
					num = 35;
					break;
					IL_0446:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 24);
						break;
					}
					goto IL_0710;
					IL_013c:
					num = 36;
					break;
					IL_0331:
					num = 9;
					break;
					IL_0560:
					num = 30;
					break;
					IL_018a:
					num = 1;
					break;
				}
			}
		}
	}
}
