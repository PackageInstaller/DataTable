namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗技能UI 设置技能是否激活（true 是激活 false是失效置灰显示）", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSkillUIItemSetActive : SimpleTask, IMemoryPackable<AT_BattleSkillUIItemSetActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSkillUIItemSetActiveFormatter : MemoryPackFormatter<AT_BattleSkillUIItemSetActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSetActive value)
			{
				AT_BattleSkillUIItemSetActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSetActive value)
			{
				AT_BattleSkillUIItemSetActive.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("SkillId")]
		[MemoryPackOrder(0)]
		public int SkillId;

		[fsSerializeAs("SkillLv")]
		[MemoryPackOrder(1)]
		public int SkillLv = 1;

		[fsSerializeAs("IsActive")]
		[MemoryPackOrder(2)]
		public bool IsActive = (byte)(1) != 0;

		static AT_BattleSkillUIItemSetActive()
		{
			AT_BattleSkillUIItemSetActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_716_default;
			__obf_state_716_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSetActive>)(new AT_BattleSkillUIItemSetActiveFormatter()));
				goto IL_003f;
			__obf_state_716_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSetActive>())
				{
					goto __obf_state_716_3;
				}
				goto IL_003f;
			__obf_state_716_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSetActive[]>)(new ArrayFormatter<AT_BattleSkillUIItemSetActive>()));
				return;
			__obf_state_716_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSetActive[]>())
					{
						goto __obf_state_716_2;
					}
					return;
				}
			IL_003f:
				goto __obf_state_716_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSetActive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.SkillId, in value.SkillLv, in value.IsActive);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSetActive? value)
		{
			int num = 0;
			bool isUserDisabled = default;
			byte b = default;
			bool isActive = default;
			int skillLv = default;
			int skillId = default;
			byte b2 = default;
			int num2 = default;
			AT_BattleSkillUIItemSetActive aT_BattleSkillUIItemSetActive = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0533;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isActive)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0533;
				case 15:
					value.SkillLv = skillLv;
					goto IL_01e5;
				case 42:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_01e5;
				case 33:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					isActive = value.IsActive;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isActive)));
					goto IL_04c0;
				case 2:
					value.IsActive = isActive;
					goto IL_02d3;
				case 6:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02d3;
				case 38:
					value._isUserDisabled = isUserDisabled;
					goto IL_037b;
				case 37:
					value.SkillId = skillId;
					goto IL_05c2;
				case 26:
					return;
				case 30:
					num = ((value == null) ? 12 : 16);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0533;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0533;
				case 34:
					value.SkillId = skillId;
					goto IL_027c;
				case 27:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_027c;
				case 18:
					b2 = (byte)num2;
					num = ((b != b2) ? 28 : 41);
					break;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_03ab;
				case 29:
					value = new AT_BattleSkillUIItemSetActive();
					num = ((!MemoryPackSerializer.release) ? 3 : 17);
					break;
				case 40:
					if (value == null)
					{
						goto IL_023b;
					}
					goto IL_04c0;
				case 17:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_03ab;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0533;
				case 12:
					isUserDisabled = (byte)(0) != 0;
					skillId = 0;
					skillLv = 0;
					isActive = (byte)(0) != 0;
					goto IL_0495;
				case 24:
					value.IsActive = isActive;
					goto IL_02d3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0533;
				case 16:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					isActive = value.IsActive;
					goto IL_0495;
				case 35:
					value = null;
					goto IL_02d3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 5);
					}
					else
					{
						num = 35;
					}
					break;
				case 11:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0387;
				case 20:
				{
					AT_BattleSkillUIItemSetActive? obj = value;
					if (obj == null)
					{
						aT_BattleSkillUIItemSetActive = obj;
						num = 26;
					}
					else
					{
						aT_BattleSkillUIItemSetActive = obj;
						num = 36;
					}
					break;
				}
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isActive)));
					_ = 4;
					goto IL_0533;
				case 23:
					value.SkillLv = skillLv;
					goto IL_0387;
				case 9:
					value._isUserDisabled = isUserDisabled;
					value.SkillId = skillId;
					value.SkillLv = skillLv;
					value.IsActive = isActive;
					goto IL_02d3;
				case 4:
					num3 = 4;
					goto IL_0688;
				case 7:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05c2;
				case 41:
					num = ((value != null) ? 33 : 31);
					break;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 38;
						break;
					}
					goto IL_037b;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&skillId)), out *(int*)((UIntPtr)(&skillLv)), out *(bool*)((UIntPtr)(&isActive)));
					goto IL_023b;
				case 5:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0688;
				case 28:
					num = ((b > b2) ? 10 : 30);
					break;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSkillUIItemSetActive)), ((b2)), ((b)));
					goto IL_02d3;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_02d3;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0533;
				case 36:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSkillUIItemSetActive)).OnAfterDeserialize();
						return;
					}
					IL_03ab:
					num = 7;
					break;
					IL_04c0:
					num = 9;
					break;
					IL_027c:
					num = 42;
					break;
					IL_0688:
					num2 = num3;
					num = 18;
					break;
					IL_0533:
					num = 40;
					break;
					IL_0387:
					num = 6;
					break;
					IL_01e5:
					num = 1;
					break;
					IL_0495:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 21);
						break;
					}
					goto IL_0533;
					IL_05c2:
					num = 11;
					break;
					IL_037b:
					num = 27;
					break;
					IL_023b:
					num = 29;
					break;
					IL_02d3:
					num = 20;
					break;
				}
			}
		}
	}
}
