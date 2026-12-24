namespace Vcm.Protocol
{
	public sealed class ClientValidHeartBeatResp : IMessage<ClientValidHeartBeatResp>, IMessage, IEquatable<ClientValidHeartBeatResp>, IDeepCloneable<ClientValidHeartBeatResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ClientValidHeartBeatResp> _parser = new MessageParser<ClientValidHeartBeatResp>(() => new ClientValidHeartBeatResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SeqFieldNumber = 2;

		private ulong seq_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientValidHeartBeatResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientValidHeartBeatResp.Descriptor;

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
		public ulong Seq
		{
			get
			{
				return seq_;
			}
			set
			{
				seq_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatResp()
		{
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatResp(ClientValidHeartBeatResp other)
		{
			int num = 2;
			ClientValidHeartBeatResp clientValidHeartBeatResp3 = default;
			ClientValidHeartBeatResp clientValidHeartBeatResp = default;
			object obj = default;
			while (true)
			{
				ClientValidHeartBeatResp clientValidHeartBeatResp2;
				object obj2;
				switch (num)
				{
				case 3:
					clientValidHeartBeatResp2 = clientValidHeartBeatResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					clientValidHeartBeatResp2 = clientValidHeartBeatResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						clientValidHeartBeatResp.retInfo_ = (RetInfo)obj;
						seq_ = other.seq_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					clientValidHeartBeatResp = clientValidHeartBeatResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					clientValidHeartBeatResp3 = this;
					num = 1;
				}
				else
				{
					clientValidHeartBeatResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ClientValidHeartBeatResp Clone()
		{
			return new ClientValidHeartBeatResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientValidHeartBeatResp)(this)).Equals((ClientValidHeartBeatResp)(other as ClientValidHeartBeatResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientValidHeartBeatResp other)
		{
			int num = ((other == null) ? 6 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ClientValidHeartBeatResp)(this)).Seq == ((ClientValidHeartBeatResp)(other)).Seq) ? 3 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 4:
					num = ((!object.Equals(((ClientValidHeartBeatResp)(this)).RetInfo, ((ClientValidHeartBeatResp)(other)).RetInfo)) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 4 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= ((ClientValidHeartBeatResp)(this)).Seq.GetHashCode();
					goto IL_00ba;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ClientValidHeartBeatResp)(this)).RetInfo.GetHashCode()));
					goto IL_003e;
				case 5:
					if (((ClientValidHeartBeatResp)(this)).Seq != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_00ba;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_003e:
					num = 5;
					continue;
					IL_00ba:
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
						goto __obf_state_32_default;
			__obf_state_32_0:
				if (_unknownFields != null)
				{
					goto __obf_state_32_4;
				}
				return;
			__obf_state_32_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_32_2:
				if (((ClientValidHeartBeatResp)(this)).Seq != 0L)
				{
					goto __obf_state_32_1;
				}
				goto IL_00db;
			__obf_state_32_default:
				if (retInfo_ != null)
				{
					goto __obf_state_32_3;
				}
				goto IL_00d0;
			__obf_state_32_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientValidHeartBeatResp)(this)).RetInfo));
				goto IL_00d0;
			__obf_state_32_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ClientValidHeartBeatResp)(this)).Seq));
					goto IL_00db;
				}
			IL_00d0:
				goto __obf_state_32_2;
			IL_00db:
				goto __obf_state_32_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientValidHeartBeatResp)(this)).RetInfo))));
					goto IL_00b0;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((ClientValidHeartBeatResp)(this)).Seq));
					goto IL_00a5;
				case 1:
					if (((ClientValidHeartBeatResp)(this)).Seq != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00a5;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00b0:
					num = 1;
					continue;
					IL_00a5:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientValidHeartBeatResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_33_default;
			__obf_state_33_6:
				if (((ClientValidHeartBeatResp)(other)).Seq != 0L)
				{
					goto __obf_state_33_0;
				}
				goto IL_007b;
			__obf_state_33_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_33_1;
				}
				goto IL_0073;
			__obf_state_33_0:
				((ClientValidHeartBeatResp)(this)).Seq = (((ClientValidHeartBeatResp)(other)).Seq);
				goto IL_007b;
			__obf_state_33_3:
				((ClientValidHeartBeatResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00aa;
			__obf_state_33_1:
				if (retInfo_ == null)
				{
					goto __obf_state_33_3;
				}
				goto IL_00aa;
			__obf_state_33_5:
				((RetInfo)(((ClientValidHeartBeatResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ClientValidHeartBeatResp)(other)).RetInfo));
				goto IL_0073;
			__obf_state_33_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00aa:
				goto __obf_state_33_5;
			IL_007b:
				goto __obf_state_33_4;
			IL_0073:
				goto __obf_state_33_6;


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
					default:
						num = ((num2 == (uint)(10)) ? 7 : 6);
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 1 : 3);
						continue;
					case 2:
						((ClientValidHeartBeatResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ca;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						((ClientValidHeartBeatResp)(this)).Seq = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientValidHeartBeatResp)(this)).RetInfo));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						{
							if (retInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_00ca;
						}
						IL_00ca:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
