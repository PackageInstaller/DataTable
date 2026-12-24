namespace VGame.UniScript.Impl
{
	[Name("IsEnemy", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断传入的owner是否与图Owner属于敌对阵营，是走True输出，否则走False。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_IsEnemy : AGlobalScriptBase, IMemoryPackable<GS_IsEnemy>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_IsEnemyFormatter : MemoryPackFormatter<GS_IsEnemy>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsEnemy value)
			{
				GS_IsEnemy.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_IsEnemy value)
			{
				GS_IsEnemy.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		static GS_IsEnemy()
		{
			GS_IsEnemy.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsEnemy[]>)(new ArrayFormatter<GS_IsEnemy>()));
					goto IL_0026;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_IsEnemy[]>())
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_IsEnemy>())
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsEnemy>)(new GS_IsEnemyFormatter()));
						break;
					}
					IL_0026:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsEnemy? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_IsEnemy? value)
		{
			int num = 17;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 48:
					value._ID = iD;
					goto IL_0863;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_02c3;
				case 24:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_02dc;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_08d9;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_02c3;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02c3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 33;
					}
					else
					{
						num = 0;
					}
					break;
				case 46:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0419;
				case 52:
					if (value == null)
					{
						goto IL_03a2;
					}
					goto IL_080e;
				case 16:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03ea;
				case 40:
					value._grouptag = grouptag;
					goto IL_064f;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_02c3;
				case 30:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_08d9;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_02c3;
				case 38:
					value._name = text;
					goto IL_03de;
				case 7:
					value._tag = text2;
					goto IL_0601;
				case 22:
					value._grouptag = grouptag;
					goto IL_078d;
				case 34:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_02c3;
				case 21:
					value = new GS_IsEnemy();
					num = (MemoryPackSerializer.release ? 15 : 24);
					break;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_03ea;
				case 12:
					value.nodeIndex = num2;
					return;
				case 14:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_06cb;
				case 51:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0601;
				case 0:
					value = null;
					return;
				case 37:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 50:
					value._UID = uID;
					goto IL_02dc;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03a2;
				case 28:
					value.nodeIndex = num2;
					return;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_IsEnemy)), ((b2)), ((b)));
					return;
				case 36:
					num = ((b > b2) ? 31 : 54);
					break;
				case 18:
					value._tag = text2;
					goto IL_04bd;
				case 54:
					num = ((value != null) ? 46 : 53);
					break;
				case 2:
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
					goto IL_080e;
				case 1:
					value._ID = iD;
					goto IL_0249;
				case 8:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03de;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02c3;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_02c3;
				case 23:
					value._UID = uID;
					goto IL_08e5;
				case 33:
					b2 = (byte)num3;
					num = ((b == b2) ? 20 : 36);
					break;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 23;
						break;
					}
					goto IL_08e5;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_02c3;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_02c3;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_02c3;
				case 47:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0249;
				case 53:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0419;
				case 3:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_078d;
				case 35:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 20:
					num = ((value != null) ? 2 : 45);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_02c3;
				case 39:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_064f;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_02c3;
				case 43:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_04bd;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_02c3;
				case 5:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0863;
				case 19:
					{
						value._name = text;
						goto IL_06cb;
					}
					IL_078d:
					num = 43;
					break;
					IL_0601:
					num = 5;
					break;
					IL_03de:
					num = 39;
					break;
					IL_0863:
					num = 16;
					break;
					IL_02dc:
					num = 14;
					break;
					IL_064f:
					num = 51;
					break;
					IL_03ea:
					num = 35;
					break;
					IL_08e5:
					num = 8;
					break;
					IL_080e:
					num = 34;
					break;
					IL_0249:
					num = 30;
					break;
					IL_03a2:
					num = 21;
					break;
					IL_04bd:
					num = 47;
					break;
					IL_0419:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 49);
						break;
					}
					goto IL_02c3;
					IL_02c3:
					num = 52;
					break;
					IL_08d9:
					num = 37;
					break;
					IL_06cb:
					num = 3;
					break;
				}
			}
		}
	}
}
