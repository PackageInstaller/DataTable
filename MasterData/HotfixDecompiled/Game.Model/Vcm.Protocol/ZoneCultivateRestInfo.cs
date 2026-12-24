namespace Vcm.Protocol
{
	public sealed class ZoneCultivateRestInfo : IMessage<ZoneCultivateRestInfo>, IMessage, IEquatable<ZoneCultivateRestInfo>, IDeepCloneable<ZoneCultivateRestInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateRestInfo> _parser = new MessageParser<ZoneCultivateRestInfo>(() => new ZoneCultivateRestInfo());

		private UnknownFieldSet _unknownFields;

		public const int RestIdFieldNumber = 1;

		private int restId_;

		public const int PressureFieldNumber = 2;

		private int pressure_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateRestInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateRestInfo.Descriptor;

		[DebuggerNonUserCode]
		public int RestId
		{
			get
			{
				return restId_;
			}
			set
			{
				restId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRestInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRestInfo(ZoneCultivateRestInfo other)
			: this()
		{
			restId_ = other.restId_;
			pressure_ = other.pressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRestInfo Clone()
		{
			return new ZoneCultivateRestInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateRestInfo)(this)).Equals((ZoneCultivateRestInfo)(other as ZoneCultivateRestInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateRestInfo other)
		{
			int num = ((other != null) ? 7 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneCultivateRestInfo)(this)).RestId != ((ZoneCultivateRestInfo)(other)).RestId) ? 5 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 7:
					num = ((other != this) ? 1 : 0);
					break;
				case 6:
					num = ((((ZoneCultivateRestInfo)(this)).Pressure != ((ZoneCultivateRestInfo)(other)).Pressure) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateRestInfo)(this)).RestId.GetHashCode()));
					goto IL_008a;
				case 3:
					num2 ^= ((ZoneCultivateRestInfo)(this)).Pressure.GetHashCode();
					goto IL_00da;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((ZoneCultivateRestInfo)(this)).Pressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00da;
				default:
					{
						num2 = 1;
						if (((ZoneCultivateRestInfo)(this)).RestId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_008a;
					}
					IL_008a:
					num = 4;
					continue;
					IL_00da:
					num = 5;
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
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateRestInfo)(this)).Pressure));
					break;
				case 1:
					if (((ZoneCultivateRestInfo)(this)).Pressure != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateRestInfo)(this)).RestId));
					goto IL_0029;
				default:
					{
						if (((ZoneCultivateRestInfo)(this)).RestId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					num = 1;
					continue;
				}
				num = 0;
			}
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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateRestInfo)(this)).Pressure))));
					goto IL_00ca;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateRestInfo)(this)).RestId));
					goto IL_0029;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneCultivateRestInfo)(this)).Pressure != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ca;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateRestInfo)(this)).RestId != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					num = 2;
					continue;
					IL_00ca:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateRestInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_623_default;
			__obf_state_623_3:
				((ZoneCultivateRestInfo)(this)).RestId = (((ZoneCultivateRestInfo)(other)).RestId);
				goto IL_0070;
			__obf_state_623_0:
				((ZoneCultivateRestInfo)(this)).Pressure = (((ZoneCultivateRestInfo)(other)).Pressure);
				goto IL_0048;
			__obf_state_623_4:
				if (((ZoneCultivateRestInfo)(other)).Pressure != 0)
				{
					goto __obf_state_623_0;
				}
				goto IL_0048;
			__obf_state_623_default:
				if (((ZoneCultivateRestInfo)(other)).RestId != 0)
				{
					goto __obf_state_623_3;
				}
				goto IL_0070;
			__obf_state_623_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0070:
				goto __obf_state_623_4;
			IL_0048:
				goto __obf_state_623_1;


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
					case 5:
						num = ((num2 == (uint)16) ? 0 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						((ZoneCultivateRestInfo)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneCultivateRestInfo)(this)).RestId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
