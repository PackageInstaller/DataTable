namespace Cfg.Script
{
	public sealed class CT_CheckCurMemberConfigID : IMessage<CT_CheckCurMemberConfigID>, IMessage, IEquatable<CT_CheckCurMemberConfigID>, IDeepCloneable<CT_CheckCurMemberConfigID>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCurMemberConfigID> _parser = new MessageParser<CT_CheckCurMemberConfigID>(() => new CT_CheckCurMemberConfigID());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int ConfigIDFieldNumber = 2;

		private int configID_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCurMemberConfigID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCurMemberConfigID.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ConfigID
		{
			get
			{
				return configID_;
			}
			set
			{
				configID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCurMemberConfigID()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCurMemberConfigID(CT_CheckCurMemberConfigID other)
			: this()
		{
			invert_ = other.invert_;
			configID_ = other.configID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCurMemberConfigID Clone()
		{
			return new CT_CheckCurMemberConfigID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Equals((Cfg.Script.CT_CheckCurMemberConfigID)(other as CT_CheckCurMemberConfigID));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCurMemberConfigID other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID == ((Cfg.Script.CT_CheckCurMemberConfigID)(other)).ConfigID) ? 6 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert == ((Cfg.Script.CT_CheckCurMemberConfigID)(other)).Invert) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 5 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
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
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_009c;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert.GetHashCode();
					goto IL_009c;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID.GetHashCode();
					goto IL_007c;
				case 2:
					if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007c;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_009c:
					num = 2;
					continue;
					IL_007c:
					num = 0;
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
						goto __obf_state_508_default;
			__obf_state_508_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID));
				goto IL_0079;
			__obf_state_508_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_508_default:
				if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert)
				{
					goto __obf_state_508_4;
				}
				goto IL_0090;
			__obf_state_508_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0090;
			__obf_state_508_2:
				if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID != 0)
				{
					goto __obf_state_508_5;
				}
				goto IL_0079;
			__obf_state_508_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_508_1;
					}
					return;
				}
			IL_0079:
				goto __obf_state_508_0;
			IL_0090:
				goto __obf_state_508_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += 2;
					goto IL_006f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID))));
					goto IL_005f;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_005f:
					num = 4;
					continue;
					IL_006f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCurMemberConfigID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_509_default;
			__obf_state_509_4:
				if (((Cfg.Script.CT_CheckCurMemberConfigID)(other)).ConfigID != 0)
				{
					goto __obf_state_509_0;
				}
				goto IL_009b;
			__obf_state_509_1:
				((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert = ((((Cfg.Script.CT_CheckCurMemberConfigID)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0090;
			__obf_state_509_default:
				if (((Cfg.Script.CT_CheckCurMemberConfigID)(other)).Invert)
				{
					goto __obf_state_509_1;
				}
				goto IL_0090;
			__obf_state_509_0:
				((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID = (((Cfg.Script.CT_CheckCurMemberConfigID)(other)).ConfigID);
				goto IL_009b;
			__obf_state_509_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009b:
				goto __obf_state_509_2;
			IL_0090:
				goto __obf_state_509_4;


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
						((Cfg.Script.CT_CheckCurMemberConfigID)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					case 2:
						((Cfg.Script.CT_CheckCurMemberConfigID)(this)).ConfigID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
