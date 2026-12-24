namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[Name("ContainTag", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Tag列表是否包含", "")]
	[ContextDefinedInputs(new System.Type[] { typeof(List<cfg.tag.ETagId>) })]
	[ContextDefinedOutputs(new System.Type[] { typeof(bool) })]
	[MemoryPackable(GenerateType.Object)]
	public class ContainTag : FlowNode, IMemoryPackable<ContainTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ContainTagFormatter : MemoryPackFormatter<ContainTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ContainTag value)
			{
				ContainTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ContainTag value)
			{
				ContainTag.Deserialize(ref reader, ref value);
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
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				ValueInput<List<cfg.tag.ETagId>> a = ((FlowNode)(this)).AddValueInput<List<cfg.tag.ETagId>>((string)("A"), (string)(""));
				ValueInput<cfg.tag.ETagId> b = ((FlowNode)(this)).AddValueInput<cfg.tag.ETagId>((string)("B"), (string)(""));
				((FlowNode)(this)).AddValueOutput((string)("Result"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0021;
					IL_0021:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return ((ValueInput<List<cfg.tag.ETagId>>)(a)).value.Contains(((ValueInput<cfg.tag.ETagId>)(b)).value);
					}
					TraceRt.E0((152156292));
					goto IL_0021;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((0x22628DF8 ^ 730332455));
			goto IL_0020;
		}

		static ContainTag()
		{
			ContainTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ContainTag>)(new ContainTagFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ContainTag>())
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<ContainTag[]>())
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<ContainTag[]>)(new ArrayFormatter<ContainTag>()));
						goto IL_002e;
					}
					IL_002e:
					num = 5;
					continue;
				}
				num = 4;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ContainTag? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ContainTag? value)
		{
			int num = 13;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_073e;
				case 44:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_015a;
				case 4:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_01dc;
				case 0:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03f1;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_02e1;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_02e1;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_017b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 1;
					break;
				case 8:
					num = ((b <= b2) ? 38 : 6);
					break;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_039f;
				case 14:
					value._inputPortValues = inputPortValues;
					return;
				case 9:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_036c;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_028a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					_ = 6;
					goto IL_02e1;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ContainTag)), ((b2)), ((b)));
					return;
				case 47:
					if (value != null)
					{
						goto IL_016f;
					}
					goto IL_0197;
				case 38:
					num = ((value != null) ? 44 : 21);
					break;
				case 49:
					value._grouptag = grouptag;
					goto IL_067c;
				case 10:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_07b6;
				case 3:
					value._ID = iD;
					goto IL_0516;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_02e1;
				case 20:
					value = new ContainTag();
					num = ((!MemoryPackSerializer.release) ? 4 : 16);
					break;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0197;
				case 11:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_067c;
				case 46:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 31:
					value = null;
					return;
				case 21:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					goto IL_015a;
				case 39:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 43:
					value._name = text2;
					goto IL_073e;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_02e1;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_02e1;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_02e1;
				case 41:
					value._grouptag = grouptag;
					goto IL_03f1;
				case 35:
					value._inputPortValues = inputPortValues;
					return;
				case 24:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_02e1;
				case 45:
					num = ((value == null) ? 22 : 27);
					break;
				case 1:
					b2 = (byte)num2;
					num = ((b == b2) ? 45 : 8);
					break;
				case 25:
					value._tag = text;
					goto IL_017b;
				case 5:
					value._ID = iD;
					goto IL_07b6;
				case 27:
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
					goto IL_016f;
				case 42:
					value._UID = uID;
					goto IL_01dc;
				case 2:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0516;
				case 29:
					value._name = text2;
					goto IL_036c;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_02e1;
				case 18:
					value._UID = uID;
					goto IL_039f;
				case 19:
					value._tag = text;
					goto IL_028a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
					}
					goto IL_02e1;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_02e1;
				case 28:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 17;
							break;
						}
						goto IL_02e1;
					}
					IL_028a:
					num = 2;
					break;
					IL_015a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 36);
						break;
					}
					goto IL_02e1;
					IL_036c:
					num = 0;
					break;
					IL_039f:
					num = 32;
					break;
					IL_02e1:
					num = 47;
					break;
					IL_03f1:
					num = 23;
					break;
					IL_073e:
					num = 11;
					break;
					IL_01dc:
					num = 9;
					break;
					IL_0516:
					num = 46;
					break;
					IL_07b6:
					num = 39;
					break;
					IL_067c:
					num = 12;
					break;
					IL_017b:
					num = 10;
					break;
					IL_016f:
					num = 24;
					break;
					IL_0197:
					num = 20;
					break;
				}
			}
		}
	}
}
