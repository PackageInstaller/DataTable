namespace Vcm.Protocol
{
	public sealed class RetInfo : IMessage<RetInfo>, IMessage, IEquatable<RetInfo>, IDeepCloneable<RetInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RetInfo> _parser = new MessageParser<RetInfo>(() => new RetInfo());

		private UnknownFieldSet _unknownFields;

		public const int RetCodeFieldNumber = 1;

		private int retCode_;

		public const int RetMsgFieldNumber = 2;

		private string retMsg_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<RetInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RetInfo.Descriptor;

		[DebuggerNonUserCode]
		public int RetCode
		{
			get
			{
				return retCode_;
			}
			set
			{
				retCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string RetMsg
		{
			get
			{
				return retMsg_;
			}
			set
			{
				retMsg_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RetInfo()
		{
		}

		[DebuggerNonUserCode]
		public RetInfo(RetInfo other)
			: this()
		{
			retCode_ = other.retCode_;
			retMsg_ = other.retMsg_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RetInfo Clone()
		{
			return new RetInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RetInfo)(this)).Equals((RetInfo)(other as RetInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(RetInfo other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 6 : 0);
					break;
				case 7:
					num = ((!(((RetInfo)(this)).RetMsg != ((RetInfo)(other)).RetMsg)) ? 2 : 1);
					break;
				case 6:
					num = ((((RetInfo)(this)).RetCode != ((RetInfo)(other)).RetCode) ? 3 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((RetInfo)(this)).RetCode.GetHashCode();
					goto IL_006e;
				case 3:
					num2 = ExprUtility.Xor((num2), (((RetInfo)(this)).RetMsg.GetHashCode()));
					goto IL_00d6;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((RetInfo)(this)).RetCode != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					{
						if (((RetInfo)(this)).RetMsg.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00d6;
					}
					IL_00d6:
					num = 2;
					continue;
					IL_006e:
					num = 4;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RetInfo)(this)).RetCode != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RetInfo)(this)).RetCode));
					goto IL_0026;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					if (((RetInfo)(this)).RetMsg.Length != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((RetInfo)(this)).RetMsg));
					break;
				case 2:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_0026:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((RetInfo)(this)).RetMsg.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0067;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((RetInfo)(this)).RetCode != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RetInfo)(this)).RetCode))));
					goto IL_0026;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((RetInfo)(this)).RetMsg));
						goto IL_0067;
					}
					IL_0026:
					num = 5;
					continue;
					IL_0067:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RetInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_38_default;
			__obf_state_38_3:
				((RetInfo)(this)).RetCode = (((RetInfo)(other)).RetCode);
				goto IL_0055;
			__obf_state_38_4:
				((RetInfo)(this)).RetMsg = (string)(((RetInfo)(other)).RetMsg);
				goto IL_0065;
			__obf_state_38_default:
				if (((RetInfo)(other)).RetCode != 0)
				{
					goto __obf_state_38_3;
				}
				goto IL_0055;
			__obf_state_38_1:
				if (((RetInfo)(other)).RetMsg.Length != 0)
				{
					goto __obf_state_38_4;
				}
				goto IL_0065;
			__obf_state_38_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0055:
				goto __obf_state_38_1;
			IL_0065:
				goto __obf_state_38_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 3:
						num = ((num2 == (uint)18) ? 0 : 4);
						continue;
					case 5:
						((RetInfo)(this)).RetCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						((RetInfo)(this)).RetMsg = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
