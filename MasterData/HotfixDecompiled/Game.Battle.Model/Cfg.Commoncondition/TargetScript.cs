namespace Cfg.Commoncondition
{
	public sealed class TargetScript : IMessage<TargetScript>, IMessage, IEquatable<TargetScript>, IDeepCloneable<TargetScript>, IBufferMessage
	{
		private static readonly MessageParser<TargetScript> _parser = new MessageParser<TargetScript>(() => new TargetScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_scriptIDList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> scriptIDList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<TargetScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TargetScript.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ScriptIDList => scriptIDList_;

		[DebuggerNonUserCode]
		public TargetScript()
		{
		}

		[DebuggerNonUserCode]
		public TargetScript(TargetScript other)
			: this()
		{
			scriptIDList_ = ((RepeatedField<int>)(other.scriptIDList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TargetScript Clone()
		{
			return new TargetScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TargetScript)(this)).Equals((Cfg.Commoncondition.TargetScript)(other as TargetScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(TargetScript other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<int>)(scriptIDList_)).Equals((RepeatedField<int>)(other.scriptIDList_)) ? 0 : 3);
					break;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= scriptIDList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<int>)(scriptIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scriptIDList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
			}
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
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(scriptIDList_)).CalculateSize((FieldCodec<int>)(_repeated_scriptIDList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TargetScript other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(scriptIDList_)).Add((IEnumerable<int>)(other.scriptIDList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (num2 != (uint)8)
						{
							num = 3;
							continue;
						}
						goto IL_00a0;
					case 2:
						((RepeatedField<int>)(scriptIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scriptIDList_codec));
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if (num2 != (uint)(10))
						{
							num = 4;
							continue;
						}
						goto IL_00a0;
					case 0:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 1;
							continue;
						}
						IL_00a0:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
