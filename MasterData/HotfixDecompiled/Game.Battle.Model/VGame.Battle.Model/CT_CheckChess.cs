namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/条件")]
	[GraphType(EGraphType.Chess)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckChess : ConditionTask, IMemoryPackable<CT_CheckChess>, IMemoryPackFormatterRegister
	{
		public enum CheckTagType
		{
			AnyMatch,
			AllMatch,
			NotCheck
		}

		[Preserve]
		private sealed class CT_CheckChessFormatter : MemoryPackFormatter<CT_CheckChess>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChess value)
			{
				CT_CheckChess.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckChess value)
			{
				CT_CheckChess.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("tm")]
		[MemoryPackOrder(0)]
		public CheckTagType tagMatch;

		[fsSerializeAs("t")]
		[MemoryPackOrder(1)]
		public List<cfg.Board.EChessTag> tags;

		[fsSerializeAs("ct")]
		[MemoryPackOrder(2)]
		public bool checkType;

		[fsSerializeAs("tp")]
		[MemoryPackOrder(3)]
		public cfg.Board.ECellType type;

		static CT_CheckChess()
		{
			CT_CheckChess.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2376_default;
			__obf_state_2376_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellType>)(new UnmanagedFormatter<cfg.Board.ECellType>()));
				return;
			__obf_state_2376_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckChess>)(new CT_CheckChessFormatter()));
				goto IL_013d;
			__obf_state_2376_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckChess>())
				{
					goto __obf_state_2376_7;
				}
				goto IL_013d;
			__obf_state_2376_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTag>)(new UnmanagedFormatter<cfg.Board.EChessTag>()));
				goto IL_0148;
			__obf_state_2376_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.Board.EChessTag>>())
				{
					goto __obf_state_2376_10;
				}
				goto IL_00f4;
			__obf_state_2376_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckChess[]>)(new ArrayFormatter<CT_CheckChess>()));
				goto IL_00e9;
			__obf_state_2376_11:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTag>())
				{
					goto __obf_state_2376_8;
				}
				goto IL_0148;
			__obf_state_2376_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellType>())
				{
					goto __obf_state_2376_3;
				}
				return;
			__obf_state_2376_9:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckChess[]>())
				{
					goto __obf_state_2376_5;
				}
				goto IL_00e9;
			__obf_state_2376_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckChess.CheckTagType>())
				{
					goto __obf_state_2376_0;
				}
				goto IL_0046;
			__obf_state_2376_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.Board.EChessTag>>)(new ListFormatter<cfg.Board.EChessTag>()));
				goto IL_00f4;
			__obf_state_2376_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckChess.CheckTagType>)(new UnmanagedFormatter<CheckTagType>()));
					goto IL_0046;
				}
			IL_0148:
				goto __obf_state_2376_1;
			IL_0046:
				goto __obf_state_2376_4;
			IL_00e9:
				goto __obf_state_2376_2;
			IL_013d:
				goto __obf_state_2376_9;
			IL_00f4:
				goto __obf_state_2376_11;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckChess? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.tagMatch);
			writer.WriteValue(in value.tags);
			writer.WriteUnmanaged(in value.checkType, in value.type);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckChess? value)
		{
			int num = 7;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool flag = default;
			bool invert = default;
			bool isUserDisabled = default;
			CheckTagType checkTagType = default;
			List<cfg.Board.EChessTag> list = default;
			cfg.Board.ECellType eCellType = default;
			CT_CheckChess cT_CheckChess = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					b2 = (byte)num2;
					num = ((b != b2) ? 16 : 25);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_0762;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0762;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckChess)), ((b2)), ((b)));
					goto IL_0646;
				case 33:
					value.Invert = invert;
					goto IL_07d6;
				case 13:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0307;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkTagType = value.tagMatch;
					list = value.tags;
					flag = value.checkType;
					eCellType = value.type;
					goto IL_042f;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0762;
				case 26:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0403;
				case 31:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					checkTagType = value.tagMatch;
					list = value.tags;
					flag = value.checkType;
					eCellType = value.type;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CT_CheckChess.CheckTagType>(out checkTagType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellType>(out eCellType);
					goto IL_079d;
				case 10:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0646;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 43;
					}
					else
					{
						num = 20;
					}
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CT_CheckChess.CheckTagType>(out checkTagType);
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0762;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0762;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CT_CheckChess.CheckTagType>(out checkTagType);
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0762;
				case 1:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0646;
				case 16:
					num = ((b <= b2) ? 18 : 17);
					break;
				case 19:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_03d8;
				case 38:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_038e;
				case 2:
					value.Invert = invert;
					goto IL_045a;
				case 18:
					num = ((value == null) ? 49 : 4);
					break;
				case 40:
					value = new CT_CheckChess();
					num = ((!MemoryPackSerializer.release) ? 13 : 24);
					break;
				case 50:
					value.tagMatch = checkTagType;
					goto IL_03d8;
				case 20:
					value = null;
					goto IL_0646;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellType>(out eCellType);
					if (b != 6)
					{
					}
					goto IL_0762;
				case 22:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_03a7;
				case 46:
					value.tags = list;
					goto IL_03a7;
				case 11:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0376;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0762;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0307;
				case 37:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_045a;
				case 39:
					if (value != null)
					{
						goto IL_079d;
					}
					goto IL_084d;
				case 23:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_07d6;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.tagMatch = checkTagType;
					value.tags = list;
					value.checkType = flag;
					value.type = eCellType;
					goto IL_0646;
				case 3:
					value.tagMatch = checkTagType;
					goto IL_0403;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0762;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_0762;
				case 21:
					value.type = eCellType;
					goto IL_0646;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0762;
				case 49:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					checkTagType = (CheckTagType)ExprUtility.Multiply((-1691519837), (0));
					list = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eCellType = (cfg.Board.ECellType)(0);
					goto IL_042f;
				case 48:
					value.tags = list;
					goto IL_0376;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, CT_CheckChess.CheckTagType>(out isUserDisabled, out invert, out checkTagType);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.Board.EChessTag>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.Board.ECellType>(out flag, out eCellType);
					goto IL_084d;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellType>(out eCellType);
					_ = 6;
					goto IL_0762;
				case 28:
					value.type = eCellType;
					goto IL_0646;
				case 24:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0225;
				case 30:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0699;
				case 52:
				{
					CT_CheckChess? obj = value;
					if (obj == null)
					{
						cT_CheckChess = obj;
						num = 35;
					}
					else
					{
						cT_CheckChess = obj;
						num = 8;
					}
					break;
				}
				case 14:
					value.checkType = flag;
					goto IL_0699;
				case 25:
					num = ((value == null) ? 29 : 31);
					break;
				case 0:
					value.checkType = flag;
					goto IL_038e;
				case 44:
					value._isUserDisabled = isUserDisabled;
					goto IL_0225;
				case 35:
					return;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckChess)).OnAfterDeserialize();
						return;
					}
					IL_042f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 51);
						break;
					}
					goto IL_0762;
					IL_0699:
					num = 10;
					break;
					IL_0225:
					num = 37;
					break;
					IL_0762:
					num = 39;
					break;
					IL_084d:
					num = 40;
					break;
					IL_0307:
					num = 23;
					break;
					IL_0376:
					num = 30;
					break;
					IL_03a7:
					num = 38;
					break;
					IL_07d6:
					num = 19;
					break;
					IL_079d:
					num = 6;
					break;
					IL_045a:
					num = 26;
					break;
					IL_038e:
					num = 1;
					break;
					IL_0403:
					num = 11;
					break;
					IL_03d8:
					num = 22;
					break;
					IL_0646:
					num = 52;
					break;
				}
			}
		}
	}
}
