namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("创建或销毁战斗技能UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSkillUIItemSwitch : SimpleTask, IMemoryPackable<AT_BattleSkillUIItemSwitch>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSkillUIItemSwitchFormatter : MemoryPackFormatter<AT_BattleSkillUIItemSwitch>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSwitch value)
			{
				AT_BattleSkillUIItemSwitch.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSwitch value)
			{
				AT_BattleSkillUIItemSwitch.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Switch")]
		[MemoryPackOrder(0)]
		public bool Switch;

		[fsSerializeAs("SkillId")]
		[MemoryPackOrder(1)]
		public int SkillId;

		[fsSerializeAs("SkillLv")]
		[MemoryPackOrder(2)]
		public int SkillLv = 1;

		[fsSerializeAs("Type")]
		[MemoryPackOrder(3)]
		public BattleSkillType Type = (BattleSkillType)(1);

		[fsSerializeAs("ShowOffset")]
		[MemoryPackOrder(4)]
		public Vector2_Int ShowOffset = new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), 300);

		static AT_BattleSkillUIItemSwitch()
		{
			AT_BattleSkillUIItemSwitch.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_718_default;
			__obf_state_718_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BattleSkillType>)(new UnmanagedFormatter<BattleSkillType>()));
				return;
			__obf_state_718_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSwitch[]>())
				{
					goto __obf_state_718_1;
				}
				goto IL_00a1;
			__obf_state_718_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSwitch>)(new AT_BattleSkillUIItemSwitchFormatter()));
				goto IL_0026;
			__obf_state_718_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSwitch>())
				{
					goto __obf_state_718_3;
				}
				goto IL_0026;
			__obf_state_718_5:
				if (!MemoryPackFormatterProvider.IsRegistered<BattleSkillType>())
				{
					goto __obf_state_718_0;
				}
				return;
			__obf_state_718_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSwitch[]>)(new ArrayFormatter<AT_BattleSkillUIItemSwitch>()));
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_718_5;
			IL_0026:
				goto __obf_state_718_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSwitch? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Switch, in value.SkillId, in value.SkillLv, in value.Type, in value.ShowOffset);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSwitch? value)
		{
			int num = 41;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			int skillId = default;
			int skillLv = default;
			BattleSkillType battleSkillType = default;
			Vector2_Int showOffset = default;
			AT_BattleSkillUIItemSwitch aT_BattleSkillUIItemSwitch = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0357;
				case 3:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 25);
					break;
				case 26:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0580;
				case 43:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0543;
				case 37:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					skillId = ExprUtility.Multiply((-1691519837), (0));
					skillLv = ExprUtility.Multiply((-1691519837), (0));
					battleSkillType = (BattleSkillType)(0);
					showOffset = default;
					goto IL_04e0;
				case 21:
					if (value == null)
					{
						goto IL_046a;
					}
					goto IL_05d0;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BattleSkillType>(out *(BattleSkillType*)((UIntPtr)(&battleSkillType)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_05dc;
				case 5:
					num = ((b <= b2) ? 44 : 51);
					break;
				case 18:
				{
					AT_BattleSkillUIItemSwitch? obj = value;
					if (obj == null)
					{
						aT_BattleSkillUIItemSwitch = obj;
						num = 38;
					}
					else
					{
						aT_BattleSkillUIItemSwitch = obj;
						num = 31;
					}
					break;
				}
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_05dc;
				case 32:
					value.Switch = flag;
					goto IL_0297;
				case 14:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_078a;
				case 42:
					isUserDisabled = value._isUserDisabled;
					flag = value.Switch;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					battleSkillType = value.Type;
					showOffset = value.ShowOffset;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BattleSkillType>(out *(BattleSkillType*)((UIntPtr)(&battleSkillType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out *(Vector2_Int*)((UIntPtr)(&showOffset)));
					goto IL_05d0;
				case 28:
					value.Type = battleSkillType;
					goto IL_0580;
				case 24:
					value.Switch = flag;
					goto IL_06f2;
				case 1:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0249;
				case 44:
					num = ((value != null) ? 29 : 37);
					break;
				case 35:
					value.SkillId = skillId;
					goto IL_03be;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_05dc;
				case 29:
					isUserDisabled = value._isUserDisabled;
					flag = value.Switch;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					battleSkillType = value.Type;
					showOffset = value.ShowOffset;
					goto IL_04e0;
				case 30:
					value.SkillLv = skillLv;
					goto IL_0796;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSkillUIItemSwitch)), ((b2)), ((b)));
					goto IL_0249;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_05dc;
				case 34:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0297;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_05dc;
				case 23:
					value.SkillId = skillId;
					goto IL_0357;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.Switch = flag;
					value.SkillId = skillId;
					value.SkillLv = skillLv;
					value.Type = battleSkillType;
					value.ShowOffset = showOffset;
					goto IL_0249;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 3;
					}
					else
					{
						num = 17;
					}
					break;
				case 47:
					value.Type = battleSkillType;
					goto IL_0543;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out *(Vector2_Int*)((UIntPtr)(&showOffset)));
					_ = 6;
					goto IL_05dc;
				case 16:
					value.ShowOffset = showOffset;
					goto IL_0249;
				case 52:
					value = new AT_BattleSkillUIItemSwitch();
					num = ((!MemoryPackSerializer.release) ? 15 : 46);
					break;
				case 36:
					value._isUserDisabled = isUserDisabled;
					goto IL_038a;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_04eb;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_05dc;
				case 38:
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_05dc;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_038a;
				case 8:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0249;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int, int, BattleSkillType, Vector2_Int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&skillId)), out *(int*)((UIntPtr)(&skillLv)), out *(BattleSkillType*)((UIntPtr)(&battleSkillType)), out *(Vector2_Int*)((UIntPtr)(&showOffset)));
					goto IL_046a;
				case 22:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_06f2;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 40;
						break;
					}
					goto IL_05dc;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_05dc;
				case 27:
					value.ShowOffset = showOffset;
					goto IL_0249;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out *(Vector2_Int*)((UIntPtr)(&showOffset)));
					if (b != 6)
					{
					}
					goto IL_05dc;
				case 25:
					num = ((value != null) ? 42 : 20);
					break;
				case 19:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03be;
				case 46:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_04eb;
				case 2:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0796;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<BattleSkillType>(out *(BattleSkillType*)((UIntPtr)(&battleSkillType)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_05dc;
				case 48:
					value.SkillLv = skillLv;
					goto IL_078a;
				case 17:
					value = null;
					goto IL_0249;
				case 31:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSkillUIItemSwitch)).OnAfterDeserialize();
						return;
					}
					IL_0357:
					num = 2;
					break;
					IL_0249:
					num = 18;
					break;
					IL_06f2:
					num = 33;
					break;
					IL_0580:
					num = 8;
					break;
					IL_078a:
					num = 26;
					break;
					IL_0297:
					num = 19;
					break;
					IL_04eb:
					num = 22;
					break;
					IL_038a:
					num = 34;
					break;
					IL_05dc:
					num = 21;
					break;
					IL_0543:
					num = 1;
					break;
					IL_05d0:
					num = 0;
					break;
					IL_0796:
					num = 43;
					break;
					IL_046a:
					num = 52;
					break;
					IL_03be:
					num = 14;
					break;
					IL_04e0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 39);
						break;
					}
					goto IL_05dc;
				}
			}
		}
	}
}
