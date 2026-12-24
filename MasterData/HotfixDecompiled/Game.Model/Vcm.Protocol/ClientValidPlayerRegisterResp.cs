namespace Vcm.Protocol
{
	public sealed class ClientValidPlayerRegisterResp : IMessage<ClientValidPlayerRegisterResp>, IMessage, IEquatable<ClientValidPlayerRegisterResp>, IDeepCloneable<ClientValidPlayerRegisterResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ClientValidPlayerRegisterResp> _parser = new MessageParser<ClientValidPlayerRegisterResp>(() => new ClientValidPlayerRegisterResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CmdIdFieldNumber = 2;

		private uint cmdId_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidPlayerRegisterResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[ExprUtility.Add((1343776737), (-1343776723))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidPlayerRegisterResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint CmdId
		{
			get
			{
				return cmdId_;
			}
			set
			{
				cmdId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterResp()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterResp(ClientValidPlayerRegisterResp other)
		{
			int num = 1;
			ClientValidPlayerRegisterResp clientValidPlayerRegisterResp3 = default;
			ClientValidPlayerRegisterResp clientValidPlayerRegisterResp = default;
			object obj = default;
			while (true)
			{
				ClientValidPlayerRegisterResp clientValidPlayerRegisterResp2;
				object obj2;
				switch (num)
				{
				case 0:
					clientValidPlayerRegisterResp2 = clientValidPlayerRegisterResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					clientValidPlayerRegisterResp2 = clientValidPlayerRegisterResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						clientValidPlayerRegisterResp.retInfo_ = (RetInfo)obj;
						cmdId_ = other.cmdId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					clientValidPlayerRegisterResp = clientValidPlayerRegisterResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					clientValidPlayerRegisterResp3 = this;
					num = 0;
				}
				else
				{
					clientValidPlayerRegisterResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ClientValidPlayerRegisterResp Clone()
		{
			return new ClientValidPlayerRegisterResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidPlayerRegisterResp)(this)).Equals((ClientValidPlayerRegisterResp)(other as ClientValidPlayerRegisterResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidPlayerRegisterResp other)
		{
			int num = ((other == null) ? 0 : 7);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 4 : 1);
					break;
				case 2:
					num = ((((ClientValidPlayerRegisterResp)(this)).CmdId == ((ClientValidPlayerRegisterResp)(other)).CmdId) ? 3 : 6);
					break;
				case 4:
					num = (object.Equals(((ClientValidPlayerRegisterResp)(this)).RetInfo, ((ClientValidPlayerRegisterResp)(other)).RetInfo) ? 2 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((ClientValidPlayerRegisterResp)(this)).RetInfo.GetHashCode();
					goto IL_00cc;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00cc;
				case 3:
					num2 ^= ((ClientValidPlayerRegisterResp)(this)).CmdId.GetHashCode();
					goto IL_004e;
				case 5:
					if (((ClientValidPlayerRegisterResp)(this)).CmdId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_004e;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00cc:
					num = 5;
					continue;
					IL_004e:
					num = 1;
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
						goto __obf_state_36_default;
			__obf_state_36_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((ClientValidPlayerRegisterResp)(this)).CmdId));
				goto IL_00dc;
			__obf_state_36_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_36_0:
				if (_unknownFields != null)
				{
					goto __obf_state_36_2;
				}
				return;
			__obf_state_36_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidPlayerRegisterResp)(this)).RetInfo));
				goto IL_007f;
			__obf_state_36_default:
				if (retInfo_ != null)
				{
					goto __obf_state_36_1;
				}
				goto IL_007f;
			__obf_state_36_5:
				{
					if (((ClientValidPlayerRegisterResp)(this)).CmdId != 0)
					{
						goto __obf_state_36_3;
					}
					goto IL_00dc;
				}
			IL_007f:
				goto __obf_state_36_5;
			IL_00dc:
				goto __obf_state_36_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidPlayerRegisterResp)(this)).RetInfo))));
					goto IL_0117;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt32Size((((ClientValidPlayerRegisterResp)(this)).CmdId))));
					goto IL_00cc;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((ClientValidPlayerRegisterResp)(this)).CmdId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00cc;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0117;
					}
					IL_00cc:
					num = 0;
					continue;
					IL_0117:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidPlayerRegisterResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_37_default;
			__obf_state_37_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_37_4;
				}
				goto IL_00a6;
			__obf_state_37_0:
				if (((ClientValidPlayerRegisterResp)(other)).CmdId != 0)
				{
					goto __obf_state_37_1;
				}
				goto IL_00c3;
			__obf_state_37_4:
				if (retInfo_ == null)
				{
					goto __obf_state_37_2;
				}
				goto IL_0050;
			__obf_state_37_3:
				((RetInfo)(((ClientValidPlayerRegisterResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ClientValidPlayerRegisterResp)(other)).RetInfo));
				goto IL_00a6;
			__obf_state_37_2:
				((ClientValidPlayerRegisterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0050;
			__obf_state_37_1:
				((ClientValidPlayerRegisterResp)(this)).CmdId = (((ClientValidPlayerRegisterResp)(other)).CmdId);
				goto IL_00c3;
			__obf_state_37_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_37_3;
			IL_00a6:
				goto __obf_state_37_0;
			IL_00c3:
				goto __obf_state_37_5;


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
					case 3:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00c9;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 7);
						continue;
					case 5:
						((ClientValidPlayerRegisterResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00c9;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidPlayerRegisterResp)(this)).RetInfo));
						break;
					case 7:
						num = ((num2 != (uint)16) ? 1 : 6);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 6:
						{
							((ClientValidPlayerRegisterResp)(this)).CmdId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
							break;
						}
						IL_00c9:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
