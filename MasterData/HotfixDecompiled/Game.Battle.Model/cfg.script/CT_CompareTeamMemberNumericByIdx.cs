namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较队伍成员数值_Idx查找", 0)]
	public class CT_CompareTeamMemberNumericByIdx : CConditionTask, IMemoryPackable<CT_CompareTeamMemberNumericByIdx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareTeamMemberNumericByIdxFormatter : MemoryPackFormatter<CT_CompareTeamMemberNumericByIdx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNumericByIdx value)
			{
				CT_CompareTeamMemberNumericByIdx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNumericByIdx value)
			{
				cfg.script.CT_CompareTeamMemberNumericByIdx.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[LubanName("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId Nid;

		[fsSerializeAs("cmpType")]
		[LubanName("cmpType")]
		[MemoryPackOrder(1)]
		public ENumericCmpType CmpType;

		[fsSerializeAs("v")]
		[LubanName("value")]
		[MemoryPackOrder(2)]
		public FP Value;

		[fsSerializeAs("idx")]
		[LubanName("idx")]
		[MemoryPackOrder(3)]
		public int Idx;

		[fsSerializeAs("ise")]
		[LubanName("isEnemy")]
		[MemoryPackOrder(4)]
		public bool IsEnemy;

		public const int __ID__ = 590136682;

		[MemoryPackConstructor]
		public CT_CompareTeamMemberNumericByIdx()
		{
		}

		public CT_CompareTeamMemberNumericByIdx(ByteBuf _buf)
			: base(_buf)
		{
			Nid = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadFP64();
			Idx = ((ByteBuf)(_buf)).ReadInt();
			IsEnemy = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CompareTeamMemberNumericByIdx DeserializeCT_CompareTeamMemberNumericByIdx(ByteBuf _buf)
		{
			return new CT_CompareTeamMemberNumericByIdx(_buf);
		}

		public override int GetTypeId()
		{
			return 590136682;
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
			string[] array = new string[13];
			array[0] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Nid:";
			array[3] = Nid.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			int num = 7;
			FP value = Value;
			array[num] = value.ToString();
			array[8] = ",Idx:";
			array[9] = Idx.ToString();
			array[10] = ",IsEnemy:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = IsEnemy.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareTeamMemberNumericByIdx()
		{
			cfg.script.CT_CompareTeamMemberNumericByIdx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2032_default;
			__obf_state_2032_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNumericByIdx>())
				{
					goto __obf_state_2032_6;
				}
				goto IL_00b0;
			__obf_state_2032_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNumericByIdx[]>())
				{
					goto __obf_state_2032_1;
				}
				goto IL_003c;
			__obf_state_2032_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
				return;
			__obf_state_2032_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNumericByIdx>)(new CT_CompareTeamMemberNumericByIdxFormatter()));
				goto IL_00b0;
			__obf_state_2032_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNumericByIdx[]>)(new ArrayFormatter<CT_CompareTeamMemberNumericByIdx>()));
				goto IL_003c;
			__obf_state_2032_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2032_5;
				}
				goto IL_00a5;
			__obf_state_2032_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				goto IL_00a5;
			__obf_state_2032_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
					{
						goto __obf_state_2032_4;
					}
					return;
				}
			IL_003c:
				goto __obf_state_2032_7;
			IL_00a5:
				goto __obf_state_2032_0;
			IL_00b0:
				goto __obf_state_2032_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNumericByIdx? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Nid, in value.CmpType, in value.Value, in value.Idx, in value.IsEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNumericByIdx? value)
		{
			int num = 34;
			int idx = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.numeric.ENumericId nid = default;
			ENumericCmpType cmpType = default;
			FP value2 = default;
			bool isEnemy = default;
			byte b2 = default;
			int num2 = default;
			CT_CompareTeamMemberNumericByIdx cT_CompareTeamMemberNumericByIdx = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					value.Idx = idx;
					goto IL_03aa;
				case 30:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0189;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.numeric.ENumericId, cfg.script.ENumericCmpType, FP, int, bool>(out isUserDisabled, out invert, out nid, out cmpType, out value2, out idx, out isEnemy);
					goto IL_044b;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out idx);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0195;
				case 18:
					value.Value = value2;
					goto IL_034c;
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Nid = nid;
					value.CmpType = cmpType;
					value.Value = value2;
					value.Idx = idx;
					value.IsEnemy = isEnemy;
					goto IL_06e6;
				case 3:
					value = null;
					goto IL_06e6;
				case 6:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_083e;
				case 2:
					value = new CT_CompareTeamMemberNumericByIdx();
					num = (MemoryPackSerializer.release ? 12 : 9);
					break;
				case 7:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_034c;
				case 36:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					nid = (cfg.numeric.ENumericId)(0);
					cmpType = (ENumericCmpType)ExprUtility.Multiply((-1691519837), (0));
					value2 = default;
					idx = ExprUtility.Multiply((-1691519837), (0));
					isEnemy = (byte)(0) != 0;
					goto IL_078f;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0195;
				case 47:
					num = ((b <= b2) ? 40 : 38);
					break;
				case 57:
					value.Nid = nid;
					goto IL_043f;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out idx);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0195;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					if (b != 7)
					{
					}
					goto IL_0195;
				case 58:
					value.IsEnemy = isEnemy;
					goto IL_06e6;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_03c2;
				case 27:
					value.IsEnemy = isEnemy;
					goto IL_06e6;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0195;
				case 42:
					value.Invert = invert;
					goto IL_0706;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0195;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 29;
						break;
					}
					goto IL_0195;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_0195;
				case 51:
					value.Nid = nid;
					goto IL_0189;
				case 28:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					idx = value.Idx;
					isEnemy = value.IsEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out idx);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					goto IL_090d;
				case 26:
					if (3 <= b)
					{
						num = 57;
						break;
					}
					goto IL_043f;
				case 24:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0358;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareTeamMemberNumericByIdx)), ((b2)), ((b)));
					goto IL_06e6;
				case 53:
					value.Value = value2;
					goto IL_0993;
				case 12:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_096f;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_010b;
				case 1:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					idx = value.Idx;
					isEnemy = value.IsEnemy;
					goto IL_078f;
				case 50:
					return;
				case 35:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_03aa;
				case 17:
					if (7 <= b)
					{
						num = 58;
						break;
					}
					goto IL_06e6;
				case 19:
					num = ((value != null) ? 28 : 8);
					break;
				case 46:
					b2 = (byte)num2;
					num = ((b == b2) ? 19 : 47);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0195;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_0195;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_0195;
				case 44:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0706;
				case 45:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_065d;
				case 55:
					value._isUserDisabled = isUserDisabled;
					goto IL_096f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0195;
				case 16:
				{
					CT_CompareTeamMemberNumericByIdx? obj = value;
					if (obj == null)
					{
						cT_CompareTeamMemberNumericByIdx = obj;
						num = 50;
					}
					else
					{
						cT_CompareTeamMemberNumericByIdx = obj;
						num = 23;
					}
					break;
				}
				case 41:
					value.CmpType = cmpType;
					goto IL_0358;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 46;
					}
					else
					{
						num = 3;
					}
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_0195;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					_ = 7;
					goto IL_0195;
				case 54:
					value.Idx = idx;
					goto IL_065d;
				case 52:
					if (value == null)
					{
						goto IL_044b;
					}
					goto IL_090d;
				case 37:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06e6;
				case 49:
					value.Invert = invert;
					goto IL_083e;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_010b;
				case 43:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0993;
				case 15:
					value.CmpType = cmpType;
					goto IL_03c2;
				case 40:
					num = ((value != null) ? 1 : 36);
					break;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareTeamMemberNumericByIdx)).OnAfterDeserialize();
						return;
					}
					IL_0706:
					num = 30;
					break;
					IL_03c2:
					num = 43;
					break;
					IL_06e6:
					num = 16;
					break;
					IL_043f:
					num = 24;
					break;
					IL_065d:
					num = 17;
					break;
					IL_034c:
					num = 35;
					break;
					IL_078f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 33);
						break;
					}
					goto IL_0195;
					IL_0195:
					num = 52;
					break;
					IL_044b:
					num = 2;
					break;
					IL_010b:
					num = 6;
					break;
					IL_096f:
					num = 44;
					break;
					IL_0993:
					num = 45;
					break;
					IL_0358:
					num = 7;
					break;
					IL_03aa:
					num = 37;
					break;
					IL_090d:
					num = 22;
					break;
					IL_0189:
					num = 13;
					break;
					IL_083e:
					num = 26;
					break;
				}
			}
		}
	}
}
