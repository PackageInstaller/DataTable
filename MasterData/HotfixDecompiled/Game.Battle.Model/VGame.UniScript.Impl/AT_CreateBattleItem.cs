namespace VGame.UniScript.Impl
{
	[Name("创建元件", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CreateBattleItem : SimpleTask, IMemoryPackable<AT_CreateBattleItem>, IMemoryPackFormatterRegister
	{
		public enum ECreateBattleItemOpType
		{
			Create,
			Modify
		}

		[Preserve]
		private sealed class AT_CreateBattleItemFormatter : MemoryPackFormatter<AT_CreateBattleItem>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CreateBattleItem value)
			{
				AT_CreateBattleItem.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CreateBattleItem value)
			{
				AT_CreateBattleItem.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("op")]
		[MemoryPackOrder(0)]
		public ECreateBattleItemOpType opType;

		[fsSerializeAs("id")]
		[MemoryPackOrder(1)]
		public int id;

		[fsSerializeAs("alias")]
		[MemoryPackOrder(2)]
		public string alias = string.Empty;

		[fsSerializeAs("po")]
		[MemoryPackOrder(3)]
		public TSVector posOffset;

		[fsSerializeAs("ao")]
		[MemoryPackOrder(4)]
		public TSVector angleOffset;

		[fsSerializeAs("f")]
		[MemoryPackOrder(5)]
		public bool follow;

		[fsSerializeAs("g")]
		[MemoryPackOrder(6)]
		public int group;

		static AT_CreateBattleItem()
		{
			AT_CreateBattleItem.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2268_default;
			__obf_state_2268_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CreateBattleItem[]>)(new ArrayFormatter<AT_CreateBattleItem>()));
				goto IL_0026;
			__obf_state_2268_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CreateBattleItem>())
				{
					goto __obf_state_2268_0;
				}
				goto IL_0066;
			__obf_state_2268_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CreateBattleItem>)(new AT_CreateBattleItemFormatter()));
				goto IL_0066;
			__obf_state_2268_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CreateBattleItem.ECreateBattleItemOpType>())
				{
					goto __obf_state_2268_5;
				}
				return;
			__obf_state_2268_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CreateBattleItem.ECreateBattleItemOpType>)(new UnmanagedFormatter<ECreateBattleItemOpType>()));
				return;
			__obf_state_2268_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CreateBattleItem[]>())
					{
						goto __obf_state_2268_4;
					}
					goto IL_0026;
				}
			IL_0066:
				goto __obf_state_2268_1;
			IL_0026:
				goto __obf_state_2268_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CreateBattleItem? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.opType, in value.id);
			writer.WriteString(value.alias);
			writer.WriteUnmanaged(in value.posOffset, in value.angleOffset, in value.follow, in value.group);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CreateBattleItem? value)
		{
			int num = 11;
			bool isUserDisabled = default;
			ECreateBattleItemOpType eCreateBattleItemOpType = default;
			int num2 = default;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			bool flag = default;
			int num3 = default;
			string text = default;
			byte b = default;
			AT_CreateBattleItem aT_CreateBattleItem = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 64:
					isUserDisabled = value._isUserDisabled;
					eCreateBattleItemOpType = value.opType;
					num2 = value.id;
					text = value.alias;
					tSVector = value.posOffset;
					tSVector2 = value.angleOffset;
					flag = value.follow;
					num3 = value.group;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_CreateBattleItem.ECreateBattleItemOpType>(out eCreateBattleItemOpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_032b;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_CreateBattleItem.ECreateBattleItemOpType>(out eCreateBattleItemOpType);
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0855;
				case 37:
					return;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0919;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 8;
					goto IL_0855;
				case 42:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_07ba;
				case 56:
					value.opType = eCreateBattleItemOpType;
					goto IL_0350;
				case 14:
					value.id = num2;
					goto IL_061b;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 17;
						break;
					}
					goto IL_0855;
				case 32:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0350;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.opType = eCreateBattleItemOpType;
					value.id = num2;
					value.alias = text;
					value.posOffset = tSVector;
					value.angleOffset = tSVector2;
					value.follow = flag;
					value.group = num3;
					goto IL_090d;
				case 0:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_061b;
				case 8:
					num = ((value == null) ? 29 : 64);
					break;
				case 38:
					if (value != null)
					{
						goto IL_032b;
					}
					goto IL_0a07;
				case 51:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_0725;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0a13;
				case 61:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0256;
				case 21:
					isUserDisabled = value._isUserDisabled;
					eCreateBattleItemOpType = value.opType;
					num2 = value.id;
					text = value.alias;
					tSVector = value.posOffset;
					tSVector2 = value.angleOffset;
					flag = value.follow;
					num3 = value.group;
					goto IL_03d1;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0855;
				case 2:
					isUserDisabled = (byte)(0) != 0;
					eCreateBattleItemOpType = (ECreateBattleItemOpType)ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					text = null;
					tSVector = default;
					tSVector2 = default;
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_03d1;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0855;
				case 52:
				{
					AT_CreateBattleItem? obj = value;
					if (obj == null)
					{
						aT_CreateBattleItem = obj;
						num = 37;
					}
					else
					{
						aT_CreateBattleItem = obj;
						num = 4;
					}
					break;
				}
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CreateBattleItem)), ((b2)), ((b)));
					goto IL_090d;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_0855;
				case 23:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_028a;
				case 30:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_090d;
				case 16:
					value.follow = flag;
					goto IL_028a;
				case 47:
					num = ((b > b2) ? 58 : 63);
					break;
				case 31:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_063f;
				case 43:
					value = null;
					goto IL_090d;
				case 55:
					value.alias = text;
					goto IL_0919;
				case 28:
					if (3 <= b)
					{
						num = 60;
						break;
					}
					goto IL_08b7;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_0855;
				case 13:
					value.opType = eCreateBattleItemOpType;
					goto IL_063f;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_0855;
				case 63:
					num = ((value != null) ? 21 : 2);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_0855;
				case 27:
					value.group = num3;
					goto IL_090d;
				case 6:
					value.angleOffset = tSVector2;
					goto IL_07dd;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_074d;
				case 15:
					value._isUserDisabled = isUserDisabled;
					goto IL_0725;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 25;
					}
					else
					{
						num = 43;
					}
					break;
				case 49:
					value.posOffset = tSVector;
					goto IL_07ba;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_0855;
				case 1:
					value.angleOffset = tSVector2;
					goto IL_0256;
				case 41:
					value.group = num3;
					goto IL_090d;
				case 33:
					value.follow = flag;
					goto IL_0942;
				case 35:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0942;
				case 48:
					value = new AT_CreateBattleItem();
					num = ((!MemoryPackSerializer.release) ? 51 : 40);
					break;
				case 25:
					b2 = (byte)num4;
					num = ((b == b2) ? 8 : 47);
					break;
				case 60:
					value.id = num2;
					goto IL_08b7;
				case 36:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07dd;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0855;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_CreateBattleItem.ECreateBattleItemOpType>(out eCreateBattleItemOpType);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0855;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0855;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0855;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_0a13;
				case 34:
					value.alias = text;
					goto IL_074d;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 8)
					{
					}
					goto IL_0855;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_0855;
				case 3:
					value.posOffset = tSVector;
					goto IL_09a8;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, AT_CreateBattleItem.ECreateBattleItemOpType, int>(out isUserDisabled, out eCreateBattleItemOpType, out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector, TSVector, bool, int>(out tSVector, out tSVector2, out flag, out num3);
					goto IL_0a07;
				case 12:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_09a8;
				case 10:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_090d;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CreateBattleItem)).OnAfterDeserialize();
						return;
					}
					IL_032b:
					num = 9;
					break;
					IL_09a8:
					num = 61;
					break;
					IL_061b:
					num = 19;
					break;
					IL_03d1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 24);
						break;
					}
					goto IL_0855;
					IL_0350:
					num = 0;
					break;
					IL_0942:
					num = 10;
					break;
					IL_0855:
					num = 38;
					break;
					IL_0256:
					num = 35;
					break;
					IL_0a13:
					num = 31;
					break;
					IL_07ba:
					num = 36;
					break;
					IL_074d:
					num = 42;
					break;
					IL_07dd:
					num = 23;
					break;
					IL_0725:
					num = 32;
					break;
					IL_0a07:
					num = 48;
					break;
					IL_08b7:
					num = 54;
					break;
					IL_063f:
					num = 28;
					break;
					IL_0919:
					num = 12;
					break;
					IL_090d:
					num = 52;
					break;
					IL_028a:
					num = 30;
					break;
				}
			}
		}
	}
}
