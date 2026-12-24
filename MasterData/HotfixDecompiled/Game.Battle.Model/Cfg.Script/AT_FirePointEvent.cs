namespace Cfg.Script
{
	public sealed class AT_FirePointEvent : IMessage<AT_FirePointEvent>, IMessage, IEquatable<AT_FirePointEvent>, IDeepCloneable<AT_FirePointEvent>, IBufferMessage
	{
		private static readonly MessageParser<AT_FirePointEvent> _parser = new MessageParser<AT_FirePointEvent>(() => new AT_FirePointEvent());

		private UnknownFieldSet _unknownFields;

		public const int EvtIDFieldNumber = 1;

		private int evtID_;

		public const int IsTeamEventFieldNumber = 2;

		private bool isTeamEvent_;

		public const int IsEnemyEventFieldNumber = 3;

		private bool isEnemyEvent_;

		[DebuggerNonUserCode]
		public static MessageParser<AT_FirePointEvent> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.AT_FirePointEvent.Descriptor;

		[DebuggerNonUserCode]
		public int EvtID
		{
			get
			{
				return evtID_;
			}
			set
			{
				evtID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsTeamEvent
		{
			get
			{
				return isTeamEvent_;
			}
			set
			{
				isTeamEvent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnemyEvent
		{
			get
			{
				return isEnemyEvent_;
			}
			set
			{
				isEnemyEvent_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AT_FirePointEvent()
		{
		}

		[DebuggerNonUserCode]
		public AT_FirePointEvent(AT_FirePointEvent other)
			: this()
		{
			evtID_ = other.evtID_;
			isTeamEvent_ = other.isTeamEvent_;
			isEnemyEvent_ = other.isEnemyEvent_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AT_FirePointEvent Clone()
		{
			return new AT_FirePointEvent(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.AT_FirePointEvent)(this)).Equals((Cfg.Script.AT_FirePointEvent)(other as AT_FirePointEvent));
		}

		[DebuggerNonUserCode]
		public bool Equals(AT_FirePointEvent other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent != ((Cfg.Script.AT_FirePointEvent)(other)).IsEnemyEvent) ? 6 : 3);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 4 : 8);
					break;
				case 8:
					num = ((((Cfg.Script.AT_FirePointEvent)(this)).EvtID == ((Cfg.Script.AT_FirePointEvent)(other)).EvtID) ? 9 : 5);
					break;
				case 9:
					num = ((((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent == ((Cfg.Script.AT_FirePointEvent)(other)).IsTeamEvent) ? 7 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent.GetHashCode();
					goto IL_0120;
				default:
					num2 = 1;
					if (((Cfg.Script.AT_FirePointEvent)(this)).EvtID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0115;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent.GetHashCode();
					goto IL_00ab;
				case 6:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent)
					{
						num = 0;
						continue;
					}
					goto IL_00ab;
				case 2:
					if (((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent)
					{
						num = 1;
						continue;
					}
					goto IL_0120;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.AT_FirePointEvent)(this)).EvtID.GetHashCode()));
						goto IL_0115;
					}
					IL_0120:
					num = 3;
					continue;
					IL_0115:
					num = 2;
					continue;
					IL_00ab:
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
						goto __obf_state_459_default;
			__obf_state_459_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_459_5:
				if (((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent)
				{
					goto __obf_state_459_2;
				}
				goto IL_0056;
			__obf_state_459_default:
				if (((Cfg.Script.AT_FirePointEvent)(this)).EvtID != 0)
				{
					goto __obf_state_459_7;
				}
				goto IL_0092;
			__obf_state_459_6:
				if (((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent)
				{
					goto __obf_state_459_1;
				}
				goto IL_0113;
			__obf_state_459_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0056;
			__obf_state_459_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.AT_FirePointEvent)(this)).EvtID));
				goto IL_0092;
			__obf_state_459_4:
				if (_unknownFields != null)
				{
					goto __obf_state_459_3;
				}
				return;
			__obf_state_459_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0113;
				}
			IL_0113:
				goto __obf_state_459_5;
			IL_0056:
				goto __obf_state_459_4;
			IL_0092:
				goto __obf_state_459_6;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += 2;
					goto IL_010e;
				case 4:
					if (((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent)
					{
						num = 7;
						continue;
					}
					goto IL_010e;
				case 6:
					if (((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.AT_FirePointEvent)(this)).EvtID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00d4;
				case 2:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0065;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.AT_FirePointEvent)(this)).EvtID))));
					goto IL_00d4;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00d4:
					num = 6;
					continue;
					IL_010e:
					num = 5;
					continue;
					IL_0065:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AT_FirePointEvent other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_460_default;
			__obf_state_460_5:
				if (((Cfg.Script.AT_FirePointEvent)(other)).IsEnemyEvent)
				{
					goto __obf_state_460_4;
				}
				goto IL_00b3;
			__obf_state_460_4:
				((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent = ((((Cfg.Script.AT_FirePointEvent)(other)).IsEnemyEvent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00b3;
			__obf_state_460_3:
				((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent = ((((Cfg.Script.AT_FirePointEvent)(other)).IsTeamEvent ? ((byte)1) : ((byte)0))) != 0;
				goto IL_006e;
			__obf_state_460_default:
				if (((Cfg.Script.AT_FirePointEvent)(other)).EvtID != 0)
				{
					goto __obf_state_460_0;
				}
				goto IL_0066;
			__obf_state_460_1:
				if (((Cfg.Script.AT_FirePointEvent)(other)).IsTeamEvent)
				{
					goto __obf_state_460_3;
				}
				goto IL_006e;
			__obf_state_460_0:
				((Cfg.Script.AT_FirePointEvent)(this)).EvtID = (((Cfg.Script.AT_FirePointEvent)(other)).EvtID);
				goto IL_0066;
			__obf_state_460_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b3:
				goto __obf_state_460_6;
			IL_0066:
				goto __obf_state_460_1;
			IL_006e:
				goto __obf_state_460_5;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((Cfg.Script.AT_FirePointEvent)(this)).EvtID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Script.AT_FirePointEvent)(this)).IsEnemyEvent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 != (uint)8) ? 6 : 4);
						continue;
					case 1:
						((Cfg.Script.AT_FirePointEvent)(this)).IsTeamEvent = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
