namespace Vcm.Protocol
{
	public sealed class ZoneActVtuberBlessItem : IMessage<ZoneActVtuberBlessItem>, IMessage, IEquatable<ZoneActVtuberBlessItem>, IDeepCloneable<ZoneActVtuberBlessItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActVtuberBlessItem> _parser = new MessageParser<ZoneActVtuberBlessItem>(() => new ZoneActVtuberBlessItem());

		private UnknownFieldSet _unknownFields;

		public const int UniqueIdFieldNumber = 1;

		private long uniqueId_;

		public const int PermillageFieldNumber = 2;

		private int permillage_;

		public const int TextFieldNumber = 3;

		private string text_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActVtuberBlessItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[25];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActVtuberBlessItem.Descriptor;

		[DebuggerNonUserCode]
		public long UniqueId
		{
			get
			{
				return uniqueId_;
			}
			set
			{
				uniqueId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Permillage
		{
			get
			{
				return permillage_;
			}
			set
			{
				permillage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Text
		{
			get
			{
				return text_;
			}
			set
			{
				text_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessItem(ZoneActVtuberBlessItem other)
			: this()
		{
			uniqueId_ = other.uniqueId_;
			permillage_ = other.permillage_;
			text_ = other.text_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessItem Clone()
		{
			return new ZoneActVtuberBlessItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActVtuberBlessItem)(this)).Equals((ZoneActVtuberBlessItem)(other as ZoneActVtuberBlessItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActVtuberBlessItem other)
		{
			int num = ((other != null) ? 3 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((!(((ZoneActVtuberBlessItem)(this)).Text != ((ZoneActVtuberBlessItem)(other)).Text)) ? 8 : 4);
					break;
				case 6:
					num = ((((ZoneActVtuberBlessItem)(this)).Permillage != ((ZoneActVtuberBlessItem)(other)).Permillage) ? 5 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 9 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((ZoneActVtuberBlessItem)(this)).UniqueId == ((ZoneActVtuberBlessItem)(other)).UniqueId) ? 6 : 1);
					break;
				case 8:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 ^= ((ZoneActVtuberBlessItem)(this)).Permillage.GetHashCode();
					goto IL_00ed;
				case 2:
					num2 ^= ((ZoneActVtuberBlessItem)(this)).Text.GetHashCode();
					goto IL_00e2;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((ZoneActVtuberBlessItem)(this)).UniqueId.GetHashCode();
					goto IL_00f8;
				case 7:
					if (((ZoneActVtuberBlessItem)(this)).Text.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e2;
				default:
					num2 = 1;
					if (((ZoneActVtuberBlessItem)(this)).UniqueId != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_00f8;
				case 6:
					{
						if (((ZoneActVtuberBlessItem)(this)).Permillage != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00ed;
					}
					IL_00ed:
					num = 7;
					continue;
					IL_00f8:
					num = 6;
					continue;
					IL_00e2:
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
						goto __obf_state_374_default;
			__obf_state_374_1:
				if (_unknownFields != null)
				{
					goto __obf_state_374_2;
				}
				return;
			__obf_state_374_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_374_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneActVtuberBlessItem)(this)).UniqueId));
				goto IL_0100;
			__obf_state_374_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneActVtuberBlessItem)(this)).Text));
				goto IL_0031;
			__obf_state_374_7:
				if (((ZoneActVtuberBlessItem)(this)).Text.Length != 0)
				{
					goto __obf_state_374_5;
				}
				goto IL_0031;
			__obf_state_374_default:
				if (((ZoneActVtuberBlessItem)(this)).UniqueId != 0L)
				{
					goto __obf_state_374_4;
				}
				goto IL_0100;
			__obf_state_374_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActVtuberBlessItem)(this)).Permillage));
				goto IL_0074;
			__obf_state_374_0:
				{
					if (((ZoneActVtuberBlessItem)(this)).Permillage != 0)
					{
						goto __obf_state_374_6;
					}
					goto IL_0074;
				}
			IL_0100:
				goto __obf_state_374_0;
			IL_0074:
				goto __obf_state_374_7;
			IL_0031:
				goto __obf_state_374_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneActVtuberBlessItem)(this)).Text));
					goto IL_0036;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneActVtuberBlessItem)(this)).UniqueId != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_011b;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneActVtuberBlessItem)(this)).Permillage))))));
					goto IL_00cf;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if (((ZoneActVtuberBlessItem)(this)).Permillage != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00cf;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneActVtuberBlessItem)(this)).UniqueId))));
					goto IL_011b;
				case 3:
					{
						if (((ZoneActVtuberBlessItem)(this)).Text.Length != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0036;
					}
					IL_011b:
					num = 1;
					continue;
					IL_00cf:
					num = 3;
					continue;
					IL_0036:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActVtuberBlessItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_375_default;
			__obf_state_375_3:
				if (((ZoneActVtuberBlessItem)(other)).Text.Length != 0)
				{
					goto __obf_state_375_1;
				}
				goto IL_0032;
			__obf_state_375_0:
				((ZoneActVtuberBlessItem)(this)).Permillage = (((ZoneActVtuberBlessItem)(other)).Permillage);
				goto IL_0057;
			__obf_state_375_1:
				((ZoneActVtuberBlessItem)(this)).Text = (string)(((ZoneActVtuberBlessItem)(other)).Text);
				goto IL_0032;
			__obf_state_375_6:
				((ZoneActVtuberBlessItem)(this)).UniqueId = (((ZoneActVtuberBlessItem)(other)).UniqueId);
				goto IL_00c6;
			__obf_state_375_default:
				if (((ZoneActVtuberBlessItem)(other)).UniqueId != 0L)
				{
					goto __obf_state_375_6;
				}
				goto IL_00c6;
			__obf_state_375_4:
				if (((ZoneActVtuberBlessItem)(other)).Permillage != 0)
				{
					goto __obf_state_375_0;
				}
				goto IL_0057;
			__obf_state_375_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0032:
				goto __obf_state_375_5;
			IL_00c6:
				goto __obf_state_375_4;
			IL_0057:
				goto __obf_state_375_3;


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
					case 7:
						((ZoneActVtuberBlessItem)(this)).UniqueId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						((ZoneActVtuberBlessItem)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((ZoneActVtuberBlessItem)(this)).Permillage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(26)) ? 2 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 7 : 6);
						continue;
					case 6:
						num = ((num2 == (uint)16) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
