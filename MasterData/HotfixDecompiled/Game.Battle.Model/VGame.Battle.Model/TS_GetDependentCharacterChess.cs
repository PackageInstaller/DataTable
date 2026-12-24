namespace VGame.Battle.Model
{
	[Name("获取依赖的角色棋子", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class TS_GetDependentCharacterChess : ATargetScriptBase, IMemoryPackable<TS_GetDependentCharacterChess>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetDependentCharacterChessFormatter : MemoryPackFormatter<TS_GetDependentCharacterChess>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetDependentCharacterChess value)
			{
				TS_GetDependentCharacterChess.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetDependentCharacterChess value)
			{
				TS_GetDependentCharacterChess.Deserialize(ref reader, ref value);
			}
		}

		public DetailChess ret = new DetailChess();

		static TS_GetDependentCharacterChess()
		{
			TS_GetDependentCharacterChess.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2386_default;
			__obf_state_2386_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetDependentCharacterChess>)(new TS_GetDependentCharacterChessFormatter()));
				goto IL_008a;
			__obf_state_2386_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2386_0;
				}
				return;
			__obf_state_2386_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetDependentCharacterChess>())
				{
					goto __obf_state_2386_3;
				}
				goto IL_008a;
			__obf_state_2386_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetDependentCharacterChess[]>())
				{
					goto __obf_state_2386_1;
				}
				goto IL_00a6;
			__obf_state_2386_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetDependentCharacterChess[]>)(new ArrayFormatter<TS_GetDependentCharacterChess>()));
				goto IL_00a6;
			__obf_state_2386_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_008a:
				goto __obf_state_2386_5;
			IL_00a6:
				goto __obf_state_2386_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetDependentCharacterChess? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetDependentCharacterChess? value)
		{
			int num = 25;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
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
				case 35:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06dd;
				case 27:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01bb;
				case 2:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0171;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 14;
					}
					else
					{
						num = 29;
					}
					break;
				case 19:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0125;
				case 14:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 44);
					break;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_01c7;
				case 37:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_02e0;
				case 54:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_03af;
				case 23:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_02ad;
				case 6:
					value._grouptag = grouptag;
					goto IL_01bb;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_0380;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_01c7;
				case 44:
					num = ((b > b2) ? 10 : 0);
					break;
				case 39:
					value._tag = text;
					goto IL_077b;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_01c7;
				case 34:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0213;
				case 0:
					num = ((value != null) ? 53 : 2);
					break;
				case 1:
					value._UID = uID;
					goto IL_07c0;
				case 17:
					value = new TS_GetDependentCharacterChess();
					num = (MemoryPackSerializer.release ? 11 : 4);
					break;
				case 22:
					num = ((value == null) ? 36 : 50);
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_03bb;
				case 31:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0732;
				case 50:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0881;
				case 24:
					value.nodeIndex = num3;
					return;
				case 53:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0171;
				case 21:
					value._tag = text;
					goto IL_06dd;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_01c7;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_01c7;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_01c7;
				case 29:
					value = null;
					return;
				case 20:
					if (value == null)
					{
						goto IL_03bb;
					}
					goto IL_0881;
				case 11:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_07c0;
				case 48:
					value._name = text2;
					goto IL_0213;
				case 46:
					value._ID = iD;
					goto IL_02e0;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_01c7;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_01c7;
				case 15:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 40:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_01c7;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_01c7;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_01c7;
				case 32:
					value.nodeIndex = num3;
					return;
				case 28:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetDependentCharacterChess)), ((b2)), ((b)));
					return;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_077b;
				case 12:
					value._name = text2;
					goto IL_0732;
				case 33:
					value._ID = iD;
					goto IL_03af;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 13;
						break;
					}
					goto IL_01c7;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_01c7;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_0125;
				case 47:
					value._UID = uID;
					goto IL_066d;
				case 4:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_066d;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_01c7;
				case 38:
					value._grouptag = grouptag;
					goto IL_02ad;
				case 41:
					{
						if (6 <= b)
						{
							num = 43;
							break;
						}
						goto IL_0380;
					}
					IL_077b:
					num = 54;
					break;
					IL_066d:
					num = 31;
					break;
					IL_0125:
					num = 15;
					break;
					IL_0380:
					num = 28;
					break;
					IL_06dd:
					num = 37;
					break;
					IL_02ad:
					num = 35;
					break;
					IL_01bb:
					num = 7;
					break;
					IL_03af:
					num = 41;
					break;
					IL_0881:
					num = 40;
					break;
					IL_01c7:
					num = 20;
					break;
					IL_0732:
					num = 27;
					break;
					IL_03bb:
					num = 17;
					break;
					IL_02e0:
					num = 19;
					break;
					IL_07c0:
					num = 34;
					break;
					IL_0213:
					num = 23;
					break;
					IL_0171:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 26 : 30);
						break;
					}
					goto IL_01c7;
				}
			}
		}
	}
}
