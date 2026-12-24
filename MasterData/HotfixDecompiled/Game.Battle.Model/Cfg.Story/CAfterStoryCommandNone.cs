namespace Cfg.Story
{
	public sealed class CAfterStoryCommandNone : IMessage<CAfterStoryCommandNone>, IMessage, IEquatable<CAfterStoryCommandNone>, IDeepCloneable<CAfterStoryCommandNone>, IBufferMessage
	{
		private static readonly MessageParser<CAfterStoryCommandNone> _parser = new MessageParser<CAfterStoryCommandNone>(() => new CAfterStoryCommandNone());

		private UnknownFieldSet _unknownFields;

		public const int Param1FieldNumber = 1;

		private int param1_;

		public const int Param2FieldNumber = 2;

		private int param2_;

		public const int Param3FieldNumber = 3;

		private int param3_;

		[DebuggerNonUserCode]
		public static MessageParser<CAfterStoryCommandNone> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Story.CAfterStoryCommandNone.Descriptor;

		[DebuggerNonUserCode]
		public int Param1
		{
			get
			{
				return param1_;
			}
			set
			{
				param1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Param2
		{
			get
			{
				return param2_;
			}
			set
			{
				param2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Param3
		{
			get
			{
				return param3_;
			}
			set
			{
				param3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandNone()
		{
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandNone(CAfterStoryCommandNone other)
			: this()
		{
			param1_ = other.param1_;
			param2_ = other.param2_;
			param3_ = other.param3_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAfterStoryCommandNone Clone()
		{
			return new CAfterStoryCommandNone(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Story.CAfterStoryCommandNone)(this)).Equals((Cfg.Story.CAfterStoryCommandNone)(other as CAfterStoryCommandNone));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAfterStoryCommandNone other)
		{
			int num = ((other == null) ? 8 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 == ((Cfg.Story.CAfterStoryCommandNone)(other)).Param3) ? 0 : 7);
					break;
				case 9:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 != ((Cfg.Story.CAfterStoryCommandNone)(other)).Param2) ? 5 : 1);
					break;
				case 6:
					num = ((((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 != ((Cfg.Story.CAfterStoryCommandNone)(other)).Param1) ? 2 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 9 : 6);
					break;
				case 0:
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
				case 0:
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Story.CAfterStoryCommandNone)(this)).Param2.GetHashCode();
					goto IL_006a;
				default:
					num2 = 1;
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00bb;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.CAfterStoryCommandNone)(this)).Param3.GetHashCode()));
					goto IL_0036;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Story.CAfterStoryCommandNone)(this)).Param1.GetHashCode()));
					goto IL_00bb;
				case 2:
					{
						if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0036;
					}
					IL_006a:
					num = 2;
					continue;
					IL_0036:
					num = 4;
					continue;
					IL_00bb:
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
						goto __obf_state_443_default;
			__obf_state_443_default:
				if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 != 0)
				{
					goto __obf_state_443_0;
				}
				goto IL_0117;
			__obf_state_443_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandNone)(this)).Param3));
				goto IL_010c;
			__obf_state_443_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandNone)(this)).Param1));
				goto IL_0117;
			__obf_state_443_1:
				if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 != 0)
				{
					goto __obf_state_443_5;
				}
				goto IL_00ab;
			__obf_state_443_2:
				if (_unknownFields != null)
				{
					goto __obf_state_443_3;
				}
				return;
			__obf_state_443_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Story.CAfterStoryCommandNone)(this)).Param2));
				goto IL_00ab;
			__obf_state_443_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_443_4:
				{
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 != 0)
					{
						goto __obf_state_443_6;
					}
					goto IL_010c;
				}
			IL_010c:
				goto __obf_state_443_2;
			IL_0117:
				goto __obf_state_443_1;
			IL_00ab:
				goto __obf_state_443_4;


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
				case 1:
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandNone)(this)).Param2))));
					goto IL_00ab;
				default:
					num2 = 0;
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00f0;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandNone)(this)).Param3))));
					goto IL_0165;
				case 7:
					if (((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0165;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Story.CAfterStoryCommandNone)(this)).Param1))));
					goto IL_00f0;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0165:
					num = 6;
					continue;
					IL_00ab:
					num = 7;
					continue;
					IL_00f0:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAfterStoryCommandNone other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_444_default;
			__obf_state_444_6:
				if (((Cfg.Story.CAfterStoryCommandNone)(other)).Param2 != 0)
				{
					goto __obf_state_444_0;
				}
				goto IL_00c1;
			__obf_state_444_5:
				((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 = (((Cfg.Story.CAfterStoryCommandNone)(other)).Param3);
				goto IL_00a7;
			__obf_state_444_4:
				((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 = (((Cfg.Story.CAfterStoryCommandNone)(other)).Param1);
				goto IL_00cc;
			__obf_state_444_0:
				((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 = (((Cfg.Story.CAfterStoryCommandNone)(other)).Param2);
				goto IL_00c1;
			__obf_state_444_default:
				if (((Cfg.Story.CAfterStoryCommandNone)(other)).Param1 != 0)
				{
					goto __obf_state_444_4;
				}
				goto IL_00cc;
			__obf_state_444_1:
				if (((Cfg.Story.CAfterStoryCommandNone)(other)).Param3 != 0)
				{
					goto __obf_state_444_5;
				}
				goto IL_00a7;
			__obf_state_444_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c1:
				goto __obf_state_444_1;
			IL_00cc:
				goto __obf_state_444_6;
			IL_00a7:
				goto __obf_state_444_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Story.CAfterStoryCommandNone)(this)).Param3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)16) ? 3 : 2);
						continue;
					case 3:
						num = ((num2 == (uint)(24)) ? 0 : 1);
						continue;
					case 2:
						((Cfg.Story.CAfterStoryCommandNone)(this)).Param2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 6:
						((Cfg.Story.CAfterStoryCommandNone)(this)).Param1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 6);
						continue;
					}
					break;
				}
			}
		}
	}
}
