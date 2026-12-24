namespace VGame.UniScript.Impl
{
	[Name("Has Member Change", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Has Member Change", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchHasMemberChange : FlowControlNode, IMemoryPackable<SwitchHasMemberChange>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchHasMemberChangeFormatter : MemoryPackFormatter<SwitchHasMemberChange>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchHasMemberChange value)
			{
				SwitchHasMemberChange.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchHasMemberChange value)
			{
				SwitchHasMemberChange.Deserialize(ref reader, ref value);
			}
		}

		static SwitchHasMemberChange()
		{
			SwitchHasMemberChange.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchHasMemberChange>())
					{
						num = 1;
						continue;
					}
					goto IL_00a9;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchHasMemberChange>)(new SwitchHasMemberChangeFormatter()));
					goto IL_00a9;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchHasMemberChange[]>)(new ArrayFormatter<SwitchHasMemberChange>()));
					break;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchHasMemberChange[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
						return;
					}
					IL_00a9:
					num = 0;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchHasMemberChange? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchHasMemberChange? value)
		{
			int num = 55;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0363;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0363;
				case 19:
					value._name = text;
					goto IL_023e;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_0363;
				case 2:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_0363;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0363;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0363;
				case 24:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03a2;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0363;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0363;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_038a;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0646;
				case 21:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_02f8;
				case 47:
					if (value == null)
					{
						goto IL_0357;
					}
					goto IL_0443;
				case 4:
					value._grouptag = grouptag;
					goto IL_02f8;
				case 32:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0493;
				case 22:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 38;
					}
					else
					{
						num = 23;
					}
					break;
				case 13:
					value._UID = uID;
					goto IL_0651;
				case 38:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 42);
					break;
				case 11:
					num = ((b <= b2) ? 10 : 39);
					break;
				case 35:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 49:
					value._ID = iD;
					goto IL_01fe;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0651;
				case 44:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_038a;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0363;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0363;
				case 37:
					value = new SwitchHasMemberChange();
					num = ((!MemoryPackSerializer.release) ? 17 : 32);
					break;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchHasMemberChange)), ((b2)), ((b)));
					return;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0646;
				case 43:
					value._UID = uID;
					goto IL_0493;
				case 36:
					value._name = text;
					goto IL_03a2;
				case 42:
					num = ((value != null) ? 45 : 3);
					break;
				case 34:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_062e;
				case 41:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_023e;
				case 20:
					value.nodeIndex = num2;
					return;
				case 15:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0702;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0363;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_00f3;
				case 7:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_00f3;
				case 45:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0443;
				case 33:
					value._ID = iD;
					goto IL_01d5;
				case 0:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_01fe;
				case 26:
					value._grouptag = grouptag;
					goto IL_062e;
				case 1:
					value.nodeIndex = num2;
					return;
				case 30:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01d5;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_011b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0363;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_0363;
				case 27:
					value._tag = text2;
					goto IL_0702;
				case 23:
					value = null;
					return;
				case 40:
					value._tag = text2;
					goto IL_011b;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0357;
				case 10:
					num = ((value == null) ? 6 : 48);
					break;
				case 51:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_0363;
					}
					IL_03a2:
					num = 34;
					break;
					IL_011b:
					num = 0;
					break;
					IL_0493:
					num = 24;
					break;
					IL_01d5:
					num = 44;
					break;
					IL_00f3:
					num = 2;
					break;
					IL_0443:
					num = 22;
					break;
					IL_0702:
					num = 30;
					break;
					IL_0357:
					num = 37;
					break;
					IL_062e:
					num = 31;
					break;
					IL_023e:
					num = 21;
					break;
					IL_02f8:
					num = 15;
					break;
					IL_0646:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 54 : 14);
						break;
					}
					goto IL_0363;
					IL_01fe:
					num = 7;
					break;
					IL_038a:
					num = 35;
					break;
					IL_0651:
					num = 41;
					break;
					IL_0363:
					num = 47;
					break;
				}
			}
		}
	}
}
