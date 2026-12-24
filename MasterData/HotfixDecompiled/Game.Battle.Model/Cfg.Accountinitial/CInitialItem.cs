namespace Cfg.Accountinitial
{
	public sealed class CInitialItem : IMessage<CInitialItem>, IMessage, IEquatable<CInitialItem>, IDeepCloneable<CInitialItem>, IBufferMessage
	{
		private static readonly MessageParser<CInitialItem> _parser = new MessageParser<CInitialItem>(() => new CInitialItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIdFieldNumber = 1;

		private int itemId_;

		public const int ItemCountFieldNumber = 2;

		private int itemCount_;

		public const int ReasonFieldNumber = 3;

		private EInitialReason reason_;

		[DebuggerNonUserCode]
		public static MessageParser<CInitialItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAccountinitialReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CInitialItem.Descriptor;

		[DebuggerNonUserCode]
		public int ItemId
		{
			get
			{
				return itemId_;
			}
			set
			{
				itemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemCount
		{
			get
			{
				return itemCount_;
			}
			set
			{
				itemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EInitialReason Reason
		{
			get
			{
				return reason_;
			}
			set
			{
				reason_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CInitialItem()
		{
		}

		[DebuggerNonUserCode]
		public CInitialItem(CInitialItem other)
			: this()
		{
			itemId_ = other.itemId_;
			itemCount_ = other.itemCount_;
			reason_ = other.reason_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CInitialItem Clone()
		{
			return new CInitialItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CInitialItem)(this)).Equals((CInitialItem)(other as CInitialItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CInitialItem other)
		{
			int num = ((other != null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((other == this) ? 5 : 8);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((CInitialItem)(this)).ItemCount != ((CInitialItem)(other)).ItemCount) ? 1 : 7);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					num = ((((CInitialItem)(this)).Reason == ((CInitialItem)(other)).Reason) ? 4 : 0);
					break;
				case 8:
					num = ((((CInitialItem)(this)).ItemId != ((CInitialItem)(other)).ItemId) ? 6 : 3);
					break;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (((CInitialItem)(this)).Reason != EInitialReason.None)
					{
						num = 2;
						continue;
					}
					goto IL_007b;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CInitialItem)(this)).ItemCount.GetHashCode()));
					goto IL_0112;
				case 2:
					num2 ^= ((CInitialItem)(this)).Reason.GetHashCode();
					goto IL_007b;
				default:
					num2 = 1;
					if (((CInitialItem)(this)).ItemId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0083;
				case 7:
					num2 ^= ((CInitialItem)(this)).ItemId.GetHashCode();
					goto IL_0083;
				case 0:
					{
						if (((CInitialItem)(this)).ItemCount != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0112;
					}
					IL_007b:
					num = 5;
					continue;
					IL_0083:
					num = 0;
					continue;
					IL_0112:
					num = 6;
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
						goto __obf_state_1477_default;
			__obf_state_1477_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1477_6:
				if (((CInitialItem)(this)).Reason != EInitialReason.None)
				{
					goto __obf_state_1477_2;
				}
				goto IL_0144;
			__obf_state_1477_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CInitialItem)(this)).Reason));
				goto IL_0144;
			__obf_state_1477_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CInitialItem)(this)).ItemCount));
				goto IL_0047;
			__obf_state_1477_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1477_3;
				}
				return;
			__obf_state_1477_default:
				if (((CInitialItem)(this)).ItemId != 0)
				{
					goto __obf_state_1477_7;
				}
				goto IL_00cd;
			__obf_state_1477_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CInitialItem)(this)).ItemId));
				goto IL_00cd;
			__obf_state_1477_4:
				{
					if (((CInitialItem)(this)).ItemCount != 0)
					{
						goto __obf_state_1477_1;
					}
					goto IL_0047;
				}
			IL_00cd:
				goto __obf_state_1477_4;
			IL_0144:
				goto __obf_state_1477_5;
			IL_0047:
				goto __obf_state_1477_6;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CInitialItem)(this)).ItemId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0053;
				case 5:
					if (((CInitialItem)(this)).Reason != EInitialReason.None)
					{
						num = 7;
						continue;
					}
					goto IL_00c8;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CInitialItem)(this)).ItemId));
					goto IL_0053;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CInitialItem)(this)).Reason))));
					goto IL_00c8;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CInitialItem)(this)).ItemCount));
					goto IL_0036;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						if (((CInitialItem)(this)).ItemCount != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
					num = 5;
					continue;
					IL_0053:
					num = 2;
					continue;
					IL_00c8:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CInitialItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1478_default;
			__obf_state_1478_2:
				if (((CInitialItem)(other)).Reason != EInitialReason.None)
				{
					goto __obf_state_1478_1;
				}
				goto IL_0061;
			__obf_state_1478_4:
				((CInitialItem)(this)).ItemId = (((CInitialItem)(other)).ItemId);
				goto IL_0059;
			__obf_state_1478_default:
				if (((CInitialItem)(other)).ItemId != 0)
				{
					goto __obf_state_1478_4;
				}
				goto IL_0059;
			__obf_state_1478_1:
				((CInitialItem)(this)).Reason = (EInitialReason)((int)((CInitialItem)(other)).Reason);
				goto IL_0061;
			__obf_state_1478_0:
				if (((CInitialItem)(other)).ItemCount != 0)
				{
					goto __obf_state_1478_3;
				}
				goto IL_00ba;
			__obf_state_1478_3:
				((CInitialItem)(this)).ItemCount = (((CInitialItem)(other)).ItemCount);
				goto IL_00ba;
			__obf_state_1478_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ba:
				goto __obf_state_1478_2;
			IL_0061:
				goto __obf_state_1478_6;
			IL_0059:
				goto __obf_state_1478_0;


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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((CInitialItem)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((CInitialItem)(this)).Reason = (EInitialReason)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 == (uint)16) ? 1 : 4);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 4:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 6);
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 1:
						((CInitialItem)(this)).ItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
