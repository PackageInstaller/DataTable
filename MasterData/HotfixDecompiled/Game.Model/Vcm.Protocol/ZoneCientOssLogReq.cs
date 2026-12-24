namespace Vcm.Protocol
{
	public sealed class ZoneCientOssLogReq : IMessage<ZoneCientOssLogReq>, IMessage, IEquatable<ZoneCientOssLogReq>, IDeepCloneable<ZoneCientOssLogReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCientOssLogReq> _parser = new MessageParser<ZoneCientOssLogReq>(() => new ZoneCientOssLogReq());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private int type_;

		public const int LogArgsFieldNumber = 2;

		private string logArgs_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCientOssLogReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCientOssLogReq.Descriptor;

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string LogArgs
		{
			get
			{
				return logArgs_;
			}
			set
			{
				logArgs_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneCientOssLogReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCientOssLogReq(ZoneCientOssLogReq other)
			: this()
		{
			type_ = other.type_;
			logArgs_ = other.logArgs_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCientOssLogReq Clone()
		{
			return new ZoneCientOssLogReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCientOssLogReq)(this)).Equals((ZoneCientOssLogReq)(other as ZoneCientOssLogReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCientOssLogReq other)
		{
			int num = ((other != null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!(((ZoneCientOssLogReq)(this)).LogArgs != ((ZoneCientOssLogReq)(other)).LogArgs)) ? 3 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneCientOssLogReq)(this)).Type == ((ZoneCientOssLogReq)(other)).Type) ? 0 : 6);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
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
					if (((ZoneCientOssLogReq)(this)).LogArgs.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0045;
				case 0:
					num2 ^= ((ZoneCientOssLogReq)(this)).Type.GetHashCode();
					goto IL_0065;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneCientOssLogReq)(this)).LogArgs.GetHashCode();
					goto IL_0045;
				default:
					{
						num2 = 1;
						if (((ZoneCientOssLogReq)(this)).Type != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0065;
					}
					IL_0045:
					num = 4;
					continue;
					IL_0065:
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
						goto __obf_state_539_default;
			__obf_state_539_3:
				if (_unknownFields != null)
				{
					goto __obf_state_539_1;
				}
				return;
			__obf_state_539_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCientOssLogReq)(this)).LogArgs));
				goto IL_00c2;
			__obf_state_539_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCientOssLogReq)(this)).Type));
				goto IL_0099;
			__obf_state_539_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_539_0:
				if (((ZoneCientOssLogReq)(this)).LogArgs.Length != 0)
				{
					goto __obf_state_539_5;
				}
				goto IL_00c2;
			__obf_state_539_default:
				{
					if (((ZoneCientOssLogReq)(this)).Type != 0)
					{
						goto __obf_state_539_2;
					}
					goto IL_0099;
				}
			IL_00c2:
				goto __obf_state_539_3;
			IL_0099:
				goto __obf_state_539_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ZoneCientOssLogReq)(this)).LogArgs.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0094;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCientOssLogReq)(this)).Type))));
					goto IL_00ba;
				default:
					num2 = 0;
					if (((ZoneCientOssLogReq)(this)).Type != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ba;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneCientOssLogReq)(this)).LogArgs));
					goto IL_0094;
				case 4:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0094:
					num = 4;
					continue;
					IL_00ba:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCientOssLogReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_540_default;
			__obf_state_540_2:
				((ZoneCientOssLogReq)(this)).LogArgs = (string)(((ZoneCientOssLogReq)(other)).LogArgs);
				goto IL_0094;
			__obf_state_540_3:
				((ZoneCientOssLogReq)(this)).Type = (((ZoneCientOssLogReq)(other)).Type);
				goto IL_0078;
			__obf_state_540_default:
				if (((ZoneCientOssLogReq)(other)).Type != 0)
				{
					goto __obf_state_540_3;
				}
				goto IL_0078;
			__obf_state_540_0:
				if (((ZoneCientOssLogReq)(other)).LogArgs.Length != 0)
				{
					goto __obf_state_540_2;
				}
				goto IL_0094;
			__obf_state_540_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0094:
				goto __obf_state_540_4;
			IL_0078:
				goto __obf_state_540_0;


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
					case 1:
						((ZoneCientOssLogReq)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 4:
						((ZoneCientOssLogReq)(this)).LogArgs = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 != (uint)18) ? 5 : 4);
						continue;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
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
