namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("受到攻击伤害", 0)]
	public class AT_AttackDamage : CActionTask, IMemoryPackable<AT_AttackDamage>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AttackDamageFormatter : MemoryPackFormatter<AT_AttackDamage>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AttackDamage value)
			{
				AT_AttackDamage.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AttackDamage value)
			{
				cfg.script.AT_AttackDamage.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("at")]
		[LubanName("dmgType")]
		[MemoryPackOrder(0)]
		public cfg.action.EActionType DmgType;

		public const int __ID__ = 1612589408;

		[MemoryPackConstructor]
		public AT_AttackDamage()
		{
		}

		public AT_AttackDamage(ByteBuf _buf)
			: base(_buf)
		{
			DmgType = (cfg.action.EActionType)((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_AttackDamage DeserializeAT_AttackDamage(ByteBuf _buf)
		{
			return new AT_AttackDamage(_buf);
		}

		public override int GetTypeId()
		{
			return 1612589408;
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
			return "{ DmgType:" + DmgType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AttackDamage()
		{
			cfg.script.AT_AttackDamage.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1991_default;
			__obf_state_1991_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				return;
			__obf_state_1991_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AttackDamage[]>)(new ArrayFormatter<AT_AttackDamage>()));
				goto IL_007e;
			__obf_state_1991_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AttackDamage[]>())
				{
					goto __obf_state_1991_5;
				}
				goto IL_007e;
			__obf_state_1991_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_1991_4;
				}
				return;
			__obf_state_1991_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AttackDamage>())
				{
					goto __obf_state_1991_2;
				}
				goto IL_0060;
			__obf_state_1991_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AttackDamage>)(new AT_AttackDamageFormatter()));
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_1991_3;
			IL_007e:
				goto __obf_state_1991_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AttackDamage? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.DmgType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AttackDamage? value)
		{
			int num = 1;
			bool isUserDisabled = default;
			cfg.action.EActionType dmgType = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			AT_AttackDamage aT_AttackDamage = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					isUserDisabled = value._isUserDisabled;
					dmgType = value.DmgType;
					goto IL_03a3;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_035d;
				case 12:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_03c9;
				case 7:
					value.DmgType = dmgType;
					goto IL_024a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 20;
					}
					else
					{
						num = 11;
					}
					break;
				case 2:
					if (value != null)
					{
						goto IL_0116;
					}
					goto IL_0312;
				case 16:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					dmgType = (cfg.action.EActionType)(0);
					goto IL_03a3;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.action.EActionType>(out isUserDisabled, out dmgType);
					goto IL_0312;
				case 22:
					return;
				case 13:
					isUserDisabled = value._isUserDisabled;
					dmgType = value.DmgType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out dmgType);
					goto IL_0116;
				case 19:
					value = new AT_AttackDamage();
					num = (MemoryPackSerializer.release ? 12 : 10);
					break;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c9;
				case 20:
					b2 = (byte)num2;
					num = ((b != b2) ? 5 : 15);
					break;
				case 11:
					value = null;
					goto IL_024a;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out dmgType);
					_ = 2;
					goto IL_035d;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_035d;
				case 3:
					num = ((value == null) ? 16 : 9);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AttackDamage)), ((b2)), ((b)));
					goto IL_024a;
				case 10:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0338;
				case 21:
					value.DmgType = dmgType;
					goto IL_024a;
				case 27:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_024a;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.action.EActionType>(out dmgType);
					if (b != 2)
					{
					}
					goto IL_035d;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.DmgType = dmgType;
					goto IL_024a;
				case 15:
					num = ((value == null) ? 8 : 13);
					break;
				case 0:
				{
					AT_AttackDamage? obj = value;
					if (obj == null)
					{
						aT_AttackDamage = obj;
						num = 22;
					}
					else
					{
						aT_AttackDamage = obj;
						num = 18;
					}
					break;
				}
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_0338;
				case 6:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_024a;
				case 5:
					num = ((b > b2) ? 14 : 3);
					break;
				case 18:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AttackDamage)).OnAfterDeserialize();
						return;
					}
					IL_0116:
					num = 25;
					break;
					IL_0312:
					num = 19;
					break;
					IL_03a3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 28 : 24);
						break;
					}
					goto IL_035d;
					IL_0338:
					num = 6;
					break;
					IL_03c9:
					num = 27;
					break;
					IL_035d:
					num = 2;
					break;
					IL_024a:
					num = 0;
					break;
				}
			}
		}
	}
}
