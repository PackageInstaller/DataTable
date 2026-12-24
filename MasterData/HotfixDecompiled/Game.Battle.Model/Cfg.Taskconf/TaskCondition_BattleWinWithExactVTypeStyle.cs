namespace Cfg.Taskconf
{
	public sealed class TaskCondition_BattleWinWithExactVTypeStyle : IMessage<TaskCondition_BattleWinWithExactVTypeStyle>, IMessage, IEquatable<TaskCondition_BattleWinWithExactVTypeStyle>, IDeepCloneable<TaskCondition_BattleWinWithExactVTypeStyle>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_BattleWinWithExactVTypeStyle> _parser = new MessageParser<TaskCondition_BattleWinWithExactVTypeStyle>(() => new TaskCondition_BattleWinWithExactVTypeStyle());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		public const int VtypeidFieldNumber = 2;

		private int vtypeid_;

		public const int StyleidFieldNumber = 3;

		private int styleid_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_BattleWinWithExactVTypeStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((-2060908889), (2060908989))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_BattleWinWithExactVTypeStyle.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Vtypeid
		{
			get
			{
				return vtypeid_;
			}
			set
			{
				vtypeid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Styleid
		{
			get
			{
				return styleid_;
			}
			set
			{
				styleid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleWinWithExactVTypeStyle()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleWinWithExactVTypeStyle(TaskCondition_BattleWinWithExactVTypeStyle other)
			: this()
		{
			cnt_ = other.cnt_;
			vtypeid_ = other.vtypeid_;
			styleid_ = other.styleid_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_BattleWinWithExactVTypeStyle Clone()
		{
			return new TaskCondition_BattleWinWithExactVTypeStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Equals((TaskCondition_BattleWinWithExactVTypeStyle)(other as TaskCondition_BattleWinWithExactVTypeStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_BattleWinWithExactVTypeStyle other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 9 : 5);
					break;
				case 1:
					num = ((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid != ((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Styleid) ? 6 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 9:
					num = ((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt != ((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Cnt) ? 4 : 3);
					break;
				case 3:
					num = ((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid != ((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Vtypeid) ? 8 : 1);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 ^= ((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt.GetHashCode();
					goto IL_00df;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a4;
				case 4:
					num2 ^= ((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid.GetHashCode();
					goto IL_011c;
				case 2:
					num2 ^= ((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid.GetHashCode();
					goto IL_00a4;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00df;
				case 0:
					{
						if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid != 0)
						{
							num = 4;
							continue;
						}
						goto IL_011c;
					}
					IL_00df:
					num = 1;
					continue;
					IL_011c:
					num = 5;
					continue;
					IL_00a4:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_225_default;
			__obf_state_225_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt));
				goto IL_00ed;
			__obf_state_225_0:
				if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid != 0)
				{
					goto __obf_state_225_1;
				}
				goto IL_0099;
			__obf_state_225_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_225_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid));
				goto IL_0099;
			__obf_state_225_3:
				if (_unknownFields != null)
				{
					goto __obf_state_225_6;
				}
				return;
			__obf_state_225_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid));
				goto IL_00d7;
			__obf_state_225_default:
				if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt != 0)
				{
					goto __obf_state_225_5;
				}
				goto IL_00ed;
			__obf_state_225_2:
				{
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid != 0)
					{
						goto __obf_state_225_4;
					}
					goto IL_00d7;
				}
			IL_00ed:
				goto __obf_state_225_0;
			IL_0099:
				goto __obf_state_225_2;
			IL_00d7:
				goto __obf_state_225_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid));
					goto IL_0031;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid));
					goto IL_00d6;
				case 1:
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d6;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e1;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt));
					goto IL_00e1;
				case 7:
					if (((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0031;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00d6:
					num = 7;
					continue;
					IL_00e1:
					num = 1;
					continue;
					IL_0031:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_BattleWinWithExactVTypeStyle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_226_default;
			__obf_state_226_3:
				((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid = (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Vtypeid);
				goto IL_002f;
			__obf_state_226_0:
				if (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Styleid != 0)
				{
					goto __obf_state_226_2;
				}
				goto IL_0047;
			__obf_state_226_4:
				((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt = (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Cnt);
				goto IL_0037;
			__obf_state_226_5:
				if (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Vtypeid != 0)
				{
					goto __obf_state_226_3;
				}
				goto IL_002f;
			__obf_state_226_2:
				((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid = (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Styleid);
				goto IL_0047;
			__obf_state_226_default:
				if (((TaskCondition_BattleWinWithExactVTypeStyle)(other)).Cnt != 0)
				{
					goto __obf_state_226_4;
				}
				goto IL_0037;
			__obf_state_226_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_226_6;
			IL_0037:
				goto __obf_state_226_5;
			IL_002f:
				goto __obf_state_226_0;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 4);
						continue;
					case 6:
						((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 6);
						continue;
					case 4:
						((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Styleid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)16) ? 1 : 3);
						continue;
					case 1:
						((TaskCondition_BattleWinWithExactVTypeStyle)(this)).Vtypeid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
