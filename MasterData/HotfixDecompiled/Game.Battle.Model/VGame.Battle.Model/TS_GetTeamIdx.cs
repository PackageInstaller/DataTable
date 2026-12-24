namespace VGame.Battle.Model
{
	[Name("获取队伍编号(0或1 -1为非法)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetTeamIdx : ATargetScriptBase, IMemoryPackable<TS_GetTeamIdx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetTeamIdxFormatter : MemoryPackFormatter<TS_GetTeamIdx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTeamIdx value)
			{
				TS_GetTeamIdx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetTeamIdx value)
			{
				TS_GetTeamIdx.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetTeamIdx()
		{
			TS_GetTeamIdx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2428_default;
			__obf_state_2428_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2428_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTeamIdx[]>())
				{
					goto __obf_state_2428_3;
				}
				goto IL_008e;
			__obf_state_2428_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTeamIdx>)(new TS_GetTeamIdxFormatter()));
				goto IL_00a4;
			__obf_state_2428_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2428_0;
				}
				return;
			__obf_state_2428_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetTeamIdx[]>)(new ArrayFormatter<TS_GetTeamIdx>()));
				goto IL_008e;
			__obf_state_2428_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetTeamIdx>())
					{
						goto __obf_state_2428_2;
					}
					goto IL_00a4;
				}
			IL_008e:
				goto __obf_state_2428_1;
			IL_00a4:
				goto __obf_state_2428_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetTeamIdx? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetTeamIdx? value)
		{
			int num = 9;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_08ac;
				case 18:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0558;
				case 10:
					value._tag = text2;
					goto IL_0570;
				case 40:
					value.nodeIndex = num2;
					return;
				case 14:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0570;
				case 25:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 49:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_0347;
				case 53:
					num = ((value != null) ? 15 : 26);
					break;
				case 38:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0836;
				case 36:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_08fb;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_08a0;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_0347;
				case 12:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 4:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0207;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0535;
				case 16:
					value._name = text;
					goto IL_060c;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0347;
				case 51:
					value._grouptag = grouptag;
					goto IL_08ac;
				case 17:
					value = null;
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0347;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0347;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0347;
				case 48:
					value._ID = iD;
					goto IL_0836;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_0347;
				case 1:
					num = ((b <= b2) ? 53 : 35);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 17;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 50;
					break;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0103;
				case 31:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_08a0;
				case 23:
					value = new TS_GetTeamIdx();
					num = ((!MemoryPackSerializer.release) ? 4 : 21);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0347;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0347;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_0347;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_054c;
				case 2:
					value._UID = uID;
					goto IL_0907;
				case 44:
					value._grouptag = grouptag;
					goto IL_0476;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0347;
				case 45:
					if (value != null)
					{
						goto IL_0139;
					}
					goto IL_054c;
				case 39:
					value._ID = iD;
					goto IL_08fb;
				case 21:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0907;
				case 34:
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
					goto IL_0139;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0153;
				case 50:
					b2 = (byte)num3;
					num = ((b == b2) ? 47 : 1);
					break;
				case 47:
					num = ((value != null) ? 34 : 30);
					break;
				case 32:
					value._name = text;
					goto IL_0558;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0347;
				case 26:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0535;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0347;
				case 46:
					value._UID = uID;
					goto IL_0207;
				case 3:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0476;
				case 20:
					value.nodeIndex = num2;
					return;
				case 13:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 0:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0103;
				case 43:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_060c;
				case 29:
					value._tag = text2;
					goto IL_0153;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetTeamIdx)), ((b2)), ((b)));
					return;
				case 19:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 28;
							break;
						}
						goto IL_0347;
					}
					IL_08ac:
					num = 14;
					break;
					IL_060c:
					num = 33;
					break;
					IL_0535:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 24);
						break;
					}
					goto IL_0347;
					IL_0347:
					num = 45;
					break;
					IL_0558:
					num = 3;
					break;
					IL_0153:
					num = 36;
					break;
					IL_0139:
					num = 12;
					break;
					IL_0207:
					num = 18;
					break;
					IL_0476:
					num = 55;
					break;
					IL_0907:
					num = 43;
					break;
					IL_054c:
					num = 23;
					break;
					IL_08a0:
					num = 25;
					break;
					IL_0103:
					num = 13;
					break;
					IL_08fb:
					num = 0;
					break;
					IL_0836:
					num = 31;
					break;
					IL_0570:
					num = 38;
					break;
				}
			}
		}
	}
}
