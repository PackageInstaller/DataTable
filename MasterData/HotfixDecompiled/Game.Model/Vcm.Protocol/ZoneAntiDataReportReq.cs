namespace Vcm.Protocol
{
	public sealed class ZoneAntiDataReportReq : IMessage<ZoneAntiDataReportReq>, IMessage, IEquatable<ZoneAntiDataReportReq>, IDeepCloneable<ZoneAntiDataReportReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAntiDataReportReq> _parser = new MessageParser<ZoneAntiDataReportReq>(() => new ZoneAntiDataReportReq());

		private UnknownFieldSet _unknownFields;

		public const int AntiDataFieldNumber = 1;

		private string antiData_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAntiDataReportReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-913963586), (-913963637))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAntiDataReportReq.Descriptor;

		[DebuggerNonUserCode]
		public string AntiData
		{
			get
			{
				return antiData_;
			}
			set
			{
				antiData_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneAntiDataReportReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAntiDataReportReq(ZoneAntiDataReportReq other)
			: this()
		{
			antiData_ = other.antiData_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAntiDataReportReq Clone()
		{
			return new ZoneAntiDataReportReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAntiDataReportReq)(this)).Equals((ZoneAntiDataReportReq)(other as ZoneAntiDataReportReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAntiDataReportReq other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!(((ZoneAntiDataReportReq)(this)).AntiData != ((ZoneAntiDataReportReq)(other)).AntiData)) ? 5 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((ZoneAntiDataReportReq)(this)).AntiData.GetHashCode();
					goto IL_005c;
				default:
					num2 = 1;
					if (((ZoneAntiDataReportReq)(this)).AntiData.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005c;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_005c:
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
						goto __obf_state_571_default;
			__obf_state_571_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_571_default:
				if (((ZoneAntiDataReportReq)(this)).AntiData.Length != 0)
				{
					goto __obf_state_571_2;
				}
				goto IL_001e;
			__obf_state_571_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAntiDataReportReq)(this)).AntiData));
				goto IL_001e;
			__obf_state_571_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_571_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_571_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneAntiDataReportReq)(this)).AntiData))));
					goto IL_0090;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneAntiDataReportReq)(this)).AntiData.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0090;
					}
					IL_0090:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAntiDataReportReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_572_default;
			__obf_state_572_default:
				if (((ZoneAntiDataReportReq)(other)).AntiData.Length != 0)
				{
					goto __obf_state_572_1;
				}
				goto IL_005e;
			__obf_state_572_1:
				((ZoneAntiDataReportReq)(this)).AntiData = (string)(((ZoneAntiDataReportReq)(other)).AntiData);
				goto IL_005e;
			__obf_state_572_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_572_0;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((ZoneAntiDataReportReq)(this)).AntiData = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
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
