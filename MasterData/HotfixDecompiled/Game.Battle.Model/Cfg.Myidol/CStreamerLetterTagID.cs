namespace Cfg.Myidol
{
	public sealed class CStreamerLetterTagID : IMessage<CStreamerLetterTagID>, IMessage, IEquatable<CStreamerLetterTagID>, IDeepCloneable<CStreamerLetterTagID>, IBufferMessage
	{
		private static readonly MessageParser<CStreamerLetterTagID> _parser = new MessageParser<CStreamerLetterTagID>(() => new CStreamerLetterTagID());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int DescFieldNumber = 2;

		private string desc_ = "";

		public const int LetterTextIDFieldNumber = 3;

		private int letterTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<CStreamerLetterTagID> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.CStreamerLetterTagID.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int LetterTextID
		{
			get
			{
				return letterTextID_;
			}
			set
			{
				letterTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CStreamerLetterTagID()
		{
		}

		[DebuggerNonUserCode]
		public CStreamerLetterTagID(CStreamerLetterTagID other)
			: this()
		{
			iD_ = other.iD_;
			desc_ = other.desc_;
			letterTextID_ = other.letterTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStreamerLetterTagID Clone()
		{
			return new CStreamerLetterTagID(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.CStreamerLetterTagID)(this)).Equals((Cfg.Myidol.CStreamerLetterTagID)(other as CStreamerLetterTagID));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStreamerLetterTagID other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 9 : 0);
					break;
				case 9:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Myidol.CStreamerLetterTagID)(this)).ID != ((Cfg.Myidol.CStreamerLetterTagID)(other)).ID) ? 8 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((!(((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc != ((Cfg.Myidol.CStreamerLetterTagID)(other)).Desc)) ? 2 : 6);
					break;
				case 2:
					num = ((((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID != ((Cfg.Myidol.CStreamerLetterTagID)(other)).LetterTextID) ? 7 : 4);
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
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_011f;
				case 1:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012a;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Myidol.CStreamerLetterTagID)(this)).ID.GetHashCode();
					goto IL_0114;
				case 7:
					num2 ^= ((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc.GetHashCode();
					goto IL_012a;
				case 4:
					num2 ^= ((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID.GetHashCode();
					goto IL_011f;
				default:
					{
						num2 = 1;
						if (((Cfg.Myidol.CStreamerLetterTagID)(this)).ID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0114;
					}
					IL_0114:
					num = 1;
					continue;
					IL_011f:
					num = 3;
					continue;
					IL_012a:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CStreamerLetterTagID)(this)).ID));
					goto IL_005c;
				default:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc));
					break;
				case 6:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010e;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID));
					goto IL_010e;
				case 0:
					{
						if (((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc.Length != 0)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_005c:
					num = 0;
					continue;
					IL_010e:
					num = 5;
					continue;
				}
				num = 6;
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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID));
					goto IL_0162;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CStreamerLetterTagID)(this)).ID));
					goto IL_00a0;
				case 5:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d7;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0162;
				default:
					num2 = 0;
					if (((Cfg.Myidol.CStreamerLetterTagID)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc));
						goto IL_00d7;
					}
					IL_00a0:
					num = 5;
					continue;
					IL_0162:
					num = 6;
					continue;
					IL_00d7:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStreamerLetterTagID other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_696_default;
			__obf_state_696_default:
				if (((Cfg.Myidol.CStreamerLetterTagID)(other)).ID != 0)
				{
					goto __obf_state_696_5;
				}
				goto IL_0069;
			__obf_state_696_1:
				((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID = (((Cfg.Myidol.CStreamerLetterTagID)(other)).LetterTextID);
				goto IL_00eb;
			__obf_state_696_3:
				if (((Cfg.Myidol.CStreamerLetterTagID)(other)).Desc.Length != 0)
				{
					goto __obf_state_696_6;
				}
				goto IL_00e0;
			__obf_state_696_6:
				((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc = (string)(((Cfg.Myidol.CStreamerLetterTagID)(other)).Desc);
				goto IL_00e0;
			__obf_state_696_4:
				if (((Cfg.Myidol.CStreamerLetterTagID)(other)).LetterTextID != 0)
				{
					goto __obf_state_696_1;
				}
				goto IL_00eb;
			__obf_state_696_5:
				((Cfg.Myidol.CStreamerLetterTagID)(this)).ID = (((Cfg.Myidol.CStreamerLetterTagID)(other)).ID);
				goto IL_0069;
			__obf_state_696_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_696_3;
			IL_00e0:
				goto __obf_state_696_4;
			IL_00eb:
				goto __obf_state_696_0;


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
					case 5:
						((Cfg.Myidol.CStreamerLetterTagID)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 7 : 5);
						continue;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 1);
						continue;
					case 0:
						((Cfg.Myidol.CStreamerLetterTagID)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						num = ((num2 == (uint)18) ? 0 : 6);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((Cfg.Myidol.CStreamerLetterTagID)(this)).LetterTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
