namespace VGame.UniScript.Impl
{
	[Name("展示对抗进度", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowAgainstProgress : SimpleTask, IMemoryPackable<AT_ShowAgainstProgress>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ShowAgainstProgressFormatter : MemoryPackFormatter<AT_ShowAgainstProgress>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowAgainstProgress value)
			{
				AT_ShowAgainstProgress.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowAgainstProgress value)
			{
				AT_ShowAgainstProgress.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("propertyFromTag")]
		[MemoryPackOrder(8)]
		public bool propertyFromTag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("scenePropertyOpen")]
		[MemoryPackOrder(2)]
		public bool scenePropertyOpen = (byte)(1) != 0;

		[fsSerializeAs("attackerVP")]
		[MemoryPackOrder(3)]
		public int attackerVP = 3;

		[fsSerializeAs("attackOffset")]
		[MemoryPackOrder(4)]
		public TSVector2 attackOffset;

		[fsSerializeAs("defenderVP")]
		[MemoryPackOrder(5)]
		public int defenderVP = 3;

		[fsSerializeAs("defenderOffset")]
		[MemoryPackOrder(6)]
		public TSVector2 defenderOffset;

		[fsSerializeAs("durationFrame")]
		[MemoryPackOrder(7)]
		public int durationTime = 1000;

		[fsHideInInspector]
		public bool attackerPropertyOpen;

		[fsHideInInspector]
		public bool defenderPropertyOpen;

		static AT_ShowAgainstProgress()
		{
			AT_ShowAgainstProgress.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2307_default;
			__obf_state_2307_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowAgainstProgress>())
				{
					goto __obf_state_2307_0;
				}
				goto IL_003a;
			__obf_state_2307_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowAgainstProgress[]>())
				{
					goto __obf_state_2307_1;
				}
				return;
			__obf_state_2307_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowAgainstProgress>)(new AT_ShowAgainstProgressFormatter()));
				goto IL_003a;
			__obf_state_2307_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowAgainstProgress[]>)(new ArrayFormatter<AT_ShowAgainstProgress>()));
					return;
				}
			IL_003a:
				goto __obf_state_2307_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowAgainstProgress? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.scenePropertyOpen, in value.attackerVP, in value.attackOffset, in value.defenderVP, in value.defenderOffset, in value.durationTime, in value.propertyFromTag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowAgainstProgress? value)
		{
			int num = 29;
			TSVector2 tSVector2 = default;
			byte b = default;
			bool flag2 = default;
			int num4 = default;
			int num2 = default;
			byte b2 = default;
			int num5 = default;
			bool flag = default;
			bool isUserDisabled = default;
			TSVector2 tSVector = default;
			int num3 = default;
			AT_ShowAgainstProgress aT_ShowAgainstProgress = default;
			while (true)
			{
				switch (num)
				{
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector2);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_07d1;
				case 22:
					value.propertyFromTag = flag2;
					goto IL_0573;
				case 34:
					value.propertyFromTag = flag2;
					goto IL_0573;
				case 10:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0866;
				case 52:
					value.durationTime = num4;
					goto IL_0866;
				case 62:
					value.attackerVP = num2;
					goto IL_0134;
				case 56:
					b2 = (byte)num5;
					num = ((b == b2) ? 39 : 42);
					break;
				case 19:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0573;
				case 55:
					value.scenePropertyOpen = flag;
					goto IL_09fd;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					_ = 8;
					goto IL_07d1;
				case 40:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0573;
				case 30:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_05ae;
				case 60:
					if (value == null)
					{
						goto IL_0507;
					}
					goto IL_0708;
				case 45:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0a79;
				case 49:
					isUserDisabled = value._isUserDisabled;
					flag = value.scenePropertyOpen;
					num2 = value.attackerVP;
					tSVector = value.attackOffset;
					num3 = value.defenderVP;
					tSVector2 = value.defenderOffset;
					num4 = value.durationTime;
					flag2 = value.propertyFromTag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					goto IL_0708;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_07d1;
				case 23:
					if (3 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0134;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_07d1;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_07d1;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector2);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_07d1;
				case 7:
				{
					AT_ShowAgainstProgress? obj = value;
					if (obj == null)
					{
						aT_ShowAgainstProgress = obj;
						num = 5;
					}
					else
					{
						aT_ShowAgainstProgress = obj;
						num = 35;
					}
					break;
				}
				case 41:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0714;
				case 25:
					value.attackOffset = tSVector;
					goto IL_0942;
				case 26:
					num = ((value == null) ? 31 : 17);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_07d1;
				case 42:
					num = ((b > b2) ? 54 : 26);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_07d1;
				case 44:
					value.attackerVP = num2;
					goto IL_04fb;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0433;
				case 64:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01b4;
				case 38:
					value.defenderVP = num3;
					goto IL_0284;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector);
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_07d1;
				case 43:
					value.defenderOffset = tSVector2;
					goto IL_03bb;
				case 18:
					value.attackOffset = tSVector;
					goto IL_0714;
				case 39:
					num = ((value != null) ? 49 : 2);
					break;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_0433;
				case 31:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					num2 = 0;
					tSVector = default;
					num3 = 0;
					tSVector2 = default;
					num4 = 0;
					flag2 = (byte)(0) != 0;
					goto IL_061f;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0942;
				case 6:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03c7;
				case 17:
					isUserDisabled = value._isUserDisabled;
					flag = value.scenePropertyOpen;
					num2 = value.attackerVP;
					tSVector = value.attackOffset;
					num3 = value.defenderVP;
					tSVector2 = value.defenderOffset;
					num4 = value.durationTime;
					flag2 = value.propertyFromTag;
					goto IL_061f;
				case 47:
					value.durationTime = num4;
					goto IL_03c7;
				case 57:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_083e;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector2>(out tSVector);
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_07d1;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_07d1;
				case 4:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0284;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num5 = (MemoryPackSerializer.release ? 8 : 8);
					num = 56;
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_07d1;
				case 5:
					return;
				case 28:
					value.defenderVP = num3;
					goto IL_01b4;
				case 53:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03bb;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_07d1;
				case 63:
					value._isUserDisabled = isUserDisabled;
					value.scenePropertyOpen = flag;
					value.attackerVP = num2;
					value.attackOffset = tSVector;
					value.defenderVP = num3;
					value.defenderOffset = tSVector2;
					value.durationTime = num4;
					value.propertyFromTag = flag2;
					goto IL_0573;
				case 11:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_09fd;
				case 1:
					value.defenderOffset = tSVector2;
					goto IL_0a79;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_05ae;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 7)
					{
						num = 32;
						break;
					}
					goto IL_07d1;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 8)
					{
					}
					goto IL_07d1;
				case 20:
					value = null;
					goto IL_0573;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowAgainstProgress)), ((b2)), ((b)));
					goto IL_0573;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int, TSVector2, int, TSVector2, int, bool>(out isUserDisabled, out flag, out num2, out tSVector, out num3, out tSVector2, out num4, out flag2);
					goto IL_0507;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_07d1;
				case 15:
					value = new AT_ShowAgainstProgress();
					num = (MemoryPackSerializer.release ? 27 : 30);
					break;
				case 48:
					value.scenePropertyOpen = flag;
					goto IL_083e;
				case 21:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_04fb;
				case 35:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowAgainstProgress)).OnAfterDeserialize();
						return;
					}
					IL_0942:
					num = 4;
					break;
					IL_0714:
					num = 64;
					break;
					IL_0573:
					num = 7;
					break;
					IL_0134:
					num = 12;
					break;
					IL_083e:
					num = 23;
					break;
					IL_03c7:
					num = 40;
					break;
					IL_061f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 14);
						break;
					}
					goto IL_07d1;
					IL_07d1:
					num = 60;
					break;
					IL_0a79:
					num = 6;
					break;
					IL_0708:
					num = 63;
					break;
					IL_0507:
					num = 15;
					break;
					IL_03bb:
					num = 10;
					break;
					IL_0284:
					num = 45;
					break;
					IL_0866:
					num = 19;
					break;
					IL_01b4:
					num = 53;
					break;
					IL_05ae:
					num = 11;
					break;
					IL_0433:
					num = 57;
					break;
					IL_04fb:
					num = 41;
					break;
					IL_09fd:
					num = 21;
					break;
				}
			}
		}
	}
}
