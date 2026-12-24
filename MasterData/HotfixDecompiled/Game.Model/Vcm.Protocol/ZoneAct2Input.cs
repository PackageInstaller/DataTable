namespace Vcm.Protocol
{
	public sealed class ZoneAct2Input : IMessage<ZoneAct2Input>, IMessage, IEquatable<ZoneAct2Input>, IDeepCloneable<ZoneAct2Input>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2Input> _parser = new MessageParser<ZoneAct2Input>(() => new ZoneAct2Input());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int ClearTaskRedDotFieldNumber = 2;

		private int clearTaskRedDot_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2Input> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2Input.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ClearTaskRedDot
		{
			get
			{
				return clearTaskRedDot_;
			}
			set
			{
				clearTaskRedDot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Input()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct2Input(ZoneAct2Input other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			clearTaskRedDot_ = other.clearTaskRedDot_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct2Input Clone()
		{
			return new ZoneAct2Input(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2Input)(this)).Equals((ZoneAct2Input)(other as ZoneAct2Input));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2Input other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 2 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneAct2Input)(this)).VtuberIpId != ((ZoneAct2Input)(other)).VtuberIpId) ? 6 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneAct2Input)(this)).ClearTaskRedDot != ((ZoneAct2Input)(other)).ClearTaskRedDot) ? 5 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneAct2Input)(this)).ClearTaskRedDot.GetHashCode();
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneAct2Input)(this)).VtuberIpId.GetHashCode()));
					goto IL_00c5;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((ZoneAct2Input)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c5;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					{
						if (((ZoneAct2Input)(this)).ClearTaskRedDot != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0026;
					}
					IL_00c5:
					num = 1;
					continue;
					IL_0026:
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
						goto __obf_state_354_default;
			__obf_state_354_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2Input)(this)).VtuberIpId));
				goto IL_0087;
			__obf_state_354_0:
				if (_unknownFields != null)
				{
					goto __obf_state_354_5;
				}
				return;
			__obf_state_354_default:
				if (((ZoneAct2Input)(this)).VtuberIpId != 0)
				{
					goto __obf_state_354_4;
				}
				goto IL_0087;
			__obf_state_354_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_354_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2Input)(this)).ClearTaskRedDot));
				goto IL_0026;
			__obf_state_354_1:
				{
					if (((ZoneAct2Input)(this)).ClearTaskRedDot != 0)
					{
						goto __obf_state_354_2;
					}
					goto IL_0026;
				}
			IL_0087:
				goto __obf_state_354_1;
			IL_0026:
				goto __obf_state_354_0;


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
				case 1:
					if (((ZoneAct2Input)(this)).ClearTaskRedDot != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0031;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAct2Input)(this)).VtuberIpId));
					goto IL_0029;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct2Input)(this)).ClearTaskRedDot));
					goto IL_0031;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((ZoneAct2Input)(this)).VtuberIpId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0029;
					}
					IL_0031:
					num = 3;
					continue;
					IL_0029:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2Input other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_355_default;
			__obf_state_355_3:
				((ZoneAct2Input)(this)).VtuberIpId = (((ZoneAct2Input)(other)).VtuberIpId);
				goto IL_005d;
			__obf_state_355_default:
				if (((ZoneAct2Input)(other)).VtuberIpId != 0)
				{
					goto __obf_state_355_3;
				}
				goto IL_005d;
			__obf_state_355_1:
				if (((ZoneAct2Input)(other)).ClearTaskRedDot != 0)
				{
					goto __obf_state_355_0;
				}
				goto IL_003c;
			__obf_state_355_0:
				((ZoneAct2Input)(this)).ClearTaskRedDot = (((ZoneAct2Input)(other)).ClearTaskRedDot);
				goto IL_003c;
			__obf_state_355_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_355_2;
			IL_005d:
				goto __obf_state_355_1;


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
					case 1:
						((ZoneAct2Input)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneAct2Input)(this)).ClearTaskRedDot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 5 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
