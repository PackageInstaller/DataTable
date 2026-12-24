namespace Cfg.Commoncondition
{
	public sealed class CompleteTxtBubble : IMessage<CompleteTxtBubble>, IMessage, IEquatable<CompleteTxtBubble>, IDeepCloneable<CompleteTxtBubble>, IBufferMessage
	{
		private static readonly MessageParser<CompleteTxtBubble> _parser = new MessageParser<CompleteTxtBubble>(() => new CompleteTxtBubble());

		private UnknownFieldSet _unknownFields;

		public const int TxtBubbleIDFieldNumber = 1;

		private int txtBubbleID_;

		[DebuggerNonUserCode]
		public static MessageParser<CompleteTxtBubble> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((568831901), (568831959))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CompleteTxtBubble.Descriptor;

		[DebuggerNonUserCode]
		public int TxtBubbleID
		{
			get
			{
				return txtBubbleID_;
			}
			set
			{
				txtBubbleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CompleteTxtBubble()
		{
		}

		[DebuggerNonUserCode]
		public CompleteTxtBubble(CompleteTxtBubble other)
			: this()
		{
			txtBubbleID_ = other.txtBubbleID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CompleteTxtBubble Clone()
		{
			return new CompleteTxtBubble(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CompleteTxtBubble)(this)).Equals((Cfg.Commoncondition.CompleteTxtBubble)(other as CompleteTxtBubble));
		}

		[DebuggerNonUserCode]
		public bool Equals(CompleteTxtBubble other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID != ((Cfg.Commoncondition.CompleteTxtBubble)(other)).TxtBubbleID) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 3 : 5);
					break;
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID.GetHashCode();
					goto IL_0083;
				default:
					{
						num2 = 1;
						if (((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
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
						goto __obf_state_1302_default;
			__obf_state_1302_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID));
				goto IL_008d;
			__obf_state_1302_default:
				if (((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID != 0)
				{
					goto __obf_state_1302_3;
				}
				goto IL_008d;
			__obf_state_1302_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1302_2;
				}
				return;
			__obf_state_1302_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_1302_1;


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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID));
					goto IL_00a9;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00a9;
					}
					IL_00a9:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CompleteTxtBubble other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1303_default;
			__obf_state_1303_default:
				if (((Cfg.Commoncondition.CompleteTxtBubble)(other)).TxtBubbleID != 0)
				{
					goto __obf_state_1303_0;
				}
				goto IL_0024;
			__obf_state_1303_0:
				((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID = (((Cfg.Commoncondition.CompleteTxtBubble)(other)).TxtBubbleID);
				goto IL_0024;
			__obf_state_1303_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1303_2;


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
						((Cfg.Commoncondition.CompleteTxtBubble)(this)).TxtBubbleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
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
