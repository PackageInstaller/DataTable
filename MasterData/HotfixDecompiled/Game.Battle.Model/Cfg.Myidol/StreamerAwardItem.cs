namespace Cfg.Myidol
{
	public sealed class StreamerAwardItem : IMessage<StreamerAwardItem>, IMessage, IEquatable<StreamerAwardItem>, IDeepCloneable<StreamerAwardItem>, IBufferMessage
	{
		private static readonly MessageParser<StreamerAwardItem> _parser = new MessageParser<StreamerAwardItem>(() => new StreamerAwardItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIDFieldNumber = 1;

		private int itemID_;

		public const int ItemNumsFieldNumber = 2;

		private int itemNums_;

		[DebuggerNonUserCode]
		public static MessageParser<StreamerAwardItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StreamerAwardItem.Descriptor;

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemNums
		{
			get
			{
				return itemNums_;
			}
			set
			{
				itemNums_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StreamerAwardItem()
		{
		}

		[DebuggerNonUserCode]
		public StreamerAwardItem(StreamerAwardItem other)
			: this()
		{
			itemID_ = other.itemID_;
			itemNums_ = other.itemNums_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StreamerAwardItem Clone()
		{
			return new StreamerAwardItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StreamerAwardItem)(this)).Equals((StreamerAwardItem)(other as StreamerAwardItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(StreamerAwardItem other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 1:
					num = ((((StreamerAwardItem)(this)).ItemID != ((StreamerAwardItem)(other)).ItemID) ? 6 : 7);
					break;
				case 7:
					num = ((((StreamerAwardItem)(this)).ItemNums != ((StreamerAwardItem)(other)).ItemNums) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((StreamerAwardItem)(this)).ItemID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 5:
					if (((StreamerAwardItem)(this)).ItemNums != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0039;
				case 3:
					num2 ^= ((StreamerAwardItem)(this)).ItemID.GetHashCode();
					goto IL_00a5;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= ((StreamerAwardItem)(this)).ItemNums.GetHashCode();
						goto IL_0039;
					}
					IL_00a5:
					num = 5;
					continue;
					IL_0039:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((StreamerAwardItem)(this)).ItemID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003c;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StreamerAwardItem)(this)).ItemID));
					goto IL_003c;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StreamerAwardItem)(this)).ItemNums));
					break;
				case 2:
					{
						if (((StreamerAwardItem)(this)).ItemNums != 0)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_003c:
					num = 2;
					continue;
				}
				num = 1;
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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((StreamerAwardItem)(this)).ItemID));
					goto IL_002e;
				default:
					num2 = 0;
					if (((StreamerAwardItem)(this)).ItemID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 5:
					if (((StreamerAwardItem)(this)).ItemNums != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StreamerAwardItem)(this)).ItemNums))));
					goto IL_005c;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_002e:
					num = 5;
					continue;
					IL_005c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StreamerAwardItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_699_default;
			__obf_state_699_2:
				if (((StreamerAwardItem)(other)).ItemNums != 0)
				{
					goto __obf_state_699_0;
				}
				goto IL_002c;
			__obf_state_699_default:
				if (((StreamerAwardItem)(other)).ItemID != 0)
				{
					goto __obf_state_699_3;
				}
				goto IL_0041;
			__obf_state_699_0:
				((StreamerAwardItem)(this)).ItemNums = (((StreamerAwardItem)(other)).ItemNums);
				goto IL_002c;
			__obf_state_699_3:
				((StreamerAwardItem)(this)).ItemID = (((StreamerAwardItem)(other)).ItemID);
				goto IL_0041;
			__obf_state_699_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_699_4;
			IL_0041:
				goto __obf_state_699_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 == (uint)16) ? 1 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						((StreamerAwardItem)(this)).ItemNums = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 5:
						((StreamerAwardItem)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
