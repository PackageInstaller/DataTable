namespace Vcm.Protocol
{
	public sealed class ZoneCultivateRedPointClearItem : IMessage<ZoneCultivateRedPointClearItem>, IMessage, IEquatable<ZoneCultivateRedPointClearItem>, IDeepCloneable<ZoneCultivateRedPointClearItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateRedPointClearItem> _parser = new MessageParser<ZoneCultivateRedPointClearItem>(() => new ZoneCultivateRedPointClearItem());

		private UnknownFieldSet _unknownFields;

		public const int RedPointIdFieldNumber = 1;

		private int redPointId_;

		public const int RedSysListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_redSysList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> redSysList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateRedPointClearItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[47];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateRedPointClearItem.Descriptor;

		[DebuggerNonUserCode]
		public int RedPointId
		{
			get
			{
				return redPointId_;
			}
			set
			{
				redPointId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> RedSysList => redSysList_;

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearItem(ZoneCultivateRedPointClearItem other)
			: this()
		{
			redPointId_ = other.redPointId_;
			redSysList_ = ((RepeatedField<int>)(other.redSysList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateRedPointClearItem Clone()
		{
			return new ZoneCultivateRedPointClearItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateRedPointClearItem)(this)).Equals((ZoneCultivateRedPointClearItem)(other as ZoneCultivateRedPointClearItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateRedPointClearItem other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!((RepeatedField<int>)(redSysList_)).Equals((RepeatedField<int>)(other.redSysList_))) ? 7 : 1);
					break;
				case 6:
					num = ((((ZoneCultivateRedPointClearItem)(this)).RedPointId == ((ZoneCultivateRedPointClearItem)(other)).RedPointId) ? 0 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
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
					num2 ^= redSysList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneCultivateRedPointClearItem)(this)).RedPointId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneCultivateRedPointClearItem)(this)).RedPointId.GetHashCode();
						goto IL_0079;
					}
					IL_0079:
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
						goto __obf_state_686_default;
			__obf_state_686_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_686_0:
				((RepeatedField<int>)(redSysList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_redSysList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_686_1;
				}
				return;
			__obf_state_686_default:
				if (((ZoneCultivateRedPointClearItem)(this)).RedPointId != 0)
				{
					goto __obf_state_686_2;
				}
				goto IL_001e;
			__obf_state_686_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateRedPointClearItem)(this)).RedPointId));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_686_0;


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
				case 0:
					num2 += ((RepeatedField<int>)(redSysList_)).CalculateSize((FieldCodec<int>)(_repeated_redSysList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateRedPointClearItem)(this)).RedPointId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b7;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateRedPointClearItem)(this)).RedPointId))));
					goto IL_00b7;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00b7:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateRedPointClearItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_687_default;
			__obf_state_687_default:
				if (((ZoneCultivateRedPointClearItem)(other)).RedPointId != 0)
				{
					goto __obf_state_687_1;
				}
				goto IL_0051;
			__obf_state_687_1:
				((ZoneCultivateRedPointClearItem)(this)).RedPointId = (((ZoneCultivateRedPointClearItem)(other)).RedPointId);
				goto IL_0051;
			__obf_state_687_0:
				{
					((RepeatedField<int>)(redSysList_)).Add((IEnumerable<int>)(other.redSysList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_687_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 6:
						((RepeatedField<int>)(redSysList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_redSysList_codec));
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((ZoneCultivateRedPointClearItem)(this)).RedPointId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 5);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							num = 0;
							continue;
						}
						goto IL_007a;
					case 0:
						{
							if (num2 != (uint)18)
							{
								num = 2;
								continue;
							}
							goto IL_007a;
						}
						IL_007a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
