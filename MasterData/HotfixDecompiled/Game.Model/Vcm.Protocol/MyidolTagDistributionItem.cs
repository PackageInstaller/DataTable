namespace Vcm.Protocol
{
	public sealed class MyidolTagDistributionItem : IMessage<MyidolTagDistributionItem>, IMessage, IEquatable<MyidolTagDistributionItem>, IDeepCloneable<MyidolTagDistributionItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<MyidolTagDistributionItem> _parser = new MessageParser<MyidolTagDistributionItem>(() => new MyidolTagDistributionItem());

		private UnknownFieldSet _unknownFields;

		public const int TagIdFieldNumber = 1;

		private int tagId_;

		public const int CountFieldNumber = 2;

		private long count_;

		[DebuggerNonUserCode]
		public static MessageParser<MyidolTagDistributionItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[140];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => MyidolTagDistributionItem.Descriptor;

		[DebuggerNonUserCode]
		public int TagId
		{
			get
			{
				return tagId_;
			}
			set
			{
				tagId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long Count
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
		public MyidolTagDistributionItem()
		{
		}

		[DebuggerNonUserCode]
		public MyidolTagDistributionItem(MyidolTagDistributionItem other)
			: this()
		{
			tagId_ = other.tagId_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MyidolTagDistributionItem Clone()
		{
			return new MyidolTagDistributionItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((MyidolTagDistributionItem)(this)).Equals((MyidolTagDistributionItem)(other as MyidolTagDistributionItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(MyidolTagDistributionItem other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((MyidolTagDistributionItem)(this)).TagId == ((MyidolTagDistributionItem)(other)).TagId) ? 5 : 7);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((MyidolTagDistributionItem)(this)).Count != ((MyidolTagDistributionItem)(other)).Count) ? 6 : 1);
					break;
				case 1:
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
				case 3:
					num2 ^= ((MyidolTagDistributionItem)(this)).TagId.GetHashCode();
					goto IL_005b;
				case 5:
					if (((MyidolTagDistributionItem)(this)).Count != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_00db;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((MyidolTagDistributionItem)(this)).TagId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005b;
				case 2:
					num2 = ExprUtility.Xor((num2), (((MyidolTagDistributionItem)(this)).Count.GetHashCode()));
					goto IL_00db;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00db:
					num = 1;
					continue;
					IL_005b:
					num = 5;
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
						goto __obf_state_271_default;
			__obf_state_271_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((MyidolTagDistributionItem)(this)).TagId));
				goto IL_00d8;
			__obf_state_271_default:
				if (((MyidolTagDistributionItem)(this)).TagId != 0)
				{
					goto __obf_state_271_3;
				}
				goto IL_00d8;
			__obf_state_271_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_271_5:
				if (_unknownFields != null)
				{
					goto __obf_state_271_1;
				}
				return;
			__obf_state_271_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((MyidolTagDistributionItem)(this)).Count));
				goto IL_00e3;
			__obf_state_271_0:
				{
					if (((MyidolTagDistributionItem)(this)).Count != 0L)
					{
						goto __obf_state_271_4;
					}
					goto IL_00e3;
				}
			IL_00d8:
				goto __obf_state_271_0;
			IL_00e3:
				goto __obf_state_271_5;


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
				case 0:
					if (((MyidolTagDistributionItem)(this)).Count != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00d1;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((MyidolTagDistributionItem)(this)).Count))));
					goto IL_00d1;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((MyidolTagDistributionItem)(this)).TagId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((MyidolTagDistributionItem)(this)).TagId));
						goto IL_0026;
					}
					IL_0026:
					num = 0;
					continue;
					IL_00d1:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MyidolTagDistributionItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_272_default;
			__obf_state_272_3:
				if (((MyidolTagDistributionItem)(other)).Count != 0L)
				{
					goto __obf_state_272_1;
				}
				goto IL_003c;
			__obf_state_272_default:
				if (((MyidolTagDistributionItem)(other)).TagId != 0)
				{
					goto __obf_state_272_4;
				}
				goto IL_006b;
			__obf_state_272_4:
				((MyidolTagDistributionItem)(this)).TagId = (((MyidolTagDistributionItem)(other)).TagId);
				goto IL_006b;
			__obf_state_272_1:
				((MyidolTagDistributionItem)(this)).Count = (((MyidolTagDistributionItem)(other)).Count);
				goto IL_003c;
			__obf_state_272_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_272_2;
			IL_006b:
				goto __obf_state_272_3;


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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((MyidolTagDistributionItem)(this)).TagId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 3:
						((MyidolTagDistributionItem)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
