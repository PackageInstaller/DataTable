namespace Vcm.Protocol
{
	public sealed class ZoneAct3BlessSendReq : IMessage<ZoneAct3BlessSendReq>, IMessage, IEquatable<ZoneAct3BlessSendReq>, IDeepCloneable<ZoneAct3BlessSendReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct3BlessSendReq> _parser = new MessageParser<ZoneAct3BlessSendReq>(() => new ZoneAct3BlessSendReq());

		private UnknownFieldSet _unknownFields;

		public const int ActIdFieldNumber = 1;

		private int actId_;

		public const int IpIdFieldNumber = 2;

		private int ipId_;

		public const int TextFieldNumber = 3;

		private string text_ = "";

		public const int AceCheckFieldNumber = 4;

		private bool aceCheck_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct3BlessSendReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Add((-225272162), (225272183))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct3BlessSendReq.Descriptor;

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
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool AceCheck
		{
			get
			{
				return aceCheck_;
			}
			set
			{
				aceCheck_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendReq(ZoneAct3BlessSendReq other)
			: this()
		{
			actId_ = other.actId_;
			ipId_ = other.ipId_;
			text_ = other.text_;
			aceCheck_ = other.aceCheck_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct3BlessSendReq Clone()
		{
			return new ZoneAct3BlessSendReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct3BlessSendReq)(this)).Equals((ZoneAct3BlessSendReq)(other as ZoneAct3BlessSendReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct3BlessSendReq other)
		{
			int num = ((other != null) ? 8 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((ZoneAct3BlessSendReq)(this)).IpId != ((ZoneAct3BlessSendReq)(other)).IpId) ? 10 : 11);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneAct3BlessSendReq)(this)).ActId == ((ZoneAct3BlessSendReq)(other)).ActId) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((other == this) ? 7 : 4);
					break;
				case 9:
					num = ((((ZoneAct3BlessSendReq)(this)).AceCheck != ((ZoneAct3BlessSendReq)(other)).AceCheck) ? 3 : 0);
					break;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((!(((ZoneAct3BlessSendReq)(this)).Text != ((ZoneAct3BlessSendReq)(other)).Text)) ? 9 : 6);
					break;
				case 0:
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
				case 3:
					if (((ZoneAct3BlessSendReq)(this)).Text.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_013a;
				case 4:
					num2 ^= ((ZoneAct3BlessSendReq)(this)).IpId.GetHashCode();
					goto IL_00f7;
				default:
					num2 = 1;
					if (((ZoneAct3BlessSendReq)(this)).ActId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e1;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneAct3BlessSendReq)(this)).AceCheck.GetHashCode()));
					goto IL_00b5;
				case 0:
					num2 ^= ((ZoneAct3BlessSendReq)(this)).ActId.GetHashCode();
					goto IL_00e1;
				case 9:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					if (((ZoneAct3BlessSendReq)(this)).AceCheck)
					{
						num = 5;
						continue;
					}
					goto IL_00b5;
				case 6:
					num2 ^= ((ZoneAct3BlessSendReq)(this)).Text.GetHashCode();
					goto IL_013a;
				case 8:
					{
						if (((ZoneAct3BlessSendReq)(this)).IpId != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00f7;
					}
					IL_00f7:
					num = 3;
					continue;
					IL_00b5:
					num = 9;
					continue;
					IL_013a:
					num = 7;
					continue;
					IL_00e1:
					num = 8;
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
						goto __obf_state_366_default;
			__obf_state_366_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3BlessSendReq)(this)).ActId));
				goto IL_0185;
			__obf_state_366_1:
				if (_unknownFields != null)
				{
					goto __obf_state_366_0;
				}
				return;
			__obf_state_366_8:
				if (((ZoneAct3BlessSendReq)(this)).IpId != 0)
				{
					goto __obf_state_366_6;
				}
				goto IL_016f;
			__obf_state_366_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneAct3BlessSendReq)(this)).AceCheck ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c4;
			__obf_state_366_9:
				if (((ZoneAct3BlessSendReq)(this)).Text.Length != 0)
				{
					goto __obf_state_366_5;
				}
				goto IL_01a3;
			__obf_state_366_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct3BlessSendReq)(this)).IpId));
				goto IL_016f;
			__obf_state_366_default:
				if (((ZoneAct3BlessSendReq)(this)).ActId != 0)
				{
					goto __obf_state_366_4;
				}
				goto IL_0185;
			__obf_state_366_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAct3BlessSendReq)(this)).Text));
				goto IL_01a3;
			__obf_state_366_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_366_7:
				{
					if (((ZoneAct3BlessSendReq)(this)).AceCheck)
					{
						goto __obf_state_366_3;
					}
					goto IL_00c4;
				}
			IL_016f:
				goto __obf_state_366_9;
			IL_0185:
				goto __obf_state_366_8;
			IL_01a3:
				goto __obf_state_366_7;
			IL_00c4:
				goto __obf_state_366_1;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneAct3BlessSendReq)(this)).ActId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_016b;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneAct3BlessSendReq)(this)).IpId))));
					goto IL_0176;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (((ZoneAct3BlessSendReq)(this)).Text.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneAct3BlessSendReq)(this)).Text));
					goto IL_0065;
				case 1:
					num2 += 2;
					goto IL_0181;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAct3BlessSendReq)(this)).ActId))));
					goto IL_016b;
				case 8:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 9:
					if (((ZoneAct3BlessSendReq)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0176;
				case 6:
					{
						if (((ZoneAct3BlessSendReq)(this)).AceCheck)
						{
							num = 1;
							continue;
						}
						goto IL_0181;
					}
					IL_0176:
					num = 2;
					continue;
					IL_0181:
					num = 8;
					continue;
					IL_016b:
					num = 9;
					continue;
					IL_0065:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct3BlessSendReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_367_default;
			__obf_state_367_3:
				if (((ZoneAct3BlessSendReq)(other)).IpId != 0)
				{
					goto __obf_state_367_4;
				}
				goto IL_010b;
			__obf_state_367_8:
				if (((ZoneAct3BlessSendReq)(other)).AceCheck)
				{
					goto __obf_state_367_7;
				}
				goto IL_0075;
			__obf_state_367_default:
				if (((ZoneAct3BlessSendReq)(other)).ActId != 0)
				{
					goto __obf_state_367_5;
				}
				goto IL_012e;
			__obf_state_367_7:
				((ZoneAct3BlessSendReq)(this)).AceCheck = ((((ZoneAct3BlessSendReq)(other)).AceCheck ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0075;
			__obf_state_367_1:
				if (((ZoneAct3BlessSendReq)(other)).Text.Length != 0)
				{
					goto __obf_state_367_6;
				}
				goto IL_00ff;
			__obf_state_367_5:
				((ZoneAct3BlessSendReq)(this)).ActId = (((ZoneAct3BlessSendReq)(other)).ActId);
				goto IL_012e;
			__obf_state_367_6:
				((ZoneAct3BlessSendReq)(this)).Text = (string)(((ZoneAct3BlessSendReq)(other)).Text);
				goto IL_00ff;
			__obf_state_367_4:
				((ZoneAct3BlessSendReq)(this)).IpId = (((ZoneAct3BlessSendReq)(other)).IpId);
				goto IL_010b;
			__obf_state_367_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0075:
				goto __obf_state_367_0;
			IL_00ff:
				goto __obf_state_367_8;
			IL_012e:
				goto __obf_state_367_3;
			IL_010b:
				goto __obf_state_367_1;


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
					case 10:
						((ZoneAct3BlessSendReq)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 1 : 10);
						continue;
					case 9:
						((ZoneAct3BlessSendReq)(this)).AceCheck = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 > (uint)16) ? 0 : 8);
						continue;
					case 8:
						num = ((num2 == (uint)8) ? 6 : 3);
						continue;
					case 6:
						((ZoneAct3BlessSendReq)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneAct3BlessSendReq)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0100;
						}
						num = 2;
						continue;
					case 1:
						{
							if (num2 == (uint)32)
							{
								num = 9;
								continue;
							}
							goto IL_0100;
						}
						IL_0100:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
