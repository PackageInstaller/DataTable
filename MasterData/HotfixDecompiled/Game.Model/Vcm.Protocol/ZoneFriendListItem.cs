namespace Vcm.Protocol
{
	public sealed class ZoneFriendListItem : IMessage<ZoneFriendListItem>, IMessage, IEquatable<ZoneFriendListItem>, IDeepCloneable<ZoneFriendListItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFriendListItem> _parser = new MessageParser<ZoneFriendListItem>(() => new ZoneFriendListItem());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private ulong id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int SortTimeFieldNumber = 3;

		private long sortTime_;

		public const int MessageFieldNumber = 4;

		private string message_ = "";

		public const int IsOnlineFieldNumber = 5;

		private bool isOnline_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFriendListItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[29];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFriendListItem.Descriptor;

		[DebuggerNonUserCode]
		public ulong Id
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
		public long SortTime
		{
			get
			{
				return sortTime_;
			}
			set
			{
				sortTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Message
		{
			get
			{
				return message_;
			}
			set
			{
				message_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool IsOnline
		{
			get
			{
				return isOnline_;
			}
			set
			{
				isOnline_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFriendListItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFriendListItem(ZoneFriendListItem other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			sortTime_ = other.sortTime_;
			message_ = other.message_;
			isOnline_ = other.isOnline_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFriendListItem Clone()
		{
			return new ZoneFriendListItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFriendListItem)(this)).Equals((ZoneFriendListItem)(other as ZoneFriendListItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFriendListItem other)
		{
			int num = ((other != null) ? 4 : 11);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneFriendListItem)(this)).IsOnline != ((ZoneFriendListItem)(other)).IsOnline) ? 1 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneFriendListItem)(this)).Name != ((ZoneFriendListItem)(other)).Name) ? 6 : 8);
					break;
				case 4:
					num = ((other == this) ? 12 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 12:
					return (byte)(1) != 0;
				case 3:
					num = ((((ZoneFriendListItem)(this)).Id == ((ZoneFriendListItem)(other)).Id) ? 2 : 13);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneFriendListItem)(this)).Message != ((ZoneFriendListItem)(other)).Message) ? 7 : 0);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((ZoneFriendListItem)(this)).SortTime != ((ZoneFriendListItem)(other)).SortTime) ? 5 : 9);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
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
					if (((ZoneFriendListItem)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0169;
				case 7:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneFriendListItem)(this)).Id != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_015d;
				case 10:
					num2 ^= ((ZoneFriendListItem)(this)).SortTime.GetHashCode();
					goto IL_0040;
				case 5:
					num2 ^= ((ZoneFriendListItem)(this)).Message.GetHashCode();
					goto IL_01c9;
				case 11:
					if (((ZoneFriendListItem)(this)).SortTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_0040;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (((ZoneFriendListItem)(this)).Message.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01c9;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendListItem)(this)).Id.GetHashCode()));
					goto IL_015d;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneFriendListItem)(this)).Name.GetHashCode()));
					goto IL_0169;
				case 2:
					num2 ^= ((ZoneFriendListItem)(this)).IsOnline.GetHashCode();
					goto IL_0175;
				case 8:
					{
						if (((ZoneFriendListItem)(this)).IsOnline)
						{
							num = 2;
							continue;
						}
						goto IL_0175;
					}
					IL_015d:
					num = 3;
					continue;
					IL_0175:
					num = 7;
					continue;
					IL_0169:
					num = 11;
					continue;
					IL_01c9:
					num = 8;
					continue;
					IL_0040:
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
						goto __obf_state_80_default;
			__obf_state_80_5:
				if (_unknownFields != null)
				{
					goto __obf_state_80_3;
				}
				return;
			__obf_state_80_4:
				if (((ZoneFriendListItem)(this)).Message.Length != 0)
				{
					goto __obf_state_80_2;
				}
				goto IL_0041;
			__obf_state_80_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFriendListItem)(this)).Message));
				goto IL_0041;
			__obf_state_80_9:
				if (((ZoneFriendListItem)(this)).SortTime != 0L)
				{
					goto __obf_state_80_7;
				}
				goto IL_0213;
			__obf_state_80_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneFriendListItem)(this)).SortTime));
				goto IL_0213;
			__obf_state_80_default:
				if (((ZoneFriendListItem)(this)).Id != 0L)
				{
					goto __obf_state_80_1;
				}
				goto IL_0172;
			__obf_state_80_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((ZoneFriendListItem)(this)).Id));
				goto IL_0172;
			__obf_state_80_11:
				if (((ZoneFriendListItem)(this)).IsOnline)
				{
					goto __obf_state_80_6;
				}
				goto IL_00c8;
			__obf_state_80_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneFriendListItem)(this)).IsOnline ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00c8;
			__obf_state_80_8:
				if (((ZoneFriendListItem)(this)).Name.Length != 0)
				{
					goto __obf_state_80_10;
				}
				goto IL_0208;
			__obf_state_80_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_80_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneFriendListItem)(this)).Name));
					goto IL_0208;
				}
			IL_0208:
				goto __obf_state_80_9;
			IL_00c8:
				goto __obf_state_80_5;
			IL_0172:
				goto __obf_state_80_8;
			IL_0041:
				goto __obf_state_80_11;
			IL_0213:
				goto __obf_state_80_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((ZoneFriendListItem)(this)).Message))));
					goto IL_00bb;
				case 0:
					if (((ZoneFriendListItem)(this)).IsOnline)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneFriendListItem)(this)).SortTime));
					goto IL_008f;
				case 11:
					if (((ZoneFriendListItem)(this)).SortTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_008f;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (((ZoneFriendListItem)(this)).Message.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bb;
				case 3:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00b0;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt64Size((((ZoneFriendListItem)(this)).Id));
					goto IL_009a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneFriendListItem)(this)).Id != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_009a;
				case 9:
					if (((ZoneFriendListItem)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneFriendListItem)(this)).Name))))));
						goto IL_0041;
					}
					IL_008f:
					num = 2;
					continue;
					IL_0041:
					num = 11;
					continue;
					IL_009a:
					num = 9;
					continue;
					IL_00bb:
					num = 0;
					continue;
					IL_00b0:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFriendListItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_81_default;
			__obf_state_81_6:
				if (((ZoneFriendListItem)(other)).Message.Length != 0)
				{
					goto __obf_state_81_2;
				}
				goto IL_012e;
			__obf_state_81_2:
				((ZoneFriendListItem)(this)).Message = (string)(((ZoneFriendListItem)(other)).Message);
				goto IL_012e;
			__obf_state_81_8:
				((ZoneFriendListItem)(this)).Name = (string)(((ZoneFriendListItem)(other)).Name);
				goto IL_00e7;
			__obf_state_81_5:
				if (((ZoneFriendListItem)(other)).IsOnline)
				{
					goto __obf_state_81_0;
				}
				goto IL_00c4;
			__obf_state_81_10:
				((ZoneFriendListItem)(this)).SortTime = (((ZoneFriendListItem)(other)).SortTime);
				goto IL_009f;
			__obf_state_81_1:
				if (((ZoneFriendListItem)(other)).Name.Length != 0)
				{
					goto __obf_state_81_8;
				}
				goto IL_00e7;
			__obf_state_81_default:
				if (((ZoneFriendListItem)(other)).Id != 0L)
				{
					goto __obf_state_81_3;
				}
				goto IL_015a;
			__obf_state_81_9:
				if (((ZoneFriendListItem)(other)).SortTime != 0L)
				{
					goto __obf_state_81_10;
				}
				goto IL_009f;
			__obf_state_81_0:
				((ZoneFriendListItem)(this)).IsOnline = ((((ZoneFriendListItem)(other)).IsOnline ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c4;
			__obf_state_81_3:
				((ZoneFriendListItem)(this)).Id = (((ZoneFriendListItem)(other)).Id);
				goto IL_015a;
			__obf_state_81_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e7:
				goto __obf_state_81_9;
			IL_015a:
				goto __obf_state_81_1;
			IL_009f:
				goto __obf_state_81_6;
			IL_012e:
				goto __obf_state_81_5;
			IL_00c4:
				goto __obf_state_81_4;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 != (uint)(40))
						{
							goto IL_0105;
						}
						num = 0;
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)18) ? 2 : 12);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						num = ((num2 == (uint)(24)) ? 11 : 8);
						continue;
					case 11:
						((ZoneFriendListItem)(this)).SortTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 12:
						num = ((num2 != (uint)8) ? 7 : 10);
						continue;
					case 8:
						num = ((num2 != (uint)34) ? 3 : 6);
						continue;
					case 5:
						((ZoneFriendListItem)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						((ZoneFriendListItem)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 6:
						((ZoneFriendListItem)(this)).Message = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						if (num2 == (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_0105;
					case 0:
						{
							((ZoneFriendListItem)(this)).IsOnline = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
							break;
						}
						IL_0105:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
