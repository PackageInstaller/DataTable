namespace Vcm.Protocol
{
	public sealed class ZoneMemoryCardRenameResp : IMessage<ZoneMemoryCardRenameResp>, IMessage, IEquatable<ZoneMemoryCardRenameResp>, IDeepCloneable<ZoneMemoryCardRenameResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMemoryCardRenameResp> _parser = new MessageParser<ZoneMemoryCardRenameResp>(() => new ZoneMemoryCardRenameResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int NameFieldNumber = 2;

		private string name_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMemoryCardRenameResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMemoryCardReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMemoryCardRenameResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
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
		public ZoneMemoryCardRenameResp()
		{
			name_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRenameResp(ZoneMemoryCardRenameResp other)
		{
			int num = 0;
			ZoneMemoryCardRenameResp zoneMemoryCardRenameResp3 = default;
			ZoneMemoryCardRenameResp zoneMemoryCardRenameResp = default;
			object obj = default;
			while (true)
			{
				ZoneMemoryCardRenameResp zoneMemoryCardRenameResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneMemoryCardRenameResp2 = zoneMemoryCardRenameResp3;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneMemoryCardRenameResp2 = zoneMemoryCardRenameResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					{
						zoneMemoryCardRenameResp.retInfo_ = (RetInfo)obj;
						name_ = other.name_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMemoryCardRenameResp = zoneMemoryCardRenameResp2;
					num = 1;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMemoryCardRenameResp3 = this;
					num = 2;
				}
				else
				{
					zoneMemoryCardRenameResp3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMemoryCardRenameResp Clone()
		{
			return new ZoneMemoryCardRenameResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMemoryCardRenameResp)(this)).Equals((ZoneMemoryCardRenameResp)(other as ZoneMemoryCardRenameResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMemoryCardRenameResp other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = (object.Equals(((ZoneMemoryCardRenameResp)(this)).RetInfo, ((ZoneMemoryCardRenameResp)(other)).RetInfo) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((ZoneMemoryCardRenameResp)(this)).Name != ((ZoneMemoryCardRenameResp)(other)).Name)) ? 3 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 7 : 5);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((ZoneMemoryCardRenameResp)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0085;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 3:
					num2 ^= ((ZoneMemoryCardRenameResp)(this)).RetInfo.GetHashCode();
					goto IL_0060;
				case 1:
					num2 ^= ((ZoneMemoryCardRenameResp)(this)).Name.GetHashCode();
					goto IL_0085;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0085:
					num = 5;
					continue;
					IL_0060:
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
						goto __obf_state_996_default;
			__obf_state_996_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_996_5:
				if (((ZoneMemoryCardRenameResp)(this)).Name.Length != 0)
				{
					goto __obf_state_996_1;
				}
				goto IL_00d9;
			__obf_state_996_2:
				if (_unknownFields != null)
				{
					goto __obf_state_996_0;
				}
				return;
			__obf_state_996_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneMemoryCardRenameResp)(this)).Name));
				goto IL_00d9;
			__obf_state_996_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMemoryCardRenameResp)(this)).RetInfo));
				goto IL_0047;
			__obf_state_996_default:
				{
					if (retInfo_ != null)
					{
						goto __obf_state_996_3;
					}
					goto IL_0047;
				}
			IL_0047:
				goto __obf_state_996_5;
			IL_00d9:
				goto __obf_state_996_2;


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
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneMemoryCardRenameResp)(this)).Name));
					goto IL_00c7;
				case 1:
					if (((ZoneMemoryCardRenameResp)(this)).Name.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c7;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMemoryCardRenameResp)(this)).RetInfo))));
					goto IL_004c;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00c7:
					num = 5;
					continue;
					IL_004c:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMemoryCardRenameResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_997_default;
			__obf_state_997_2:
				((RetInfo)(((ZoneMemoryCardRenameResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMemoryCardRenameResp)(other)).RetInfo));
				goto IL_00c1;
			__obf_state_997_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_997_4;
				}
				goto IL_00c1;
			__obf_state_997_3:
				((ZoneMemoryCardRenameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_007e;
			__obf_state_997_1:
				if (((ZoneMemoryCardRenameResp)(other)).Name.Length != 0)
				{
					goto __obf_state_997_5;
				}
				goto IL_0068;
			__obf_state_997_4:
				if (retInfo_ == null)
				{
					goto __obf_state_997_3;
				}
				goto IL_007e;
			__obf_state_997_5:
				((ZoneMemoryCardRenameResp)(this)).Name = (string)(((ZoneMemoryCardRenameResp)(other)).Name);
				goto IL_0068;
			__obf_state_997_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c1:
				goto __obf_state_997_1;
			IL_0068:
				goto __obf_state_997_6;
			IL_007e:
				goto __obf_state_997_2;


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
					case 4:
						((ZoneMemoryCardRenameResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00ae;
					case 3:
						num = ((num2 == (uint)18) ? 6 : 0);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 6:
						((ZoneMemoryCardRenameResp)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_00ae;
					case 1:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMemoryCardRenameResp)(this)).RetInfo));
							break;
						}
						IL_00ae:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
