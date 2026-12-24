namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断队伍人数", 0)]
	public class CT_CheckTeamMemberCnt : CConditionTask, IMemoryPackable<CT_CheckTeamMemberCnt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckTeamMemberCntFormatter : MemoryPackFormatter<CT_CheckTeamMemberCnt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTeamMemberCnt value)
			{
				CT_CheckTeamMemberCnt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckTeamMemberCnt value)
			{
				cfg.script.CT_CheckTeamMemberCnt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("Num")]
		[MemoryPackOrder(0)]
		public int Num;

		[fsSerializeAs("ba")]
		[LubanName("bOnlyActive")]
		[MemoryPackOrder(1)]
		public bool BOnlyActive;

		[fsSerializeAs("be")]
		[LubanName("bEnemy")]
		[MemoryPackOrder(2)]
		public bool BEnemy;

		public const int __ID__ = -333404107;

		[MemoryPackConstructor]
		public CT_CheckTeamMemberCnt()
		{
		}

		public CT_CheckTeamMemberCnt(ByteBuf _buf)
			: base(_buf)
		{
			Num = ((ByteBuf)(_buf)).ReadInt();
			BOnlyActive = ((ByteBuf)(_buf)).ReadBool();
			BEnemy = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CheckTeamMemberCnt DeserializeCT_CheckTeamMemberCnt(ByteBuf _buf)
		{
			return new CT_CheckTeamMemberCnt(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1349050946), (1015646839));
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
			string[] array = new string[9];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Num:";
			array[3] = Num.ToString();
			array[4] = ",BOnlyActive:";
			array[5] = BOnlyActive.ToString();
			array[6] = ",BEnemy:";
			array[7] = BEnemy.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckTeamMemberCnt()
		{
			cfg.script.CT_CheckTeamMemberCnt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2026_default;
			__obf_state_2026_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTeamMemberCnt>())
				{
					goto __obf_state_2026_1;
				}
				goto IL_001e;
			__obf_state_2026_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckTeamMemberCnt[]>())
				{
					goto __obf_state_2026_3;
				}
				return;
			__obf_state_2026_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTeamMemberCnt>)(new CT_CheckTeamMemberCntFormatter()));
				goto IL_001e;
			__obf_state_2026_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckTeamMemberCnt[]>)(new ArrayFormatter<CT_CheckTeamMemberCnt>()));
					return;
				}
			IL_001e:
				goto __obf_state_2026_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTeamMemberCnt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Num, in value.BOnlyActive, in value.BEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckTeamMemberCnt? value)
		{
			int num = 32;
			byte b = default;
			bool bOnlyActive = default;
			byte b2 = default;
			bool bEnemy = default;
			bool invert = default;
			int num2 = default;
			int num3 = default;
			bool isUserDisabled = default;
			CT_CheckTeamMemberCnt cT_CheckTeamMemberCnt = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_03fa;
				case 14:
					value.BOnlyActive = bOnlyActive;
					goto IL_06cf;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckTeamMemberCnt)), ((b2)), ((b)));
					goto IL_06eb;
				case 19:
					value.BEnemy = bEnemy;
					goto IL_06eb;
				case 4:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0271;
				case 11:
					value.Invert = invert;
					goto IL_019f;
				case 45:
					value.Num = num2;
					goto IL_0614;
				case 42:
					num = ((value != null) ? 40 : 9);
					break;
				case 26:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06cf;
				case 5:
					value = new CT_CheckTeamMemberCnt();
					num = (MemoryPackSerializer.release ? 35 : 1);
					break;
				case 20:
					value = null;
					goto IL_06eb;
				case 44:
					b2 = (byte)num3;
					num = ((b != b2) ? 13 : 42);
					break;
				case 13:
					num = ((b <= b2) ? 33 : 41);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_0406;
				case 29:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.Num;
					bOnlyActive = value.BOnlyActive;
					bEnemy = value.BEnemy;
					goto IL_04b8;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0406;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					_ = 5;
					goto IL_0406;
				case 15:
					value.BEnemy = bEnemy;
					goto IL_06eb;
				case 30:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0614;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0406;
				case 37:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_019f;
				case 10:
				{
					CT_CheckTeamMemberCnt? obj = value;
					if (obj == null)
					{
						cT_CheckTeamMemberCnt = obj;
						num = 16;
					}
					else
					{
						cT_CheckTeamMemberCnt = obj;
						num = 21;
					}
					break;
				}
				case 33:
					num = ((value != null) ? 29 : 27);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int, bool, bool>(out isUserDisabled, out invert, out num2, out bOnlyActive, out bEnemy);
					goto IL_031d;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Num = num2;
					value.BOnlyActive = bOnlyActive;
					value.BEnemy = bEnemy;
					goto IL_06eb;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_0406;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0438;
				case 3:
					value.Num = num2;
					goto IL_0271;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_06bf;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 5)
					{
					}
					goto IL_0406;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0406;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_06bf;
				case 24:
					if (value == null)
					{
						goto IL_031d;
					}
					goto IL_0481;
				case 34:
					value.Invert = invert;
					goto IL_02f5;
				case 40:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num2 = value.Num;
					bOnlyActive = value.BOnlyActive;
					bEnemy = value.BEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyActive);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					goto IL_0481;
				case 36:
					value._isUserDisabled = isUserDisabled;
					goto IL_03fa;
				case 28:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_06eb;
				case 6:
					value.BOnlyActive = bOnlyActive;
					goto IL_0438;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyActive);
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0406;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0406;
				case 27:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					bOnlyActive = (byte)(0) != 0;
					bEnemy = (byte)(0) != 0;
					goto IL_04b8;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bOnlyActive);
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_0406;
				case 16:
					return;
				case 38:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02f5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 44;
					break;
				case 8:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_06eb;
				case 21:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckTeamMemberCnt)).OnAfterDeserialize();
						return;
					}
					IL_04b8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 17);
						break;
					}
					goto IL_0406;
					IL_0614:
					num = 26;
					break;
					IL_019f:
					num = 30;
					break;
					IL_0406:
					num = 24;
					break;
					IL_03fa:
					num = 37;
					break;
					IL_02f5:
					num = 4;
					break;
					IL_0481:
					num = 18;
					break;
					IL_0271:
					num = 2;
					break;
					IL_06bf:
					num = 38;
					break;
					IL_0438:
					num = 8;
					break;
					IL_031d:
					num = 5;
					break;
					IL_06eb:
					num = 10;
					break;
					IL_06cf:
					num = 28;
					break;
				}
			}
		}
	}
}
