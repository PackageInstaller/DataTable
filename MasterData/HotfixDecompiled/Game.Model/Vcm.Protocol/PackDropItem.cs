namespace Vcm.Protocol
{
	public sealed class PackDropItem : IMessage<PackDropItem>, IMessage, IEquatable<PackDropItem>, IDeepCloneable<PackDropItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PackDropItem> _parser = new MessageParser<PackDropItem>(() => new PackDropItem());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CountFieldNumber = 2;

		private int count_;

		public const int ReservedIdFieldNumber = 3;

		private int reservedId_;

		[DebuggerNonUserCode]
		public static MessageParser<PackDropItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1701099547), (-457783901))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PackDropItem.Descriptor;

		[DebuggerNonUserCode]
		public int Id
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
		public int ReservedId
		{
			get
			{
				return reservedId_;
			}
			set
			{
				reservedId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PackDropItem()
		{
		}

		[DebuggerNonUserCode]
		public PackDropItem(PackDropItem other)
			: this()
		{
			id_ = other.id_;
			count_ = other.count_;
			reservedId_ = other.reservedId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PackDropItem Clone()
		{
			return new PackDropItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PackDropItem)(this)).Equals((PackDropItem)(other as PackDropItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(PackDropItem other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 3 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((((PackDropItem)(this)).ReservedId != ((PackDropItem)(other)).ReservedId) ? 7 : 8);
					break;
				case 9:
					num = ((((PackDropItem)(this)).Id == ((PackDropItem)(other)).Id) ? 6 : 5);
					break;
				case 6:
					num = ((((PackDropItem)(this)).Count == ((PackDropItem)(other)).Count) ? 2 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 8:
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
				case 4:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((PackDropItem)(this)).Id.GetHashCode();
					goto IL_0051;
				case 2:
					num2 ^= ((PackDropItem)(this)).ReservedId.GetHashCode();
					goto IL_00a3;
				case 5:
					if (((PackDropItem)(this)).ReservedId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a3;
				case 7:
					num2 ^= ((PackDropItem)(this)).Count.GetHashCode();
					goto IL_0119;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((PackDropItem)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0051;
				case 6:
					{
						if (((PackDropItem)(this)).Count != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0119;
					}
					IL_0051:
					num = 6;
					continue;
					IL_0119:
					num = 5;
					continue;
					IL_00a3:
					num = 4;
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
						goto __obf_state_118_default;
			__obf_state_118_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_118_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PackDropItem)(this)).Count));
				goto IL_0152;
			__obf_state_118_1:
				if (_unknownFields != null)
				{
					goto __obf_state_118_3;
				}
				return;
			__obf_state_118_default:
				if (((PackDropItem)(this)).Id != 0)
				{
					goto __obf_state_118_6;
				}
				goto IL_0095;
			__obf_state_118_2:
				if (((PackDropItem)(this)).ReservedId != 0)
				{
					goto __obf_state_118_0;
				}
				goto IL_0077;
			__obf_state_118_5:
				if (((PackDropItem)(this)).Count != 0)
				{
					goto __obf_state_118_7;
				}
				goto IL_0152;
			__obf_state_118_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PackDropItem)(this)).Id));
				goto IL_0095;
			__obf_state_118_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PackDropItem)(this)).ReservedId));
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_118_1;
			IL_0152:
				goto __obf_state_118_2;
			IL_0095:
				goto __obf_state_118_5;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PackDropItem)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0174;
				case 1:
					if (((PackDropItem)(this)).Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_017f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PackDropItem)(this)).Id));
					goto IL_0174;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PackDropItem)(this)).ReservedId))));
					goto IL_018a;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PackDropItem)(this)).Count))))));
					goto IL_017f;
				case 5:
					{
						if (((PackDropItem)(this)).ReservedId != 0)
						{
							num = 6;
							continue;
						}
						goto IL_018a;
					}
					IL_018a:
					num = 4;
					continue;
					IL_0174:
					num = 1;
					continue;
					IL_017f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PackDropItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_119_default;
			__obf_state_119_2:
				((PackDropItem)(this)).ReservedId = (((PackDropItem)(other)).ReservedId);
				goto IL_00c2;
			__obf_state_119_0:
				((PackDropItem)(this)).Id = (((PackDropItem)(other)).Id);
				goto IL_004a;
			__obf_state_119_4:
				((PackDropItem)(this)).Count = (((PackDropItem)(other)).Count);
				goto IL_0083;
			__obf_state_119_5:
				if (((PackDropItem)(other)).Count != 0)
				{
					goto __obf_state_119_4;
				}
				goto IL_0083;
			__obf_state_119_default:
				if (((PackDropItem)(other)).Id != 0)
				{
					goto __obf_state_119_0;
				}
				goto IL_004a;
			__obf_state_119_6:
				if (((PackDropItem)(other)).ReservedId != 0)
				{
					goto __obf_state_119_2;
				}
				goto IL_00c2;
			__obf_state_119_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_119_5;
			IL_00c2:
				goto __obf_state_119_3;
			IL_0083:
				goto __obf_state_119_6;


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
					case 3:
						((PackDropItem)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 4);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((PackDropItem)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)16) ? 3 : 2);
						continue;
					case 4:
						((PackDropItem)(this)).ReservedId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
