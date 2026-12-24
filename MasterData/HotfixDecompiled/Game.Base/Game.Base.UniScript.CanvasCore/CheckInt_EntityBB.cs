namespace Game.Base.UniScript.CanvasCore
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckInt_EntityBB : ConditionTask, IMemoryPackable<CheckInt_EntityBB>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckInt_EntityBBFormatter : MemoryPackFormatter<CheckInt_EntityBB>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckInt_EntityBB value)
			{
				CheckInt_EntityBB.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckInt_EntityBB value)
			{
				CheckInt_EntityBB.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CheckInt_EntityBB?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("blackBoardKey")]
		[MemoryPackOrder(0)]
		public string blackBoardKey;

		[fsSerializeAs("checkType")]
		[MemoryPackOrder(1)]
		public CompareMethod checkType;

		[fsSerializeAs("value")]
		[MemoryPackOrder(2)]
		public int value;

		[fsSerializeAs("isEnemy")]
		[MemoryPackOrder(3)]
		public bool isEnemy;

		[fsSerializeAs("isTeam")]
		[MemoryPackOrder(4)]
		public bool isTeam;

		protected override string info => ZString.Concat((string)(blackBoardKey), (string)(OperationTools.GetCompareString((CompareMethod)((int)checkType))), (string)(value.ToString()));

		static CheckInt_EntityBB()
		{
			CheckInt_EntityBB.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_223_default;
			__obf_state_223_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckInt_EntityBB>())
				{
					goto __obf_state_223_0;
				}
				goto IL_0026;
			__obf_state_223_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CompareMethod>)(new UnmanagedFormatter<CompareMethod>()));
				return;
			__obf_state_223_4:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckInt_EntityBB[]>())
				{
					goto __obf_state_223_5;
				}
				goto IL_002e;
			__obf_state_223_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckInt_EntityBB[]>)(new ArrayFormatter<CheckInt_EntityBB>()));
				goto IL_002e;
			__obf_state_223_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CompareMethod>())
				{
					goto __obf_state_223_2;
				}
				return;
			__obf_state_223_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckInt_EntityBB>)(new CheckInt_EntityBBFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_223_4;
			IL_002e:
				goto __obf_state_223_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckInt_EntityBB? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteString(value.blackBoardKey);
			writer.WriteUnmanaged(in value.checkType, in value.value, in value.isEnemy, in value.isTeam);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckInt_EntityBB? value)
		{
			int num = 12;
			bool isUserDisabled = default;
			byte b = default;
			bool invert = default;
			CompareMethod compareMethod = default;
			int num2 = default;
			bool flag = default;
			bool flag2 = default;
			int num3 = default;
			byte b2 = default;
			CheckInt_EntityBB checkInt_EntityBB = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_0285;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod, int, bool, bool>(out *(CompareMethod*)((UIntPtr)(&compareMethod)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_054a;
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					text = value.blackBoardKey;
					compareMethod = value.checkType;
					num2 = value.value;
					flag = value.isEnemy;
					flag2 = value.isTeam;
					goto IL_03d8;
				case 1:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05e3;
				case 13:
					num = ((value == null) ? 48 : 26);
					break;
				case 7:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04ab;
				case 40:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0416;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0285;
				case 54:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01f7;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_0285;
				case 44:
					if (value == null)
					{
						goto IL_054a;
					}
					goto IL_095f;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 38;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 22;
					break;
				case 50:
					value.isEnemy = flag;
					goto IL_05e3;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_0285;
				case 9:
					value.checkType = compareMethod;
					goto IL_0279;
				case 15:
					value.Invert = invert;
					goto IL_0227;
				case 46:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0137;
				case 27:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_05a6;
				case 10:
					value = new CheckInt_EntityBB();
					num = ((!MemoryPackSerializer.release) ? 20 : 14);
					break;
				case 31:
					value.value = num2;
					goto IL_01f7;
				case 3:
					if (7 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0416;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0285;
				case 14:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0756;
				case 17:
					value.blackBoardKey = text;
					goto IL_0137;
				case 39:
					value.isTeam = flag2;
					goto IL_0416;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0285;
				case 42:
					num = ((b <= b2) ? 13 : 41);
					break;
				case 48:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					text = null;
					compareMethod = (CompareMethod)ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_03d8;
				case 53:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0285;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0285;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 7;
					goto IL_0285;
				case 36:
					value.value = num2;
					goto IL_05a6;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.blackBoardKey = text;
					value.checkType = compareMethod;
					value.value = num2;
					value.isEnemy = flag;
					value.isTeam = flag2;
					goto IL_0416;
				case 22:
					b2 = (byte)num3;
					num = ((b != b2) ? 42 : 56);
					break;
				case 20:
					if ((1) <= b)
					{
						num = 51;
						break;
					}
					goto IL_00ff;
				case 38:
					value = null;
					goto IL_0416;
				case 34:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0227;
				case 58:
					value._isUserDisabled = isUserDisabled;
					goto IL_0756;
				case 56:
					num = ((value != null) ? 35 : 47);
					break;
				case 19:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0487;
				case 57:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0285;
				case 23:
					value.isTeam = flag2;
					goto IL_0416;
				case 43:
				{
					CheckInt_EntityBB? obj = value;
					if (obj == null)
					{
						checkInt_EntityBB = obj;
						num = 45;
					}
					else
					{
						checkInt_EntityBB = obj;
						num = 29;
					}
					break;
				}
				case 45:
					return;
				case 11:
					value.Invert = invert;
					goto IL_04ab;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckInt_EntityBB)), ((b2)), ((b)));
					goto IL_0416;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
					}
					goto IL_0285;
				case 35:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					text = value.blackBoardKey;
					compareMethod = value.checkType;
					num2 = value.value;
					flag = value.isEnemy;
					flag2 = value.isTeam;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CompareMethod>(out *(CompareMethod*)((UIntPtr)(&compareMethod)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_095f;
				case 32:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06e9;
				case 51:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ff;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_0285;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_0285;
				case 0:
					value.blackBoardKey = text;
					goto IL_06e9;
				case 49:
					value.checkType = compareMethod;
					goto IL_0487;
				case 16:
					value.isEnemy = flag;
					goto IL_08be;
				case 8:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08be;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0279;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0285;
				case 29:
					{
						((Task)(checkInt_EntityBB)).OnAfterDeserialize();
						return;
					}
					IL_0137:
					num = 19;
					break;
					IL_08be:
					num = 3;
					break;
					IL_0227:
					num = 32;
					break;
					IL_0279:
					num = 54;
					break;
					IL_06e9:
					num = 52;
					break;
					IL_054a:
					num = 10;
					break;
					IL_0487:
					num = 27;
					break;
					IL_04ab:
					num = 46;
					break;
					IL_0285:
					num = 44;
					break;
					IL_00ff:
					num = 34;
					break;
					IL_095f:
					num = 6;
					break;
					IL_05e3:
					num = 40;
					break;
					IL_01f7:
					num = 8;
					break;
					IL_0756:
					num = 7;
					break;
					IL_03d8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 2);
						break;
					}
					goto IL_0285;
					IL_0416:
					num = 43;
					break;
					IL_05a6:
					num = 1;
					break;
				}
			}
		}
	}
}
