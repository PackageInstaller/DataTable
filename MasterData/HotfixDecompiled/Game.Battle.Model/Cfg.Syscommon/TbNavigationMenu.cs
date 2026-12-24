namespace Cfg.Syscommon
{
	public sealed class TbNavigationMenu : IMessage<TbNavigationMenu>, IMessage, IEquatable<TbNavigationMenu>, IDeepCloneable<TbNavigationMenu>, IBufferMessage
	{
		private static readonly MessageParser<TbNavigationMenu> _parser = new MessageParser<TbNavigationMenu>(() => new TbNavigationMenu());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CNavigationMenu> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Syscommon.CNavigationMenu>)(Cfg.Syscommon.CNavigationMenu.Parser));

		private readonly RepeatedField<CNavigationMenu> dataList_ = new RepeatedField<CNavigationMenu>();

		[DebuggerNonUserCode]
		public static MessageParser<TbNavigationMenu> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.TbNavigationMenu.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CNavigationMenu> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbNavigationMenu()
		{
		}

		[DebuggerNonUserCode]
		public TbNavigationMenu(TbNavigationMenu other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbNavigationMenu Clone()
		{
			return new TbNavigationMenu(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.TbNavigationMenu)(this)).Equals((Cfg.Syscommon.TbNavigationMenu)(other as TbNavigationMenu));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbNavigationMenu other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(dataList_)).Equals((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(other.dataList_)) ? 4 : 1);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Syscommon.CNavigationMenu>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(dataList_)).CalculateSize((FieldCodec<Cfg.Syscommon.CNavigationMenu>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbNavigationMenu other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(dataList_)).Add((IEnumerable<Cfg.Syscommon.CNavigationMenu>)(other.dataList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<Cfg.Syscommon.CNavigationMenu>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Syscommon.CNavigationMenu>)(_repeated_dataList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
