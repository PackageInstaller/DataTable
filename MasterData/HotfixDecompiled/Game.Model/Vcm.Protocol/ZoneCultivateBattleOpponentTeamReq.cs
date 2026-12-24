namespace Vcm.Protocol
{
	public sealed class ZoneCultivateBattleOpponentTeamReq : IMessage<ZoneCultivateBattleOpponentTeamReq>, IMessage, IEquatable<ZoneCultivateBattleOpponentTeamReq>, IDeepCloneable<ZoneCultivateBattleOpponentTeamReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateBattleOpponentTeamReq> _parser = new MessageParser<ZoneCultivateBattleOpponentTeamReq>(() => new ZoneCultivateBattleOpponentTeamReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateBattleOpponentTeamReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2022886147), (-1018384833))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateBattleOpponentTeamReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamReq(ZoneCultivateBattleOpponentTeamReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateBattleOpponentTeamReq Clone()
		{
			return new ZoneCultivateBattleOpponentTeamReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateBattleOpponentTeamReq)(this)).Equals((ZoneCultivateBattleOpponentTeamReq)(other as ZoneCultivateBattleOpponentTeamReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateBattleOpponentTeamReq other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				case 2:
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				}
				break;
				IL_004d:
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
					if (_unknownFields != null)
					{
						goto IL_0049;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0049:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateBattleOpponentTeamReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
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
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
