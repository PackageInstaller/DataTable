namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("上回合受击技能Tag", 0)]
	public class CT_LastBeHitSkillTag : CConditionTask, IMemoryPackable<CT_LastBeHitSkillTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_LastBeHitSkillTagFormatter : MemoryPackFormatter<CT_LastBeHitSkillTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_LastBeHitSkillTag value)
			{
				CT_LastBeHitSkillTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_LastBeHitSkillTag value)
			{
				cfg.script.CT_LastBeHitSkillTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("SkillTag")]
		[MemoryPackOrder(0)]
		public cfg.attackCombo.EComboTag SkillTag;

		public const int __ID__ = -664024616;

		[MemoryPackConstructor]
		public CT_LastBeHitSkillTag()
		{
		}

		public CT_LastBeHitSkillTag(ByteBuf _buf)
			: base(_buf)
		{
			SkillTag = (cfg.attackCombo.EComboTag)((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_LastBeHitSkillTag DeserializeCT_LastBeHitSkillTag(ByteBuf _buf)
		{
			return new CT_LastBeHitSkillTag(_buf);
		}

		public override int GetTypeId()
		{
			return -664024616;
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
			array[1] = Invert.ToString();
			array[2] = ",SkillTag:";
			array[3] = SkillTag.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_LastBeHitSkillTag()
		{
			cfg.script.CT_LastBeHitSkillTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2035_default;
			__obf_state_2035_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.attackCombo.EComboTag>())
				{
					goto __obf_state_2035_1;
				}
				return;
			__obf_state_2035_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_LastBeHitSkillTag[]>())
				{
					goto __obf_state_2035_5;
				}
				goto IL_003a;
			__obf_state_2035_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_LastBeHitSkillTag[]>)(new ArrayFormatter<CT_LastBeHitSkillTag>()));
				goto IL_003a;
			__obf_state_2035_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.attackCombo.EComboTag>)(new UnmanagedFormatter<cfg.attackCombo.EComboTag>()));
				return;
			__obf_state_2035_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_LastBeHitSkillTag>)(new CT_LastBeHitSkillTagFormatter()));
				goto IL_0079;
			__obf_state_2035_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_LastBeHitSkillTag>())
					{
						goto __obf_state_2035_2;
					}
					goto IL_0079;
				}
			IL_003a:
				goto __obf_state_2035_4;
			IL_0079:
				goto __obf_state_2035_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_LastBeHitSkillTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.SkillTag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_LastBeHitSkillTag? value)
		{
			int num = 19;
			bool invert = default;
			bool isUserDisabled = default;
			cfg.attackCombo.EComboTag skillTag = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			CT_LastBeHitSkillTag cT_LastBeHitSkillTag = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					return;
				case 25:
					value = null;
					goto IL_0242;
				case 24:
					value.Invert = invert;
					goto IL_018e;
				case 17:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.SkillTag = skillTag;
					goto IL_0242;
				case 30:
					num = ((value != null) ? 18 : 4);
					break;
				case 3:
					value = new CT_LastBeHitSkillTag();
					num = ((!MemoryPackSerializer.release) ? 16 : 0);
					break;
				case 15:
					b2 = (byte)num2;
					num = ((b == b2) ? 12 : 10);
					break;
				case 1:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_00a8;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					skillTag = value.SkillTag;
					goto IL_00e0;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_036a;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_036a;
				case 12:
					num = ((value == null) ? 28 : 33);
					break;
				case 31:
				{
					CT_LastBeHitSkillTag? obj = value;
					if (obj == null)
					{
						cT_LastBeHitSkillTag = obj;
						num = 20;
					}
					else
					{
						cT_LastBeHitSkillTag = obj;
						num = 6;
					}
					break;
				}
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_036a;
				case 23:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_018e;
				case 5:
					value.SkillTag = skillTag;
					goto IL_0242;
				case 33:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					skillTag = value.SkillTag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EComboTag>(out skillTag);
					goto IL_049b;
				case 21:
					if (value == null)
					{
						goto IL_01f0;
					}
					goto IL_049b;
				case 13:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0242;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_0459;
				case 4:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					skillTag = (cfg.attackCombo.EComboTag)(0);
					goto IL_00e0;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_036a;
				case 2:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0242;
				case 16:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0459;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.attackCombo.EComboTag>(out isUserDisabled, out invert, out skillTag);
					goto IL_01f0;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_04fb;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_LastBeHitSkillTag)), ((b2)), ((b)));
					goto IL_0242;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_04fb;
				case 26:
					value.Invert = invert;
					goto IL_00a8;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EComboTag>(out skillTag);
					if (b != 3)
					{
					}
					goto IL_036a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 25;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 15;
					break;
				case 10:
					num = ((b <= b2) ? 30 : 29);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.attackCombo.EComboTag>(out skillTag);
					_ = 3;
					goto IL_036a;
				case 27:
					value.SkillTag = skillTag;
					goto IL_0242;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_LastBeHitSkillTag)).OnAfterDeserialize();
						return;
					}
					IL_0242:
					num = 31;
					break;
					IL_04fb:
					num = 1;
					break;
					IL_00e0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 8);
						break;
					}
					goto IL_036a;
					IL_018e:
					num = 2;
					break;
					IL_0459:
					num = 23;
					break;
					IL_01f0:
					num = 3;
					break;
					IL_049b:
					num = 17;
					break;
					IL_036a:
					num = 21;
					break;
					IL_00a8:
					num = 13;
					break;
				}
			}
		}
	}
}
