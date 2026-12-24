namespace VGame.UniScript.Impl
{
	[Name("获取敌方", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取owner的敌方队伍成员，分别输出主角(EnemyMain)、二号位(Enemy2)、三号位(Enemy3)；不传owner则默认取Owner的敌方。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetEnemy : AGlobalScriptBase, IMemoryPackable<GS_GetEnemy>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetEnemyFormatter : MemoryPackFormatter<GS_GetEnemy>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetEnemy value)
			{
				GS_GetEnemy.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetEnemy value)
			{
				GS_GetEnemy.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		static GS_GetEnemy()
		{
			GS_GetEnemy.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2103_default;
			__obf_state_2103_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetEnemy[]>)(new ArrayFormatter<GS_GetEnemy>()));
				goto IL_0036;
			__obf_state_2103_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetEnemy[]>())
				{
					goto __obf_state_2103_1;
				}
				goto IL_0036;
			__obf_state_2103_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2103_0;
				}
				return;
			__obf_state_2103_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetEnemy>)(new GS_GetEnemyFormatter()));
				goto IL_0026;
			__obf_state_2103_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetEnemy>())
				{
					goto __obf_state_2103_5;
				}
				goto IL_0026;
			__obf_state_2103_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0036:
				goto __obf_state_2103_4;
			IL_0026:
				goto __obf_state_2103_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetEnemy? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetEnemy? value)
		{
			int num = 10;
			int iD = default;
			byte b = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 3:
					value._tag = text2;
					goto IL_0546;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 52;
						break;
					}
					goto IL_05f0;
				case 12:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_01e4;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_05f0;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_05f0;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_05f0;
				case 36:
					if (value != null)
					{
						goto IL_0590;
					}
					goto IL_08ba;
				case 23:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_05c0;
				case 51:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0785;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_05f0;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_08ba;
				case 8:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0253;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetEnemy)), ((b2)), ((b)));
					return;
				case 31:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0275;
				case 42:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 54;
					}
					else
					{
						num = 34;
					}
					break;
				case 7:
					value = new GS_GetEnemy();
					num = (MemoryPackSerializer.release ? 31 : 33);
					break;
				case 29:
					value._grouptag = grouptag;
					goto IL_050d;
				case 22:
					num = ((value == null) ? 47 : 4);
					break;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0590;
				case 0:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_050d;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_05f0;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_05f0;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_05f0;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0670;
				case 50:
					value._ID = iD;
					goto IL_083d;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_05f0;
				case 54:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 5);
					break;
				case 18:
					value._name = text;
					goto IL_01e4;
				case 27:
					num = ((value != null) ? 13 : 20);
					break;
				case 39:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0546;
				case 16:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0831;
				case 34:
					value = null;
					return;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_0253;
				case 48:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0492;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0331;
				case 21:
					value.nodeIndex = num3;
					return;
				case 17:
					value._tag = text2;
					goto IL_0785;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_05f0;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_05f0;
				case 43:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 38:
					value._grouptag = grouptag;
					goto IL_05d8;
				case 55:
					value._UID = uID;
					goto IL_0670;
				case 32:
					value.nodeIndex = num3;
					return;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_05f0;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_0331;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_05f0;
				case 6:
					value._UID = uID;
					goto IL_0275;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_05f0;
				case 46:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_083d;
				case 25:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05c0;
				case 24:
					value._ID = iD;
					goto IL_0831;
				case 5:
					num = ((b <= b2) ? 27 : 40);
					break;
				case 15:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_05d8;
				case 9:
					{
						value._name = text;
						goto IL_0492;
					}
					IL_050d:
					num = 51;
					break;
					IL_0590:
					num = 23;
					break;
					IL_08ba:
					num = 7;
					break;
					IL_05d8:
					num = 39;
					break;
					IL_05f0:
					num = 36;
					break;
					IL_0331:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 14);
						break;
					}
					goto IL_05f0;
					IL_0492:
					num = 0;
					break;
					IL_0275:
					num = 48;
					break;
					IL_0831:
					num = 25;
					break;
					IL_01e4:
					num = 15;
					break;
					IL_0253:
					num = 42;
					break;
					IL_083d:
					num = 8;
					break;
					IL_0670:
					num = 12;
					break;
					IL_0546:
					num = 46;
					break;
					IL_0785:
					num = 16;
					break;
					IL_05c0:
					num = 43;
					break;
				}
			}
		}
	}
}
