namespace Vcm.Protocol
{
	public sealed class StreamerStatus : IMessage<StreamerStatus>, IMessage, IEquatable<StreamerStatus>, IDeepCloneable<StreamerStatus>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<StreamerStatus> _parser = new MessageParser<StreamerStatus>(() => new StreamerStatus());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int LiveStatusFieldNumber = 2;

		private bool liveStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<StreamerStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StreamerStatus.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool LiveStatus
		{
			get
			{
				return liveStatus_;
			}
			set
			{
				liveStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StreamerStatus()
		{
		}

		[DebuggerNonUserCode]
		public StreamerStatus(StreamerStatus other)
			: this()
		{
			ipId_ = other.ipId_;
			liveStatus_ = other.liveStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StreamerStatus Clone()
		{
			return new StreamerStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StreamerStatus)(this)).Equals((StreamerStatus)(other as StreamerStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(StreamerStatus other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((StreamerStatus)(this)).LiveStatus != ((StreamerStatus)(other)).LiveStatus) ? 5 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((StreamerStatus)(this)).IpId != ((StreamerStatus)(other)).IpId) ? 6 : 1);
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((StreamerStatus)(this)).LiveStatus.GetHashCode()));
					goto IL_0047;
				case 2:
					if (((StreamerStatus)(this)).LiveStatus)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((StreamerStatus)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00db;
				case 4:
					num2 = ExprUtility.Xor((num2), (((StreamerStatus)(this)).IpId.GetHashCode()));
					goto IL_00db;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0047:
					num = 3;
					continue;
					IL_00db:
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
						goto __obf_state_1021_default;
			__obf_state_1021_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((StreamerStatus)(this)).LiveStatus ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004e;
			__obf_state_1021_5:
				if (((StreamerStatus)(this)).LiveStatus)
				{
					goto __obf_state_1021_1;
				}
				goto IL_004e;
			__obf_state_1021_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1021_default:
				if (((StreamerStatus)(this)).IpId != 0)
				{
					goto __obf_state_1021_3;
				}
				goto IL_008f;
			__obf_state_1021_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StreamerStatus)(this)).IpId));
				goto IL_008f;
			__obf_state_1021_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1021_0;
					}
					return;
				}
			IL_004e:
				goto __obf_state_1021_2;
			IL_008f:
				goto __obf_state_1021_5;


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
				default:
					num2 = 0;
					if (((StreamerStatus)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StreamerStatus)(this)).IpId))));
					goto IL_0026;
				case 4:
					if (((StreamerStatus)(this)).LiveStatus)
					{
						num = 2;
						continue;
					}
					goto IL_00a8;
				case 2:
					num2 += 2;
					goto IL_00a8;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00a8:
					num = 1;
					continue;
					IL_0026:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StreamerStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1022_default;
			__obf_state_1022_0:
				if (((StreamerStatus)(other)).LiveStatus)
				{
					goto __obf_state_1022_3;
				}
				goto IL_0068;
			__obf_state_1022_2:
				((StreamerStatus)(this)).IpId = (((StreamerStatus)(other)).IpId);
				goto IL_002c;
			__obf_state_1022_default:
				if (((StreamerStatus)(other)).IpId != 0)
				{
					goto __obf_state_1022_2;
				}
				goto IL_002c;
			__obf_state_1022_3:
				((StreamerStatus)(this)).LiveStatus = ((((StreamerStatus)(other)).LiveStatus ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0068;
			__obf_state_1022_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0068:
				goto __obf_state_1022_1;
			IL_002c:
				goto __obf_state_1022_0;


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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 0:
						((StreamerStatus)(this)).LiveStatus = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 0 : 2);
						continue;
					case 3:
						((StreamerStatus)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
