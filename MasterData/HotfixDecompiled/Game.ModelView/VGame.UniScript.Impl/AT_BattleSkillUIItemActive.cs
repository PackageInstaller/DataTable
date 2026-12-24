namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("激活战斗技能UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSkillUIItemActive : SimpleTask, IMemoryPackable<AT_BattleSkillUIItemActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSkillUIItemActiveFormatter : MemoryPackFormatter<AT_BattleSkillUIItemActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemActive value)
			{
				AT_BattleSkillUIItemActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemActive value)
			{
				AT_BattleSkillUIItemActive.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("SkillId")]
		[MemoryPackOrder(0)]
		public int SkillId;

		[fsSerializeAs("SkillLv")]
		[MemoryPackOrder(1)]
		public int SkillLv = 1;

		static AT_BattleSkillUIItemActive()
		{
			AT_BattleSkillUIItemActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_715_default;
			__obf_state_715_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemActive>)(new AT_BattleSkillUIItemActiveFormatter()));
				goto IL_0074;
			__obf_state_715_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemActive>())
				{
					goto __obf_state_715_3;
				}
				goto IL_0074;
			__obf_state_715_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemActive[]>())
				{
					goto __obf_state_715_1;
				}
				return;
			__obf_state_715_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemActive[]>)(new ArrayFormatter<AT_BattleSkillUIItemActive>()));
					return;
				}
			IL_0074:
				goto __obf_state_715_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemActive? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.SkillId, in value.SkillLv);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemActive? value)
		{
			int num = 7;
			bool isUserDisabled = default;
			int skillId = default;
			int skillLv = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_BattleSkillUIItemActive aT_BattleSkillUIItemActive = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					goto IL_04a9;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_01da;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
					}
					goto IL_01da;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_02bb;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					skillId = 0;
					skillLv = 0;
					goto IL_0272;
				case 34:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0432;
				case 2:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0207;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 19;
					}
					else
					{
						num = 26;
					}
					break;
				case 24:
					num = ((b <= b2) ? 11 : 28);
					break;
				case 3:
					value.SkillLv = skillLv;
					goto IL_0207;
				case 18:
					value._isUserDisabled = isUserDisabled;
					goto IL_02bb;
				case 11:
					num = ((value != null) ? 17 : 8);
					break;
				case 31:
					value = new AT_BattleSkillUIItemActive();
					num = ((!MemoryPackSerializer.release) ? 16 : 21);
					break;
				case 10:
					value._isUserDisabled = isUserDisabled;
					value.SkillId = skillId;
					value.SkillLv = skillLv;
					goto IL_0207;
				case 32:
					num = ((value != null) ? 20 : 15);
					break;
				case 26:
					value = null;
					goto IL_0207;
				case 21:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0426;
				case 19:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 32);
					break;
				case 14:
					value.SkillId = skillId;
					goto IL_0432;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&skillId)), out *(int*)((UIntPtr)(&skillLv)));
					goto IL_0367;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSkillUIItemActive)), ((b2)), ((b)));
					goto IL_0207;
				case 30:
					value.SkillId = skillId;
					goto IL_00fd;
				case 33:
					value.SkillLv = skillLv;
					goto IL_0207;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_01da;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_01da;
				case 17:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					goto IL_0272;
				case 25:
					return;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_0426;
				case 29:
				{
					AT_BattleSkillUIItemActive? obj = value;
					if (obj == null)
					{
						aT_BattleSkillUIItemActive = obj;
						num = 25;
					}
					else
					{
						aT_BattleSkillUIItemActive = obj;
						num = 5;
					}
					break;
				}
				case 13:
					if (value == null)
					{
						goto IL_0367;
					}
					goto IL_04a9;
				case 9:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_00fd;
				case 4:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0207;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_01da;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					_ = 3;
					goto IL_01da;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSkillUIItemActive)).OnAfterDeserialize();
						return;
					}
					IL_0272:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 27 : 12);
						break;
					}
					goto IL_01da;
					IL_04a9:
					num = 10;
					break;
					IL_00fd:
					num = 4;
					break;
					IL_0367:
					num = 31;
					break;
					IL_01da:
					num = 13;
					break;
					IL_0426:
					num = 9;
					break;
					IL_02bb:
					num = 34;
					break;
					IL_0207:
					num = 29;
					break;
					IL_0432:
					num = 2;
					break;
				}
			}
		}
	}
}
