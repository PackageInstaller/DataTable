namespace Cfg.Svrwhitelistconf
{
	public sealed class CSvrSvrWhiteListConf : IMessage<CSvrSvrWhiteListConf>, IMessage, IEquatable<CSvrSvrWhiteListConf>, IDeepCloneable<CSvrSvrWhiteListConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrSvrWhiteListConf> _parser = new MessageParser<CSvrSvrWhiteListConf>(() => new CSvrSvrWhiteListConf());

		private UnknownFieldSet _unknownFields;

		public const int GopenIdFieldNumber = 1;

		private string gopenId_ = "";

		public const int CommentFieldNumber = 2;

		private string comment_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrSvrWhiteListConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrSvrWhiteListConf.Descriptor;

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
		public CSvrSvrWhiteListConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrSvrWhiteListConf(CSvrSvrWhiteListConf other)
			: this()
		{
			gopenId_ = other.gopenId_;
			comment_ = other.comment_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrSvrWhiteListConf Clone()
		{
			return new CSvrSvrWhiteListConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrSvrWhiteListConf)(this)).Equals((CSvrSvrWhiteListConf)(other as CSvrSvrWhiteListConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrSvrWhiteListConf other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((CSvrSvrWhiteListConf)(this)).Comment != ((CSvrSvrWhiteListConf)(other)).Comment)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 6 : 7);
					break;
				case 7:
					num = ((!(((CSvrSvrWhiteListConf)(this)).GopenId != ((CSvrSvrWhiteListConf)(other)).GopenId)) ? 0 : 5);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((CSvrSvrWhiteListConf)(this)).Comment.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0078;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((CSvrSvrWhiteListConf)(this)).GopenId.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CSvrSvrWhiteListConf)(this)).GopenId.GetHashCode()));
					goto IL_0026;
				case 5:
					{
						num2 ^= ((CSvrSvrWhiteListConf)(this)).Comment.GetHashCode();
						goto IL_0078;
					}
					IL_0026:
					num = 4;
					continue;
					IL_0078:
					num = 3;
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
						goto __obf_state_378_default;
			__obf_state_378_0:
				if (_unknownFields != null)
				{
					goto __obf_state_378_5;
				}
				return;
			__obf_state_378_3:
				if (((CSvrSvrWhiteListConf)(this)).Comment.Length != 0)
				{
					goto __obf_state_378_2;
				}
				goto IL_007b;
			__obf_state_378_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_378_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrSvrWhiteListConf)(this)).GopenId));
				goto IL_0039;
			__obf_state_378_default:
				if (((CSvrSvrWhiteListConf)(this)).GopenId.Length != 0)
				{
					goto __obf_state_378_4;
				}
				goto IL_0039;
			__obf_state_378_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrSvrWhiteListConf)(this)).Comment));
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_378_0;
			IL_0039:
				goto __obf_state_378_3;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrSvrWhiteListConf)(this)).Comment));
					goto IL_0086;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CSvrSvrWhiteListConf)(this)).GopenId.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0091;
				case 3:
					if (((CSvrSvrWhiteListConf)(this)).Comment.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0086;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrSvrWhiteListConf)(this)).GopenId))))));
						goto IL_0091;
					}
					IL_0086:
					num = 1;
					continue;
					IL_0091:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrSvrWhiteListConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_379_default;
			__obf_state_379_0:
				if (((CSvrSvrWhiteListConf)(other)).Comment.Length != 0)
				{
					goto __obf_state_379_4;
				}
				goto IL_0079;
			__obf_state_379_2:
				((CSvrSvrWhiteListConf)(this)).GopenId = (string)(((CSvrSvrWhiteListConf)(other)).GopenId);
				goto IL_00a5;
			__obf_state_379_default:
				if (((CSvrSvrWhiteListConf)(other)).GopenId.Length != 0)
				{
					goto __obf_state_379_2;
				}
				goto IL_00a5;
			__obf_state_379_4:
				((CSvrSvrWhiteListConf)(this)).Comment = (string)(((CSvrSvrWhiteListConf)(other)).Comment);
				goto IL_0079;
			__obf_state_379_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_379_3;
			IL_00a5:
				goto __obf_state_379_0;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 == (uint)18) ? 5 : 4);
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						((CSvrSvrWhiteListConf)(this)).GopenId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						((CSvrSvrWhiteListConf)(this)).Comment = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
