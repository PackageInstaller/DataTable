namespace VGame.UniScript.Impl
{
	[Name("SelfUnit", 100)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Variables")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Returns the Owner Unit", "")]
	[ContextDefinedOutputs(new System.Type[] { typeof(Unit) })]
	[MemoryPackable(GenerateType.Object)]
	public class OwnerUnit : FlowNode, IMemoryPackable<OwnerUnit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OwnerUnitFormatter : MemoryPackFormatter<OwnerUnit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OwnerUnit value)
			{
				OwnerUnit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OwnerUnit value)
			{
				OwnerUnit.Deserialize(ref reader, ref value);
			}
		}

		public override string name => "<size=20>SELF</size>";

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(this)).AddValueOutput((string)("Value"), (ValueHandler<Unit>)(new ValueHandler<Unit>(GraphAgent<Unit>)), (string)(""));
				return;
			}
			TraceRt.E0((103006326));
			goto IL_0029;
		}

		static OwnerUnit()
		{
			OwnerUnit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2188_default;
			__obf_state_2188_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OwnerUnit>())
				{
					goto __obf_state_2188_2;
				}
				goto IL_0068;
			__obf_state_2188_4:
				if (!MemoryPackFormatterProvider.IsRegistered<OwnerUnit[]>())
				{
					goto __obf_state_2188_0;
				}
				goto IL_0036;
			__obf_state_2188_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2188_5;
				}
				return;
			__obf_state_2188_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2188_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OwnerUnit[]>)(new ArrayFormatter<OwnerUnit>()));
				goto IL_0036;
			__obf_state_2188_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OwnerUnit>)(new OwnerUnitFormatter()));
					goto IL_0068;
				}
			IL_0068:
				goto __obf_state_2188_4;
			IL_0036:
				goto __obf_state_2188_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OwnerUnit? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OwnerUnit? value)
		{
			int num = 7;
			int iD = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					value._ID = iD;
					goto IL_0106;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0827;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0827;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0827;
				case 30:
					value._grouptag = grouptag;
					goto IL_01fe;
				case 40:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 35);
					break;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OwnerUnit)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 40;
					}
					else
					{
						num = 43;
					}
					break;
				case 28:
					value._grouptag = grouptag;
					goto IL_00fa;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0827;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					_ = 6;
					goto IL_0827;
				case 9:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_00fa;
				case 3:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_052e;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_0827;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_06e8;
				case 2:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_01fe;
				case 15:
					num = ((value == null) ? 13 : 27);
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0827;
				case 31:
					value._tag = text2;
					goto IL_022d;
				case 34:
					value = new OwnerUnit();
					num = ((!MemoryPackSerializer.release) ? 10 : 3);
					break;
				case 4:
					value._tag = text2;
					goto IL_0277;
				case 43:
					value = null;
					return;
				case 1:
					value._inputPortValues = inputPortValues;
					return;
				case 0:
					if (value != null)
					{
						goto IL_013a;
					}
					goto IL_0449;
				case 37:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 19:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0277;
				case 32:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_022d;
				case 6:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 35:
					num = ((b <= b2) ? 23 : 42);
					break;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_06e8;
				case 25:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0594;
				case 47:
					value._inputPortValues = inputPortValues;
					return;
				case 21:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0106;
				case 23:
					num = ((value == null) ? 18 : 12);
					break;
				case 45:
					value._name = text;
					goto IL_026b;
				case 11:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 27:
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
					goto IL_013a;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_0827;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0827;
				case 36:
					value._UID = uID;
					goto IL_052e;
				case 48:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_026b;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0827;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0449;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 46;
						break;
					}
					goto IL_0827;
				case 10:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_05ac;
				case 5:
					value._name = text;
					goto IL_016f;
				case 49:
					value._UID = uID;
					goto IL_05ac;
				case 14:
					value._ID = iD;
					goto IL_0594;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
					}
					goto IL_0827;
				case 16:
					{
						if (2 <= b)
						{
							num = 5;
							break;
						}
						goto IL_016f;
					}
					IL_016f:
					num = 9;
					break;
					IL_05ac:
					num = 16;
					break;
					IL_06e8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 44 : 24);
						break;
					}
					goto IL_0827;
					IL_0827:
					num = 0;
					break;
					IL_026b:
					num = 2;
					break;
					IL_0594:
					num = 6;
					break;
					IL_052e:
					num = 48;
					break;
					IL_0106:
					num = 37;
					break;
					IL_013a:
					num = 11;
					break;
					IL_0449:
					num = 34;
					break;
					IL_0277:
					num = 21;
					break;
					IL_00fa:
					num = 32;
					break;
					IL_022d:
					num = 25;
					break;
					IL_01fe:
					num = 19;
					break;
				}
			}
		}
	}
}
