namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("比较队伍成员数值_VType查找", 0)]
	public class CT_CompareTeamMemberNumericByVType : CConditionTask, IMemoryPackable<CT_CompareTeamMemberNumericByVType>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CompareTeamMemberNumericByVTypeFormatter : MemoryPackFormatter<CT_CompareTeamMemberNumericByVType>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNumericByVType value)
			{
				CT_CompareTeamMemberNumericByVType.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNumericByVType value)
			{
				cfg.script.CT_CompareTeamMemberNumericByVType.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("vid")]
		[LubanName("VTypeID")]
		[MemoryPackOrder(3)]
		public int VTypeID;

		[fsSerializeAs("ise")]
		[LubanName("isEnemy")]
		[MemoryPackOrder(4)]
		public bool IsEnemy;

		public const int __ID__ = 197201981;

		[MemoryPackConstructor]
		public CT_CompareTeamMemberNumericByVType()
		{
		}

		public CT_CompareTeamMemberNumericByVType(ByteBuf _buf)
			: base(_buf)
		{
			Nid = (cfg.numeric.ENumericId)((ByteBuf)(_buf)).ReadInt();
			CmpType = (ENumericCmpType)((ByteBuf)(_buf)).ReadInt();
			Value = ((ByteBuf)(_buf)).ReadFP64();
			VTypeID = ((ByteBuf)(_buf)).ReadInt();
			IsEnemy = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CompareTeamMemberNumericByVType DeserializeCT_CompareTeamMemberNumericByVType(ByteBuf _buf)
		{
			return new CT_CompareTeamMemberNumericByVType(_buf);
		}

		public override int GetTypeId()
		{
			return 197201981;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",Nid:";
			array[3] = Nid.ToString();
			array[4] = ",CmpType:";
			array[5] = CmpType.ToString();
			array[6] = ",Value:";
			int num = 7;
			FP value = Value;
			array[num] = value.ToString();
			array[8] = ",VTypeID:";
			array[9] = VTypeID.ToString();
			array[10] = ",IsEnemy:";
			array[11] = IsEnemy.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CompareTeamMemberNumericByVType()
		{
			cfg.script.CT_CompareTeamMemberNumericByVType.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.ENumericCmpType>())
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNumericByVType[]>)(new ArrayFormatter<CT_CompareTeamMemberNumericByVType>()));
					break;
				case 6:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CompareTeamMemberNumericByVType>)(new CT_CompareTeamMemberNumericByVTypeFormatter()));
					goto IL_0042;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNumericByVType[]>())
					{
						num = 7;
						continue;
					}
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CompareTeamMemberNumericByVType>())
					{
						num = 6;
						continue;
					}
					goto IL_0042;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.ENumericCmpType>)(new UnmanagedFormatter<ENumericCmpType>()));
					return;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
						goto IL_0068;
					}
					IL_0068:
					num = 4;
					continue;
					IL_0042:
					num = 1;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CompareTeamMemberNumericByVType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.Nid, in value.CmpType, in value.Value, in value.VTypeID, in value.IsEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CompareTeamMemberNumericByVType? value)
		{
			int num = 35;
			ENumericCmpType cmpType = default;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			cfg.numeric.ENumericId nid = default;
			FP value2 = default;
			int vTypeID = default;
			bool isEnemy = default;
			byte b2 = default;
			CT_CompareTeamMemberNumericByVType cT_CompareTeamMemberNumericByVType = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0300;
				case 43:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					vTypeID = value.VTypeID;
					isEnemy = value.IsEnemy;
					goto IL_0239;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					_ = 7;
					goto IL_0300;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out vTypeID);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0300;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Nid = nid;
					value.CmpType = cmpType;
					value.Value = value2;
					value.VTypeID = vTypeID;
					value.IsEnemy = isEnemy;
					goto IL_0220;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_0193;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0193;
				case 6:
					num = ((value == null) ? 23 : 13);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_0300;
				case 50:
					value.IsEnemy = isEnemy;
					goto IL_0220;
				case 26:
					value.IsEnemy = isEnemy;
					goto IL_0220;
				case 48:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_04a4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_0300;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CompareTeamMemberNumericByVType)), ((b2)), ((b)));
					goto IL_0220;
				case 14:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0354;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_0300;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, cfg.numeric.ENumericId, cfg.script.ENumericCmpType, FP, int, bool>(out isUserDisabled, out invert, out nid, out cmpType, out value2, out vTypeID, out isEnemy);
					goto IL_0287;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0300;
				case 47:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					nid = (cfg.numeric.ENumericId)(0);
					cmpType = (ENumericCmpType)(0);
					value2 = default;
					vTypeID = ExprUtility.Multiply((-1691519837), (0));
					isEnemy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0239;
				case 4:
					value.Nid = nid;
					goto IL_027b;
				case 45:
				{
					CT_CompareTeamMemberNumericByVType? obj = value;
					if (obj == null)
					{
						cT_CompareTeamMemberNumericByVType = obj;
						num = 53;
					}
					else
					{
						cT_CompareTeamMemberNumericByVType = obj;
						num = 54;
					}
					break;
				}
				case 17:
					value.Invert = invert;
					goto IL_06a4;
				case 33:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_097d;
				case 56:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_08ca;
				case 20:
					if (value == null)
					{
						goto IL_0287;
					}
					goto IL_08e2;
				case 27:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0326;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0300;
				case 8:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0531;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0300;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					if (b != 7)
					{
					}
					goto IL_0300;
				case 5:
					value = new CT_CompareTeamMemberNumericByVType();
					num = ((!MemoryPackSerializer.release) ? 52 : 48);
					break;
				case 16:
					value = null;
					goto IL_0220;
				case 53:
					return;
				case 10:
					num = ((b <= b2) ? 1 : 32);
					break;
				case 38:
					value.VTypeID = vTypeID;
					goto IL_0354;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0300;
				case 21:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0557;
				case 51:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0591;
				case 9:
					value.CmpType = cmpType;
					goto IL_094b;
				case 49:
					value.VTypeID = vTypeID;
					goto IL_0591;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_094b;
				case 11:
					value.Invert = invert;
					goto IL_097d;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0300;
				case 13:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					nid = value.Nid;
					cmpType = value.CmpType;
					value2 = value.Value;
					vTypeID = value.VTypeID;
					isEnemy = value.IsEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out nid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.script.ENumericCmpType>(out cmpType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out value2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out vTypeID);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemy);
					goto IL_08e2;
				case 30:
					value.CmpType = cmpType;
					goto IL_08ca;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_04a4;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 10);
					break;
				case 57:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_06a4;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out vTypeID);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0300;
				case 42:
					value.Nid = nid;
					goto IL_0557;
				case 58:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0220;
				case 1:
					num = ((value == null) ? 47 : 43);
					break;
				case 40:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_027b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 7;
					}
					else
					{
						num = 16;
					}
					break;
				case 3:
					value.Value = value2;
					goto IL_0326;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0300;
				case 44:
					value.Value = value2;
					goto IL_0531;
				case 15:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0220;
				case 54:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CompareTeamMemberNumericByVType)).OnAfterDeserialize();
						return;
					}
					IL_06a4:
					num = 21;
					break;
					IL_0300:
					num = 20;
					break;
					IL_027b:
					num = 18;
					break;
					IL_0193:
					num = 57;
					break;
					IL_0287:
					num = 5;
					break;
					IL_0220:
					num = 45;
					break;
					IL_0354:
					num = 15;
					break;
					IL_094b:
					num = 8;
					break;
					IL_0591:
					num = 58;
					break;
					IL_0557:
					num = 56;
					break;
					IL_04a4:
					num = 33;
					break;
					IL_0531:
					num = 51;
					break;
					IL_0326:
					num = 14;
					break;
					IL_08e2:
					num = 0;
					break;
					IL_0239:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 25);
						break;
					}
					goto IL_0300;
					IL_08ca:
					num = 27;
					break;
					IL_097d:
					num = 40;
					break;
				}
			}
		}
	}
}
