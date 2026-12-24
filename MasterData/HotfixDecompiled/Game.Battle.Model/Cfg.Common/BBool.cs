namespace Cfg.Common
{
	public sealed class BBool : IMessage<BBool>, IMessage, IEquatable<BBool>, IDeepCloneable<BBool>, IBufferMessage
	{
		private static readonly MessageParser<BBool> _parser = new MessageParser<BBool>(() => new BBool());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private bool value_;

		[DebuggerNonUserCode]
		public static MessageParser<BBool> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BBool.Descriptor;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BBool()
		{
		}

		[DebuggerNonUserCode]
		public BBool(BBool other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BBool Clone()
		{
			return new BBool(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BBool)(this)).Equals((Cfg.Common.BBool)(other as BBool));
		}

		[DebuggerNonUserCode]
		public bool Equals(BBool other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((Cfg.Common.BBool)(this)).Value != ((Cfg.Common.BBool)(other)).Value) ? 1 : 7);
					break;
				case 3:
					num = ((((Cfg.Common.BBool)(this)).Name != ((Cfg.Common.BBool)(other)).Name) ? 2 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 7:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Common.BBool)(this)).Value)
					{
						num = 4;
						continue;
					}
					goto IL_0081;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((Cfg.Common.BBool)(this)).Name.GetHashCode();
					goto IL_00d2;
				case 4:
					num2 ^= ((Cfg.Common.BBool)(this)).Value.GetHashCode();
					goto IL_0081;
				default:
					{
						num2 = 1;
						if (((Cfg.Common.BBool)(this)).Name.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00d2;
					}
					IL_0081:
					num = 2;
					continue;
					IL_00d2:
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
						goto __obf_state_1334_default;
			__obf_state_1334_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1334_default:
				if (((Cfg.Common.BBool)(this)).Name.Length != 0)
				{
					goto __obf_state_1334_3;
				}
				goto IL_002e;
			__obf_state_1334_1:
				if (((Cfg.Common.BBool)(this)).Value)
				{
					goto __obf_state_1334_2;
				}
				goto IL_004c;
			__obf_state_1334_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1334_0;
				}
				return;
			__obf_state_1334_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Common.BBool)(this)).Value ? ((byte)1) : ((byte)0))) != 0);
				goto IL_004c;
			__obf_state_1334_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BBool)(this)).Name));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_1334_1;
			IL_004c:
				goto __obf_state_1334_4;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00b2;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Common.BBool)(this)).Value)
					{
						num = 1;
						continue;
					}
					goto IL_00b2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Common.BBool)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ec;
				case 4:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BBool)(this)).Name))));
						goto IL_00ec;
					}
					IL_00ec:
					num = 0;
					continue;
					IL_00b2:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BBool other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1335_default;
			__obf_state_1335_0:
				((Cfg.Common.BBool)(this)).Name = (string)(((Cfg.Common.BBool)(other)).Name);
				goto IL_004a;
			__obf_state_1335_1:
				if (((Cfg.Common.BBool)(other)).Value)
				{
					goto __obf_state_1335_3;
				}
				goto IL_002c;
			__obf_state_1335_default:
				if (((Cfg.Common.BBool)(other)).Name.Length != 0)
				{
					goto __obf_state_1335_0;
				}
				goto IL_004a;
			__obf_state_1335_3:
				((Cfg.Common.BBool)(this)).Value = ((((Cfg.Common.BBool)(other)).Value ? ((byte)1) : ((byte)0))) != 0;
				goto IL_002c;
			__obf_state_1335_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_1335_1;
			IL_002c:
				goto __obf_state_1335_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Cfg.Common.BBool)(this)).Value = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 3:
						((Cfg.Common.BBool)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
