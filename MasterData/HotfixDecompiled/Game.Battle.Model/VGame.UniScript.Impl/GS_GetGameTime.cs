namespace VGame.UniScript.Impl
{
	[Name("获取游戏时间", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取当前游戏时间，TimeType=FixedTime返回累计时间，DeltaTime返回本帧间隔。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetGameTime : AGlobalScriptBase, IMemoryPackable<GS_GetGameTime>, IMemoryPackFormatterRegister
	{
		public enum ETimeType
		{
			FixedTime,
			DeltaTime
		}

		[Preserve]
		private sealed class GS_GetGameTimeFormatter : MemoryPackFormatter<GS_GetGameTime>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetGameTime value)
			{
				GS_GetGameTime.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetGameTime value)
			{
				GS_GetGameTime.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TimeType")]
		[MemoryPackOrder(0)]
		public ETimeType TimeType;

		[NonSerialized]
		public bool Debug;

		public override string name => ZString.Concat((string)(((Node)(this)).name), (string)(ZString.Format((string)("({0})"), (GS_GetGameTime.ETimeType)((int)TimeType))));

		static GS_GetGameTime()
		{
			GS_GetGameTime.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetGameTime.ETimeType>())
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetGameTime[]>)(new ArrayFormatter<GS_GetGameTime>()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetGameTime>())
					{
						num = 6;
						continue;
					}
					goto IL_0036;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetGameTime.ETimeType>)(new UnmanagedFormatter<ETimeType>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					goto IL_0052;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0052;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetGameTime[]>())
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetGameTime>)(new GS_GetGameTimeFormatter()));
						goto IL_0036;
					}
					IL_0036:
					num = 2;
					continue;
					IL_0052:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetGameTime? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.TimeType, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetGameTime? value)
		{
			int num = 41;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int iD = default;
			ETimeType timeType = default;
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
				case 10:
					num = ((value == null) ? 3 : 30);
					break;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_044c;
				case 38:
					value.nodeIndex = num2;
					return;
				case 14:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_05f0;
				case 50:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					timeType = (ETimeType)(0);
					num2 = 0;
					goto IL_02d8;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TimeType = timeType;
					value.nodeIndex = num2;
					return;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_028c;
				case 52:
					value._UID = uID;
					goto IL_05f0;
				case 12:
					value.TimeType = timeType;
					goto IL_0380;
				case 42:
					value._ID = iD;
					goto IL_0965;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_GetGameTime.ETimeType>(out timeType);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0a08;
				case 2:
					num = ((value != null) ? 36 : 50);
					break;
				case 60:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_09ba;
				case 29:
					value = new GS_GetGameTime();
					num = ((!MemoryPackSerializer.release) ? 14 : 45);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_GetGameTime.ETimeType>(out timeType);
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_0a08;
				case 31:
					value._ID = iD;
					goto IL_09ba;
				case 6:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0569;
				case 28:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_052b;
				case 22:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_044c;
				case 13:
					if (value != null)
					{
						goto IL_0326;
					}
					goto IL_033e;
				case 18:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_09e2;
				case 34:
					value._UID = uID;
					goto IL_028c;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0a08;
				case 58:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0989;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0a08;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 53;
					}
					else
					{
						num = 43;
					}
					break;
				case 55:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0458;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0a08;
				case 46:
					value._tag = text2;
					goto IL_0989;
				case 48:
					value.nodeIndex = num2;
					return;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetGameTime)), ((b2)), ((b)));
					return;
				case 57:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_0a08;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_0a08;
				case 7:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0209;
				case 37:
					value._grouptag = grouptag;
					goto IL_0569;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_0a08;
				case 25:
					value._name = text;
					goto IL_052b;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0a08;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_03ec;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_GetGameTime.ETimeType, int>(out timeType, out num2);
					goto IL_033e;
				case 21:
					value._grouptag = grouptag;
					goto IL_0458;
				case 43:
					value = null;
					return;
				case 5:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0380;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0a08;
				case 53:
					b2 = (byte)num3;
					num = ((b != b2) ? 15 : 10);
					break;
				case 54:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0965;
				case 36:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					timeType = value.TimeType;
					num2 = value.nodeIndex;
					goto IL_02d8;
				case 19:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05a1;
				case 16:
					value.TimeType = timeType;
					goto IL_09e2;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 56;
						break;
					}
					goto IL_0a08;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_0a08;
				case 11:
					value._tag = text2;
					goto IL_05a1;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0a08;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					timeType = value.TimeType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_GetGameTime.ETimeType>(out timeType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0326;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_0a08;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0a08;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0a08;
				case 9:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 47:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 15:
					num = ((b <= b2) ? 2 : 20);
					break;
				case 4:
					value._name = text;
					goto IL_0209;
				case 33:
					{
						if (6 <= b)
						{
							num = 51;
							break;
						}
						goto IL_03ec;
					}
					IL_0326:
					num = 44;
					break;
					IL_033e:
					num = 29;
					break;
					IL_028c:
					num = 28;
					break;
					IL_052b:
					num = 55;
					break;
					IL_0569:
					num = 19;
					break;
					IL_05a1:
					num = 60;
					break;
					IL_02d8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 40);
						break;
					}
					goto IL_0a08;
					IL_03ec:
					num = 5;
					break;
					IL_044c:
					num = 18;
					break;
					IL_09ba:
					num = 22;
					break;
					IL_0209:
					num = 6;
					break;
					IL_0a08:
					num = 13;
					break;
					IL_0458:
					num = 58;
					break;
					IL_0380:
					num = 9;
					break;
					IL_0965:
					num = 33;
					break;
					IL_0989:
					num = 54;
					break;
					IL_05f0:
					num = 7;
					break;
					IL_09e2:
					num = 47;
					break;
				}
			}
		}
	}
}
