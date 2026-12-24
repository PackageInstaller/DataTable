namespace Cfg.Item
{
	public sealed class FuncConsumeItem : IMessage<FuncConsumeItem>, IMessage, IEquatable<FuncConsumeItem>, IDeepCloneable<FuncConsumeItem>, IBufferMessage
	{
		private static readonly MessageParser<FuncConsumeItem> _parser = new MessageParser<FuncConsumeItem>(() => new FuncConsumeItem());

		private UnknownFieldSet _unknownFields;

		public const int ItemIdFieldNumber = 1;

		private int itemId_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<FuncConsumeItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Item.FuncConsumeItem.Descriptor;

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
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FuncConsumeItem()
		{
		}

		[DebuggerNonUserCode]
		public FuncConsumeItem(FuncConsumeItem other)
			: this()
		{
			itemId_ = other.itemId_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FuncConsumeItem Clone()
		{
			return new FuncConsumeItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Item.FuncConsumeItem)(this)).Equals((Cfg.Item.FuncConsumeItem)(other as FuncConsumeItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(FuncConsumeItem other)
		{
			int num = ((other == null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Item.FuncConsumeItem)(this)).ItemId != ((Cfg.Item.FuncConsumeItem)(other)).ItemId) ? 3 : 0);
					break;
				case 7:
					num = ((other == this) ? 1 : 2);
					break;
				case 0:
					num = ((((Cfg.Item.FuncConsumeItem)(this)).Count != ((Cfg.Item.FuncConsumeItem)(other)).Count) ? 5 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Item.FuncConsumeItem)(this)).Count.GetHashCode();
					goto IL_00a8;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.FuncConsumeItem)(this)).ItemId.GetHashCode()));
					goto IL_009d;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Item.FuncConsumeItem)(this)).ItemId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009d;
				case 2:
					{
						if (((Cfg.Item.FuncConsumeItem)(this)).Count != 0)
						{
							num = 4;
							continue;
						}
						goto IL_00a8;
					}
					IL_00a8:
					num = 1;
					continue;
					IL_009d:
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
						goto __obf_state_798_default;
			__obf_state_798_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.FuncConsumeItem)(this)).ItemId));
				goto IL_0085;
			__obf_state_798_default:
				if (((Cfg.Item.FuncConsumeItem)(this)).ItemId != 0)
				{
					goto __obf_state_798_2;
				}
				goto IL_0085;
			__obf_state_798_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_798_0:
				if (_unknownFields != null)
				{
					goto __obf_state_798_1;
				}
				return;
			__obf_state_798_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.FuncConsumeItem)(this)).Count));
				goto IL_0026;
			__obf_state_798_4:
				{
					if (((Cfg.Item.FuncConsumeItem)(this)).Count != 0)
					{
						goto __obf_state_798_5;
					}
					goto IL_0026;
				}
			IL_0085:
				goto __obf_state_798_4;
			IL_0026:
				goto __obf_state_798_0;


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
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.FuncConsumeItem)(this)).Count))));
					goto IL_006f;
				case 1:
					if (((Cfg.Item.FuncConsumeItem)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006f;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.FuncConsumeItem)(this)).ItemId));
					goto IL_00c7;
				default:
					num2 = 0;
					if (((Cfg.Item.FuncConsumeItem)(this)).ItemId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c7;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_006f:
					num = 3;
					continue;
					IL_00c7:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FuncConsumeItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_799_default;
			__obf_state_799_default:
				if (((Cfg.Item.FuncConsumeItem)(other)).ItemId != 0)
				{
					goto __obf_state_799_3;
				}
				goto IL_0024;
			__obf_state_799_0:
				((Cfg.Item.FuncConsumeItem)(this)).Count = (((Cfg.Item.FuncConsumeItem)(other)).Count);
				goto IL_0043;
			__obf_state_799_1:
				if (((Cfg.Item.FuncConsumeItem)(other)).Count != 0)
				{
					goto __obf_state_799_0;
				}
				goto IL_0043;
			__obf_state_799_3:
				((Cfg.Item.FuncConsumeItem)(this)).ItemId = (((Cfg.Item.FuncConsumeItem)(other)).ItemId);
				goto IL_0024;
			__obf_state_799_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_799_1;
			IL_0043:
				goto __obf_state_799_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.Item.FuncConsumeItem)(this)).ItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Item.FuncConsumeItem)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
