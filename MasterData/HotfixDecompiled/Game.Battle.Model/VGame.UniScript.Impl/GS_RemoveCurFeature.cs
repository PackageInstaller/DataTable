namespace VGame.UniScript.Impl
{
	[Name("删除当前被动以及所属特性", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("移除当前被动技能所属的整个特性（连同下挂的所有被动一起移除）。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RemoveCurFeature : AGlobalScriptBase, IMemoryPackable<GS_RemoveCurFeature>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RemoveCurFeatureFormatter : MemoryPackFormatter<GS_RemoveCurFeature>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RemoveCurFeature value)
			{
				GS_RemoveCurFeature.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RemoveCurFeature value)
			{
				GS_RemoveCurFeature.Deserialize(ref reader, ref value);
			}
		}

		static GS_RemoveCurFeature()
		{
			GS_RemoveCurFeature.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2142_default;
			__obf_state_2142_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RemoveCurFeature>())
				{
					goto __obf_state_2142_0;
				}
				goto IL_0073;
			__obf_state_2142_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RemoveCurFeature[]>())
				{
					goto __obf_state_2142_5;
				}
				goto IL_006b;
			__obf_state_2142_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RemoveCurFeature[]>)(new ArrayFormatter<GS_RemoveCurFeature>()));
				goto IL_006b;
			__obf_state_2142_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2142_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RemoveCurFeature>)(new GS_RemoveCurFeatureFormatter()));
				goto IL_0073;
			__obf_state_2142_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2142_1;
					}
					return;
				}
			IL_0073:
				goto __obf_state_2142_4;
			IL_006b:
				goto __obf_state_2142_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RemoveCurFeature? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RemoveCurFeature? value)
		{
			int num = 15;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 38:
					value._ID = iD;
					goto IL_06ab;
				case 52:
					value = new GS_RemoveCurFeature();
					num = ((!MemoryPackSerializer.release) ? 50 : 22);
					break;
				case 30:
					value._name = text;
					goto IL_0485;
				case 3:
					num = ((value == null) ? 9 : 14);
					break;
				case 36:
					value._tag = text2;
					goto IL_01ba;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_01de;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_01de;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0546;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08a8;
				case 18:
					num = ((value != null) ? 46 : 47);
					break;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0411;
				case 44:
					value.nodeIndex = num2;
					return;
				case 33:
					value._name = text;
					goto IL_015a;
				case 28:
					if (value != null)
					{
						goto IL_071c;
					}
					goto IL_08a8;
				case 21:
					value._UID = uID;
					goto IL_08fe;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_01de;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_01de;
				case 5:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0734;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_01de;
				case 19:
					num = ((b > b2) ? 39 : 18);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01de;
				case 49:
					value._grouptag = grouptag;
					goto IL_01d2;
				case 23:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_015a;
				case 31:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_01d2;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_01de;
				case 24:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0485;
				case 34:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_05a7;
				case 13:
					value._UID = uID;
					goto IL_0546;
				case 45:
					value._grouptag = grouptag;
					goto IL_05a7;
				case 53:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_01ba;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RemoveCurFeature)), ((b2)), ((b)));
					return;
				case 43:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 17:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 51;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 7;
					break;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 3 : 19);
					break;
				case 14:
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
					goto IL_071c;
				case 16:
					value._ID = iD;
					goto IL_036c;
				case 25:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 51:
					value = null;
					return;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_01de;
				case 27:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06ab;
				case 26:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_036c;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_01de;
				case 50:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_08fe;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_01de;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04e9;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01de;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_01de;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_088e;
				case 46:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0411;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_01de;
				case 29:
					value._tag = text2;
					goto IL_04e9;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0734;
				case 0:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_088e;
				case 32:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 1:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
						if (b != 6)
						{
							num = 41;
							break;
						}
						goto IL_01de;
					}
					IL_0734:
					num = 25;
					break;
					IL_088e:
					num = 43;
					break;
					IL_04e9:
					num = 27;
					break;
					IL_01de:
					num = 28;
					break;
					IL_08fe:
					num = 24;
					break;
					IL_071c:
					num = 32;
					break;
					IL_036c:
					num = 5;
					break;
					IL_015a:
					num = 34;
					break;
					IL_0411:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 54 : 6);
						break;
					}
					goto IL_01de;
					IL_01ba:
					num = 26;
					break;
					IL_06ab:
					num = 0;
					break;
					IL_05a7:
					num = 55;
					break;
					IL_08a8:
					num = 52;
					break;
					IL_01d2:
					num = 53;
					break;
					IL_0546:
					num = 23;
					break;
					IL_0485:
					num = 31;
					break;
				}
			}
		}
	}
}
