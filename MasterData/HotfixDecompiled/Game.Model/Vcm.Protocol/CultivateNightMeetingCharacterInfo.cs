namespace Vcm.Protocol
{
	public sealed class CultivateNightMeetingCharacterInfo : IMessage<CultivateNightMeetingCharacterInfo>, IMessage, IEquatable<CultivateNightMeetingCharacterInfo>, IDeepCloneable<CultivateNightMeetingCharacterInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateNightMeetingCharacterInfo> _parser = new MessageParser<CultivateNightMeetingCharacterInfo>(() => new CultivateNightMeetingCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int BeforePressureFieldNumber = 2;

		private int beforePressure_;

		public const int AfterPressureFieldNumber = 3;

		private int afterPressure_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateNightMeetingCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[39];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateNightMeetingCharacterInfo.Descriptor;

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
		public int BeforePressure
		{
			get
			{
				return beforePressure_;
			}
			set
			{
				beforePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AfterPressure
		{
			get
			{
				return afterPressure_;
			}
			set
			{
				afterPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingCharacterInfo(CultivateNightMeetingCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			beforePressure_ = other.beforePressure_;
			afterPressure_ = other.afterPressure_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingCharacterInfo Clone()
		{
			return new CultivateNightMeetingCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateNightMeetingCharacterInfo)(this)).Equals((CultivateNightMeetingCharacterInfo)(other as CultivateNightMeetingCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateNightMeetingCharacterInfo other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 9:
					num = ((((CultivateNightMeetingCharacterInfo)(this)).AfterPressure == ((CultivateNightMeetingCharacterInfo)(other)).AfterPressure) ? 4 : 6);
					break;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num = ((((CultivateNightMeetingCharacterInfo)(this)).BeforePressure != ((CultivateNightMeetingCharacterInfo)(other)).BeforePressure) ? 0 : 9);
					break;
				case 7:
					num = ((((CultivateNightMeetingCharacterInfo)(this)).IpId == ((CultivateNightMeetingCharacterInfo)(other)).IpId) ? 8 : 2);
					break;
				case 1:
					num = ((other == this) ? 3 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 7:
					num2 ^= ((CultivateNightMeetingCharacterInfo)(this)).IpId.GetHashCode();
					goto IL_010c;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CultivateNightMeetingCharacterInfo)(this)).AfterPressure.GetHashCode()));
					goto IL_0036;
				default:
					num2 = 1;
					if (((CultivateNightMeetingCharacterInfo)(this)).IpId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010c;
				case 2:
					if (((CultivateNightMeetingCharacterInfo)(this)).BeforePressure != 0)
					{
						num = 6;
						continue;
					}
					goto IL_002e;
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((CultivateNightMeetingCharacterInfo)(this)).AfterPressure != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 6:
					num2 ^= ((CultivateNightMeetingCharacterInfo)(this)).BeforePressure.GetHashCode();
					goto IL_002e;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0036:
					num = 4;
					continue;
					IL_002e:
					num = 1;
					continue;
					IL_010c:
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
						goto __obf_state_674_default;
			__obf_state_674_6:
				if (_unknownFields != null)
				{
					goto __obf_state_674_3;
				}
				return;
			__obf_state_674_1:
				if (((CultivateNightMeetingCharacterInfo)(this)).BeforePressure != 0)
				{
					goto __obf_state_674_4;
				}
				goto IL_00c6;
			__obf_state_674_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateNightMeetingCharacterInfo)(this)).AfterPressure));
				goto IL_004e;
			__obf_state_674_default:
				if (((CultivateNightMeetingCharacterInfo)(this)).IpId != 0)
				{
					goto __obf_state_674_7;
				}
				goto IL_0075;
			__obf_state_674_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateNightMeetingCharacterInfo)(this)).IpId));
				goto IL_0075;
			__obf_state_674_5:
				if (((CultivateNightMeetingCharacterInfo)(this)).AfterPressure != 0)
				{
					goto __obf_state_674_2;
				}
				goto IL_004e;
			__obf_state_674_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_674_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateNightMeetingCharacterInfo)(this)).BeforePressure));
					goto IL_00c6;
				}
			IL_00c6:
				goto __obf_state_674_5;
			IL_0075:
				goto __obf_state_674_1;
			IL_004e:
				goto __obf_state_674_6;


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
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateNightMeetingCharacterInfo)(this)).IpId))))));
					goto IL_00b8;
				case 3:
					if (((CultivateNightMeetingCharacterInfo)(this)).AfterPressure != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0071;
				case 0:
					if (((CultivateNightMeetingCharacterInfo)(this)).BeforePressure != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CultivateNightMeetingCharacterInfo)(this)).IpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b8;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CultivateNightMeetingCharacterInfo)(this)).BeforePressure));
					goto IL_0079;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CultivateNightMeetingCharacterInfo)(this)).AfterPressure))));
						goto IL_0071;
					}
					IL_00b8:
					num = 0;
					continue;
					IL_0071:
					num = 1;
					continue;
					IL_0079:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateNightMeetingCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_675_default;
			__obf_state_675_1:
				if (((CultivateNightMeetingCharacterInfo)(other)).AfterPressure != 0)
				{
					goto __obf_state_675_2;
				}
				goto IL_004e;
			__obf_state_675_2:
				((CultivateNightMeetingCharacterInfo)(this)).AfterPressure = (((CultivateNightMeetingCharacterInfo)(other)).AfterPressure);
				goto IL_004e;
			__obf_state_675_3:
				((CultivateNightMeetingCharacterInfo)(this)).BeforePressure = (((CultivateNightMeetingCharacterInfo)(other)).BeforePressure);
				goto IL_0076;
			__obf_state_675_default:
				if (((CultivateNightMeetingCharacterInfo)(other)).IpId != 0)
				{
					goto __obf_state_675_6;
				}
				goto IL_0056;
			__obf_state_675_6:
				((CultivateNightMeetingCharacterInfo)(this)).IpId = (((CultivateNightMeetingCharacterInfo)(other)).IpId);
				goto IL_0056;
			__obf_state_675_5:
				if (((CultivateNightMeetingCharacterInfo)(other)).BeforePressure != 0)
				{
					goto __obf_state_675_3;
				}
				goto IL_0076;
			__obf_state_675_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004e:
				goto __obf_state_675_0;
			IL_0056:
				goto __obf_state_675_5;
			IL_0076:
				goto __obf_state_675_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)(24)) ? 3 : 0);
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 6);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((CultivateNightMeetingCharacterInfo)(this)).AfterPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((CultivateNightMeetingCharacterInfo)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((CultivateNightMeetingCharacterInfo)(this)).BeforePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
