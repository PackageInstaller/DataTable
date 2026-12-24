namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测起手攻击", 0)]
	public class CT_CheckFirstAttack : CConditionTask, IMemoryPackable<CT_CheckFirstAttack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckFirstAttackFormatter : MemoryPackFormatter<CT_CheckFirstAttack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFirstAttack value)
			{
				CT_CheckFirstAttack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckFirstAttack value)
			{
				cfg.script.CT_CheckFirstAttack.Deserialize(ref reader, ref value);
			}
		}

		public const int __ID__ = 764946299;

		[MemoryPackConstructor]
		public CT_CheckFirstAttack()
		{
		}

		public CT_CheckFirstAttack(ByteBuf _buf)
			: base(_buf)
		{
		}

		public static CT_CheckFirstAttack DeserializeCT_CheckFirstAttack(ByteBuf _buf)
		{
			return new CT_CheckFirstAttack(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1655124212), (-890177913));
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
			return "{ Invert:" + Invert + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckFirstAttack()
		{
			cfg.script.CT_CheckFirstAttack.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2014_default;
			__obf_state_2014_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckFirstAttack>())
				{
					goto __obf_state_2014_2;
				}
				goto IL_005b;
			__obf_state_2014_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckFirstAttack[]>())
				{
					goto __obf_state_2014_3;
				}
				return;
			__obf_state_2014_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckFirstAttack>)(new CT_CheckFirstAttackFormatter()));
				goto IL_005b;
			__obf_state_2014_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckFirstAttack[]>)(new ArrayFormatter<CT_CheckFirstAttack>()));
					return;
				}
			IL_005b:
				goto __obf_state_2014_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFirstAttack? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckFirstAttack? value)
		{
			int num = 24;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			int num2 = default;
			byte b2 = default;
			CT_CheckFirstAttack cT_CheckFirstAttack = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_00df;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_02a2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 15;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 10;
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_01b3;
				case 27:
					num = ((b > b2) ? 19 : 3);
					break;
				case 20:
					value = new CT_CheckFirstAttack();
					num = ((!MemoryPackSerializer.release) ? 22 : 18);
					break;
				case 3:
					num = ((value == null) ? 21 : 26);
					break;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_015e;
				case 0:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_00c7;
				case 16:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_00c7;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_00df;
				case 7:
					num = ((value != null) ? 13 : 12);
					break;
				case 5:
				{
					CT_CheckFirstAttack? obj = value;
					if (obj == null)
					{
						cT_CheckFirstAttack = obj;
						num = 25;
					}
					else
					{
						cT_CheckFirstAttack = obj;
						num = 17;
					}
					break;
				}
				case 28:
					value.Invert = invert;
					goto IL_00c7;
				case 2:
					value.Invert = invert;
					goto IL_00c7;
				case 15:
					value = null;
					goto IL_00c7;
				case 1:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_00c7;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 7);
					break;
				case 26:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_017f;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_01b3;
				case 13:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_020e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 23;
						break;
					}
					goto IL_01b3;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckFirstAttack)), ((b2)), ((b)));
					goto IL_00c7;
				case 21:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_017f;
				case 25:
					return;
				case 18:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_015e;
				case 6:
					if (value != null)
					{
						goto IL_020e;
					}
					goto IL_02a2;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_01b3;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckFirstAttack)).OnAfterDeserialize();
						return;
					}
					IL_00c7:
					num = 5;
					break;
					IL_020e:
					num = 16;
					break;
					IL_017f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 14);
						break;
					}
					goto IL_01b3;
					IL_015e:
					num = 1;
					break;
					IL_01b3:
					num = 6;
					break;
					IL_02a2:
					num = 20;
					break;
					IL_00df:
					num = 0;
					break;
				}
			}
		}
	}
}
