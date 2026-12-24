namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Name("限次触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("每次In输入使计数+1，未达limit时走InLimit，等于limit时走EqualLimit，超过则走OutLimit；Reset输入把计数归零并走OnReset。", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class GS_LimitedExecutor : AGlobalScriptBase, IMemoryPackable<GS_LimitedExecutor>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_LimitedExecutorFormatter : MemoryPackFormatter<GS_LimitedExecutor>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_LimitedExecutor value)
			{
				GS_LimitedExecutor.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_LimitedExecutor value)
			{
				GS_LimitedExecutor.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput EqualLimit;

		[NonSerialized]
		public int execCnt;

		[NonSerialized]
		public FlowInput In;

		[NonSerialized]
		public FlowOutput InLimit;

		public ValueInput<int> limit;

		[NonSerialized]
		public new FlowOutput OnReset;

		[NonSerialized]
		public FlowOutput OutLimit;

		[NonSerialized]
		public new FlowInput Reset;

		static GS_LimitedExecutor()
		{
			GS_LimitedExecutor.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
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
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_LimitedExecutor>)(new GS_LimitedExecutorFormatter()));
					goto IL_0058;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_LimitedExecutor[]>)(new ArrayFormatter<GS_LimitedExecutor>()));
					break;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_LimitedExecutor[]>())
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_LimitedExecutor>())
						{
							num = 2;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_LimitedExecutor? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_LimitedExecutor? value)
		{
			int num = 39;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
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
					goto IL_0596;
				case 15:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0242;
				case 34:
					value.nodeIndex = num2;
					return;
				case 3:
					value._UID = uID;
					goto IL_0885;
				case 8:
					value._tag = text2;
					goto IL_042b;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 45;
						break;
					}
					goto IL_037e;
				case 40:
					value._name = text;
					goto IL_03fc;
				case 9:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07cc;
				case 16:
					if (value != null)
					{
						goto IL_0596;
					}
					goto IL_0632;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0632;
				case 32:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_03fc;
				case 35:
					value._grouptag = grouptag;
					goto IL_0879;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_037e;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_037e;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_037e;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_037e;
				case 12:
					num = ((value != null) ? 7 : 0);
					break;
				case 50:
					value.nodeIndex = num2;
					return;
				case 17:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 47);
					break;
				case 1:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_0759;
				case 13:
					value._grouptag = grouptag;
					goto IL_07d8;
				case 30:
					value = new GS_LimitedExecutor();
					num = ((!MemoryPackSerializer.release) ? 33 : 21);
					break;
				case 14:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0879;
				case 51:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0511;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_LimitedExecutor)), ((b2)), ((b)));
					return;
				case 46:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0736;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_037e;
				case 19:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_07d8;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_037e;
				case 49:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04ae;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_037e;
				case 41:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_037e;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0885;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_037e;
				case 26:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_052d;
				case 37:
					value._UID = uID;
					goto IL_06ed;
				case 28:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0759;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_052d;
				case 55:
					value._name = text;
					goto IL_0511;
				case 47:
					num = ((b <= b2) ? 43 : 2);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_037e;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_06ed;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_042b;
				case 24:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 17;
					}
					else
					{
						num = 24;
					}
					break;
				case 52:
					value._ID = iD;
					goto IL_07cc;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_037e;
				case 43:
					num = ((value == null) ? 48 : 27);
					break;
				case 11:
					value._tag = text2;
					goto IL_04ae;
				case 29:
					value._ID = iD;
					goto IL_0242;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0736;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_037e;
				case 44:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 31;
							break;
						}
						goto IL_037e;
					}
					IL_0759:
					num = 1;
					break;
					IL_037e:
					num = 16;
					break;
					IL_042b:
					num = 15;
					break;
					IL_0885:
					num = 51;
					break;
					IL_06ed:
					num = 32;
					break;
					IL_052d:
					num = 46;
					break;
					IL_0879:
					num = 49;
					break;
					IL_04ae:
					num = 9;
					break;
					IL_0596:
					num = 6;
					break;
					IL_0736:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 53 : 54);
						break;
					}
					goto IL_037e;
					IL_0632:
					num = 30;
					break;
					IL_0242:
					num = 26;
					break;
					IL_0511:
					num = 19;
					break;
					IL_07cc:
					num = 28;
					break;
					IL_03fc:
					num = 14;
					break;
					IL_07d8:
					num = 4;
					break;
				}
			}
		}
	}
}
