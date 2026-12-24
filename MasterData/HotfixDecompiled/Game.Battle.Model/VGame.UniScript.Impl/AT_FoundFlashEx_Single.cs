namespace VGame.UniScript.Impl
{
	[Name("寻找闪现(单人时间轴版)", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_FoundFlashEx_Single : SimpleTask, IMemoryPackable<AT_FoundFlashEx_Single>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_FoundFlashEx_SingleFormatter : MemoryPackFormatter<AT_FoundFlashEx_Single>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlashEx_Single value)
			{
				AT_FoundFlashEx_Single.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlashEx_Single value)
			{
				AT_FoundFlashEx_Single.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[MemoryPackOrder(5)]
		public EFlashTarget Target;

		[fsSerializeAs("st")]
		[MemoryPackOrder(0)]
		public AT_FoundFlashEx.ESearchTargetType SearchType;

		[fsSerializeAs("be")]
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

		static AT_FoundFlashEx_Single()
		{
			AT_FoundFlashEx_Single.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2276_default;
			__obf_state_2276_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx_Single[]>)(new ArrayFormatter<AT_FoundFlashEx_Single>()));
				goto IL_0060;
			__obf_state_2276_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx.ESearchTargetType>)(new UnmanagedFormatter<AT_FoundFlashEx.ESearchTargetType>()));
				goto IL_00d2;
			__obf_state_2276_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx_Single>())
				{
					goto __obf_state_2276_1;
				}
				goto IL_0058;
			__obf_state_2276_6:
				if (!MemoryPackFormatterProvider.IsRegistered<EFlashTarget>())
				{
					goto __obf_state_2276_4;
				}
				return;
			__obf_state_2276_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx_Single[]>())
				{
					goto __obf_state_2276_7;
				}
				goto IL_0060;
			__obf_state_2276_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EFlashTarget>)(new UnmanagedFormatter<EFlashTarget>()));
				return;
			__obf_state_2276_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlashEx.ESearchTargetType>())
				{
					goto __obf_state_2276_0;
				}
				goto IL_00d2;
			__obf_state_2276_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlashEx_Single>)(new AT_FoundFlashEx_SingleFormatter()));
					goto IL_0058;
				}
			IL_00d2:
				goto __obf_state_2276_6;
			IL_0060:
				goto __obf_state_2276_3;
			IL_0058:
				goto __obf_state_2276_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlashEx_Single? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TeamIdx, in value.configID, in value.bEnemy, in value.SearchType, in value.bChangePos, in value.offsetPos, in value.bChangeRot, in value.offsetEuler, in value.Target);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlashEx_Single? value)
		{
			int num = 65;
			bool flag2 = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			byte b = default;
			AT_FoundFlashEx.ESearchTargetType searchType = default;
			bool flag3 = default;
			EFlashTarget target = default;
			int teamIdx = default;
			TSVector tSVector = default;
			bool isUserDisabled = default;
			TSVector tSVector2 = default;
			bool flag = default;
			AT_FoundFlashEx_Single aT_FoundFlashEx_Single = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 51:
					value.bChangePos = flag2;
					goto IL_049f;
				case 3:
					value.configID = num3;
					goto IL_0a96;
				case 70:
					b2 = (byte)num4;
					num = ((b != b2) ? 23 : 21);
					break;
				case 10:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0493;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_05b2;
				case 5:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0a96;
				case 54:
					value.bChangeRot = flag3;
					goto IL_04f9;
				case 32:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0b2f;
				case 31:
					value.Target = target;
					goto IL_074c;
				case 11:
					value.TeamIdx = teamIdx;
					goto IL_014f;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_05b2;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_05d6;
				case 71:
					value._isUserDisabled = isUserDisabled;
					goto IL_028b;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_05b2;
				case 22:
					if (value == null)
					{
						goto IL_0230;
					}
					goto IL_06e2;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFlashTarget>(out target);
					if (b != 10)
					{
					}
					goto IL_05b2;
				case 24:
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_05b2;
				case 55:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a22;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_05b2;
				case 58:
					value.offsetEuler = tSVector2;
					goto IL_02cf;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool, AT_FoundFlashEx.ESearchTargetType, bool, TSVector, bool, TSVector, EFlashTarget>(out isUserDisabled, out teamIdx, out num3, out flag, out searchType, out flag2, out tSVector, out flag3, out tSVector2, out isUserDisabled0);
					goto IL_0230;
				case 23:
					num = ((b <= b2) ? 61 : 40);
					break;
				case 56:
					value.offsetPos = tSVector;
					goto IL_0a22;
				case 73:
					value.Target = target;
					goto IL_074c;
				case 17:
					value.TeamIdx = teamIdx;
					goto IL_0333;
				case 34:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0b3b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 62 : 68);
					}
					else
					{
						num = 9;
					}
					break;
				case 36:
					value.configID = num3;
					goto IL_0493;
				case 2:
					value.offsetPos = tSVector;
					goto IL_0b3b;
				case 64:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_04bf;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_05b2;
				case 66:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_05d6;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 78;
						break;
					}
					goto IL_05b2;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_05b2;
				case 15:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_049f;
				case 44:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_055e;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					teamIdx = 0;
					num3 = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					searchType = (AT_FoundFlashEx.ESearchTargetType)(0);
					flag2 = (byte)(0) != 0;
					tSVector = default;
					flag3 = (byte)(0) != 0;
					tSVector2 = default;
					target = (EFlashTarget)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0c40;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_05b2;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_05b2;
				case 37:
					value.SearchType = searchType;
					goto IL_09af;
				case 53:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0260;
				case 38:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_09af;
				case 68:
					num2 = 10;
					goto IL_0ccf;
				case 52:
					value._isUserDisabled = isUserDisabled;
					value.TeamIdx = teamIdx;
					value.configID = num3;
					value.bEnemy = flag;
					value.SearchType = searchType;
					value.bChangePos = flag2;
					value.offsetPos = tSVector;
					value.bChangeRot = flag3;
					value.offsetEuler = tSVector2;
					value.Target = target;
					goto IL_074c;
				case 12:
					if (10 <= b)
					{
						num = 31;
						break;
					}
					goto IL_074c;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_05b2;
				case 50:
					isUserDisabled = value._isUserDisabled;
					teamIdx = value.TeamIdx;
					num3 = value.configID;
					flag = value.bEnemy;
					searchType = value.SearchType;
					flag2 = value.bChangePos;
					tSVector = value.offsetPos;
					flag3 = value.bChangeRot;
					tSVector2 = value.offsetEuler;
					target = value.Target;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlashEx.ESearchTargetType>(out searchType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFlashTarget>(out target);
					goto IL_06e2;
				case 7:
					value.SearchType = searchType;
					goto IL_0a3e;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 9)
					{
						num = 57;
						break;
					}
					goto IL_05b2;
				case 74:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_014f;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 69;
						break;
					}
					goto IL_05b2;
				case 45:
					if (9 <= b)
					{
						num = 76;
						break;
					}
					goto IL_09de;
				case 0:
					value = new AT_FoundFlashEx_Single();
					num = ((!MemoryPackSerializer.release) ? 66 : 13);
					break;
				case 28:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0333;
				case 13:
					if ((1) <= b)
					{
						num = 71;
						break;
					}
					goto IL_028b;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FoundFlashEx_Single)), ((b2)), ((b)));
					goto IL_074c;
				case 46:
					value.bChangeRot = flag3;
					goto IL_0260;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 63;
						break;
					}
					goto IL_05b2;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFlashTarget>(out target);
					_ = 10;
					goto IL_05b2;
				case 19:
					value.bEnemy = flag;
					goto IL_0b2f;
				case 75:
				{
					AT_FoundFlashEx_Single? obj = value;
					if (obj == null)
					{
						aT_FoundFlashEx_Single = obj;
						num = 24;
					}
					else
					{
						aT_FoundFlashEx_Single = obj;
						num = 27;
					}
					break;
				}
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 9)
					{
						num = 67;
						break;
					}
					goto IL_05b2;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 8)
					{
						num = 43;
						break;
					}
					goto IL_05b2;
				case 49:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_04f9;
				case 14:
					isUserDisabled = value._isUserDisabled;
					teamIdx = value.TeamIdx;
					num3 = value.configID;
					flag = value.bEnemy;
					searchType = value.SearchType;
					flag2 = value.bChangePos;
					tSVector = value.offsetPos;
					flag3 = value.bChangeRot;
					tSVector2 = value.offsetEuler;
					target = value.Target;
					goto IL_0c40;
				case 76:
					value.offsetEuler = tSVector2;
					goto IL_09de;
				case 9:
					value = null;
					goto IL_074c;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamIdx);
					if (b != 2)
					{
						num = 72;
						break;
					}
					goto IL_05b2;
				case 6:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_02cf;
				case 39:
					if (10 <= b)
					{
						num = 73;
						break;
					}
					goto IL_074c;
				case 21:
					num = ((value == null) ? 77 : 50);
					break;
				case 4:
					value.bChangePos = flag2;
					goto IL_04bf;
				case 61:
					num = ((value == null) ? 8 : 14);
					break;
				case 47:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0a3e;
				case 30:
					value.bEnemy = flag;
					goto IL_055e;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 7)
					{
						num = 33;
						break;
					}
					goto IL_05b2;
				case 62:
					num2 = 10;
					goto IL_0ccf;
				case 27:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FoundFlashEx_Single)).OnAfterDeserialize();
						return;
					}
					IL_049f:
					num = 34;
					break;
					IL_0b3b:
					num = 53;
					break;
					IL_0333:
					num = 5;
					break;
					IL_02cf:
					num = 39;
					break;
					IL_05b2:
					num = 22;
					break;
					IL_0a22:
					num = 49;
					break;
					IL_09de:
					num = 12;
					break;
					IL_0a96:
					num = 32;
					break;
					IL_0a3e:
					num = 15;
					break;
					IL_06e2:
					num = 52;
					break;
					IL_0230:
					num = 0;
					break;
					IL_0ccf:
					num4 = num2;
					num = 70;
					break;
					IL_0493:
					num = 44;
					break;
					IL_0260:
					num = 45;
					break;
					IL_09af:
					num = 64;
					break;
					IL_028b:
					num = 74;
					break;
					IL_0c40:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 59 : 60);
						break;
					}
					goto IL_05b2;
					IL_05d6:
					num = 28;
					break;
					IL_055e:
					num = 47;
					break;
					IL_014f:
					num = 10;
					break;
					IL_074c:
					num = 75;
					break;
					IL_04bf:
					num = 55;
					break;
					IL_0b2f:
					num = 38;
					break;
					IL_04f9:
					num = 6;
					break;
				}
			}
		}
	}
}
