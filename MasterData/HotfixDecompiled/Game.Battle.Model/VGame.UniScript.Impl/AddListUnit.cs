namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class AddListUnit : FlowNode, IMemoryPackable<AddListUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AddListUnitFormatter : MemoryPackFormatter<AddListUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddListUnit value)
			{
				AddListUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AddListUnit value)
			{
				AddListUnit.Deserialize(ref reader, ref value);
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
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ValueInput<List<Unit>> p1 = ((FlowNode)(this)).AddValueInput<List<Unit>>((string)("List"), (string)(""));
				ValueInput<Unit> p2 = ((FlowNode)(this)).AddValueInput<Unit>((string)("Unit"), (string)(""));
				FlowOutput outD = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0039;
					IL_0039:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					List<Unit> list = default;
					Unit unit = default;
					while (true)
					{
						List<Unit> list2;
						Unit unit2;
						switch (num2)
						{
						case 2:
							list2 = list;
							unit2 = unit;
							TraceRt.WS((956806638 ^ 0x23A8C5EB));
							goto IL_00a0;
						case 1:
							list2 = ((ValueInput<List<Unit>>)(p1)).GetValue();
							unit2 = ((ValueInput<Unit>)(p2)).GetValue();
							if (TraceRt.On)
							{
								unit = unit2;
								list = list2;
								num2 = 2;
								continue;
							}
							goto IL_00a0;
						case 3:
							{
								list.Add(unit);
								((FlowOutput)(outD)).Call((f));
								return;
							}
							IL_00a0:
							unit = unit2;
							list = list2;
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((289723447));
					goto IL_0039;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((0x44912C81 ^ 1356802351));
			goto IL_0040;
		}

		static AddListUnit()
		{
			AddListUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2184_default;
			__obf_state_2184_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AddListUnit[]>)(new ArrayFormatter<AddListUnit>()));
				goto IL_0047;
			__obf_state_2184_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AddListUnit>())
				{
					goto __obf_state_2184_0;
				}
				goto IL_0073;
			__obf_state_2184_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AddListUnit[]>())
				{
					goto __obf_state_2184_4;
				}
				goto IL_0047;
			__obf_state_2184_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2184_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AddListUnit>)(new AddListUnitFormatter()));
				goto IL_0073;
			__obf_state_2184_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2184_5;
					}
					return;
				}
			IL_0073:
				goto __obf_state_2184_1;
			IL_0047:
				goto __obf_state_2184_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddListUnit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AddListUnit? value)
		{
			int num = 16;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_019c;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0285;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_019c;
				case 27:
					value._tag = text;
					goto IL_0396;
				case 49:
					value._grouptag = grouptag;
					goto IL_07d7;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_019c;
				case 4:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_019c;
				case 22:
					value = null;
					return;
				case 26:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					goto IL_010f;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AddListUnit)), ((b2)), ((b)));
					return;
				case 28:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0513;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_019c;
				case 30:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_02f8;
				case 21:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0396;
				case 40:
					value._name = text2;
					goto IL_07b2;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_019c;
				case 35:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_010f;
				case 47:
					value._UID = uID;
					goto IL_048f;
				case 14:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07b2;
				case 48:
					b2 = (byte)num2;
					num = ((b != b2) ? 1 : 25);
					break;
				case 2:
					value._ID = iD;
					goto IL_07e3;
				case 24:
					num = ((value != null) ? 35 : 26);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_019c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_019c;
				case 18:
					value._grouptag = grouptag;
					goto IL_080c;
				case 45:
					value._inputPortValues = inputPortValues;
					return;
				case 12:
					value = new AddListUnit();
					num = ((!MemoryPackSerializer.release) ? 30 : 13);
					break;
				case 13:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_048f;
				case 23:
					value._inputPortValues = inputPortValues;
					return;
				case 36:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_041b;
				case 1:
					num = ((b > b2) ? 20 : 24);
					break;
				case 33:
					value._UID = uID;
					goto IL_02f8;
				case 32:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					_ = 6;
					goto IL_019c;
				case 34:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_07e3;
				case 25:
					num = ((value == null) ? 38 : 8);
					break;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_019c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 48;
					}
					else
					{
						num = 22;
					}
					break;
				case 17:
					if (value == null)
					{
						goto IL_0285;
					}
					goto IL_0459;
				case 6:
					value._ID = iD;
					goto IL_0513;
				case 29:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0291;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_019c;
				case 7:
					value._name = text2;
					goto IL_041b;
				case 46:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07d7;
				case 8:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					goto IL_0459;
				case 15:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_080c;
				case 43:
					value._tag = text;
					goto IL_0291;
				case 0:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 10:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
						}
						goto IL_019c;
					}
					IL_048f:
					num = 36;
					break;
					IL_0291:
					num = 28;
					break;
					IL_0459:
					num = 4;
					break;
					IL_07b2:
					num = 46;
					break;
					IL_07d7:
					num = 29;
					break;
					IL_02f8:
					num = 14;
					break;
					IL_0396:
					num = 34;
					break;
					IL_0513:
					num = 32;
					break;
					IL_041b:
					num = 15;
					break;
					IL_010f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 31 : 5);
						break;
					}
					goto IL_019c;
					IL_080c:
					num = 21;
					break;
					IL_019c:
					num = 17;
					break;
					IL_07e3:
					num = 0;
					break;
					IL_0285:
					num = 12;
					break;
				}
			}
		}
	}
}
