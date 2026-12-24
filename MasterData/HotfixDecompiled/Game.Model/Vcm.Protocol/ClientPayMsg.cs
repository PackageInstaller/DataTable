namespace Vcm.Protocol
{
	public sealed class ClientPayMsg : IMessage<ClientPayMsg>, IMessage, IEquatable<ClientPayMsg>, IDeepCloneable<ClientPayMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientPayMsg> _parser = new MessageParser<ClientPayMsg>(() => new ClientPayMsg());

		private UnknownFieldSet _unknownFields;

		public const int AccessInfoFieldNumber = 1;

		private string accessInfo_ = "";

		public const int PayTokenFieldNumber = 2;

		private string payToken_ = "";

		public const int PfStrFieldNumber = 3;

		private string pfStr_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ClientPayMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientPayMsg.Descriptor;

		[DebuggerNonUserCode]
		public string AccessInfo
		{
			get
			{
				return accessInfo_;
			}
			set
			{
				accessInfo_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string PayToken
		{
			get
			{
				return payToken_;
			}
			set
			{
				payToken_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string PfStr
		{
			get
			{
				return pfStr_;
			}
			set
			{
				pfStr_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ClientPayMsg()
		{
		}

		[DebuggerNonUserCode]
		public ClientPayMsg(ClientPayMsg other)
			: this()
		{
			accessInfo_ = other.accessInfo_;
			payToken_ = other.payToken_;
			pfStr_ = other.pfStr_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ClientPayMsg Clone()
		{
			return new ClientPayMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientPayMsg)(this)).Equals((ClientPayMsg)(other as ClientPayMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientPayMsg other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 7:
					num = ((((ClientPayMsg)(this)).AccessInfo != ((ClientPayMsg)(other)).AccessInfo) ? 8 : 2);
					break;
				case 2:
					num = ((!(((ClientPayMsg)(this)).PayToken != ((ClientPayMsg)(other)).PayToken)) ? 9 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 3 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ClientPayMsg)(this)).PfStr != ((ClientPayMsg)(other)).PfStr) ? 5 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 6:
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
					num2 ^= ((ClientPayMsg)(this)).AccessInfo.GetHashCode();
					goto IL_00d4;
				case 0:
					if (((ClientPayMsg)(this)).PayToken.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ClientPayMsg)(this)).PayToken.GetHashCode()));
					goto IL_0082;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ClientPayMsg)(this)).PfStr.GetHashCode();
					goto IL_00c9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ClientPayMsg)(this)).AccessInfo.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00d4;
				case 4:
					{
						if (((ClientPayMsg)(this)).PfStr.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c9;
					}
					IL_00d4:
					num = 0;
					continue;
					IL_0082:
					num = 4;
					continue;
					IL_00c9:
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
						goto __obf_state_62_default;
			__obf_state_62_default:
				if (((ClientPayMsg)(this)).AccessInfo.Length != 0)
				{
					goto __obf_state_62_0;
				}
				goto IL_0058;
			__obf_state_62_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_62_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientPayMsg)(this)).AccessInfo));
				goto IL_0058;
			__obf_state_62_2:
				if (((ClientPayMsg)(this)).PayToken.Length != 0)
				{
					goto __obf_state_62_1;
				}
				goto IL_00e1;
			__obf_state_62_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientPayMsg)(this)).PayToken));
				goto IL_00e1;
			__obf_state_62_3:
				if (_unknownFields != null)
				{
					goto __obf_state_62_4;
				}
				return;
			__obf_state_62_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ClientPayMsg)(this)).PfStr));
				goto IL_00b5;
			__obf_state_62_6:
				{
					if (((ClientPayMsg)(this)).PfStr.Length != 0)
					{
						goto __obf_state_62_5;
					}
					goto IL_00b5;
				}
			IL_00b5:
				goto __obf_state_62_3;
			IL_0058:
				goto __obf_state_62_2;
			IL_00e1:
				goto __obf_state_62_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((ClientPayMsg)(this)).PayToken))))));
					goto IL_012a;
				case 7:
					if (((ClientPayMsg)(this)).PfStr.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bc;
				default:
					num2 = 0;
					if (((ClientPayMsg)(this)).AccessInfo.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0140;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ClientPayMsg)(this)).AccessInfo))));
					goto IL_0140;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ClientPayMsg)(this)).PfStr));
					goto IL_00bc;
				case 1:
					if (((ClientPayMsg)(this)).PayToken.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_012a;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_012a:
					num = 7;
					continue;
					IL_00bc:
					num = 4;
					continue;
					IL_0140:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientPayMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_63_default;
			__obf_state_63_default:
				if (((ClientPayMsg)(other)).AccessInfo.Length != 0)
				{
					goto __obf_state_63_2;
				}
				goto IL_0037;
			__obf_state_63_4:
				if (((ClientPayMsg)(other)).PfStr.Length != 0)
				{
					goto __obf_state_63_1;
				}
				goto IL_00dd;
			__obf_state_63_2:
				((ClientPayMsg)(this)).AccessInfo = (string)(((ClientPayMsg)(other)).AccessInfo);
				goto IL_0037;
			__obf_state_63_0:
				if (((ClientPayMsg)(other)).PayToken.Length != 0)
				{
					goto __obf_state_63_6;
				}
				goto IL_00a3;
			__obf_state_63_6:
				((ClientPayMsg)(this)).PayToken = (string)(((ClientPayMsg)(other)).PayToken);
				goto IL_00a3;
			__obf_state_63_1:
				((ClientPayMsg)(this)).PfStr = (string)(((ClientPayMsg)(other)).PfStr);
				goto IL_00dd;
			__obf_state_63_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a3:
				goto __obf_state_63_4;
			IL_0037:
				goto __obf_state_63_0;
			IL_00dd:
				goto __obf_state_63_3;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)18) ? 3 : 4);
						continue;
					case 1:
						((ClientPayMsg)(this)).AccessInfo = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 0 : 2);
						continue;
					case 0:
						((ClientPayMsg)(this)).PfStr = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 5);
						continue;
					case 4:
						((ClientPayMsg)(this)).PayToken = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
