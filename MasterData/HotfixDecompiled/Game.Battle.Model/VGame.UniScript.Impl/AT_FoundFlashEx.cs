namespace VGame.UniScript.Impl
{
	[Name("寻找闪现(多人时间轴强化版)", 0)]
	[MemoryPackable(GenerateType.Object)]
	[ExecuteInEdit]
	public class AT_FoundFlashEx : SimpleTask, IMemoryPackable<AT_FoundFlashEx>, IMemoryPackFormatterRegister
	{
		public enum ESearchTargetType
		{
			Owner,
			Self,
			ConfigID,
			TeamIdx
		}

		[Preserve]
		private sealed class AT_FoundFlashExFormatter : MemoryPackFormatter<AT_FoundFlashEx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlashEx value)
			{
				AT_FoundFlashEx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlashEx value)
			{
				AT_FoundFlashEx.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("st")]
		[MemoryPackOrder(0)]
		public ESearchTargetType SearchType;

		[fsSerializeAs("idx")]
		[MemoryPackOrder(-1)]
		public bool bEnemy;

		[fsSerializeAs("c")]
		[MemoryPackOrder(-2)]
		public int configID;

		[fsSerializeAs("idx")]
		[MemoryPackOrder(-3)]
		public int TeamIdx;

		[fsSerializeAs("cp")]
		[MemoryPackOrder(1)]
		public bool bChangePos;

		[fsSerializeAs("op")]
		[MemoryPackOrder(2)]
		public TSVector offsetPos;

		[fsSerializeAs("cr")]
		[MemoryPackOrder(3)]
		public bool bChangeRot;

		[fsSerializeAs("oe")]
		[MemoryPackOrder(4)]
		public TSVector offsetEuler;

		static AT_FoundFlashEx()
		{
			AT_FoundFlashEx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx.ESearchTargetType>())
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx.ESearchTargetType>)(new UnmanagedFormatter<ESearchTargetType>()));
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx>)(new AT_FoundFlashExFormatter()));
					goto IL_0082;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx[]>())
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx[]>)(new ArrayFormatter<AT_FoundFlashEx>()));
					break;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx>())
						{
							num = 2;
							continue;
						}
						goto IL_0082;
					}
					IL_0082:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlashEx? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TeamIdx, in value.configID, in value.bEnemy, in value.SearchType, in value.bChangePos, in value.offsetPos, in value.bChangeRot, in value.offsetEuler);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlashEx? value)
		{
			int num = 14;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			int teamIdx = default;
			bool flag3 = default;
			ESearchTargetType searchType = default;
			bool flag2 = default;
			TSVector tSVector = default;
			bool flag = default;
			TSVector tSVector2 = default;
			byte b2 = default;
			int num3 = default;
			AT_FoundFlashEx aT_FoundFlashEx = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0a47;
				case 18:
					value.configID = num2;
					goto IL_08c0;
				case 42:
					if (9 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0528;
				case 62:
					value.configID = num2;
					goto IL_0596;
				case 65:
					isUserDisabled = value._isUserDisabled;
					teamIdx = value.TeamIdx;
					num2 = value.configID;
					flag3 = value.bEnemy;
					searchType = value.SearchType;
					flag2 = value.bChangePos;
					tSVector = value.offsetPos;
					flag = value.bChangeRot;
					tSVector2 = value.offsetEuler;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					goto IL_0199;
				case 41:
					value.TeamIdx = teamIdx;
					goto IL_0475;
				case 51:
					value.offsetEuler = tSVector2;
					goto IL_0528;
				case 68:
					b2 = (byte)num3;
					num = ((b != b2) ? 66 : 20);
					break;
				case 12:
					value.bChangePos = flag2;
					goto IL_0a47;
				case 47:
					if (4 <= b)
					{
						num = 63;
						break;
					}
					goto IL_03e5;
				case 15:
				{
					AT_FoundFlashEx? obj = value;
					if (obj == null)
					{
						aT_FoundFlashEx = obj;
						num = 8;
					}
					else
					{
						aT_FoundFlashEx = obj;
						num = 61;
					}
					break;
				}
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.TeamIdx = teamIdx;
					value.configID = num2;
					value.bEnemy = flag3;
					value.SearchType = searchType;
					value.bChangePos = flag2;
					value.offsetPos = tSVector;
					value.bChangeRot = flag;
					value.offsetEuler = tSVector2;
					goto IL_0528;
				case 7:
					if (7 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02f0;
				case 45:
					value.offsetPos = tSVector;
					goto IL_02f0;
				case 48:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_08c0;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0b79;
				case 58:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0475;
				case 11:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_02b2;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 9)
					{
					}
					goto IL_0b79;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 68;
					}
					else
					{
						num = 34;
					}
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0b79;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0b79;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0b79;
				case 0:
					if (8 <= b)
					{
						num = 17;
						break;
					}
					goto IL_088d;
				case 57:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0850;
				case 22:
					value.bChangeRot = flag;
					goto IL_0158;
				case 20:
					num = ((value != null) ? 65 : 67);
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0b79;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					_ = 9;
					goto IL_0b79;
				case 28:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0158;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_0b79;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0b79;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool, AT_FoundFlashEx.ESearchTargetType, bool, TSVector, bool, TSVector>(out isUserDisabled, out teamIdx, out num2, out flag3, out searchType, out flag2, out tSVector, out flag, out tSVector2);
					goto IL_0308;
				case 52:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0550;
				case 66:
					num = ((b > b2) ? 64 : 54);
					break;
				case 69:
					value._isUserDisabled = isUserDisabled;
					goto IL_0850;
				case 1:
					value.bChangePos = flag2;
					goto IL_0876;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0b79;
				case 70:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0b13;
				case 49:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02d6;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0b79;
				case 30:
					isUserDisabled = value._isUserDisabled;
					teamIdx = value.TeamIdx;
					num2 = value.configID;
					flag3 = value.bEnemy;
					searchType = value.SearchType;
					flag2 = value.bChangePos;
					tSVector = value.offsetPos;
					flag = value.bChangeRot;
					tSVector2 = value.offsetEuler;
					goto IL_0882;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_0b79;
				case 3:
					value.offsetEuler = tSVector2;
					goto IL_0528;
				case 56:
					if (value != null)
					{
						goto IL_0199;
					}
					goto IL_0308;
				case 17:
					value.bChangeRot = flag;
					goto IL_088d;
				case 63:
					value.bEnemy = flag3;
					goto IL_03e5;
				case 9:
					value.bEnemy = flag3;
					goto IL_06a5;
				case 50:
					isUserDisabled = (byte)(0) != 0;
					teamIdx = 0;
					num2 = 0;
					flag3 = (byte)(0) != 0;
					searchType = (ESearchTargetType)ExprUtility.Multiply((-1691519837), (0));
					flag2 = (byte)(0) != 0;
					tSVector = default;
					flag = (byte)(0) != 0;
					tSVector2 = default;
					goto IL_0882;
				case 55:
					value.SearchType = searchType;
					goto IL_0a13;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0b79;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_0b79;
				case 29:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0a13;
				case 44:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0876;
				case 38:
					value.SearchType = searchType;
					goto IL_0b13;
				case 64:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FoundFlashEx)), ((b2)), ((b)));
					goto IL_0528;
				case 54:
					num = ((value != null) ? 30 : 50);
					break;
				case 6:
					if (3 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0596;
				case 39:
					value = new AT_FoundFlashEx();
					num = ((!MemoryPackSerializer.release) ? 52 : 57);
					break;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0b79;
				case 25:
					value.TeamIdx = teamIdx;
					goto IL_02b2;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_0b79;
				case 26:
					value.offsetPos = tSVector;
					goto IL_02d6;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 13;
						break;
					}
					goto IL_0b79;
				case 33:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06a5;
				case 8:
					return;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0550;
				case 46:
					if (9 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0528;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 8)
					{
						num = 31;
						break;
					}
					goto IL_0b79;
				case 34:
					value = null;
					goto IL_0528;
				case 61:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FoundFlashEx)).OnAfterDeserialize();
						return;
					}
					IL_088d:
					num = 46;
					break;
					IL_03e5:
					num = 70;
					break;
					IL_08c0:
					num = 33;
					break;
					IL_0475:
					num = 6;
					break;
					IL_0a13:
					num = 44;
					break;
					IL_06a5:
					num = 29;
					break;
					IL_0882:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 60 : 4);
						break;
					}
					goto IL_0b79;
					IL_02b2:
					num = 48;
					break;
					IL_0199:
					num = 19;
					break;
					IL_02d6:
					num = 28;
					break;
					IL_0b79:
					num = 56;
					break;
					IL_0b13:
					num = 37;
					break;
					IL_0876:
					num = 49;
					break;
					IL_0596:
					num = 47;
					break;
					IL_0550:
					num = 11;
					break;
					IL_0308:
					num = 39;
					break;
					IL_02f0:
					num = 0;
					break;
					IL_0a47:
					num = 7;
					break;
					IL_0528:
					num = 15;
					break;
					IL_0158:
					num = 42;
					break;
					IL_0850:
					num = 58;
					break;
				}
			}
		}
	}
}
