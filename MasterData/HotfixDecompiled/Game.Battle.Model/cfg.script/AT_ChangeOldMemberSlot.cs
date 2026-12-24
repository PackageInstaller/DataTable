namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("修改换人后旧角色位置", 0)]
	public class AT_ChangeOldMemberSlot : CActionTask, IMemoryPackable<AT_ChangeOldMemberSlot>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ChangeOldMemberSlotFormatter : MemoryPackFormatter<AT_ChangeOldMemberSlot>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeOldMemberSlot value)
			{
				AT_ChangeOldMemberSlot.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeOldMemberSlot value)
			{
				cfg.script.AT_ChangeOldMemberSlot.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bEnemy")]
		[LubanName("bEnemy")]
		[MemoryPackOrder(0)]
		public bool BEnemy;

		[fsSerializeAs("value")]
		[LubanName("value")]
		[MemoryPackOrder(1)]
		public int Value;

		public const int __ID__ = 724514246;

		[MemoryPackConstructor]
		public AT_ChangeOldMemberSlot()
		{
		}

		public AT_ChangeOldMemberSlot(ByteBuf _buf)
			: base(_buf)
		{
			BEnemy = ((ByteBuf)(_buf)).ReadBool();
			Value = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_ChangeOldMemberSlot DeserializeAT_ChangeOldMemberSlot(ByteBuf _buf)
		{
			return new AT_ChangeOldMemberSlot(_buf);
		}

		public override int GetTypeId()
		{
			return 724514246;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ BEnemy:";
			array[1] = BEnemy.ToString();
			array[2] = ",Value:";
			array[3] = Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_ChangeOldMemberSlot()
		{
			cfg.script.AT_ChangeOldMemberSlot.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1994_default;
			__obf_state_1994_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ChangeOldMemberSlot>())
				{
					goto __obf_state_1994_0;
				}
				goto IL_0026;
			__obf_state_1994_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ChangeOldMemberSlot>)(new AT_ChangeOldMemberSlotFormatter()));
				goto IL_0026;
			__obf_state_1994_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_ChangeOldMemberSlot[]>)(new ArrayFormatter<AT_ChangeOldMemberSlot>()));
				return;
			__obf_state_1994_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_ChangeOldMemberSlot[]>())
					{
						goto __obf_state_1994_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1994_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeOldMemberSlot? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.BEnemy, in value.Value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeOldMemberSlot? value)
		{
			int num = 3;
			byte b = default;
			bool isUserDisabled = default;
			bool bEnemy = default;
			int value2 = default;
			AT_ChangeOldMemberSlot aT_ChangeOldMemberSlot = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0205;
				case 8:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_012f;
				case 28:
					isUserDisabled = value._isUserDisabled;
					bEnemy = value.BEnemy;
					value2 = value.Value;
					goto IL_00cf;
				case 27:
					isUserDisabled = value._isUserDisabled;
					bEnemy = value.BEnemy;
					value2 = value.Value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					goto IL_009f;
				case 4:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_00b7;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 13;
						break;
					}
					goto IL_0500;
				case 6:
					num = ((value != null) ? 28 : 25);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0500;
				case 5:
					value = null;
					goto IL_00b7;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					if (b != 3)
					{
					}
					goto IL_0500;
				case 31:
					value.Value = value2;
					goto IL_00b7;
				case 30:
					value = new AT_ChangeOldMemberSlot();
					num = ((!MemoryPackSerializer.release) ? 24 : 16);
					break;
				case 9:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_00b7;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_0205;
				case 2:
				{
					AT_ChangeOldMemberSlot? obj = value;
					if (obj == null)
					{
						aT_ChangeOldMemberSlot = obj;
						num = 29;
					}
					else
					{
						aT_ChangeOldMemberSlot = obj;
						num = 14;
					}
					break;
				}
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_0410;
				case 34:
					num = ((b <= b2) ? 6 : 33);
					break;
				case 10:
					num = ((value != null) ? 27 : 0);
					break;
				case 26:
					value.Value = value2;
					goto IL_00b7;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeOldMemberSlot)), ((b2)), ((b)));
					goto IL_00b7;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0500;
				case 12:
					value.BEnemy = bEnemy;
					goto IL_04ed;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 5;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 17;
					break;
				case 23:
					value._isUserDisabled = isUserDisabled;
					value.BEnemy = bEnemy;
					value.Value = value2;
					goto IL_00b7;
				case 25:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bEnemy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					value2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cf;
				case 29:
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out value2);
					_ = 3;
					goto IL_0500;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out bEnemy, out value2);
					goto IL_04cf;
				case 7:
					if (value != null)
					{
						goto IL_009f;
					}
					goto IL_04cf;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0500;
				case 11:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_04ed;
				case 17:
					b2 = (byte)num2;
					num = ((b != b2) ? 34 : 10);
					break;
				case 1:
					value.BEnemy = bEnemy;
					goto IL_012f;
				case 16:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0410;
				case 14:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeOldMemberSlot)).OnAfterDeserialize();
						return;
					}
					IL_00cf:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 18);
						break;
					}
					goto IL_0500;
					IL_04cf:
					num = 30;
					break;
					IL_012f:
					num = 4;
					break;
					IL_0205:
					num = 8;
					break;
					IL_04ed:
					num = 9;
					break;
					IL_0500:
					num = 7;
					break;
					IL_0410:
					num = 11;
					break;
					IL_00b7:
					num = 2;
					break;
					IL_009f:
					num = 23;
					break;
				}
			}
		}
	}
}
