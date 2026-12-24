namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetListUnit : FlowNode, IMemoryPackable<GetListUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListUnitFormatter : MemoryPackFormatter<GetListUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListUnit value)
			{
				GetListUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetListUnit value)
			{
				GetListUnit.Deserialize(ref reader, ref value);
			}
		}

		protected override void RegisterPorts()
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
			{
				ValueInput<List<Unit>> p1 = ((FlowNode)(this)).AddValueInput<List<Unit>>((string)("List"), (string)(""));
				ValueInput<int> p2 = ((FlowNode)(this)).AddValueInput<int>((string)("Index"), (string)(""));
				((FlowNode)(this)).AddValueOutput((string)("Value"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_00a4;
					IL_00a4:
					num2 = 3;
					goto IL_0008;
					IL_0008:
					int num3 = default;
					List<Unit> list = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (num3 >= 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_00bd;
						case 0:
							return list[num3];
						case 3:
							list = ((ValueInput<List<Unit>>)(p1)).GetValue();
							num3 = ((ValueInput<int>)(p2)).GetValue();
							if (list != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bd;
						case 4:
							{
								if (num3 < list.Count)
								{
									num2 = 0;
									continue;
								}
								goto IL_00bd;
							}
							IL_00bd:
							return (Unit)null;
						}
						break;
					}
					TraceRt.E0((257836900));
					goto IL_00a4;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((0x1F869114 ^ 245723279));
			goto IL_0029;
		}

		static GetListUnit()
		{
			GetListUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2183_default;
			__obf_state_2183_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2183_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GetListUnit[]>())
				{
					goto __obf_state_2183_3;
				}
				goto IL_003a;
			__obf_state_2183_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2183_4;
				}
				return;
			__obf_state_2183_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListUnit[]>)(new ArrayFormatter<GetListUnit>()));
				goto IL_003a;
			__obf_state_2183_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetListUnit>())
				{
					goto __obf_state_2183_1;
				}
				goto IL_0077;
			__obf_state_2183_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListUnit>)(new GetListUnitFormatter()));
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_2183_0;
			IL_003a:
				goto __obf_state_2183_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListUnit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListUnit? value)
		{
			int num = 49;
			byte b = default;
			byte b2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_03fd;
				case 2:
					value = new GetListUnit();
					num = (MemoryPackSerializer.release ? 25 : 22);
					break;
				case 40:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06cc;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetListUnit)), ((b2)), ((b)));
					return;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_02b9;
				case 31:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06b3;
				case 13:
					value._grouptag = grouptag;
					goto IL_014d;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_0743;
				case 45:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 17:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 0:
					value._tag = text2;
					goto IL_069b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_022f;
				case 21:
					value._UID = uID;
					goto IL_02b9;
				case 34:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_014d;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_00f3;
				case 32:
					value._ID = iD;
					goto IL_047b;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_0743;
				case 16:
					if (value == null)
					{
						goto IL_00f3;
					}
					goto IL_06d8;
				case 19:
					value._tag = text2;
					goto IL_03fd;
				case 5:
					value._UID = uID;
					goto IL_01c0;
				case 41:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_069b;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_022f;
				case 46:
					value = null;
					return;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_022f;
				case 30:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
					}
					goto IL_022f;
				case 35:
					value._name = text;
					goto IL_01e8;
				case 27:
					b2 = (byte)num2;
					num = ((b != b2) ? 33 : 23);
					break;
				case 23:
					num = ((value != null) ? 37 : 36);
					break;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_022f;
				case 9:
					value._name = text;
					goto IL_06b3;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_022f;
				case 44:
					value._ID = iD;
					goto IL_06cc;
				case 7:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01e8;
				case 48:
					value._inputPortValues = inputPortValues;
					return;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_022f;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_022f;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					goto IL_06d8;
				case 14:
					value._grouptag = grouptag;
					goto IL_07f0;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 27;
					}
					else
					{
						num = 46;
					}
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					_ = 6;
					goto IL_022f;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_022f;
				case 47:
					num = ((value == null) ? 20 : 4);
					break;
				case 10:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_047b;
				case 29:
					value._inputPortValues = inputPortValues;
					return;
				case 43:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07f0;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_022f;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_022f;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_01c0;
				case 33:
					{
						num = ((b <= b2) ? 47 : 26);
						break;
					}
					IL_06d8:
					num = 17;
					break;
					IL_047b:
					num = 30;
					break;
					IL_00f3:
					num = 2;
					break;
					IL_02b9:
					num = 7;
					break;
					IL_069b:
					num = 40;
					break;
					IL_07f0:
					num = 24;
					break;
					IL_0743:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 39);
						break;
					}
					goto IL_022f;
					IL_03fd:
					num = 10;
					break;
					IL_06cc:
					num = 45;
					break;
					IL_022f:
					num = 16;
					break;
					IL_014d:
					num = 41;
					break;
					IL_01e8:
					num = 34;
					break;
					IL_06b3:
					num = 43;
					break;
					IL_01c0:
					num = 31;
					break;
				}
			}
		}
	}
}
