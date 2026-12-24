namespace Cfg.Script
{
	public sealed class CT_CheckEnemyCurMemberConfigID : IMessage<CT_CheckEnemyCurMemberConfigID>, IMessage, IEquatable<CT_CheckEnemyCurMemberConfigID>, IDeepCloneable<CT_CheckEnemyCurMemberConfigID>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckEnemyCurMemberConfigID> _parser = new MessageParser<CT_CheckEnemyCurMemberConfigID>(() => new CT_CheckEnemyCurMemberConfigID());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int ConfigIDFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_configID_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> configID_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckEnemyCurMemberConfigID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[0x23965891 ^ 597055631];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckEnemyCurMemberConfigID.Descriptor;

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
		public RepeatedField<int> ConfigID => configID_;

		[DebuggerNonUserCode]
		public CT_CheckEnemyCurMemberConfigID()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckEnemyCurMemberConfigID(CT_CheckEnemyCurMemberConfigID other)
			: this()
		{
			invert_ = other.invert_;
			configID_ = ((RepeatedField<int>)(other.configID_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckEnemyCurMemberConfigID Clone()
		{
			return new CT_CheckEnemyCurMemberConfigID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Equals((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(other as CT_CheckEnemyCurMemberConfigID));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckEnemyCurMemberConfigID other)
		{
			int num = ((other != null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert != ((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(other)).Invert) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<int>)(configID_)).Equals((RepeatedField<int>)(other.configID_))) ? 4 : 3);
					break;
				case 6:
					num = ((other == this) ? 2 : 7);
					break;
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
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_005a;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert.GetHashCode()));
					goto IL_005a;
				case 1:
					num2 ^= configID_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_005a:
					num = 1;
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
						goto __obf_state_510_default;
			__obf_state_510_default:
				if (((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert)
				{
					goto __obf_state_510_0;
				}
				goto IL_002d;
			__obf_state_510_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_002d;
			__obf_state_510_2:
				((RepeatedField<int>)(configID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_configID_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_510_1;
				}
				return;
			__obf_state_510_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002d:
				goto __obf_state_510_2;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert)
					{
						num = 0;
						continue;
					}
					goto IL_009a;
				case 1:
					num2 += ((RepeatedField<int>)(configID_)).CalculateSize((FieldCodec<int>)(_repeated_configID_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_009a;
					}
					IL_009a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckEnemyCurMemberConfigID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_511_default;
			__obf_state_511_default:
				if (((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(other)).Invert)
				{
					goto __obf_state_511_0;
				}
				goto IL_0041;
			__obf_state_511_0:
				((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert = ((((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0041;
			__obf_state_511_1:
				{
					((RepeatedField<int>)(configID_)).Add((IEnumerable<int>)(other.configID_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_511_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							num = 5;
							continue;
						}
						goto IL_00e8;
					case 2:
						((RepeatedField<int>)(configID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_configID_codec));
						break;
					case 1:
						((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						{
							if (num2 != (uint)18)
							{
								num = 0;
								continue;
							}
							goto IL_00e8;
						}
						IL_00e8:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
