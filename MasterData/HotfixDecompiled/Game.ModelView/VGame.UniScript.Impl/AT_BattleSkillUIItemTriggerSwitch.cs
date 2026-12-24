namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗技能UI持续触发效果开关", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSkillUIItemTriggerSwitch : SimpleTask, IMemoryPackable<AT_BattleSkillUIItemTriggerSwitch>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSkillUIItemTriggerSwitchFormatter : MemoryPackFormatter<AT_BattleSkillUIItemTriggerSwitch>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemTriggerSwitch value)
			{
				AT_BattleSkillUIItemTriggerSwitch.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemTriggerSwitch value)
			{
				AT_BattleSkillUIItemTriggerSwitch.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("SkillId")]
		[MemoryPackOrder(0)]
		public int SkillId;

		[fsSerializeAs("SkillLv")]
		[MemoryPackOrder(1)]
		public int SkillLv = 1;

		[fsSerializeAs("TriggerWwitch")]
		[MemoryPackOrder(2)]
		public bool TriggerSwitch;

		static AT_BattleSkillUIItemTriggerSwitch()
		{
			AT_BattleSkillUIItemTriggerSwitch.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_719_default;
			__obf_state_719_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemTriggerSwitch>())
				{
					goto __obf_state_719_1;
				}
				goto IL_001e;
			__obf_state_719_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemTriggerSwitch[]>())
				{
					goto __obf_state_719_3;
				}
				return;
			__obf_state_719_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemTriggerSwitch>)(new AT_BattleSkillUIItemTriggerSwitchFormatter()));
				goto IL_001e;
			__obf_state_719_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemTriggerSwitch[]>)(new ArrayFormatter<AT_BattleSkillUIItemTriggerSwitch>()));
					return;
				}
			IL_001e:
				goto __obf_state_719_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemTriggerSwitch? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.SkillId, in value.SkillLv, in value.TriggerSwitch);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemTriggerSwitch? value)
		{
			int num = 17;
			int skillLv = default;
			byte b = default;
			bool triggerSwitch = default;
			bool isUserDisabled = default;
			int skillId = default;
			byte b2 = default;
			int num3 = default;
			AT_BattleSkillUIItemTriggerSwitch aT_BattleSkillUIItemTriggerSwitch = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_00fd;
				case 26:
					num = ((value != null) ? 37 : 9);
					break;
				case 35:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0615;
				case 7:
					value.TriggerSwitch = triggerSwitch;
					goto IL_03e8;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&triggerSwitch)));
					if (b != 4)
					{
					}
					goto IL_00fd;
				case 15:
					if (value != null)
					{
						goto IL_02ff;
					}
					goto IL_0473;
				case 32:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_024e;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_03e8;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0615;
				case 11:
					value = null;
					goto IL_03e8;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_00fd;
				case 18:
					num = ((value == null) ? 42 : 40);
					break;
				case 20:
					value.SkillLv = skillLv;
					goto IL_024e;
				case 6:
					num2 = 4;
					goto IL_0667;
				case 10:
					value.SkillLv = skillLv;
					goto IL_032f;
				case 1:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_016a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 6);
					}
					else
					{
						num = 11;
					}
					break;
				case 23:
					num = ((b > b2) ? 22 : 26);
					break;
				case 5:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_032f;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_0518;
				case 13:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0518;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSkillUIItemTriggerSwitch)), ((b2)), ((b)));
					goto IL_03e8;
				case 38:
					if (4 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03e8;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_00fd;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_00fd;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 18);
					break;
				case 28:
					value.SkillId = skillId;
					goto IL_016a;
				case 34:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_025a;
				case 19:
					value = new AT_BattleSkillUIItemTriggerSwitch();
					num = (MemoryPackSerializer.release ? 35 : 13);
					break;
				case 31:
					value.TriggerSwitch = triggerSwitch;
					goto IL_03e8;
				case 30:
					value.SkillId = skillId;
					goto IL_025a;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_00fd;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_00fd;
				case 37:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					triggerSwitch = value.TriggerSwitch;
					goto IL_0109;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&triggerSwitch)));
					_ = 4;
					goto IL_00fd;
				case 9:
					isUserDisabled = (byte)(0) != 0;
					skillId = 0;
					skillLv = ExprUtility.Multiply((-1691519837), (0));
					triggerSwitch = (byte)(0) != 0;
					goto IL_0109;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&skillId)), out *(int*)((UIntPtr)(&skillLv)), out *(bool*)((UIntPtr)(&triggerSwitch)));
					goto IL_0473;
				case 40:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					triggerSwitch = value.TriggerSwitch;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&triggerSwitch)));
					goto IL_02ff;
				case 2:
					return;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.SkillId = skillId;
					value.SkillLv = skillLv;
					value.TriggerSwitch = triggerSwitch;
					goto IL_03e8;
				case 14:
				{
					AT_BattleSkillUIItemTriggerSwitch? obj = value;
					if (obj == null)
					{
						aT_BattleSkillUIItemTriggerSwitch = obj;
						num = 2;
					}
					else
					{
						aT_BattleSkillUIItemTriggerSwitch = obj;
						num = 29;
					}
					break;
				}
				case 41:
					num2 = 4;
					goto IL_0667;
				case 29:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSkillUIItemTriggerSwitch)).OnAfterDeserialize();
						return;
					}
					IL_016a:
					num = 32;
					break;
					IL_0109:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 36);
						break;
					}
					goto IL_00fd;
					IL_032f:
					num = 38;
					break;
					IL_0667:
					num3 = num2;
					num = 8;
					break;
					IL_00fd:
					num = 15;
					break;
					IL_025a:
					num = 5;
					break;
					IL_0615:
					num = 34;
					break;
					IL_0518:
					num = 1;
					break;
					IL_024e:
					num = 39;
					break;
					IL_02ff:
					num = 0;
					break;
					IL_0473:
					num = 19;
					break;
					IL_03e8:
					num = 14;
					break;
				}
			}
		}
	}
}
