namespace Cfg.Svrwhitelistconf
{
	public sealed class CSvrWhiteListOnlineConf : IMessage<CSvrWhiteListOnlineConf>, IMessage, IEquatable<CSvrWhiteListOnlineConf>, IDeepCloneable<CSvrWhiteListOnlineConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrWhiteListOnlineConf> _parser = new MessageParser<CSvrWhiteListOnlineConf>(() => new CSvrWhiteListOnlineConf());

		private UnknownFieldSet _unknownFields;

		public const int GopenIdFieldNumber = 1;

		private string gopenId_ = "";

		public const int CommentFieldNumber = 2;

		private string comment_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrWhiteListOnlineConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrWhiteListOnlineConf.Descriptor;

		[DebuggerNonUserCode]
		public string GopenId
		{
			get
			{
				return gopenId_;
			}
			set
			{
				gopenId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Comment
		{
			get
			{
				return comment_;
			}
			set
			{
				comment_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CSvrWhiteListOnlineConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrWhiteListOnlineConf(CSvrWhiteListOnlineConf other)
			: this()
		{
			gopenId_ = other.gopenId_;
			comment_ = other.comment_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrWhiteListOnlineConf Clone()
		{
			return new CSvrWhiteListOnlineConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrWhiteListOnlineConf)(this)).Equals((CSvrWhiteListOnlineConf)(other as CSvrWhiteListOnlineConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrWhiteListOnlineConf other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((CSvrWhiteListOnlineConf)(this)).Comment != ((CSvrWhiteListOnlineConf)(other)).Comment) ? 7 : 1);
					break;
				case 2:
					num = ((other == this) ? 3 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((CSvrWhiteListOnlineConf)(this)).GopenId != ((CSvrWhiteListOnlineConf)(other)).GopenId) ? 6 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CSvrWhiteListOnlineConf)(this)).Comment.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 4:
					num2 ^= ((CSvrWhiteListOnlineConf)(this)).Comment.GetHashCode();
					goto IL_0026;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CSvrWhiteListOnlineConf)(this)).GopenId.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((CSvrWhiteListOnlineConf)(this)).GopenId.GetHashCode()));
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
					IL_0026:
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
						goto __obf_state_380_default;
			__obf_state_380_3:
				if (((CSvrWhiteListOnlineConf)(this)).Comment.Length != 0)
				{
					goto __obf_state_380_4;
				}
				goto IL_00b2;
			__obf_state_380_2:
				if (_unknownFields != null)
				{
					goto __obf_state_380_5;
				}
				return;
			__obf_state_380_default:
				if (((CSvrWhiteListOnlineConf)(this)).GopenId.Length != 0)
				{
					goto __obf_state_380_0;
				}
				goto IL_0026;
			__obf_state_380_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrWhiteListOnlineConf)(this)).GopenId));
				goto IL_0026;
			__obf_state_380_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_380_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrWhiteListOnlineConf)(this)).Comment));
					goto IL_00b2;
				}
			IL_0026:
				goto __obf_state_380_3;
			IL_00b2:
				goto __obf_state_380_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrWhiteListOnlineConf)(this)).GopenId));
					goto IL_0063;
				case 4:
					if (((CSvrWhiteListOnlineConf)(this)).Comment.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b4;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrWhiteListOnlineConf)(this)).Comment));
					goto IL_00b4;
				default:
					num2 = 0;
					if (((CSvrWhiteListOnlineConf)(this)).GopenId.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00b4:
					num = 3;
					continue;
					IL_0063:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrWhiteListOnlineConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_381_default;
			__obf_state_381_2:
				((CSvrWhiteListOnlineConf)(this)).Comment = (string)(((CSvrWhiteListOnlineConf)(other)).Comment);
				goto IL_0027;
			__obf_state_381_4:
				if (((CSvrWhiteListOnlineConf)(other)).Comment.Length != 0)
				{
					goto __obf_state_381_2;
				}
				goto IL_0027;
			__obf_state_381_1:
				((CSvrWhiteListOnlineConf)(this)).GopenId = (string)(((CSvrWhiteListOnlineConf)(other)).GopenId);
				goto IL_009b;
			__obf_state_381_default:
				if (((CSvrWhiteListOnlineConf)(other)).GopenId.Length != 0)
				{
					goto __obf_state_381_1;
				}
				goto IL_009b;
			__obf_state_381_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_381_4;
			IL_0027:
				goto __obf_state_381_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)18) ? 1 : 3);
						continue;
					case 1:
						((CSvrWhiteListOnlineConf)(this)).Comment = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						((CSvrWhiteListOnlineConf)(this)).GopenId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 4 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
