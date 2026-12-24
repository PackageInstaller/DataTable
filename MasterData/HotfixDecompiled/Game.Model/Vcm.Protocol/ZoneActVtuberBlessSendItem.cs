namespace Vcm.Protocol
{
	public sealed class ZoneActVtuberBlessSendItem : IMessage<ZoneActVtuberBlessSendItem>, IMessage, IEquatable<ZoneActVtuberBlessSendItem>, IDeepCloneable<ZoneActVtuberBlessSendItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActVtuberBlessSendItem> _parser = new MessageParser<ZoneActVtuberBlessSendItem>(() => new ZoneActVtuberBlessSendItem());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int UniqueIdFieldNumber = 2;

		private long uniqueId_;

		public const int PermillageFieldNumber = 3;

		private int permillage_;

		public const int TextFieldNumber = 4;

		private string text_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActVtuberBlessSendItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActVtuberBlessSendItem.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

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
		public ZoneActVtuberBlessSendItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendItem(ZoneActVtuberBlessSendItem other)
			: this()
		{
			ipId_ = other.ipId_;
			uniqueId_ = other.uniqueId_;
			permillage_ = other.permillage_;
			text_ = other.text_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneActVtuberBlessSendItem Clone()
		{
			return new ZoneActVtuberBlessSendItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActVtuberBlessSendItem)(this)).Equals((ZoneActVtuberBlessSendItem)(other as ZoneActVtuberBlessSendItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActVtuberBlessSendItem other)
		{
			int num = ((other == null) ? 11 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((ZoneActVtuberBlessSendItem)(this)).IpId == ((ZoneActVtuberBlessSendItem)(other)).IpId) ? 7 : 9);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneActVtuberBlessSendItem)(this)).Permillage == ((ZoneActVtuberBlessSendItem)(other)).Permillage) ? 1 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other == this) ? 3 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					num = ((!(((ZoneActVtuberBlessSendItem)(this)).Text != ((ZoneActVtuberBlessSendItem)(other)).Text)) ? 0 : 8);
					break;
				case 7:
					num = ((((ZoneActVtuberBlessSendItem)(this)).UniqueId == ((ZoneActVtuberBlessSendItem)(other)).UniqueId) ? 10 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((ZoneActVtuberBlessSendItem)(this)).IpId.GetHashCode();
					goto IL_00b5;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneActVtuberBlessSendItem)(this)).Permillage.GetHashCode()));
					goto IL_00c0;
				case 9:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneActVtuberBlessSendItem)(this)).UniqueId.GetHashCode();
					goto IL_009f;
				case 8:
					if (((ZoneActVtuberBlessSendItem)(this)).UniqueId != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_009f;
				default:
					num2 = 1;
					if (((ZoneActVtuberBlessSendItem)(this)).IpId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00b5;
				case 4:
					if (((ZoneActVtuberBlessSendItem)(this)).Text.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00cb;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((ZoneActVtuberBlessSendItem)(this)).Permillage != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c0;
				case 1:
					{
						num2 ^= ((ZoneActVtuberBlessSendItem)(this)).Text.GetHashCode();
						goto IL_00cb;
					}
					IL_00b5:
					num = 8;
					continue;
					IL_00cb:
					num = 9;
					continue;
					IL_00c0:
					num = 4;
					continue;
					IL_009f:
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
						goto __obf_state_379_default;
			__obf_state_379_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActVtuberBlessSendItem)(this)).IpId));
				goto IL_0102;
			__obf_state_379_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActVtuberBlessSendItem)(this)).Permillage));
				goto IL_00f7;
			__obf_state_379_1:
				if (((ZoneActVtuberBlessSendItem)(this)).UniqueId != 0L)
				{
					goto __obf_state_379_4;
				}
				goto IL_012a;
			__obf_state_379_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneActVtuberBlessSendItem)(this)).UniqueId));
				goto IL_012a;
			__obf_state_379_3:
				if (_unknownFields != null)
				{
					goto __obf_state_379_6;
				}
				return;
			__obf_state_379_default:
				if (((ZoneActVtuberBlessSendItem)(this)).IpId != 0)
				{
					goto __obf_state_379_8;
				}
				goto IL_0102;
			__obf_state_379_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneActVtuberBlessSendItem)(this)).Text));
				goto IL_010d;
			__obf_state_379_0:
				if (((ZoneActVtuberBlessSendItem)(this)).Text.Length != 0)
				{
					goto __obf_state_379_2;
				}
				goto IL_010d;
			__obf_state_379_9:
				if (((ZoneActVtuberBlessSendItem)(this)).Permillage != 0)
				{
					goto __obf_state_379_5;
				}
				goto IL_00f7;
			__obf_state_379_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_012a:
				goto __obf_state_379_9;
			IL_010d:
				goto __obf_state_379_3;
			IL_00f7:
				goto __obf_state_379_0;
			IL_0102:
				goto __obf_state_379_1;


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
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneActVtuberBlessSendItem)(this)).Permillage))));
					goto IL_0174;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneActVtuberBlessSendItem)(this)).IpId))))));
					goto IL_0169;
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneActVtuberBlessSendItem)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0169;
				case 9:
					if (((ZoneActVtuberBlessSendItem)(this)).Permillage != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0174;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((ZoneActVtuberBlessSendItem)(this)).UniqueId))));
					goto IL_0115;
				case 4:
					if (((ZoneActVtuberBlessSendItem)(this)).UniqueId != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0115;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((ZoneActVtuberBlessSendItem)(this)).Text.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_017f;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneActVtuberBlessSendItem)(this)).Text))));
						goto IL_017f;
					}
					IL_0174:
					num = 5;
					continue;
					IL_017f:
					num = 7;
					continue;
					IL_0115:
					num = 9;
					continue;
					IL_0169:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActVtuberBlessSendItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_380_default;
			__obf_state_380_3:
				((ZoneActVtuberBlessSendItem)(this)).UniqueId = (((ZoneActVtuberBlessSendItem)(other)).UniqueId);
				goto IL_00a2;
			__obf_state_380_6:
				((ZoneActVtuberBlessSendItem)(this)).Text = (string)(((ZoneActVtuberBlessSendItem)(other)).Text);
				goto IL_0139;
			__obf_state_380_5:
				if (((ZoneActVtuberBlessSendItem)(other)).Permillage != 0)
				{
					goto __obf_state_380_1;
				}
				goto IL_006d;
			__obf_state_380_8:
				if (((ZoneActVtuberBlessSendItem)(other)).Text.Length != 0)
				{
					goto __obf_state_380_6;
				}
				goto IL_0139;
			__obf_state_380_4:
				((ZoneActVtuberBlessSendItem)(this)).IpId = (((ZoneActVtuberBlessSendItem)(other)).IpId);
				goto IL_0097;
			__obf_state_380_default:
				if (((ZoneActVtuberBlessSendItem)(other)).IpId != 0)
				{
					goto __obf_state_380_4;
				}
				goto IL_0097;
			__obf_state_380_7:
				if (((ZoneActVtuberBlessSendItem)(other)).UniqueId != 0L)
				{
					goto __obf_state_380_3;
				}
				goto IL_00a2;
			__obf_state_380_1:
				((ZoneActVtuberBlessSendItem)(this)).Permillage = (((ZoneActVtuberBlessSendItem)(other)).Permillage);
				goto IL_006d;
			__obf_state_380_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0139:
				goto __obf_state_380_2;
			IL_0097:
				goto __obf_state_380_7;
			IL_00a2:
				goto __obf_state_380_5;
			IL_006d:
				goto __obf_state_380_8;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 9:
						((ZoneActVtuberBlessSendItem)(this)).Text = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 7:
						num = ((num2 != (uint)(24)) ? 2 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 10:
						((ZoneActVtuberBlessSendItem)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_0052;
						}
						num = 0;
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 1);
						continue;
					case 2:
						if (num2 == (uint)34)
						{
							num = 9;
							continue;
						}
						goto IL_0052;
					case 1:
						num = ((num2 != (uint)8) ? 5 : 10);
						continue;
					case 3:
						((ZoneActVtuberBlessSendItem)(this)).Permillage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						{
							((ZoneActVtuberBlessSendItem)(this)).UniqueId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
							break;
						}
						IL_0052:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
