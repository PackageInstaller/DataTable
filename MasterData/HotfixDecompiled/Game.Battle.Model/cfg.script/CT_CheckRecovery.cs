namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测后摇", 0)]
	public class CT_CheckRecovery : CConditionTask, IMemoryPackable<CT_CheckRecovery>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckRecoveryFormatter : MemoryPackFormatter<CT_CheckRecovery>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRecovery value)
			{
				CT_CheckRecovery.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckRecovery value)
			{
				cfg.script.CT_CheckRecovery.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("t")]
		[LubanName("Target")]
		[MemoryPackOrder(0)]
		public ECheckUnitTarget Target;

		public const int __ID__ = 1762432018;

		[MemoryPackConstructor]
		public CT_CheckRecovery()
		{
		}

		public CT_CheckRecovery(ByteBuf _buf)
			: base(_buf)
		{
			Target = (ECheckUnitTarget)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckRecovery DeserializeCT_CheckRecovery(ByteBuf _buf)
		{
			return new CT_CheckRecovery(_buf);
		}

		public override int GetTypeId()
		{
			return 1762432018;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",Target:";
			array[3] = Target.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckRecovery()
		{
			cfg.script.CT_CheckRecovery.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2019_default;
			__obf_state_2019_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRecovery[]>())
				{
					goto __obf_state_2019_4;
				}
				goto IL_0065;
			__obf_state_2019_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRecovery[]>)(new ArrayFormatter<CT_CheckRecovery>()));
				goto IL_0065;
			__obf_state_2019_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ECheckUnitTarget>())
				{
					goto __obf_state_2019_5;
				}
				return;
			__obf_state_2019_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckRecovery>())
				{
					goto __obf_state_2019_0;
				}
				goto IL_0026;
			__obf_state_2019_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ECheckUnitTarget>)(new UnmanagedFormatter<ECheckUnitTarget>()));
				return;
			__obf_state_2019_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckRecovery>)(new CT_CheckRecoveryFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2019_3;
			IL_0065:
				goto __obf_state_2019_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckRecovery? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Target);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckRecovery? value)
		{
			int num = 25;
			CT_CheckRecovery cT_CheckRecovery = default;
			bool invert = default;
			byte b = default;
			int num2 = default;
			ECheckUnitTarget target = default;
			byte b2 = default;
			bool isUserDisabled = default;
			while (true)
			{
				switch (num)
				{
				case 28:
				{
					CT_CheckRecovery? obj = value;
					if (obj == null)
					{
						cT_CheckRecovery = obj;
						num = 21;
					}
					else
					{
						cT_CheckRecovery = obj;
						num = 15;
					}
					break;
				}
				case 16:
					value.Invert = invert;
					goto IL_02aa;
				case 20:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_04f2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 0;
					break;
				case 17:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04f2;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					if (b != 3)
					{
					}
					goto IL_0145;
				case 12:
					value = null;
					goto IL_04f2;
				case 27:
					value.Target = target;
					goto IL_04f2;
				case 4:
					value.Invert = invert;
					goto IL_0466;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 26 : 18);
					break;
				case 18:
					num = ((value != null) ? 2 : 14);
					break;
				case 24:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					target = (ECheckUnitTarget)(0);
					goto IL_0293;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckRecovery)), ((b2)), ((b)));
					goto IL_04f2;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.script.ECheckUnitTarget>(out isUserDisabled, out invert, out target);
					goto IL_04fe;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_0145;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Target = target;
					goto IL_04f2;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b6;
				case 9:
					num = ((value == null) ? 24 : 3);
					break;
				case 21:
					return;
				case 7:
					value = new CT_CheckRecovery();
					num = (MemoryPackSerializer.release ? 8 : 33);
					break;
				case 29:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0466;
				case 32:
					value.Target = target;
					goto IL_04f2;
				case 2:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					target = value.Target;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					goto IL_03eb;
				case 3:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					target = value.Target;
					goto IL_0293;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0145;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_029e;
				case 13:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_02aa;
				case 8:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_01b6;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ECheckUnitTarget>(out target);
					_ = 3;
					goto IL_0145;
				case 33:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_029e;
				case 26:
					num = ((b > b2) ? 22 : 9);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0145;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0145;
				case 5:
					if (value != null)
					{
						goto IL_03eb;
					}
					goto IL_04fe;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckRecovery)).OnAfterDeserialize();
						return;
					}
					IL_04f2:
					num = 28;
					break;
					IL_029e:
					num = 13;
					break;
					IL_02aa:
					num = 20;
					break;
					IL_03eb:
					num = 11;
					break;
					IL_0466:
					num = 17;
					break;
					IL_01b6:
					num = 29;
					break;
					IL_0145:
					num = 5;
					break;
					IL_04fe:
					num = 7;
					break;
					IL_0293:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 6);
						break;
					}
					goto IL_0145;
				}
			}
		}
	}
}
