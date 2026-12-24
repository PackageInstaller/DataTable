namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗技能UI切状态(展示到屏幕上方显示描述)", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_BattleSkillUIItemSetState : SimpleTask, IMemoryPackable<AT_BattleSkillUIItemSetState>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_BattleSkillUIItemSetStateFormatter : MemoryPackFormatter<AT_BattleSkillUIItemSetState>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSetState value)
			{
				AT_BattleSkillUIItemSetState.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSetState value)
			{
				AT_BattleSkillUIItemSetState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("SkillId")]
		[MemoryPackOrder(0)]
		public int SkillId;

		[fsSerializeAs("SkillLv")]
		[MemoryPackOrder(1)]
		public int SkillLv = ExprUtility.Xor((-2097817526), (-2097817525));

		static AT_BattleSkillUIItemSetState()
		{
			AT_BattleSkillUIItemSetState.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_717_default;
			__obf_state_717_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSetState>())
				{
					goto __obf_state_717_2;
				}
				goto IL_003d;
			__obf_state_717_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSetState[]>)(new ArrayFormatter<AT_BattleSkillUIItemSetState>()));
				return;
			__obf_state_717_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_BattleSkillUIItemSetState>)(new AT_BattleSkillUIItemSetStateFormatter()));
				goto IL_003d;
			__obf_state_717_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_BattleSkillUIItemSetState[]>())
					{
						goto __obf_state_717_0;
					}
					return;
				}
			IL_003d:
				goto __obf_state_717_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattleSkillUIItemSetState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattleSkillUIItemSetState? value)
		{
			int num = 6;
			byte b = default;
			int skillId = default;
			int skillLv = default;
			bool isUserDisabled = default;
			int num2 = default;
			AT_BattleSkillUIItemSetState aT_BattleSkillUIItemSetState = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0271;
				case 27:
					num = ((value == null) ? 17 : 22);
					break;
				case 21:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0108;
				case 20:
					value.SkillId = skillId;
					goto IL_04ac;
				case 5:
					value.SkillLv = skillLv;
					goto IL_0108;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_0271;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					_ = 3;
					goto IL_02d6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 25;
					}
					else
					{
						num = 3;
					}
					break;
				case 7:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0108;
				case 32:
					value.SkillId = skillId;
					goto IL_00fc;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					skillId = ExprUtility.Multiply((-1691519837), (0));
					skillLv = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0463;
				case 23:
				{
					AT_BattleSkillUIItemSetState? obj = value;
					if (obj == null)
					{
						aT_BattleSkillUIItemSetState = obj;
						num = 9;
					}
					else
					{
						aT_BattleSkillUIItemSetState = obj;
						num = 29;
					}
					break;
				}
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_04c4;
				case 0:
					value = new AT_BattleSkillUIItemSetState();
					num = (MemoryPackSerializer.release ? 19 : 31);
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattleSkillUIItemSetState)), ((b2)), ((b)));
					goto IL_0108;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&skillId)), out *(int*)((UIntPtr)(&skillLv)));
					goto IL_02ad;
				case 4:
					num = ((b <= b2) ? 27 : 13);
					break;
				case 9:
					return;
				case 3:
					value = null;
					goto IL_0108;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.SkillId = skillId;
					value.SkillLv = skillLv;
					goto IL_0108;
				case 24:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_00fc;
				case 8:
					if (value != null)
					{
						goto IL_00f0;
					}
					goto IL_02ad;
				case 1:
					value.SkillLv = skillLv;
					goto IL_0108;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					if (b != 3)
					{
					}
					goto IL_02d6;
				case 25:
					b2 = (byte)num2;
					num = ((b != b2) ? 4 : 15);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_02d6;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_02d6;
				case 26:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillLv)));
					goto IL_00f0;
				case 14:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_04ac;
				case 15:
					num = ((value != null) ? 26 : 33);
					break;
				case 31:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_04c4;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_02d6;
				case 22:
					isUserDisabled = value._isUserDisabled;
					skillId = value.SkillId;
					skillLv = value.SkillLv;
					goto IL_0463;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&skillId)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_02d6;
				case 29:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattleSkillUIItemSetState)).OnAfterDeserialize();
						return;
					}
					IL_0463:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 30);
						break;
					}
					goto IL_02d6;
					IL_00fc:
					num = 7;
					break;
					IL_04ac:
					num = 21;
					break;
					IL_00f0:
					num = 18;
					break;
					IL_0271:
					num = 14;
					break;
					IL_02ad:
					num = 0;
					break;
					IL_0108:
					num = 23;
					break;
					IL_04c4:
					num = 24;
					break;
					IL_02d6:
					num = 8;
					break;
				}
			}
		}
	}
}
