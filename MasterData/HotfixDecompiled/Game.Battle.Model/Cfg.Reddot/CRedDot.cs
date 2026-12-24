namespace Cfg.Reddot
{
	public sealed class CRedDot : IMessage<CRedDot>, IMessage, IEquatable<CRedDot>, IDeepCloneable<CRedDot>, IBufferMessage
	{
		private static readonly MessageParser<CRedDot> _parser = new MessageParser<CRedDot>(() => new CRedDot());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private ERedDot id_;

		[DebuggerNonUserCode]
		public static MessageParser<CRedDot> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReddotReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Reddot.CRedDot.Descriptor;

		[DebuggerNonUserCode]
		public ERedDot Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CRedDot()
		{
		}

		[DebuggerNonUserCode]
		public CRedDot(CRedDot other)
			: this()
		{
			id_ = other.id_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CRedDot Clone()
		{
			return new CRedDot(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Reddot.CRedDot)(this)).Equals((Cfg.Reddot.CRedDot)(other as CRedDot));
		}

		[DebuggerNonUserCode]
		public bool Equals(CRedDot other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Reddot.CRedDot)(this)).Id != ((Cfg.Reddot.CRedDot)(other)).Id) ? 1 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Reddot.CRedDot)(this)).Id.GetHashCode();
					goto IL_0092;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Reddot.CRedDot)(this)).Id != ERedDot.None)
						{
							num = 3;
							continue;
						}
						goto IL_0092;
					}
					IL_0092:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((Cfg.Reddot.CRedDot)(this)).Id != ERedDot.None)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Reddot.CRedDot)(this)).Id));
					break;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Reddot.CRedDot)(this)).Id))))));
					goto IL_0071;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Reddot.CRedDot)(this)).Id != ERedDot.None)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0071:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CRedDot other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_589_default;
			__obf_state_589_default:
				if (((Cfg.Reddot.CRedDot)(other)).Id != ERedDot.None)
				{
					goto __obf_state_589_1;
				}
				goto IL_002b;
			__obf_state_589_1:
				((Cfg.Reddot.CRedDot)(this)).Id = (Cfg.Reddot.ERedDot)((int)((Cfg.Reddot.CRedDot)(other)).Id);
				goto IL_002b;
			__obf_state_589_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002b:
				goto __obf_state_589_2;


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
						num = 3;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((Cfg.Reddot.CRedDot)(this)).Id = (Cfg.Reddot.ERedDot)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
