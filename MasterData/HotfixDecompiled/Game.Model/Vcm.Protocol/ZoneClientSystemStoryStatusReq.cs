namespace Vcm.Protocol
{
	public sealed class ZoneClientSystemStoryStatusReq : IMessage<ZoneClientSystemStoryStatusReq>, IMessage, IEquatable<ZoneClientSystemStoryStatusReq>, IDeepCloneable<ZoneClientSystemStoryStatusReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneClientSystemStoryStatusReq> _parser = new MessageParser<ZoneClientSystemStoryStatusReq>(() => new ZoneClientSystemStoryStatusReq());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int StatusFieldNumber = 2;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneClientSystemStoryStatusReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Add((211491680), (-211491641))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneClientSystemStoryStatusReq.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryStatusReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryStatusReq(ZoneClientSystemStoryStatusReq other)
			: this()
		{
			id_ = other.id_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneClientSystemStoryStatusReq Clone()
		{
			return new ZoneClientSystemStoryStatusReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneClientSystemStoryStatusReq)(this)).Equals((ZoneClientSystemStoryStatusReq)(other as ZoneClientSystemStoryStatusReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneClientSystemStoryStatusReq other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneClientSystemStoryStatusReq)(this)).Id != ((ZoneClientSystemStoryStatusReq)(other)).Id) ? 1 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((ZoneClientSystemStoryStatusReq)(this)).Status == ((ZoneClientSystemStoryStatusReq)(other)).Status) ? 3 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				case 3:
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
				case 2:
					if (((ZoneClientSystemStoryStatusReq)(this)).Status != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneClientSystemStoryStatusReq)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0064;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneClientSystemStoryStatusReq)(this)).Status.GetHashCode();
					goto IL_0074;
				case 4:
					num2 ^= ((ZoneClientSystemStoryStatusReq)(this)).Id.GetHashCode();
					goto IL_0064;
				case 0:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0074:
					num = 3;
					continue;
					IL_0064:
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
						goto __obf_state_547_default;
			__obf_state_547_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_547_1:
				if (_unknownFields != null)
				{
					goto __obf_state_547_2;
				}
				return;
			__obf_state_547_5:
				if (((ZoneClientSystemStoryStatusReq)(this)).Status != 0)
				{
					goto __obf_state_547_4;
				}
				goto IL_0026;
			__obf_state_547_default:
				if (((ZoneClientSystemStoryStatusReq)(this)).Id != 0)
				{
					goto __obf_state_547_3;
				}
				goto IL_002e;
			__obf_state_547_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientSystemStoryStatusReq)(this)).Status));
				goto IL_0026;
			__obf_state_547_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneClientSystemStoryStatusReq)(this)).Id));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_547_5;
			IL_0026:
				goto __obf_state_547_1;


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
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneClientSystemStoryStatusReq)(this)).Status));
					goto IL_00a7;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((ZoneClientSystemStoryStatusReq)(this)).Status != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a7;
				default:
					num2 = 0;
					if (((ZoneClientSystemStoryStatusReq)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0065;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneClientSystemStoryStatusReq)(this)).Id))));
					goto IL_0065;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00a7:
					num = 3;
					continue;
					IL_0065:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneClientSystemStoryStatusReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_548_default;
			__obf_state_548_1:
				((ZoneClientSystemStoryStatusReq)(this)).Id = (((ZoneClientSystemStoryStatusReq)(other)).Id);
				goto IL_0080;
			__obf_state_548_default:
				if (((ZoneClientSystemStoryStatusReq)(other)).Id != 0)
				{
					goto __obf_state_548_1;
				}
				goto IL_0080;
			__obf_state_548_0:
				if (((ZoneClientSystemStoryStatusReq)(other)).Status != 0)
				{
					goto __obf_state_548_4;
				}
				goto IL_0073;
			__obf_state_548_4:
				((ZoneClientSystemStoryStatusReq)(this)).Status = (((ZoneClientSystemStoryStatusReq)(other)).Status);
				goto IL_0073;
			__obf_state_548_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0073:
				goto __obf_state_548_2;
			IL_0080:
				goto __obf_state_548_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 4:
						((ZoneClientSystemStoryStatusReq)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneClientSystemStoryStatusReq)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
