namespace Vcm.Protocol
{
	public sealed class ZoneActRunCmdReq : IMessage<ZoneActRunCmdReq>, IMessage, IEquatable<ZoneActRunCmdReq>, IDeepCloneable<ZoneActRunCmdReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActRunCmdReq> _parser = new MessageParser<ZoneActRunCmdReq>(() => new ZoneActRunCmdReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int CmdIdFieldNumber = 2;

		private int cmdId_;

		public const int CmdInputFieldNumber = 3;

		private ZoneActRunCmdInput cmdInput_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActRunCmdReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActRunCmdReq.Descriptor;

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CmdId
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
		public ZoneActRunCmdInput CmdInput
		{
			get
			{
				return cmdInput_;
			}
			set
			{
				cmdInput_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdReq(ZoneActRunCmdReq other)
		{
			int num = 1;
			ZoneActRunCmdReq zoneActRunCmdReq3 = default;
			ZoneActRunCmdReq zoneActRunCmdReq = default;
			object obj = default;
			while (true)
			{
				ZoneActRunCmdReq zoneActRunCmdReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneActRunCmdReq2 = zoneActRunCmdReq3;
					obj2 = null;
					goto IL_0078;
				case 0:
					zoneActRunCmdReq2 = zoneActRunCmdReq3;
					obj2 = ((ZoneActRunCmdInput)(other.cmdInput_)).Clone();
					goto IL_0078;
				case 2:
					{
						zoneActRunCmdReq.cmdInput_ = (ZoneActRunCmdInput)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					obj = obj2;
					zoneActRunCmdReq = zoneActRunCmdReq2;
					num = 2;
					continue;
				}
				this..ctor();
				actId_ = other.actId_;
				cmdId_ = other.cmdId_;
				if (other.cmdInput_ == null)
				{
					zoneActRunCmdReq3 = this;
					num = 3;
				}
				else
				{
					zoneActRunCmdReq3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActRunCmdReq Clone()
		{
			return new ZoneActRunCmdReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActRunCmdReq)(this)).Equals((ZoneActRunCmdReq)(other as ZoneActRunCmdReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActRunCmdReq other)
		{
			int num = ((other == null) ? 3 : 9);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((other != this) ? 6 : 5);
					break;
				case 6:
					num = ((((ZoneActRunCmdReq)(this)).ActId != ((ZoneActRunCmdReq)(other)).ActId) ? 1 : 7);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneActRunCmdReq)(this)).CmdId == ((ZoneActRunCmdReq)(other)).CmdId) ? 2 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((ZoneActRunCmdReq)(this)).CmdInput, ((ZoneActRunCmdReq)(other)).CmdInput) ? 8 : 4);
					break;
				case 8:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					if (((ZoneActRunCmdReq)(this)).CmdId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0078;
				case 6:
					num2 ^= ((ZoneActRunCmdReq)(this)).CmdId.GetHashCode();
					goto IL_0078;
				case 1:
					num2 ^= ((ZoneActRunCmdReq)(this)).ActId.GetHashCode();
					goto IL_0101;
				case 4:
					num2 ^= ((ZoneActRunCmdReq)(this)).CmdInput.GetHashCode();
					goto IL_0117;
				case 0:
					if (cmdInput_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0117;
				default:
					num2 = 1;
					if (((ZoneActRunCmdReq)(this)).ActId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0101;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0078:
					num = 0;
					continue;
					IL_0117:
					num = 3;
					continue;
					IL_0101:
					num = 2;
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
						goto __obf_state_347_default;
			__obf_state_347_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_347_default:
				if (((ZoneActRunCmdReq)(this)).ActId != 0)
				{
					goto __obf_state_347_1;
				}
				goto IL_0056;
			__obf_state_347_3:
				if (_unknownFields != null)
				{
					goto __obf_state_347_7;
				}
				return;
			__obf_state_347_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActRunCmdReq)(this)).ActId));
				goto IL_0056;
			__obf_state_347_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActRunCmdReq)(this)).CmdInput));
				goto IL_0141;
			__obf_state_347_2:
				if (cmdInput_ != null)
				{
					goto __obf_state_347_4;
				}
				goto IL_0141;
			__obf_state_347_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActRunCmdReq)(this)).CmdId));
				goto IL_012b;
			__obf_state_347_0:
				{
					if (((ZoneActRunCmdReq)(this)).CmdId != 0)
					{
						goto __obf_state_347_6;
					}
					goto IL_012b;
				}
			IL_012b:
				goto __obf_state_347_2;
			IL_0141:
				goto __obf_state_347_3;
			IL_0056:
				goto __obf_state_347_0;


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
				case 1:
					if (((ZoneActRunCmdReq)(this)).CmdId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fa;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneActRunCmdReq)(this)).ActId))));
					goto IL_0031;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActRunCmdReq)(this)).CmdInput));
					goto IL_0138;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (cmdInput_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0138;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActRunCmdReq)(this)).CmdId));
					goto IL_00fa;
				default:
					{
						num2 = 0;
						if (((ZoneActRunCmdReq)(this)).ActId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					continue;
					IL_00fa:
					num = 2;
					continue;
					IL_0138:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActRunCmdReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_348_default;
			__obf_state_348_0:
				((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(this)).CmdInput)).MergeFrom((ZoneActRunCmdInput)(((ZoneActRunCmdReq)(other)).CmdInput));
				goto IL_004a;
			__obf_state_348_5:
				((ZoneActRunCmdReq)(this)).CmdInput = (ZoneActRunCmdInput)(new ZoneActRunCmdInput());
				goto IL_00bf;
			__obf_state_348_8:
				((ZoneActRunCmdReq)(this)).ActId = (((ZoneActRunCmdReq)(other)).ActId);
				goto IL_00d5;
			__obf_state_348_3:
				if (other.cmdInput_ != null)
				{
					goto __obf_state_348_2;
				}
				goto IL_004a;
			__obf_state_348_2:
				if (cmdInput_ == null)
				{
					goto __obf_state_348_5;
				}
				goto IL_00bf;
			__obf_state_348_6:
				if (((ZoneActRunCmdReq)(other)).CmdId != 0)
				{
					goto __obf_state_348_1;
				}
				goto IL_009f;
			__obf_state_348_1:
				((ZoneActRunCmdReq)(this)).CmdId = (((ZoneActRunCmdReq)(other)).CmdId);
				goto IL_009f;
			__obf_state_348_default:
				if (((ZoneActRunCmdReq)(other)).ActId != 0)
				{
					goto __obf_state_348_8;
				}
				goto IL_00d5;
			__obf_state_348_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bf:
				goto __obf_state_348_0;
			IL_009f:
				goto __obf_state_348_3;
			IL_004a:
				goto __obf_state_348_4;
			IL_00d5:
				goto __obf_state_348_6;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ZoneActRunCmdReq)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActRunCmdReq)(this)).CmdInput));
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 0:
						((ZoneActRunCmdReq)(this)).CmdId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneActRunCmdReq)(this)).CmdInput = (ZoneActRunCmdInput)(new ZoneActRunCmdInput());
						goto IL_00ad;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						if (cmdInput_ == null)
						{
							num = 8;
							continue;
						}
						goto IL_00ad;
					case 4:
						num = ((num2 == (uint)16) ? 0 : 6);
						continue;
					case 6:
						{
							num = ((num2 != (uint)(26)) ? 2 : 7);
							continue;
						}
						IL_00ad:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
