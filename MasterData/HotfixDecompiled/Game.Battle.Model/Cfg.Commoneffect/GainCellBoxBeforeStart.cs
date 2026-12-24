namespace Cfg.Commoneffect
{
	public sealed class GainCellBoxBeforeStart : IMessage<GainCellBoxBeforeStart>, IMessage, IEquatable<GainCellBoxBeforeStart>, IDeepCloneable<GainCellBoxBeforeStart>, IBufferMessage
	{
		private static readonly MessageParser<GainCellBoxBeforeStart> _parser = new MessageParser<GainCellBoxBeforeStart>(() => new GainCellBoxBeforeStart());

		private UnknownFieldSet _unknownFields;

		public const int ObjIDFieldNumber = 1;

		private int objID_;

		[DebuggerNonUserCode]
		public static MessageParser<GainCellBoxBeforeStart> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.GainCellBoxBeforeStart.Descriptor;

		[DebuggerNonUserCode]
		public int ObjID
		{
			get
			{
				return objID_;
			}
			set
			{
				objID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public GainCellBoxBeforeStart()
		{
		}

		[DebuggerNonUserCode]
		public GainCellBoxBeforeStart(GainCellBoxBeforeStart other)
			: this()
		{
			objID_ = other.objID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public GainCellBoxBeforeStart Clone()
		{
			return new GainCellBoxBeforeStart(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).Equals((Cfg.Commoneffect.GainCellBoxBeforeStart)(other as GainCellBoxBeforeStart));
		}

		[DebuggerNonUserCode]
		public bool Equals(GainCellBoxBeforeStart other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID != ((Cfg.Commoneffect.GainCellBoxBeforeStart)(other)).ObjID) ? 1 : 5);
					break;
				case 0:
					num = ((other == this) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID.GetHashCode()));
					goto IL_0030;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0030;
					}
					IL_0030:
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
						goto __obf_state_1131_default;
			__obf_state_1131_default:
				if (((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID != 0)
				{
					goto __obf_state_1131_1;
				}
				goto IL_0035;
			__obf_state_1131_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1131_3;
				}
				return;
			__obf_state_1131_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1131_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID));
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_1131_0;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID))));
						goto IL_001e;
					}
					IL_001e:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GainCellBoxBeforeStart other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1132_default;
			__obf_state_1132_default:
				if (((Cfg.Commoneffect.GainCellBoxBeforeStart)(other)).ObjID != 0)
				{
					goto __obf_state_1132_2;
				}
				goto IL_0024;
			__obf_state_1132_2:
				((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID = (((Cfg.Commoneffect.GainCellBoxBeforeStart)(other)).ObjID);
				goto IL_0024;
			__obf_state_1132_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1132_1;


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
					default:
						num = ((num2 == (uint)8) ? 3 : 2);
						continue;
					case 3:
						((Cfg.Commoneffect.GainCellBoxBeforeStart)(this)).ObjID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
